using System.Text.Json.Serialization;
using Vev.Fabric.Contracts.Entitlements;

namespace Vev.Fabric.Contracts.Taxonomy;

/// <summary>
/// High-level category for a taxonomy definition.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<TaxonomyKind>))]
public enum TaxonomyKind
{
    Feature,
    Limit,
    Resource,
    Reason
}

/// <summary>
/// A registered capability or limit in the VEV taxonomy.
/// </summary>
public sealed record CapabilityDefinition(
    string Id,
    TaxonomyKind Kind,
    string Description,
    bool Reserved = false);

/// <summary>
/// A shared decision reason in the Fabric error model.
/// </summary>
public sealed record DecisionReasonDefinition(
    string Code,
    string Description,
    bool Deny = false);

/// <summary>
/// Public catalog document for the current Fabric taxonomy slice.
/// </summary>
public sealed record TaxonomyCatalogDocument(
    string ContractVersion,
    IReadOnlyList<CapabilityDefinition> Capabilities,
    IReadOnlyList<DecisionReasonDefinition> Reasons);

/// <summary>
/// Naming rules and seeded ids for the public taxonomy.
/// </summary>
public static class TaxonomyCatalog
{
    public const string ContractVersion = "1";

    public static bool IsWellFormedCapabilityId(string value) =>
        !string.IsNullOrWhiteSpace(value) &&
        value.All(ch => char.IsLower(ch) || char.IsDigit(ch) || ch is '.' or '-');

    public static bool IsWellFormedLimitKey(string value) =>
        IsWellFormedCapabilityId(value);

    public static bool IsWellFormedResourceId(string value) =>
        !string.IsNullOrWhiteSpace(value) &&
        value.All(ch => char.IsLower(ch) || char.IsDigit(ch) || ch is '.' or '-' or ':' or '/');

    public static TaxonomyCatalogDocument Document { get; } =
        new(
            ContractVersion,
            Capabilities.All,
            Reasons.All);
}

