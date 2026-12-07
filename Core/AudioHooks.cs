using System.Text.Json;
using System.Text.Json.Serialization;
using Raylib_cs;

namespace SubspaceProtocols.Core;

public sealed class OfficerVoiceSettings
{
    [JsonPropertyName("officerAnchorMatch")]
    public string OfficerAnchorMatch { get; set; } = "Send subspace protocols";

    [JsonPropertyName("officerConsoleCooldownMs")]
    public int OfficerConsoleCooldownMs { get; set; } = 62;

    [JsonPropertyName("officerConsolePitch")]
    public float OfficerConsolePitch { get; set; } = 1.0f;

    [JsonPropertyName("officerConsoleJitter")]
    public float OfficerConsoleJitter { get; set; } = 0.025f;

    [JsonPropertyName("officerConsoleVolume")]
    public float OfficerConsoleVolume { get; set; } = 0.75f;
}

public sealed class SpeciesVoiceProfile
{
    [JsonPropertyName("bank")]
    public string Bank { get; set; } = "Human_GU";

    [JsonPropertyName("cooldownMs")]
    public int CooldownMs { get; set; } = 68;

    [JsonPropertyName("pitchMin")]
    public float PitchMin { get; set; } = 0.94f;

    [JsonPropertyName("pitchMax")]
    public float PitchMax { get; set; } = 1.06f;

    [JsonPropertyName("jitter")]
    public float Jitter { get; set; } = 0.04f;

    [JsonPropertyName("volume")]
    public float Volume { get; set; } = 0.85f;
}

/// <summary>
/// Audio event logger, comms voice bank runtime, and Raylib audio device manager.
/// Gracefully runs in headless mode and with missing .wav files without throwing.
/// </summary>
public static class AudioHooks
{
    private const int MaxLoggedEvents = 128;
    private const int AliasesPerClip = 3;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private sealed class VoiceProfilesDocument
    {
        [JsonPropertyName("officerSettings")]
        public OfficerVoiceSettings? OfficerSettings { get; set; }

        [JsonPropertyName("speciesProfiles")]
        public Dictionary<string, SpeciesVoiceProfile>? SpeciesProfiles { get; set; }
    }

    private sealed class LoadedClipSlot
    {
        public Sound BaseSound;
        public Sound[] Aliases = [];
        public int NextAliasIndex;
    }

    private static readonly List<string> RecentEvents = [];
    private static readonly List<string> CommsEventLog = [];
    private static readonly Dictionary<string, SpeciesVoiceProfile> SpeciesProfiles = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, LoadedClipSlot> SystemClips = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, List<LoadedClipSlot>> VoiceBankClips = new(StringComparer.OrdinalIgnoreCase);
    private static readonly List<Sound> LoadedBaseSounds = [];
    private static readonly List<Sound> LoadedAliases = [];
    private static readonly Random Rng = new();

    private static OfficerVoiceSettings _officerSettings = new();
    private static bool _profilesLoaded;
    private static float _blipCooldownSeconds;
    private static bool _captainLineOpen;
    private static int _lastClipIndex = -1;

    // Preserved legacy public surface
    public static IReadOnlyList<string> LoggedEvents => RecentEvents;
    public static string LastPlayedSoundId { get; private set; } = "NONE";
    public static float MasterVolume { get; set; } = 0.80f;
    public static bool IsMuted { get; set; } = false;

    // Extended comms audio & voice profile surface
    public static bool IsAudioDeviceInitialized { get; private set; }
    public static int ActiveSoundCount { get; private set; }
    public static int ActiveSoundAliasCount { get; private set; }
    public static int LoadedSpeciesProfileCount => SpeciesProfiles.Count;
    public static string ActivePresentedSpecies { get; private set; } = "Human";
    public static string ActiveVoiceBank { get; private set; } = "Human_GU";
    public static float ActiveEncounterBasePitch { get; private set; } = 1.0f;
    public static bool ActiveUseRadioSquelch { get; private set; } = true;
    public static bool IsAnchorBlipSuppressed { get; private set; }
    public static float CurrentBlipCooldownSeconds => _blipCooldownSeconds;
    public static IReadOnlyList<string> CommsEvents => CommsEventLog;

