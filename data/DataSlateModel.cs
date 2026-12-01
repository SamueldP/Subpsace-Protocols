using SubspaceProtocols.Procedural;

namespace SubspaceProtocols.Data;

/// <summary>
/// Inspectable fields displayed on a vessel's 3:4 vertical Data Slate
/// after subspace protocol transmission ("Send subspace protocols.").
/// Strictly decoupled from Raylib rendering and input.
/// </summary>
public sealed class DataSlateModel
{
    public string ShipName { get; set; } = string.Empty;

    /// <summary>
    /// Full Registration Code combining canonical prefix + random suffix (Part 2.5),
    /// e.g., "GUV-771-A", "ORN-442819", or "KDF-304-V".
    /// </summary>
    public string RegistrationCode { get; set; } = string.Empty;

    /// <summary>
    /// Canonical 4-character registration prefix (e.g., "GUV-", "KDF-", "BMC-", "FTC-").
    /// </summary>
    public string DeclaredPrefix { get; set; } = string.Empty;

    /// <summary>
    /// Declared Faction or Commercial Organization display name.
    /// </summary>
    public string DeclaredFactionName { get; set; } = string.Empty;

    /// <summary>
    /// Registration expiry cycle year (e.g., 2409) and month (1..12).
    /// Must not be earlier than the current station cycle (e.g., 2409.04).
    /// </summary>
    public int RegistrationExpiryYear { get; set; } = 2410;
    public int RegistrationExpiryMonth { get; set; } = 6;
    public string RegistrationExpiryDisplay => $"CYC {RegistrationExpiryYear:D4}.{RegistrationExpiryMonth:D2}";

    /// <summary>
    /// Expected hull visual faction schematic associated with DeclaredPrefix
    /// (Note: HBR- canonically maps to ShipFaction.FreeTraders / FTV- schematic).
    /// </summary>
    public ShipFaction DeclaredVisualFaction { get; set; } = ShipFaction.GalacticUnion;

    /// <summary>
    /// Declared Ship Class on the manifest (Military, Civilian, Cargo, Diplomatic, HackJob).
    /// </summary>
    public ShipClass DeclaredShipClass { get; set; } = ShipClass.Civilian;

    /// <summary>
    /// Declared Captain Name on the manifest.
    /// </summary>
    public string DeclaredCaptainName { get; set; } = string.Empty;

    /// <summary>
    /// Declared Captain Species on the manifest.
    /// </summary>
    public PortraitSpecies DeclaredCaptainSpecies { get; set; } = PortraitSpecies.Human;

    /// <summary>
    /// Declared Departure / Origin Star System (one of the 8 sector systems).
    /// </summary>
    public string OriginSystem { get; set; } = string.Empty;

    /// <summary>
    /// Declared Destination Star System or Station Dock.
    /// </summary>
    public string DestinationSystem { get; set; } = string.Empty;

    /// <summary>
    /// Declared hull/cargo tonnage in metric tons (stored on Day 1, cross-checked Day 4-5+).
    /// </summary>
    public int DeclaredTonnage { get; set; } = 420;

    /// <summary>
    /// Declared Cargo Manifest summary string.
    /// </summary>
    public string CargoManifest { get; set; } = string.Empty;

    /// <summary>
    /// Declared Purpose of Visit (verified via Day 1 Auto-Interrogation).
    /// </summary>
    public string PurposeOfVisit { get; set; } = string.Empty;

    /// <summary>
    /// Telemetry-reported shield status ("DOWN" or "ACTIVE").
    /// </summary>
    public string DeclaredShieldsStatus { get; set; } = "DOWN";

    /// <summary>
    /// Telemetry-reported weapons status ("OFFLINE" -- may be spoofed if SPS shows hot forward mounts).
    /// </summary>
    public string DeclaredWeaponsStatus { get; set; } = "OFFLINE";

    // =========================================================================
    // Procedural Holo-Portrait Parameters (64x64 Data Slate ID Photo)
    // =========================================================================
    public string PortraitSeedId { get; set; } = string.Empty;
    public PortraitSpecies HoloPortraitSpecies { get; set; } = PortraitSpecies.Human;
    public bool HoloAmber { get; set; } = false;
    public bool IsMolting { get; set; } = false;
    public bool CrudeCrayon { get; set; } = false;

    // =========================================================================
    // Progressive Rule Escalation Hooks (Day 6+ Waiver, Encrypted Bribes)
    // =========================================================================
    public bool VisualWaiverAuthorized { get; set; } = false;
    public int BribeOfferScrip { get; set; } = 0;
    public bool IsInternalAffairsSting { get; set; } = false;

    public PortraitRenderOptions BuildHoloPortraitOptions() =>
        new()
        {
            SeedId = PortraitSeedId,
            Species = HoloPortraitSpecies,
            Mode = PortraitRenderMode.Holo,
            FactionPrefix = DeclaredPrefix,
            IsMolting = IsMolting,
            DoppleInTrueForm = false,
            CrudeCrayon = CrudeCrayon,
            HoloAmber = HoloAmber
        };
}

/// <summary>
/// Day 21+ physical Bio-Clearance Cert-Wafer demuxed over the one-way Wafer Writer conduit.
/// Canonical valid MedicalSealCode is "KDF-MED-7"; Ashen Spores / Silt Worms permits are always forged.
/// Strictly decoupled from Raylib.
/// </summary>
public sealed class BioClearanceWaferData
{
    public const string ValidMedicalSealCode = "KDF-MED-7";

    public string VesselRegistration { get; set; } = string.Empty;
    public string DeclaredBioSpecimen { get; set; } = "Hydro-Grain";
    public int ExpiryCycleYear { get; set; } = 2410;
    public int ExpiryCycleMonth { get; set; } = 6;
    public string ExpiryDisplay { get; set; } = "CYC 2410.06";
    public string MedicalSealCode { get; set; } = ValidMedicalSealCode;
    public bool IsForgedSeal { get; set; } = false;
    public bool IsExpired { get; set; } = false;
}

/// <summary>
/// Day 24+ physical Brengop Transit Pass Cert-Wafer (required for ALL vessels with zero exemptions).
/// Canonical valid ConsortiumSealCode is "BMC-TRN-9" and CorridorEndorsement is "VG3-CORE".
/// Strictly decoupled from Raylib.
/// </summary>
public sealed class TransitPassWaferData
{
    public const string ValidConsortiumSealCode = "BMC-TRN-9";
    public const string ValidCorridorEndorsement = "VG3-CORE";

    public string VesselRegistration { get; set; } = string.Empty;
    public string CorridorEndorsement { get; set; } = ValidCorridorEndorsement;
    public string OriginSystem { get; set; } = "Veridia";
    public int ExpiryCycleYear { get; set; } = 2410;
    public int ExpiryCycleMonth { get; set; } = 6;
    public string ExpiryDisplay { get; set; } = "CYC 2410.06";
    public string ConsortiumSealCode { get; set; } = ValidConsortiumSealCode;
    public bool IsForgedSeal { get; set; } = false;
    public bool IsInvalidCorridor { get; set; } = false;
    public bool IsExpired { get; set; } = false;
}