/// <summary>
/// Seeded capabilities and limits in the public contract catalogue.
/// </summary>
public static class Capabilities
{
    public static IReadOnlyList<CapabilityDefinition> All { get; } =
    [
        // Weekli: units only, without default allowances or commercial plan mapping.
        new(WeekliTaxonomy.PlanningExtended.Value, TaxonomyKind.Feature, "Extended Weekli planning horizon."),
        new(WeekliTaxonomy.AiText.Value, TaxonomyKind.Feature, "Weekli text AI attempts."),
        new(WeekliTaxonomy.AiImage.Value, TaxonomyKind.Feature, "Weekli image AI attempts."),
        new(WeekliTaxonomy.PlanningHorizonDays.Value, TaxonomyKind.Limit, "Calendar days from the Monday of the current ISO week in the consumer calendar time zone, including the current week."),
        new(WeekliTaxonomy.AiTextAttemptsMonth.Value, TaxonomyKind.Limit, "Dispatched text provider attempts per UTC calendar month, including failed or unknown outcomes; not tokens, money or user actions."),
        new(WeekliTaxonomy.AiImageAttemptsMonth.Value, TaxonomyKind.Limit, "Dispatched image provider attempts per UTC calendar month, including failed or unknown outcomes; not delivered images or user actions."),
        new(WeekliTaxonomy.AiTextAttemptsDay.Value, TaxonomyKind.Limit, "Dispatched text provider attempts per UTC calendar day, including failed or unknown outcomes; not tokens, money or user actions."),
        new(WeekliTaxonomy.AiTextAttemptsWeek.Value, TaxonomyKind.Limit, "Dispatched text provider attempts per UTC ISO week from Monday, including failed or unknown outcomes; not tokens, money or user actions."),
        new(WeekliTaxonomy.AiImageAttemptsWeek.Value, TaxonomyKind.Limit, "Dispatched image provider attempts per UTC ISO week from Monday, including failed or unknown outcomes; not delivered images or user actions."),
        new(WeekliTaxonomy.PlansExtra.Value, TaxonomyKind.Limit, "Number of additional active week plans; a count, not a price or plan tier."),

        // Sprig: units only, without default allowances or commercial plan mapping.
        new(SprigTaxonomy.AiBuild.Value, TaxonomyKind.Feature, "Sprig AI creation with a model."),
        new(SprigTaxonomy.AiTokensMonth.Value, TaxonomyKind.Limit, "Model tokens Sprig may spend per UTC calendar month for one customer, including unusable answers; not money or user actions."),

        // Atlas free/community catalogue surface
        new(AtlasTaxonomy.CatalogueRead.Value, TaxonomyKind.Feature, "Read the Atlas catalogue."),
        new(AtlasTaxonomy.CatalogueWrite.Value, TaxonomyKind.Feature, "Create, edit or delete Atlas catalogue entries."),
        new(AtlasTaxonomy.ExportPortableBundle.Value, TaxonomyKind.Feature, "Export a portable Atlas bundle."),

        // History vocabulary only; grants and concrete window sizes are assigned by consumers.
        new(AtlasTaxonomy.HistoryView.Value, TaxonomyKind.Feature, "Read the Atlas landscape as of a date, bounded by atlas.history.window-months."),
        new(AtlasTaxonomy.HistoryTimeline.Value, TaxonomyKind.Feature, "Reserved extension for unlimited history look-back, date comparison and baselines.", Reserved: true),
        new(AtlasTaxonomy.HistoryWindowMonths.Value, TaxonomyKind.Limit, "Maximum look-back window in calendar months for atlas.history.view."),

        // Atlas commercial/hosted feature surface
        new(AtlasTaxonomy.AnalysisIntegrationMap.Value, TaxonomyKind.Feature, "Integration mapping across the landscape.", Reserved: true),
        new(AtlasTaxonomy.AnalysisEndOfLife.Value, TaxonomyKind.Feature, "End-of-life analysis over the landscape.", Reserved: true),
        new(AtlasTaxonomy.AnalysisApm.Value, TaxonomyKind.Feature, "Application portfolio management analysis.", Reserved: true),
        new(AtlasTaxonomy.AnalysisRoadmap.Value, TaxonomyKind.Feature, "Roadmap generation over the landscape.", Reserved: true),
        new(AtlasTaxonomy.AiReview.Value, TaxonomyKind.Feature, "AI-assisted architecture review.", Reserved: true),
        new(AtlasTaxonomy.AiGenerate.Value, TaxonomyKind.Feature, "AI-generated draft deliverables over a selected landscape slice.", Reserved: true),
        new(AtlasTaxonomy.AiStructureBulk.Value, TaxonomyKind.Feature, "Batch document structuring into a reviewable landscape draft.", Reserved: true),
        new(AtlasTaxonomy.DiscoveryIngestion.Value, TaxonomyKind.Feature, "Discovery ingestion into Atlas.", Reserved: true),
        new(AtlasTaxonomy.LandscapeShare.Value, TaxonomyKind.Feature, "Push a minimized landscape digest to a consenting consuming product.", Reserved: true),
        new(AtlasTaxonomy.LandscapeShareRelations.Value, TaxonomyKind.Feature, "Share minimized runsOn, suppliedBy and explicitly activated stage-2 integrates associations and a layer hint; requires atlas.landscape.share and customer-admin opt-in. No network details or edge metadata; stage-1 activation does not authorize stage 2.", Reserved: true),
        new(AtlasTaxonomy.DataIntrospection.Value, TaxonomyKind.Feature, "Database schema introspection into the Atlas data catalogue.", Reserved: true),
        new(AtlasTaxonomy.DataOverlap.Value, TaxonomyKind.Feature, "Data overlap analysis (domain/dublet and consumer-map) over the Atlas data catalogue.", Reserved: true),
        new(AtlasTaxonomy.DataQuality.Value, TaxonomyKind.Feature, "Data-quality, provenance and classification profiling over the Atlas data catalogue.", Reserved: true),
        new(AtlasTaxonomy.PortalReadonly.Value, TaxonomyKind.Feature, "Read-only Atlas portal surface."),

        // Free AI adoption hook (not reserved): landscape structuring from pasted content.
        new(AtlasTaxonomy.AiStructure.Value, TaxonomyKind.Feature, "AI-assisted landscape structuring from pasted content."),

        // Fabric and module system anchors
        new(FabricTaxonomy.MarketplaceInstall.Value, TaxonomyKind.Feature, "Install a marketplace extension."),

        // Atlas operational limits
        new(AtlasTaxonomy.Entities.Value, TaxonomyKind.Limit, "Maximum number of Atlas entities in scope."),
        new(AtlasTaxonomy.Users.Value, TaxonomyKind.Limit, "Maximum number of Atlas users."),
        new(AtlasTaxonomy.Storage.Value, TaxonomyKind.Limit, "Maximum Atlas storage allotment."),
        new(AtlasTaxonomy.Workspaces.Value, TaxonomyKind.Limit, "Maximum number of Atlas workspaces."),
        new(AtlasTaxonomy.ImportJobs.Value, TaxonomyKind.Limit, "Maximum Atlas import jobs."),
        new(AtlasTaxonomy.AiStructureDaily.Value, TaxonomyKind.Limit, "Daily free landscape-structuring allowance."),

        // Example Fabric/Portic anchors used in handbook and examples
        new(AtlasTaxonomy.ExportArchiMate.Value, TaxonomyKind.Feature, "Export Atlas content to ArchiMate.", Reserved: true),
        new(AtlasTaxonomy.RepositoryApplicationMax.Value, TaxonomyKind.Limit, "Maximum number of application records in Atlas."),
        new(PorticTaxonomy.GovernancePolicyAdvanced.Value, TaxonomyKind.Feature, "Advanced Portic governance policy surface."),
        new(PorticTaxonomy.GatewayProvidersMax.Value, TaxonomyKind.Limit, "Maximum number of Portic providers.")
    ];
}