    public static void Play(string soundId)
    {
        if (string.IsNullOrWhiteSpace(soundId))
            return;

        LastPlayedSoundId = IsMuted ? $"{soundId} [MUTED]" : soundId;
        AppendBounded(RecentEvents, soundId);
    }

    public static void PlayLiftGateClose()
    {
        Play("lift_gate_close");
        PlaySystemClip("lift_gate_close", 1.0f, 0.72f);
    }

    public static void PlayLiftMotorPulse()
    {
        Play("lift_motor_pulse");
        PlaySystemClip("lift_motor_pulse", 1.0f, 0.36f);
    }

    public static void PlayLiftFloorTick()
    {
        Play("lift_floor_tick");
        PlaySystemClip("lift_floor_tick", 1.0f, 0.55f);
    }

    public static void PlayLiftPaChime()
    {
        Play("lift_pa_chime");
        PlaySystemClip("lift_pa_chime", 1.0f, 0.68f);
    }

    public static void PlayLiftBrownoutCut()
    {
        Play("lift_brownout_cut");
        PlaySystemClip("lift_brownout_cut", 1.0f, 0.80f);
    }

    public static void PlayLiftGateOpen()
    {
        Play("lift_gate_open");
        PlaySystemClip("lift_gate_open", 1.0f, 0.72f);
    }

    public static void Initialize(
        bool headlessMode = false,
        string? voiceProfilesPathOverride = null,
        string? commsAudioDirOverride = null)
    {
        // Cleanly release any prior audio resources before re-initializing.
        if (IsAudioDeviceInitialized || LoadedBaseSounds.Count > 0 || LoadedAliases.Count > 0)
        {
            Shutdown();
        }

        LoadVoiceProfiles(voiceProfilesPathOverride);

        if (headlessMode)
            return;

        try
        {
            if (!Raylib.IsAudioDeviceReady())
            {
                Raylib.InitAudioDevice();
            }

            if (!Raylib.IsAudioDeviceReady())
                return;

            IsAudioDeviceInitialized = true;
            string commsDir = string.IsNullOrWhiteSpace(commsAudioDirOverride)
                ? Path.Combine(AppContext.BaseDirectory, "assets", "audio", "comms")
                : commsAudioDirOverride;
            string? sfxDir = string.IsNullOrWhiteSpace(commsAudioDirOverride)
                ? Path.Combine(AppContext.BaseDirectory, "assets", "audio", "sfx")
                : null;

            ScanAndLoadCommsAudio(commsDir, sfxDir);
        }
        catch
        {
            // Audio hardware/driver unavailable; continue silently.
            IsAudioDeviceInitialized = RaylibIsDeviceReadySafe();
        }
    }

    public static void Shutdown()
    {
        StopActiveCommsVoices();

        if (IsAudioDeviceInitialized)
        {
            for (int i = 0; i < LoadedAliases.Count; i++)
            {
                try
                {
                    Raylib.UnloadSoundAlias(LoadedAliases[i]);
                }
                catch
                {
                }
            }

            for (int i = 0; i < LoadedBaseSounds.Count; i++)
            {
                try
                {
                    Raylib.UnloadSound(LoadedBaseSounds[i]);
                }
                catch
                {
                }
            }
        }

        LoadedAliases.Clear();
        LoadedBaseSounds.Clear();
        SystemClips.Clear();
        VoiceBankClips.Clear();
        ActiveSoundCount = 0;
        ActiveSoundAliasCount = 0;

        if (IsAudioDeviceInitialized)
        {
            try
            {
                if (Raylib.IsAudioDeviceReady())
                {
                    Raylib.CloseAudioDevice();
                }
            }
            catch
            {
            }

            IsAudioDeviceInitialized = false;
        }
    }

