using System.Text.Json;
using System.Text.Json.Serialization;
using SubspaceProtocols.Core;

namespace SubspaceProtocols.Data;

public sealed class CorridorPosterEntry
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("pool")]
    public string Pool { get; set; } = string.Empty;

    [JsonPropertyName("style")]
    public string Style { get; set; } = "BrengopYellow";

    [JsonPropertyName("assetKey")]
    public string AssetKey { get; set; } = string.Empty;

    [JsonPropertyName("minDayKey")]
    public string MinDayKey { get; set; } = string.Empty;

    [JsonPropertyName("powerPrefix")]
    public string PowerPrefix { get; set; } = string.Empty;

    [JsonPropertyName("requiresBrownout")]
    public bool RequiresBrownout { get; set; }

    [JsonPropertyName("wallLabelTop")]
    public string WallLabelTop { get; set; } = string.Empty;

    [JsonPropertyName("wallLabelBottom")]
    public string WallLabelBottom { get; set; } = string.Empty;

    [JsonPropertyName("headline")]
    public string Headline { get; set; } = string.Empty;

    [JsonPropertyName("body")]
    public string Body { get; set; } = string.Empty;

    [JsonPropertyName("footer")]
    public string Footer { get; set; } = string.Empty;
}

public sealed class CorridorPosterDatabase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    [JsonPropertyName("posters")]
    public List<CorridorPosterEntry> Posters { get; set; } = [];

    public static CorridorPosterDatabase Load(string? explicitPath = null)
    {
        string path = string.IsNullOrWhiteSpace(explicitPath)
            ? Path.Combine(DataLoader.GetDataDirectory(), "corridor_posters.json")
            : explicitPath;

        if (!File.Exists(path))
            return new CorridorPosterDatabase();

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<CorridorPosterDatabase>(json, JsonOptions) ?? new CorridorPosterDatabase();
        }
        catch
        {
            return new CorridorPosterDatabase();
        }
    }

    public List<CorridorPosterEntry> SelectActivePosters(GameState state, ConfigFlags config, int maxCount = 3)
    {
        bool brownout = state.NextDayPowerBrownout || state.StokerOverloadedToday;
        List<CorridorPosterEntry> eligible = [];

        foreach (CorridorPosterEntry p in Posters)
        {
            if (p.RequiresBrownout && !brownout)
                continue;

            int minDay = ResolveMinDayFromConfig(p.MinDayKey, config);
            if (state.Day < minDay)
                continue;

            eligible.Add(p);
        }

        if (eligible.Count == 0)
            return [];

        // Prioritize brownout/stage-relevant posters first, then cycle deterministically by Day/RunSeed
        List<CorridorPosterEntry> ordered = eligible
            .OrderByDescending(p => p.RequiresBrownout && brownout)
            .ThenByDescending(p => !string.IsNullOrWhiteSpace(p.MinDayKey))
            .ToList();

        List<CorridorPosterEntry> selected = [];
        int count = Math.Min(maxCount, ordered.Count);
        int offset = Math.Abs(state.Day + (state.RunSeed & 0xFF)) % ordered.Count;
        for (int i = 0; i < count; i++)
        {
            selected.Add(ordered[(i + offset) % ordered.Count]);
        }
        return selected;
    }

    public static int ResolveMinDayFromConfig(string? minDayKey, ConfigFlags config)
    {
        if (string.IsNullOrWhiteSpace(minDayKey))
            return 1;

        return minDayKey.Trim() switch
        {
            "DayUnlockWarpScanner" => config.DayUnlockWarpScanner,
            "DayUnlockManualPart1" => config.DayUnlockManualPart1,
            "DayUnlockManualHulls" => config.DayUnlockManualHulls,
            "DayUnlockWaferCargo" => config.DayUnlockWaferCargo,
            "DayUnlockStoker" => config.DayUnlockStoker,
            "DayUnlockFaceBribes" => config.DayUnlockFaceBribes,
            "DayUnlockCargoBioScan" or "DayUnlockBioQuarantine" => config.DayUnlockCargoBioScan,
            "DayUnlockHostilityDestroy" => config.DayUnlockHostilityDestroy,
            "DayUnlockTransitPass" => config.DayUnlockTransitPass,
            "DayPactClimax" or "DayUnlockClimax" => config.DayPactClimax,
            _ => 1
        };
    }
}

public sealed class CorridorBarkDatabase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    [JsonPropertyName("corridorStateCaptions")]
    public Dictionary<string, string> CorridorStateCaptions { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    [JsonPropertyName("barks")]
    public Dictionary<string, Dictionary<string, List<string>>> Barks { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public static CorridorBarkDatabase Load(string? explicitPath = null)
    {
        string path = string.IsNullOrWhiteSpace(explicitPath)
            ? Path.Combine(DataLoader.GetDataDirectory(), "corridor_barks.json")
            : explicitPath;

        if (!File.Exists(path))
            return new CorridorBarkDatabase();

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<CorridorBarkDatabase>(json, JsonOptions) ?? new CorridorBarkDatabase();
        }
        catch
        {
            return new CorridorBarkDatabase();
        }
    }

    public string ResolveStageKey(GameState state, ConfigFlags config)
    {
        if (state.KordaniSabotageAuditOccurred || state.BerthSearchAuditOccurred)
            return "postAuditMorning";
        if (state.NextDayPowerBrownout || state.StokerOverloadedToday)
            return "brownoutMorning";
        if (state.Day >= config.DayPactClimax)
            return "stage4_postClimaxFallout";
        if (state.Day >= config.DayUnlockCargoBioScan)
            return "stage3_climaxForeshadowing";
        if (state.Day >= config.DayUnlockWaferCargo)
            return "stage2_openTurfWar";
        return "stage1_mundaneFriction";
    }

    public string PickBarkForRole(GameState state, ConfigFlags config, CorridorSpriteRole role, int salt)
    {
        string stageKey = ResolveStageKey(state, config);
        string roleKey = role.ToString();

        if (Barks.TryGetValue(stageKey, out var stageMap) &&
            stageMap.TryGetValue(roleKey, out var lines) &&
            lines.Count > 0)
        {
            int idx = Math.Abs(state.Day * 17 + state.RunSeed + salt) % lines.Count;
            string line = lines[idx];
            return line.Length >= 100 ? line[..99] : line;
        }

        if (Barks.TryGetValue("stage1_mundaneFriction", out var fallbackMap) &&
            fallbackMap.TryGetValue(roleKey, out var fallbackLines) &&
            fallbackLines.Count > 0)
        {
            string line = fallbackLines[Math.Abs(salt) % fallbackLines.Count];
            return line.Length >= 100 ? line[..99] : line;
        }

        return string.Empty;
    }
}