/// <summary>
/// Canonical Weekli capability and limit identifiers, without default grants or commercial plan mapping.
/// </summary>
public static class WeekliTaxonomy
{
    public static readonly CapabilityId PlanningExtended = new("weekli.planning.extended");
    public static readonly CapabilityId AiText = new("weekli.ai.text");
    public static readonly CapabilityId AiImage = new("weekli.ai.image");
    public static readonly LimitKey PlanningHorizonDays = new("weekli.planning.horizon-days");
    public static readonly LimitKey AiTextAttemptsMonth = new("weekli.ai.text.attempts.month");
    public static readonly LimitKey AiImageAttemptsMonth = new("weekli.ai.image.attempts.month");
    public static readonly LimitKey PlansExtra = new("weekli.plans.extra");
    public static readonly LimitKey AiTextAttemptsDay = new("weekli.ai.text.attempts.day");
    public static readonly LimitKey AiTextAttemptsWeek = new("weekli.ai.text.attempts.week");
    public static readonly LimitKey AiImageAttemptsWeek = new("weekli.ai.image.attempts.week");
}

/// <summary>
/// Canonical Sprig capability and limit identifiers, without default grants or commercial plan mapping.
/// </summary>
public static class SprigTaxonomy
{
    public static readonly CapabilityId AiBuild = new("sprig.ai.build");
    public static readonly LimitKey AiTokensMonth = new("sprig.ai.tokens.month");
}

/// <summary>Canonical Atlas capability and limit identifiers.</summary>
public static class AtlasTaxonomy
{
    public static readonly CapabilityId HistoryView = new("atlas.history.view");
    public static readonly CapabilityId HistoryTimeline = new("atlas.history.timeline");
    public static readonly LimitKey HistoryWindowMonths = new("atlas.history.window-months");
    public static readonly CapabilityId CatalogueRead = new("atlas.catalogue.read");
    public static readonly CapabilityId CatalogueWrite = new("atlas.catalogue.write");
    public static readonly CapabilityId AnalysisIntegrationMap = new("atlas.analysis.integration-map");
    public static readonly CapabilityId AnalysisEndOfLife = new("atlas.analysis.eol");
    public static readonly CapabilityId AnalysisApm = new("atlas.analysis.apm");
    public static readonly CapabilityId AnalysisRoadmap = new("atlas.analysis.roadmap");
    public static readonly CapabilityId AiReview = new("atlas.ai.review");