    public static string NormalizeSpeciesKey(string? presentedSpecies)
    {
        if (string.IsNullOrWhiteSpace(presentedSpecies))
            return "Human";

        string trimmed = presentedSpecies.Trim();
        return trimmed.ToLowerInvariant() switch
        {
            "human" => "Human",
            "helani" => "Helani",
            "klaasari" => "Klaasari",
            "thane" => "Thane",
            "veldor" => "Veldor",
            "kordani" => "Kordani",
            "brengop" => "Brengop",
            "krushvak" => "Krushvak",
            "hunborian" or "hun-borian" or "hun borian" => "HunBorian",
            "oruun" or "orun" => "Oruun",
            "prunjun" => "Prunjun",
            "tolvak" => "Tolvak",
            "dopple" => "Human", // Zero-Tell Dopple Rule: never leak internal impostor species
            _ => "Human"
        };
    }

    public static SpeciesVoiceProfile GetSpeciesProfile(string? presentedSpecies)
    {
        EnsureProfilesLoaded();
        string key = NormalizeSpeciesKey(presentedSpecies);
        if (SpeciesProfiles.TryGetValue(key, out SpeciesVoiceProfile? profile))
            return profile;
        if (SpeciesProfiles.TryGetValue("Human", out SpeciesVoiceProfile? fallback))
            return fallback;
        return new SpeciesVoiceProfile();
    }

    public static OfficerVoiceSettings GetOfficerSettings()
    {
        EnsureProfilesLoaded();
        return _officerSettings;
    }

    public static void BeginEncounterVoice(string presentedSpecies, int seed, bool useRadioSquelch = true)
    {
        EnsureProfilesLoaded();

        string canonical = NormalizeSpeciesKey(presentedSpecies);
        SpeciesVoiceProfile profile = GetSpeciesProfile(canonical);

        ActivePresentedSpecies = canonical;
        ActiveVoiceBank = string.IsNullOrWhiteSpace(profile.Bank) ? "Human_GU" : profile.Bank;
        ActiveUseRadioSquelch = useRadioSquelch;

        float minPitch = Math.Min(profile.PitchMin, profile.PitchMax);
        float maxPitch = Math.Max(profile.PitchMin, profile.PitchMax);
        float t = ComputeDeterministicUnit(canonical, seed);
        ActiveEncounterBasePitch = Math.Clamp(minPitch + (maxPitch - minPitch) * t, 0.5f, 2.0f);

        _blipCooldownSeconds = 0f;
        IsAnchorBlipSuppressed = false;
        _captainLineOpen = false;
        _lastClipIndex = -1;
    }

    public static void TickCommsCooldown(float rawDeltaSeconds)
    {
        if (rawDeltaSeconds <= 0f || _blipCooldownSeconds <= 0f)
            return;

        _blipCooldownSeconds = Math.Max(0f, _blipCooldownSeconds - rawDeltaSeconds);
    }

    public static void OnCommsLineStart(bool isOfficer, bool isCaptain, string lineText)
    {
        EnsureProfilesLoaded();

        _blipCooldownSeconds = 0f;
        string text = lineText ?? string.Empty;
        string anchor = _officerSettings.OfficerAnchorMatch;

        if (isOfficer &&
            !string.IsNullOrWhiteSpace(anchor) &&
            text.Contains(anchor, StringComparison.OrdinalIgnoreCase))
        {
            PlaySystemClip("officer_protocols", 1.0f, _officerSettings.OfficerConsoleVolume);
            RecordCommsEvent("officer_protocols");
            IsAnchorBlipSuppressed = true;
            _captainLineOpen = false;
            return;
        }

        IsAnchorBlipSuppressed = false;

        if (isCaptain)
        {
            _captainLineOpen = true;
            if (ActiveUseRadioSquelch)
            {
                PlaySystemClip("squelch_open", 1.0f, GetSpeciesProfile(ActivePresentedSpecies).Volume);
                RecordCommsEvent("squelch_open");
            }
        }
        else
        {
            _captainLineOpen = false;
        }
    }

