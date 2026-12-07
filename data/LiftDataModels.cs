using System.Text.Json;
using System.Text.Json.Serialization;
using SubspaceProtocols.Core;

namespace SubspaceProtocols.Data;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LiftFallbackTheme
{
    FtcScraped = 0,
    BrengopYellow = 1,
    FlareAmber = 2,
    KordaniRed = 3,
    AmberWarning = 4,
    KordaniMonochrome = 5
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LiftShaftEvent
{
    Normal = 0,
    BrownoutStall = 1,
    QuarantineDeck = 2,
    MartialLockdown = 3
}

public sealed class LiftPosterEntry
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("assetKey")]
    public string AssetKey { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("headline")]
    public string Headline { get; set; } = string.Empty;

    [JsonPropertyName("body")]
    public string Body { get; set; } = string.Empty;

    [JsonPropertyName("footer")]
    public string Footer { get; set; } = string.Empty;

    [JsonPropertyName("fallbackTheme")]
    public LiftFallbackTheme FallbackTheme { get; set; } = LiftFallbackTheme.FtcScraped;
}

public sealed class LiftPosterDatabase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    [JsonPropertyName("posters")]
    public List<LiftPosterEntry> Posters { get; set; } = [];

    public static LiftPosterDatabase Load(string? explicitPath = null)
    {
        if (string.IsNullOrWhiteSpace(explicitPath))
        {
            return DataLoader.LoadJson<LiftPosterDatabase>("lift_posters.json") ?? new LiftPosterDatabase();
        }

        if (!File.Exists(explicitPath))
            return new LiftPosterDatabase();

        try
        {
            string json = File.ReadAllText(explicitPath);
            return JsonSerializer.Deserialize<LiftPosterDatabase>(json, JsonOptions) ?? new LiftPosterDatabase();
        }
        catch
        {
            return new LiftPosterDatabase();
        }
    }

    public LiftPosterEntry? FindById(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        for (int i = 0; i < Posters.Count; i++)
        {
            if (string.Equals(Posters[i].Id, id.Trim(), StringComparison.OrdinalIgnoreCase))
                return Posters[i];
        }
        return null;
    }
}

public sealed class LiftDayScheduleEntry
{
    [JsonPropertyName("day")]
    public int Day { get; set; } = 1;

    [JsonPropertyName("rightPosterId")]
    public string RightPosterId { get; set; } = "bmc_productivity";

    [JsonPropertyName("leftOverpastePosterId")]
    public string? LeftOverpastePosterId { get; set; }

    [JsonPropertyName("shaftEvent")]
    public LiftShaftEvent ShaftEvent { get; set; } = LiftShaftEvent.Normal;

    [JsonPropertyName("paLine")]
    public string? PaLine { get; set; }

    [JsonPropertyName("paRuleGroup")]
    public string? PaRuleGroup { get; set; }
}

public sealed class ResolvedLiftRidePlan
{
    public int Day { get; init; }
    public LiftPosterEntry? LeftBasePoster { get; init; }
    public LiftPosterEntry? LeftOverpastePoster { get; init; }
    public LiftPosterEntry? RightPoster { get; init; }
    public bool IsBrownoutStall { get; init; }
    public LiftShaftEvent Deck2VisualEvent { get; init; } = LiftShaftEvent.Normal;
    public LiftShaftEvent EffectiveShaftEvent { get; init; } = LiftShaftEvent.Normal;
    public string ScheduledPaLine { get; init; } = string.Empty;
    public string BrownoutStallPaLine { get; init; } = string.Empty;

    public bool HasLeftOverpaste => LeftOverpastePoster != null;
    public LiftPosterEntry? PrimaryLeftPoster => LeftOverpastePoster ?? LeftBasePoster;
    public bool HasAnyPaBroadcast =>
        !string.IsNullOrWhiteSpace(ScheduledPaLine) ||
        (IsBrownoutStall && !string.IsNullOrWhiteSpace(BrownoutStallPaLine));
}