    /// <summary>
    /// AI-assisted landscape structuring from pasted content ("Paste to landscape"). A free adoption
    /// hook (not Reserved): the community/free bundle grants it with a daily limit
    /// (<see cref="AiStructureDaily"/>); paid tiers grant it without a daily cap.
    /// </summary>
    public static readonly CapabilityId AiStructure = new("atlas.ai.structure");
    /// <summary>Reserved batch document structuring capability, separate from the free structuring allowance.</summary>
    public static readonly CapabilityId AiStructureBulk = new("atlas.ai.structure.bulk");
    public static readonly CapabilityId AiGenerate = new("atlas.ai.generate");
    public static readonly CapabilityId DiscoveryIngestion = new("atlas.discovery.ingestion");

    /// <summary>
    /// Push a minimized landscape digest to a consuming product the customer consented to, through a data-sharing
    /// enrollment. Reserved: whether outbound push is part of the free edition is decided by the edition, not here.
    /// </summary>
    public static readonly CapabilityId LandscapeShare = new("atlas.landscape.share");
    /// <summary>Share runsOn and suppliedBy relations and a layer hint, requiring LandscapeShare and admin opt-in; excludes integration topology.</summary>
    public static readonly CapabilityId LandscapeShareRelations = new("atlas.landscape.share.relations");
    public static readonly CapabilityId DataIntrospection = new("atlas.data.introspection");
    public static readonly CapabilityId DataOverlap = new("atlas.data.overlap");
    public static readonly CapabilityId DataQuality = new("atlas.data.quality");
    public static readonly CapabilityId PortalReadonly = new("atlas.portal.readonly");
    public static readonly CapabilityId ExportPortableBundle = new("atlas.export.portable-bundle");
    public static readonly CapabilityId ExportArchiMate = new("atlas.export.archimate");

    public static readonly LimitKey Entities = new("atlas.entities");
    public static readonly LimitKey Users = new("atlas.users");
    public static readonly LimitKey Storage = new("atlas.storage");
    public static readonly LimitKey Workspaces = new("atlas.workspaces");
    public static readonly LimitKey ImportJobs = new("atlas.import.jobs");
    public static readonly LimitKey RepositoryApplicationMax = new("atlas.repository.application.max");

    /// <summary>Daily allotment for the free landscape-structuring hook (<see cref="AiStructure"/>).</summary>
    public static readonly LimitKey AiStructureDaily = new("atlas.ai.structure.daily");
}

public static class FabricTaxonomy
{
    public static readonly CapabilityId MarketplaceInstall = new("fabric.marketplace.install");
}

public static class PorticTaxonomy
{
    public static readonly CapabilityId GovernancePolicyAdvanced = new("portic.governance.policy.advanced");
    public static readonly LimitKey GatewayProvidersMax = new("portic.gateway.providers.max");
}