    public static bool OnCommsCharRevealed(char revealedChar, bool isOfficer, bool isCaptain)
    {
        if (!char.IsLetterOrDigit(revealedChar))
            return false;

        if (IsAnchorBlipSuppressed || _blipCooldownSeconds > 0f)
            return false;

        EnsureProfilesLoaded();

        if (isOfficer)
        {
            float jitter = Math.Max(0f, _officerSettings.OfficerConsoleJitter);
            float pitch = Math.Clamp(
                _officerSettings.OfficerConsolePitch * (1.0f + NextSignedUnit() * jitter),
                0.5f,
                2.0f);

            PlaySystemClip("officer_console_blip", pitch, _officerSettings.OfficerConsoleVolume);
            _blipCooldownSeconds = Math.Max(0f, _officerSettings.OfficerConsoleCooldownMs / 1000.0f);
            RecordCommsEvent("officer_console_blip");
            Play("comms_type_officer");
            return true;
        }

        if (isCaptain)
        {
            SpeciesVoiceProfile profile = GetSpeciesProfile(ActivePresentedSpecies);
            string bank = string.IsNullOrWhiteSpace(ActiveVoiceBank) ? profile.Bank : ActiveVoiceBank;
            float jitter = Math.Max(0f, profile.Jitter);
            float pitch = Math.Clamp(
                ActiveEncounterBasePitch * (1.0f + NextSignedUnit() * jitter),
                0.5f,
                2.0f);

            if (VoiceBankClips.TryGetValue(bank, out List<LoadedClipSlot>? clips) && clips.Count > 0)
            {
                int clipIdx = PickNonRepeatingClipIndex(clips.Count, _lastClipIndex, Rng);
                if (clipIdx >= 0 && clipIdx < clips.Count)
                {
                    _lastClipIndex = clipIdx;
                    PlayClipSlot(clips[clipIdx], pitch, profile.Volume);
                }
            }

            _blipCooldownSeconds = Math.Max(0f, profile.CooldownMs / 1000.0f);
            RecordCommsEvent($"voice_blip:{bank}");
            Play("comms_type_captain");
            return true;
        }

        return false;
    }

    public static void OnCommsLineEnd(bool isCaptain)
    {
        bool wasAnchorSuppressed = IsAnchorBlipSuppressed;
        IsAnchorBlipSuppressed = false;

        if (wasAnchorSuppressed && !isCaptain)
        {
            StopSystemClip("officer_protocols");
        }

        if (isCaptain && _captainLineOpen)
        {
            _captainLineOpen = false;
            if (ActiveUseRadioSquelch)
            {
                PlaySystemClip("squelch_close", 1.0f, GetSpeciesProfile(ActivePresentedSpecies).Volume);
                RecordCommsEvent("squelch_close");
            }
        }
    }

    public static void StopActiveCommsVoices()
    {
        if (IsAudioDeviceInitialized)
        {
            for (int i = 0; i < LoadedAliases.Count; i++)
            {
                try
                {
                    Raylib.StopSound(LoadedAliases[i]);
                }
                catch
                {
                }
            }

            for (int i = 0; i < LoadedBaseSounds.Count; i++)
            {
                try
                {
                    Raylib.StopSound(LoadedBaseSounds[i]);
                }
                catch
                {
                }
            }
        }

        _blipCooldownSeconds = 0f;
        IsAnchorBlipSuppressed = false;
        _captainLineOpen = false;
    }

    private static void StopSystemClip(string key)
    {
        if (!IsAudioDeviceInitialized || string.IsNullOrWhiteSpace(key))
            return;

        if (!SystemClips.TryGetValue(key, out LoadedClipSlot? slot))
            return;

        try
        {
            Raylib.StopSound(slot.BaseSound);
        }
        catch
        {
        }

        for (int i = 0; i < slot.Aliases.Length; i++)
        {
            try
            {
                Raylib.StopSound(slot.Aliases[i]);
            }
            catch
            {
            }
        }
    }

    public static int PickNonRepeatingClipIndex(int clipCount, int lastIndex, Random? rng = null)
    {
        if (clipCount <= 0)
            return -1;
        if (clipCount == 1)
            return 0;

        Random random = rng ?? Rng;
        if (lastIndex < 0 || lastIndex >= clipCount)
            return random.Next(clipCount);

        int pick = random.Next(clipCount - 1);
        return pick >= lastIndex ? pick + 1 : pick;
    }

    public static void ClearEventHistory()
    {
        RecentEvents.Clear();
        CommsEventLog.Clear();
        LastPlayedSoundId = "NONE";
    }

    private static void EnsureProfilesLoaded()
    {
        if (!_profilesLoaded)
        {
            LoadVoiceProfiles(null);
        }
    }