/// <summary>
/// Loads data/lift_schedule.json and resolves the active 28-day Deck 4 Cage Lift ride plan
/// (posters, shaft events, player-driven Stoker brownout stall, and reactive PA broadcasts).
/// Strictly decoupled from Raylib.
/// </summary>
public sealed class LiftScheduleDatabase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    [JsonPropertyName("defaultLeftBasePosterId")]
    public string DefaultLeftBasePosterId { get; set; } = "ftc_torn";

    [JsonPropertyName("brownoutStallPaLine")]
    public string BrownoutStallPaLine { get; set; } = string.Empty;

    [JsonPropertyName("reactivePaGroups")]
    public Dictionary<string, Dictionary<string, string>> ReactivePaGroups { get; set; } =
        new(StringComparer.OrdinalIgnoreCase);

    [JsonPropertyName("days")]
    public List<LiftDayScheduleEntry> Days { get; set; } = [];

    public static LiftScheduleDatabase Load(string? explicitPath = null)
    {
        if (string.IsNullOrWhiteSpace(explicitPath))
        {
            return DataLoader.LoadJson<LiftScheduleDatabase>("lift_schedule.json") ?? new LiftScheduleDatabase();
        }

        if (!File.Exists(explicitPath))
            return new LiftScheduleDatabase();

        try
        {
            string json = File.ReadAllText(explicitPath);
            return JsonSerializer.Deserialize<LiftScheduleDatabase>(json, JsonOptions) ?? new LiftScheduleDatabase();
        }
        catch
        {
            return new LiftScheduleDatabase();
        }
    }

    public LiftDayScheduleEntry GetEntryForDay(int day)
    {
        int clamped = Math.Clamp(day, 1, Constants.MaxCampaignDay);
        for (int i = 0; i < Days.Count; i++)
        {
            if (Days[i].Day == clamped)
                return Days[i];
        }

        if (Days.Count > 0)
            return Days[Days.Count - 1];

        return new LiftDayScheduleEntry { Day = clamped };
    }

    public ResolvedLiftRidePlan ResolveRidePlan(
        GameState state,
        LiftPosterDatabase posters,
        DebugBrownoutForceMode brownoutForce = DebugBrownoutForceMode.Auto)
    {
        int clampedDay = Math.Clamp(state.Day, 1, Constants.MaxCampaignDay);
        LiftDayScheduleEntry entry = GetEntryForDay(clampedDay);

        bool isBrownoutStall = brownoutForce == DebugBrownoutForceMode.ForceOn ||
                               (brownoutForce != DebugBrownoutForceMode.ForceOff && state.NextDayPowerBrownout);

        LiftShaftEvent deck2Event = entry.ShaftEvent == LiftShaftEvent.BrownoutStall
            ? LiftShaftEvent.Normal
            : entry.ShaftEvent;
        LiftShaftEvent effectiveEvent = isBrownoutStall
            ? LiftShaftEvent.BrownoutStall
            : deck2Event;

        string scheduledPa = ResolveScheduledPaLine(entry, state);
        string stallPa = isBrownoutStall ? (BrownoutStallPaLine ?? string.Empty).Trim() : string.Empty;

        return new ResolvedLiftRidePlan
        {
            Day = clampedDay,
            LeftBasePoster = posters.FindById(DefaultLeftBasePosterId),
            LeftOverpastePoster = posters.FindById(entry.LeftOverpastePosterId),
            RightPoster = posters.FindById(entry.RightPosterId),
            IsBrownoutStall = isBrownoutStall,
            Deck2VisualEvent = deck2Event,
            EffectiveShaftEvent = effectiveEvent,
            ScheduledPaLine = scheduledPa,
            BrownoutStallPaLine = stallPa
        };
    }

    private string ResolveScheduledPaLine(LiftDayScheduleEntry entry, GameState state)
    {
        if (!string.IsNullOrWhiteSpace(entry.PaRuleGroup))
        {
            string groupKey = entry.PaRuleGroup.Trim();
            if (string.Equals(groupKey, "day19_fallout", StringComparison.OrdinalIgnoreCase))
            {
                if (state.ChuteReportedToVorst)
                    return GetReactiveLine(groupKey, "chuteReportedToVorst");
                if (state.AcceptedNixaLedger)
                    return GetReactiveLine(groupKey, "acceptedNixaLedger");
                if (state.GuvTrust >= 2)
                    return GetReactiveLine(groupKey, "guvTrustHigh");
                return GetReactiveLine(groupKey, "fallback");
            }

            if (string.Equals(groupKey, "day24_fallout", StringComparison.OrdinalIgnoreCase))
            {
                if (state.OrlaVanceStatus is OrlaVanceStatus.Detained or OrlaVanceStatus.Destroyed)
                    return GetReactiveLine(groupKey, "orlaImpounded");
                if (state.KdfTrust >= state.BmcTrust && state.KdfTrust >= state.GuvTrust && state.KdfTrust >= 2)
                    return GetReactiveLine(groupKey, "kdfDominant");
                if (state.BmcTrust >= 2)
                    return GetReactiveLine(groupKey, "bmcHigh");
                return GetReactiveLine(groupKey, "fallback");
            }

            if (string.Equals(groupKey, "day27_endgame", StringComparison.OrdinalIgnoreCase))
            {
                return state.LockedFactionPath switch
                {
                    LockedFactionPath.GuvExtraction => GetReactiveLine(groupKey, "guvExtraction"),
                    LockedFactionPath.KdfIronCollar => GetReactiveLine(groupKey, "kdfIronCollar"),
                    LockedFactionPath.BmcBuyout => GetReactiveLine(groupKey, "bmcBuyout"),
                    _ => GetReactiveLine(groupKey, "fallback")
                };
            }
        }

        return string.IsNullOrWhiteSpace(entry.PaLine) ? string.Empty : entry.PaLine.Trim();
    }

    private string GetReactiveLine(string groupKey, string branchKey)
    {
        if (ReactivePaGroups.TryGetValue(groupKey, out Dictionary<string, string>? group))
        {
            foreach (KeyValuePair<string, string> kvp in group)
            {
                if (string.Equals(kvp.Key, branchKey, StringComparison.OrdinalIgnoreCase))
                    return (kvp.Value ?? string.Empty).Trim();
            }

            foreach (KeyValuePair<string, string> kvp in group)
            {
                if (string.Equals(kvp.Key, "fallback", StringComparison.OrdinalIgnoreCase))
                    return (kvp.Value ?? string.Empty).Trim();
            }
        }

        return string.Empty;
    }
}