/// <summary>
/// Shared allow/deny reasons used across entitlement and authorization decisions.
/// </summary>
public static class Reasons
{
    public static IReadOnlyList<DecisionReasonDefinition> All { get; } =
    [
        new(ReasonCodes.Allow, "The action or capability is allowed."),
        new(ReasonCodes.RoleMissing, "The principal lacks a required role.", Deny: true),
        new(ReasonCodes.EntitlementGranted, "The capability is granted by the active entitlement source."),
        new(ReasonCodes.EntitlementDenied, "The tenant does not hold the capability.", Deny: true),
        new(ReasonCodes.EntitlementUnavailable, "No current entitlement snapshot is available.", Deny: true),
        new(ReasonCodes.EntitlementSnapshotInvalid, "The signed entitlement snapshot failed validation.", Deny: true),
        new(ReasonCodes.EntitlementSnapshotStale, "The entitlement snapshot expired beyond grace.", Deny: true),
        new(ReasonCodes.EntitlementSnapshotTenantMismatch, "The entitlement snapshot belongs to a different tenant.", Deny: true),
        new(ReasonCodes.LifecycleTrialExpired, "Trial access has expired and the tenant is in retention mode.", Deny: true),
        new(ReasonCodes.LifecycleReadOnly, "The tenant is in read-only lifecycle mode.", Deny: true),
        new(ReasonCodes.LifecycleLocked, "The tenant is locked pending purge or upgrade.", Deny: true),
        new(ReasonCodes.LifecycleRetention, "The tenant is inside the retention window.", Deny: true),
        new(ReasonCodes.LifecyclePurged, "The tenant data has been purged.", Deny: true),
        new(ReasonCodes.LifecycleTransitionInvalid, "The requested lifecycle transition is not valid from the current state.", Deny: true),
        new(ReasonCodes.DiscoveryEnrollmentPending, "The discovery enrollment exists but is not yet active.", Deny: true),
        new(ReasonCodes.DiscoveryEnrollmentSuspended, "The discovery enrollment is suspended.", Deny: true),
        new(ReasonCodes.DiscoveryEnrollmentRevoked, "The discovery enrollment is revoked.", Deny: true),
        new(ReasonCodes.DiscoveryCredentialExpired, "The discovery credential has expired and must be rotated before use.", Deny: true),
        new(ReasonCodes.DiscoveryLifecycleTransitionInvalid, "The requested discovery enrollment transition is not valid from the current state.", Deny: true),
        new(ReasonCodes.SharingEnrollmentPending, "The data-sharing enrollment exists but is not yet active.", Deny: true),
        new(ReasonCodes.SharingEnrollmentSuspended, "The data-sharing enrollment is suspended.", Deny: true),
        new(ReasonCodes.SharingEnrollmentRevoked, "The data-sharing enrollment is revoked.", Deny: true),
        new(ReasonCodes.SharingCredentialExpired, "The data-sharing credential has expired and must be rotated before use.", Deny: true),
        new(ReasonCodes.SharingLifecycleTransitionInvalid, "The requested data-sharing enrollment transition is not valid from the current state.", Deny: true),
        new(ReasonCodes.SharingActivationCodeInvalid, "The activation code is not valid for this enrollment.", Deny: true),
        new(ReasonCodes.SharingActivationCodeExpired, "The activation code has expired.", Deny: true),
        new(ReasonCodes.SharingActivationCodeUsed, "The activation code has already been used.", Deny: true),
        new(ReasonCodes.SharingBindingMismatch, "The push names a tenant or consumer account other than the one the enrollment is bound to.", Deny: true),
        new(ReasonCodes.MembershipSnapshotUnavailable, "No tenant membership snapshot has been applied yet.", Deny: true),
        new(ReasonCodes.MembershipSnapshotInvalid, "The tenant membership snapshot is malformed or conflicts with the snapshot already applied at the same sequence.", Deny: true),
        new(ReasonCodes.MembershipSnapshotUnsupportedVersion, "The tenant membership snapshot declares a schema version this consumer does not know.", Deny: true),
        new(ReasonCodes.MembershipSnapshotTenantMismatch, "The tenant membership snapshot is scoped to a different tenant.", Deny: true),
        new(ReasonCodes.MembershipSnapshotRolledBack, "A tenant membership snapshot older than the one already applied was rejected (anti-rollback).", Deny: true),
        new(ReasonCodes.MembershipSnapshotExpired, "The tenant membership snapshot is past its validity window and confers no membership.", Deny: true),
        new(ReasonCodes.MembershipNotFound, "The issuer and subject are not members of the tenant.", Deny: true),
        new(ReasonCodes.EntitlementSnapshotRolledBack, "A snapshot older than the highest already seen was rejected (anti-rollback).", Deny: true),
        new(ReasonCodes.EntitlementClockRegression, "The wall clock moved backwards past the last observed time.", Deny: true),
        new(ReasonCodes.TrialExpired, "The trial entitlement has expired; trials hard-stop and are not frozen open by an outage.", Deny: true)
    ];
}