    private static void LoadVoiceProfiles(string? voiceProfilesPathOverride)
    {
        SpeciesProfiles.Clear();
        _officerSettings = new OfficerVoiceSettings();

        string path = string.IsNullOrWhiteSpace(voiceProfilesPathOverride)
            ? Path.Combine(AppContext.BaseDirectory, "data", "voice_profiles.json")
            : voiceProfilesPathOverride;

        try
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                VoiceProfilesDocument? doc = JsonSerializer.Deserialize<VoiceProfilesDocument>(json, JsonOptions);
                if (doc?.OfficerSettings != null)
                {
                    _officerSettings = doc.OfficerSettings;
                }
                if (doc?.SpeciesProfiles != null)
                {
                    foreach (KeyValuePair<string, SpeciesVoiceProfile> kvp in doc.SpeciesProfiles)
                    {
                        if (!string.IsNullOrWhiteSpace(kvp.Key) && kvp.Value != null)
                        {
                            SpeciesProfiles[NormalizeSpeciesKey(kvp.Key)] = kvp.Value;
                        }
                    }
                }
            }
        }
        catch
        {
            // Fall back cleanly to built-in defaults below.
        }

        SeedMissingDefaultProfiles();
        _profilesLoaded = true;
    }

    private static void SeedMissingDefaultProfiles()
    {
        void Ensure(string species, string bank, int cooldownMs, float pitchMin, float pitchMax, float jitter, float volume)
        {
            if (!SpeciesProfiles.ContainsKey(species))
            {
                SpeciesProfiles[species] = new SpeciesVoiceProfile
                {
                    Bank = bank,
                    CooldownMs = cooldownMs,
                    PitchMin = pitchMin,
                    PitchMax = pitchMax,
                    Jitter = jitter,
                    Volume = volume
                };
            }
        }

        Ensure("Human", "Human_GU", 68, 0.94f, 1.06f, 0.04f, 0.85f);
        Ensure("Helani", "Human_GU", 120, 0.96f, 1.04f, 0.015f, 0.82f);
        Ensure("Klaasari", "GU_Alien", 65, 1.12f, 1.24f, 0.045f, 0.85f);
        Ensure("Thane", "GU_Alien", 74, 0.76f, 0.88f, 0.035f, 0.88f);
        Ensure("Veldor", "GU_Alien", 70, 0.92f, 1.04f, 0.05f, 0.84f);
        Ensure("Kordani", "Kordani", 66, 0.86f, 0.98f, 0.035f, 0.88f);
        Ensure("Brengop", "Brengop", 64, 1.04f, 1.18f, 0.055f, 0.86f);
        Ensure("Krushvak", "Krushvak", 72, 0.74f, 0.86f, 0.045f, 0.92f);
        Ensure("HunBorian", "HunBorian", 75, 0.84f, 0.94f, 0.03f, 0.84f);
        Ensure("Oruun", "Oruun", 78, 0.78f, 0.88f, 0.02f, 0.86f);
        Ensure("Prunjun", "Prunjun", 58, 1.18f, 1.34f, 0.065f, 0.85f);
        Ensure("Tolvak", "Tolvak", 64, 0.96f, 1.10f, 0.05f, 0.85f);
    }

    private static void ScanAndLoadCommsAudio(string commsDir, string? sfxDir = null)
    {
        if (!string.IsNullOrWhiteSpace(commsDir) && Directory.Exists(commsDir))
        {
            string systemDir = Path.Combine(commsDir, "system");
            LoadSystemClipsFromDirectory(systemDir);

            string voicesDir = Path.Combine(commsDir, "voices");
            if (Directory.Exists(voicesDir))
            {
                string[] bankDirs = Directory.GetDirectories(voicesDir);
                Array.Sort(bankDirs, StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < bankDirs.Length; i++)
                {
                    string bankName = Path.GetFileName(bankDirs[i]);
                    if (string.IsNullOrWhiteSpace(bankName))
                        continue;

                    string[] wavFiles = Directory.GetFiles(bankDirs[i], "*.wav", SearchOption.TopDirectoryOnly);
                    Array.Sort(wavFiles, StringComparer.OrdinalIgnoreCase);
                    List<LoadedClipSlot> bankList = [];
                    for (int j = 0; j < wavFiles.Length; j++)
                    {
                        LoadedClipSlot? slot = TryLoadClipSlot(wavFiles[j]);
                        if (slot != null)
                        {
                            bankList.Add(slot);
                        }
                    }

                    if (bankList.Count > 0)
                    {
                        VoiceBankClips[bankName] = bankList;
                    }
                }
            }
        }

        if (!string.IsNullOrWhiteSpace(sfxDir))
        {
            LoadSystemClipsFromDirectory(sfxDir);
        }

        RegisterLiftProceduralPlaceholders();

        ActiveSoundCount = LoadedBaseSounds.Count;
        ActiveSoundAliasCount = LoadedAliases.Count;
    }

    private static void LoadSystemClipsFromDirectory(string dir)
    {
        if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir))
            return;

        string[] wavFiles = Directory.GetFiles(dir, "*.wav", SearchOption.TopDirectoryOnly);
        Array.Sort(wavFiles, StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < wavFiles.Length; i++)
        {
            string key = Path.GetFileNameWithoutExtension(wavFiles[i]);
            if (SystemClips.ContainsKey(key))
                continue;

            LoadedClipSlot? slot = TryLoadClipSlot(wavFiles[i]);
            if (slot != null)
            {
                SystemClips[key] = slot;
            }
        }
    }

    private static readonly string[] LiftSynthKeys =
    [
        "lift_gate_close",
        "lift_motor_pulse",
        "lift_floor_tick",
        "lift_pa_chime",
        "lift_brownout_cut",
        "lift_gate_open"
    ];

    private static void RegisterLiftProceduralPlaceholders()
    {
        if (!IsAudioDeviceInitialized)
            return;

        for (int i = 0; i < LiftSynthKeys.Length; i++)
        {
            string key = LiftSynthKeys[i];
            if (SystemClips.ContainsKey(key))
                continue;

            byte[] wavBytes = BuildProceduralLiftWavBytes(key);
            LoadedClipSlot? slot = TryLoadSynthClipSlot(wavBytes);
            if (slot != null)
            {
                SystemClips[key] = slot;
            }
        }
    }

    private static LoadedClipSlot? TryLoadClipSlot(string wavPath)
    {
        try
        {
            Sound baseSound = Raylib.LoadSound(wavPath);
            if (!Raylib.IsSoundReady(baseSound))
                return null;

            return RegisterLoadedSoundSlot(baseSound);
        }
        catch
        {
            return null;
        }
    }

    private static LoadedClipSlot? TryLoadSynthClipSlot(byte[] wavBytes)
    {
        if (wavBytes.Length <= 44)
            return null;

        try
        {
            Wave wave = Raylib.LoadWaveFromMemory(".wav", wavBytes);
            if (!Raylib.IsWaveReady(wave))
                return null;

            Sound baseSound = Raylib.LoadSoundFromWave(wave);
            Raylib.UnloadWave(wave);
            if (!Raylib.IsSoundReady(baseSound))
                return null;

            return RegisterLoadedSoundSlot(baseSound);
        }
        catch
        {
            return null;
        }
    }

    private static LoadedClipSlot RegisterLoadedSoundSlot(Sound baseSound)
    {
        LoadedBaseSounds.Add(baseSound);
        List<Sound> aliasList = new(AliasesPerClip);
        for (int i = 0; i < AliasesPerClip; i++)
        {
            Sound alias = Raylib.LoadSoundAlias(baseSound);
            if (Raylib.IsSoundReady(alias))
            {
                aliasList.Add(alias);
                LoadedAliases.Add(alias);
            }
        }

        return new LoadedClipSlot
        {
            BaseSound = baseSound,
            Aliases = aliasList.ToArray(),
            NextAliasIndex = 0
        };
    }

    internal static byte[] BuildProceduralLiftWavBytes(string key)
    {
        const int sampleRate = 22050;
        float durationSec = key switch
        {
            "lift_floor_tick" => 0.085f,
            "lift_pa_chime" => 0.34f,
            "lift_motor_pulse" => 0.38f,
            "lift_brownout_cut" => 0.42f,
            _ => 0.22f
        };

        int sampleCount = Math.Max(256, (int)(sampleRate * durationSec));
        byte[] buffer = new byte[44 + sampleCount * 2];

        // RIFF/WAVE 16-bit mono PCM header
        WriteAscii(buffer, 0, "RIFF");
        WriteInt32Le(buffer, 4, 36 + sampleCount * 2);
        WriteAscii(buffer, 8, "WAVE");
        WriteAscii(buffer, 12, "fmt ");
        WriteInt32Le(buffer, 16, 16);
        WriteInt16Le(buffer, 20, 1); // PCM
        WriteInt16Le(buffer, 22, 1); // Mono
        WriteInt32Le(buffer, 24, sampleRate);
        WriteInt32Le(buffer, 28, sampleRate * 2);
        WriteInt16Le(buffer, 32, 2);
        WriteInt16Le(buffer, 34, 16);
        WriteAscii(buffer, 36, "data");
        WriteInt32Le(buffer, 40, sampleCount * 2);

        uint noiseState = 0x5A17E11Au;
        double phaseA = 0.0;
        double phaseB = 0.0;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float u = i / (float)(sampleCount - 1);
            noiseState ^= noiseState << 13;
            noiseState ^= noiseState >> 17;
            noiseState ^= noiseState << 5;
            float noise = ((noiseState & 0xFFFF) / 32767.5f) - 1.0f;

            float sample = 0f;
            switch (key)
            {
                case "lift_gate_close":
                {
                    float env = MathF.Exp(-t * 16f);
                    float latchBurst = t > 0.045f && t < 0.095f ? MathF.Exp(-(t - 0.045f) * 42f) : 0f;
                    float thud = MathF.Sin(2f * MathF.PI * 82f * t) * env * 0.55f;
                    float clack = (MathF.Sin(2f * MathF.PI * 235f * t) * 0.30f + noise * 0.35f) * latchBurst;
                    sample = (thud + clack) * 0.65f;
                    break;
                }
                case "lift_gate_open":
                {
                    float env = MathF.Exp(-t * 14f);
                    float release = MathF.Sin(2f * MathF.PI * (145f + u * 95f) * t) * env * 0.45f;
                    float click = (t < 0.045f ? noise * MathF.Exp(-t * 55f) * 0.35f : 0f);
                    sample = (release + click) * 0.65f;
                    break;
                }
                case "lift_motor_pulse":
                {
                    float fade = MathF.Sin(MathF.PI * u);
                    float flutter = 0.72f + 0.28f * MathF.Sin(2f * MathF.PI * 7.5f * t);
                    float hum = MathF.Sin(2f * MathF.PI * 56f * t) * 0.42f +
                                MathF.Sin(2f * MathF.PI * 112f * t) * 0.16f +
                                noise * 0.04f;
                    sample = hum * fade * flutter * 0.50f;
                    break;
                }
                case "lift_floor_tick":
                {
                    float env = MathF.Exp(-t * 48f);
                    float ping = MathF.Sin(2f * MathF.PI * 760f * t) * 0.32f +
                                 MathF.Sin(2f * MathF.PI * 190f * t) * 0.36f +
                                 noise * 0.12f;
                    sample = ping * env * 0.65f;
                    break;
                }
                case "lift_pa_chime":
                {
                    double freq = u < 0.46f ? 440.0 : 330.0;
                    double localT = u < 0.46f ? t : (t - durationSec * 0.46f);
                    phaseA += freq / sampleRate;
                    phaseB += (freq * 2.0) / sampleRate;
                    float toneEnv = MathF.Min(1f, (float)localT / 0.012f) * MathF.Exp(-(float)localT * 9.5f);
                    float tone = (float)(Math.Sin(2.0 * Math.PI * phaseA) * 0.55 + Math.Sin(2.0 * Math.PI * phaseB) * 0.15);
                    sample = tone * toneEnv * 0.55f;
                    break;
                }
                case "lift_brownout_cut":
                {
                    double freq = 210.0 * Math.Pow(0.20, u);
                    phaseA += freq / sampleRate;
                    float env = (1f - u) * (1f - 0.3f * u);
                    float arc = t < 0.03f ? noise * 0.40f : noise * 0.06f;
                    sample = ((float)Math.Sin(2.0 * Math.PI * phaseA) * 0.50f + arc) * env * 0.70f;
                    break;
                }
            }

            // Smooth tiny edge ramps to avoid speaker pops
            float edge = MathF.Min(1f, MathF.Min(i / 48f, (sampleCount - 1 - i) / 64f));
            short pcm = (short)Math.Clamp((int)(sample * edge * short.MaxValue), short.MinValue, short.MaxValue);
            int offset = 44 + i * 2;
            buffer[offset] = (byte)(pcm & 0xFF);
            buffer[offset + 1] = (byte)((pcm >> 8) & 0xFF);
        }

        return buffer;
    }

    private static void WriteAscii(byte[] dst, int offset, string text)
    {
        for (int i = 0; i < text.Length; i++)
            dst[offset + i] = (byte)text[i];
    }

    private static void WriteInt32Le(byte[] dst, int offset, int value)
    {
        dst[offset] = (byte)(value & 0xFF);
        dst[offset + 1] = (byte)((value >> 8) & 0xFF);
        dst[offset + 2] = (byte)((value >> 16) & 0xFF);
        dst[offset + 3] = (byte)((value >> 24) & 0xFF);
    }

    private static void WriteInt16Le(byte[] dst, int offset, short value)
    {
        dst[offset] = (byte)(value & 0xFF);
        dst[offset + 1] = (byte)((value >> 8) & 0xFF);
    }

    private static void PlaySystemClip(string clipKey, float pitch, float volume)
    {
        if (!IsAudioDeviceInitialized)
            return;

        if (SystemClips.TryGetValue(clipKey, out LoadedClipSlot? slot))
        {
            PlayClipSlot(slot, pitch, volume);
        }
    }

    private static void PlayClipSlot(LoadedClipSlot slot, float pitch, float clipVolume)
    {
        if (!IsAudioDeviceInitialized || IsMuted || MasterVolume <= 0.0001f)
            return;

        try
        {
            Sound soundToPlay;
            if (slot.Aliases.Length > 0)
            {
                soundToPlay = slot.Aliases[slot.NextAliasIndex % slot.Aliases.Length];
                slot.NextAliasIndex = (slot.NextAliasIndex + 1) % slot.Aliases.Length;
            }
            else
            {
                soundToPlay = slot.BaseSound;
            }

            float clampedPitch = Math.Clamp(pitch, 0.5f, 2.0f);
            float effectiveVolume = Math.Clamp(clipVolume * MasterVolume, 0f, 1f);
            Raylib.SetSoundPitch(soundToPlay, clampedPitch);
            Raylib.SetSoundVolume(soundToPlay, effectiveVolume);
            Raylib.PlaySound(soundToPlay);
        }
        catch
        {
        }
    }

    private static void RecordCommsEvent(string eventId)
    {
        AppendBounded(CommsEventLog, eventId);
    }

    private static void AppendBounded(List<string> list, string value)
    {
        if (list.Count >= MaxLoggedEvents)
        {
            list.RemoveAt(0);
        }
        list.Add(value);
    }

    private static float NextSignedUnit() => (float)(Rng.NextDouble() * 2.0 - 1.0);

    private static float ComputeDeterministicUnit(string canonicalSpecies, int seed)
    {
        unchecked
        {
            uint hash = 2166136261u;
            for (int i = 0; i < canonicalSpecies.Length; i++)
            {
                hash ^= canonicalSpecies[i];
                hash *= 16777619u;
            }
            hash ^= (uint)seed;
            hash *= 16777619u;
            hash ^= hash >> 16;
            hash *= 0x85ebca6bu;
            hash ^= hash >> 13;
            hash *= 0xc2b2ae35u;
            hash ^= hash >> 16;
            return (hash & 0x00FFFFFFu) / (float)0x00FFFFFFu;
        }
    }

    private static bool RaylibIsDeviceReadySafe()
    {
        try
        {
            return Raylib.IsAudioDeviceReady();
        }
        catch
        {
            return false;
        }
    }
}
