export const CONTRACT_VERSION = "1" as const;

export type ReasonCode =
  | "allow"
  | "role_missing"
  | "entitlement_granted"
  | "entitlement_denied"
  | "entitlement_unavailable"
  | "entitlement_snapshot_invalid"
  | "entitlement_snapshot_stale"
  | "entitlement_snapshot_tenant_mismatch"
  | "lifecycle_trial_expired"
  | "lifecycle_read_only"
  | "lifecycle_locked"
  | "lifecycle_retention"
  | "lifecycle_purged"
  | "ai_policy_required"
  | "ai_provider_unavailable"
  | "lifecycle_transition_invalid";

export type EntitlementOffer =
  | "CommunitySelfHosted"
  | "HostedTrial"
  | "HostedStarter"
  | "Pro"
  | "Enterprise"
  | "SelfHostedEnterprise";

export type EntitlementLifecycleState =
  | "Active"
  | "TrialActive"
  | "TrialExpired"
  | "ReadOnly"
  | "Locked"
  | "RetentionPeriod"
  | "DataPurged";

export type TenantLifecycleState =
  | "TrialActive"
  | "TrialExpired"
  | "ReadOnly"
  | "Locked"
  | "RetentionPeriod"
  | "DataPurged";

export type TenantLifecycleTransition =
  | "EnterReadOnly"
  | "Lock"
  | "StartRetention"
  | "PurgeData";
export type DiscoveryEnrollmentState =
  | "Pending"
  | "Active"
  | "Suspended"
  | "Revoked"
  | "Expired";

export type DiscoveryEnrollmentTransition =
  | "Activate"
  | "RotateCredential"
  | "Suspend"
  | "Revoke";

export type DiscoveryLifecycleEventType =
  | "EnrollmentCreated"
  | "EnrollmentActivated"
  | "CredentialRotated"
  | "AccessDenied"
  | "EnrollmentSuspended"
  | "EnrollmentRevoked"
  | "CredentialExpired";
export type TaxonomyKind = "Feature" | "Limit" | "Resource" | "Reason";

export interface TenantContext {
  tenantId: string;
}

export interface PrincipalContext {
  principalId: string;
  displayName?: string | null;
  roles: string[];
  /** Optional provider-neutral claims (e.g. selected OIDC claims). Never secrets or tokens. */
  claims?: Record<string, string> | null;
}

export interface CapabilityId {
  value: string;
}

export interface ResourceId {
  value: string;
}

export interface EntitlementRequest {
  tenant: TenantContext;
  capability: CapabilityId;
  principal: PrincipalContext;
  resource?: ResourceId | null;
}

export interface AuthorizationRequest {
  tenant: TenantContext;
  principal: PrincipalContext;
  action: string;
  resource: ResourceId;
}

export interface AuthorizationDecision {
  allowed: boolean;
  action: string;
  resource: ResourceId;
  reasonCode: ReasonCode | string;
  source: string;
}

export interface EntitlementDecision {
  allowed: boolean;
  capability: CapabilityId;
  reasonCode: ReasonCode;
  source: string;
  evaluatedAt: string;
  validUntil?: string | null;
  limits?: Record<string, number> | null;
}

export interface EvaluateEntitlementsRequest {
  requests: EntitlementRequest[];
}

export interface EvaluateEntitlementsResponse {
  decisions: EntitlementDecision[];
}

export interface EntitlementGrant {
  capability: string;
  source: string;
  limits?: Record<string, number> | null;
  validFrom?: string | null;
  validUntil?: string | null;
}

export interface EntitlementSnapshot {
  tenant: string;
  issuedAt: string;
  expiresAt: string;
  graceUntil: string;
  entitlements: EntitlementGrant[];
  /** Optional monotonic anti-rollback nonce per tenant+deployment (fabric#9). */
  counter?: number | null;
}

export interface SignedEntitlementSnapshot {
  keyId: string;
  algorithm: string;
  payloadJson: string;
  signature: string;
}

export interface ImportSignedEntitlementSnapshotRequest {
  document: SignedEntitlementSnapshot;
  validateOnly?: boolean;
}

export interface ImportSignedEntitlementSnapshotResponse {
  accepted: boolean;
  reasonCode: ReasonCode | string;
  snapshot?: EntitlementSnapshot | null;
}

export interface CapabilityDefinition {
  id: string;
  kind: TaxonomyKind;
  description: string;
  reserved?: boolean;
}

export interface DecisionReasonDefinition {
  code: string;
  description: string;
  deny?: boolean;
}

export interface TaxonomyCatalogDocument {
  contractVersion: string;
  capabilities: CapabilityDefinition[];
  reasons: DecisionReasonDefinition[];
}

export interface EntitlementBundleRequest {
  tenant: string;
  offer: EntitlementOffer;
  lifecycleState: EntitlementLifecycleState;
  issuedAt: string;
  expiresAt: string;
  graceUntil: string;
}

export interface EntitlementBundleResolution {
  snapshot: EntitlementSnapshot;
  resolutionReasonCode: ReasonCode | string;
}

export interface TenantLifecycleTimeline {
  trialStartedAt: string;
  trialExpiresAt: string;
  readOnlyUntil?: string | null;
  lockedAt?: string | null;
  retentionUntil?: string | null;
  purgedAt?: string | null;
}

export interface TenantLifecycleQuery {
  tenant: string;
  asOf?: string | null;
}

/** Issuer-qualified member identity; both parts are compared exactly. */
export interface TenantMemberIdentity {
  issuer: string;
  subject: string;
}

export interface TenantMember {
  identity: TenantMemberIdentity;
  /** Opaque role names; their meaning is product policy. */
  roles: string[];
}

/** Portable, versioned tenant membership (fabric#57). Data only: no credentials, transport or role policy. */
export interface TenantMembershipSnapshot {
  /** Reject every value other than a version you know. */
  schemaVersion: 1;
  tenant: TenantContext;
  sequence: number;
  issuedAt: string;
  validUntil: string;
  /** The complete membership; absence means "not a member". */
  members: TenantMember[];
}

/** Opaque, stable customer identifier; never an e-mail address or other personal data. */
export interface CustomerRef {
  customerId: string;
}

export type ProductEnrolmentSource = "Paid" | "Gift" | "Trial" | "Bundle";

export type ProductEnrolmentStatus = "Active" | "Suspended" | "Ended";

/** One customer's enrolment in one product: identifiers and a period only, no price or payment concept. */
export interface ProductEnrolment {
  /** Stable lower-case product identifier (^[a-z][a-z0-9-]*$). */
  productId: string;
  /** Opaque issuer-chosen offer identifier; no price, plan or tier meaning is implied. */
  offerId: string;
  source: ProductEnrolmentSource;
  status: ProductEnrolmentStatus;
  from: string;
  /** Absent or null means open-ended. */
  until?: string | null;
}

/** Portable, versioned statement of the products one customer is enrolled in (fabric#69). Data only. */
export interface CustomerEnrolmentSnapshot {
  /** Reject every value other than a version you know. */
  schemaVersion: 1;
  customer: CustomerRef;
  sequence: number;
  issuedAt: string;
  /** The complete set of enrolments, at most one per product. */
  enrolments: ProductEnrolment[];
}

export interface TenantLifecycleStatus {
  tenant: string;
  state: TenantLifecycleState;
  reasonCode: ReasonCode | string;
  evaluatedAt: string;
  timeline: TenantLifecycleTimeline;
}

export interface TenantLifecycleTransitionRequest {
  tenant: string;
  transition: TenantLifecycleTransition;
  occurredAt: string;
  timeline: TenantLifecycleTimeline;
  phaseUntil?: string | null;
}

export interface TenantLifecycleTransitionResult {
  accepted: boolean;
  reasonCode: ReasonCode | string;
  lifecycle: TenantLifecycleStatus;
}

export interface DiscoveryEnrollmentTimeline {
  enrolledAt: string;
  credentialExpiresAt?: string | null;
  activatedAt?: string | null;
  lastRotatedAt?: string | null;
  suspendedAt?: string | null;
  revokedAt?: string | null;
}

export interface DiscoveryEnrollmentQuery {
  enrollmentId: string;
  tenant: TenantContext;
  principal: PrincipalContext;
  capability: CapabilityId;
  asOf?: string | null;
}

export interface DiscoveryEnrollmentStatus {
  enrollmentId: string;
  tenant: TenantContext;
  principal: PrincipalContext;
  capability: CapabilityId;
  state: DiscoveryEnrollmentState;
  reasonCode: ReasonCode | string;
  evaluatedAt: string;
  timeline: DiscoveryEnrollmentTimeline;
}

export interface DiscoveryEnrollmentTransitionRequest {
  enrollmentId: string;
  tenant: TenantContext;
  principal: PrincipalContext;
  capability: CapabilityId;
  transition: DiscoveryEnrollmentTransition;
  occurredAt: string;
  timeline: DiscoveryEnrollmentTimeline;
  credentialExpiresAt?: string | null;
}

export interface DiscoveryEnrollmentTransitionResult {
  accepted: boolean;
  reasonCode: ReasonCode | string;
  enrollment: DiscoveryEnrollmentStatus;
}

export interface DiscoveryLifecycleEvent {
  eventId: string;
  occurredAt: string;
  tenant: TenantContext;
  enrollmentId: string;
  principalId: string;
  source: string;
  eventType: DiscoveryLifecycleEventType;
  reasonCode: ReasonCode | string;
  capability: CapabilityId;
  correlationId: string;
  metadata?: Record<string, string> | null;
}

export type AtlasDiscoveryAssetLifecycleEventType =
  | "eu.vev.atlas.server.created.v1"
  | "eu.vev.atlas.server.updated.v1"
  | "eu.vev.atlas.application.created.v1"
  | "eu.vev.atlas.application.updated.v1";

export interface AtlasDiscoveryAssetLifecycleEvent {
  eventId: string;
  occurredAt: string;
  tenant: TenantContext;
  enrollmentId: string;
  principalId: string;
  source: string;
  eventType: AtlasDiscoveryAssetLifecycleEventType;
  assetId: string;
  sourceAgentId: string;
  observedId: string;
  correlationId: string;
  capability: CapabilityId;
  metadata?: Record<string, string> | null;
}

export interface DiscoveryIngestionAccessRequest {
  tenant: TenantContext;
  principal: PrincipalContext;
  enrollmentId: string;
  capability: CapabilityId;
  enrollmentTimeline: DiscoveryEnrollmentTimeline;
  tenantLifecycleTimeline: TenantLifecycleTimeline;
  entitlement: EntitlementDecision;
  asOf?: string | null;
}

export interface DiscoveryIngestionAccessDecision {
  allowed: boolean;
  enrollmentId: string;
  capability: CapabilityId;
  reasonCode: ReasonCode | string;
  source: string;
  evaluatedAt: string;
  enrollmentState: DiscoveryEnrollmentState;
  tenantLifecycleState: TenantLifecycleState;
  validUntil?: string | null;
}

export type DataSharingEnrollmentState = DiscoveryEnrollmentState;

export type DataSharingEnrollmentTransition = DiscoveryEnrollmentTransition;

/** Which side of a data-sharing enrollment acted: the product that holds and pushes the data, or the one that receives it. */
export type DataSharingParty = "Source" | "Consumer";

export type DataSharingLifecycleEventType =
  | "EnrollmentCreated"
  | "EnrollmentActivated"
  | "CredentialRotated"
  | "PushDenied"
  | "EnrollmentSuspended"
  | "EnrollmentRevoked"
  | "CredentialExpired";

/** One source tenant bound to one consumer-side account. The consumer decides it; a push never does. */
export interface DataSharingBinding {
  sourceTenant: { tenantId: string };
  consumerAccountId: string;
}

export interface DataSharingEnrollmentTimeline {
  enrolledAt: string;
  credentialExpiresAt?: string | null;
  activatedAt?: string | null;
  lastRotatedAt?: string | null;
  suspendedAt?: string | null;
  revokedAt?: string | null;
  revokedBy?: DataSharingParty | null;
}

/** The one-time activation code as stored: a hash bound to the enrollment, never the code. */
export interface DataSharingActivationRecord {
  enrollmentId: string;
  codeHash: string;
  issuedAt: string;
  expiresAt: string;
  consumedAt?: string | null;
}

export interface DataSharingEnrollmentQuery {
  enrollmentId: string;
  binding: DataSharingBinding;
  principal: PrincipalContext;
  capability: CapabilityId;
  asOf?: string | null;
}

export interface DataSharingEnrollmentStatus {
  enrollmentId: string;
  binding: DataSharingBinding;
  principal: PrincipalContext;
  capability: CapabilityId;
  state: DataSharingEnrollmentState;
  reasonCode: ReasonCode | string;
  evaluatedAt: string;
  timeline: DataSharingEnrollmentTimeline;
}

export interface DataSharingEnrollmentTransitionRequest {
  enrollmentId: string;
  binding: DataSharingBinding;
  principal: PrincipalContext;
  capability: CapabilityId;
  transition: DataSharingEnrollmentTransition;
  occurredAt: string;
  timeline: DataSharingEnrollmentTimeline;
  credentialExpiresAt?: string | null;
  /** Required for Revoke: either side may revoke. */
  requestedBy?: DataSharingParty | null;
  /** Required for Activate, together with the code that was presented. */
  activation?: DataSharingActivationRecord | null;
  presentedActivationCode?: string | null;
}

export interface DataSharingEnrollmentTransitionResult {
  accepted: boolean;
  reasonCode: ReasonCode | string;
  enrollment: DataSharingEnrollmentStatus;
  /** After a successful activation: the consumed record to store. */
  activation?: DataSharingActivationRecord | null;
}

export interface DataSharingLifecycleEvent {
  eventId: string;
  occurredAt: string;
  binding: DataSharingBinding;
  enrollmentId: string;
  principalId: string;
  source: string;
  eventType: DataSharingLifecycleEventType;
  reasonCode: ReasonCode | string;
  capability: CapabilityId;
  correlationId: string;
  metadata?: Record<string, string> | null;
}

export interface DataSharingPushAccessRequest {
  binding: DataSharingBinding;
  principal: PrincipalContext;
  enrollmentId: string;
  capability: CapabilityId;
  enrollmentTimeline: DataSharingEnrollmentTimeline;
  tenantLifecycleTimeline: TenantLifecycleTimeline;
  entitlement: EntitlementDecision;
  /** What the push says about itself. Never trusted: a claim that differs from the binding is denied. */
  claimed?: { tenantId?: string | null; consumerAccountId?: string | null } | null;
  asOf?: string | null;
}

export interface DataSharingPushAccessDecision {
  allowed: boolean;
  enrollmentId: string;
  capability: CapabilityId;
  reasonCode: ReasonCode | string;
  source: string;
  evaluatedAt: string;
  enrollmentState: DataSharingEnrollmentState;
  tenantLifecycleState: TenantLifecycleState;
  validUntil?: string | null;
}

export type AuditCategory = "Data" | "Admin" | "Security";

export type AuditOutcome = "Success" | "Failure" | "Denied";

export type AiDataResidency = "EuropeanEconomicArea";
export type AiPromptInjectionHandling = "Required";
export type AiAssistOutcome = "Completed" | "Denied" | "Unavailable" | "Failed";

/** Mandatory provider-routing safeguards for every Fabric AI request. */
export interface AiSafetyPolicy {
  noTraining: true;
  requiredDataResidency: AiDataResidency;
  redactionRequired: true;
  promptInjectionHandling: AiPromptInjectionHandling;
}

/** Provider-neutral advisory request; product state is never mutated by this contract. */
export interface AiAssistRequest {
  tenant: TenantContext;
  principal: PrincipalContext;
  capability: CapabilityId;
  purpose: string;
  input: string;
  policy: AiSafetyPolicy;
  correlationId: string;
  grounding?: Record<string, string> | null;
}

export interface AiUsage {
  usageId: string;
  inputUnits: number;
  outputUnits: number;
  meteredAt: string;
}

export interface AiPolicyAttestation {
  noTraining: boolean;
  dataResidency: AiDataResidency;
  redactionApplied: boolean;
  promptInjectionHandling: AiPromptInjectionHandling;
}

export interface AiAssistResult {
  outcome: AiAssistOutcome;
  reasonCode: ReasonCode | string;
  policy: AiPolicyAttestation;
  output?: string | null;
  provider?: string | null;
  usage?: AiUsage | null;
}

/** Redaction-safe projection of the acting principal. Never carries claims, secrets or tokens. */
export interface AuditActor {
  principalId: string;
  displayName?: string | null;
  roles?: string[];
}

export interface AuditResource {
  value: string;
  type?: string | null;
}

/** Append-only audit event envelope shared across VEV products (fabric#6). */
export interface AuditEvent {
  eventId: string;
  occurredAt: string;
  tenant: TenantContext;
  actor: AuditActor;
  source: string;
  action: string;
  resource: AuditResource;
  category: AuditCategory;
  outcome: AuditOutcome;
  correlationId: string;
  causationId?: string | null;
  /** Product-supplied, string-valued context. Must not carry secrets or customer content. */
  metadata?: Record<string, string> | null;
}

// Extensions (fabric#10) — the closed extension-type set + the deny-by-default manifest.
export type ExtensionType =
  | "provider-adapter"
  | "importer-exporter"
  | "policy-pack"
  | "workflow-action"
  | "connector"
  | "ui-extension"
  | "domain-module";

export interface ExtensionCompatibility {
  fabricApi: string;
  product?: string | null;
}

export interface ExtensionManifest {
  id: string;
  version: string;
  publisher: string;
  type: ExtensionType;
  compatibleWith: ExtensionCompatibility;
  /** Declared capabilities; deny-by-default. A reserved paid capability here is rejected. */
  permissions?: CapabilityId[];
  resources?: ResourceId[];
  network?: string[];
  secrets?: string[];
}

export interface ExtensionValidationError {
  code: string;
  message: string;
}

export interface ExtensionValidationResult {
  valid: boolean;
  errors: ExtensionValidationError[];
}

export const EXTENSION_VALIDATION_REASON_CODES = {
  missingId: "extension_missing_id",
  missingVersion: "extension_missing_version",
  missingPublisher: "extension_missing_publisher",
  missingFabricApiCompatibility: "extension_missing_fabric_api_compatibility",
  reservedCapabilityDeclared: "extension_reserved_capability"
} as const;

/** Stable public Weekli identifiers; no default grant, price or allowance is implied. */
export const WEEKLI_CAPABILITIES = {
  planningExtended: "weekli.planning.extended",
  aiText: "weekli.ai.text",
  aiImage: "weekli.ai.image"
} as const;

export const WEEKLI_LIMIT_KEYS = {
  /** Calendar days from the current ISO week's Monday, in the consumer calendar time zone. */
  planningHorizonDays: "weekli.planning.horizon-days",
  /** Dispatched text provider attempts per UTC calendar month, including failed/unknown outcomes. */
  aiTextAttemptsMonth: "weekli.ai.text.attempts.month",
  /** Dispatched image provider attempts per UTC calendar month, including failed/unknown outcomes. */
  aiImageAttemptsMonth: "weekli.ai.image.attempts.month",
  /** Dispatched text provider attempts per UTC calendar day, including failed/unknown outcomes. */
  aiTextAttemptsDay: "weekli.ai.text.attempts.day",
  /** Dispatched text provider attempts per UTC ISO week from Monday, including failed/unknown outcomes. */
  aiTextAttemptsWeek: "weekli.ai.text.attempts.week",
  /** Dispatched image provider attempts per UTC ISO week from Monday, including failed/unknown outcomes. */
  aiImageAttemptsWeek: "weekli.ai.image.attempts.week",
  /** Number of additional active week plans (a count). */
  plansExtra: "weekli.plans.extra"
} as const;

/** Stable public Sprig identifiers; no default grant, price or allowance is implied. */
export const SPRIG_CAPABILITIES = {
  aiBuild: "sprig.ai.build"
} as const;

export const SPRIG_LIMIT_KEYS = {
  /** Model tokens per UTC calendar month for one customer, including unusable answers. */
  aiTokensMonth: "sprig.ai.tokens.month"
} as const;

export const ATLAS_CAPABILITIES = {
  historyView: "atlas.history.view",
  /** Reserved extension for unlimited look-back, comparison and baselines. */
  historyTimeline: "atlas.history.timeline",
  catalogueRead: "atlas.catalogue.read",
  catalogueWrite: "atlas.catalogue.write",
  analysisIntegrationMap: "atlas.analysis.integration-map",
  analysisEndOfLife: "atlas.analysis.eol",
  analysisApm: "atlas.analysis.apm",
  analysisRoadmap: "atlas.analysis.roadmap",
  aiReview: "atlas.ai.review",
  aiStructure: "atlas.ai.structure",
  aiStructureBulk: "atlas.ai.structure.bulk",
  aiGenerate: "atlas.ai.generate",
  discoveryIngestion: "atlas.discovery.ingestion",
  landscapeShare: "atlas.landscape.share",
  /** Only runsOn, suppliedBy and a layer hint; requires landscapeShare and admin opt-in, excludes integration topology. */
  landscapeShareRelations: "atlas.landscape.share.relations",
  dataIntrospection: "atlas.data.introspection",
  dataOverlap: "atlas.data.overlap",
  dataQuality: "atlas.data.quality",
  portalReadonly: "atlas.portal.readonly",
  exportPortableBundle: "atlas.export.portable-bundle",
  exportArchiMate: "atlas.export.archimate"
} as const;

export const ATLAS_LIMIT_KEYS = {
  /** Maximum look-back in calendar months for historyView; no default is assigned. */
  historyWindowMonths: "atlas.history.window-months",
  entities: "atlas.entities",
  users: "atlas.users",
  storage: "atlas.storage",
  workspaces: "atlas.workspaces",
  importJobs: "atlas.import.jobs",
  repositoryApplicationMax: "atlas.repository.application.max",
  aiStructureDaily: "atlas.ai.structure.daily"
} as const;

export const FABRIC_CAPABILITIES = {
  marketplaceInstall: "fabric.marketplace.install"
} as const;

export const PORTIC_TAXONOMY = {
  governancePolicyAdvanced: "portic.governance.policy.advanced",
  gatewayProvidersMax: "portic.gateway.providers.max"
} as const;

export const DECISION_REASON_CODES = {
  allow: "allow",
  roleMissing: "role_missing",
  entitlementGranted: "entitlement_granted",
  entitlementDenied: "entitlement_denied",
  entitlementUnavailable: "entitlement_unavailable",
  entitlementSnapshotInvalid: "entitlement_snapshot_invalid",
  entitlementSnapshotStale: "entitlement_snapshot_stale",
  entitlementSnapshotTenantMismatch: "entitlement_snapshot_tenant_mismatch",
  lifecycleTrialExpired: "lifecycle_trial_expired",
  lifecycleReadOnly: "lifecycle_read_only",
  lifecycleLocked: "lifecycle_locked",
  lifecycleRetention: "lifecycle_retention",
  lifecyclePurged: "lifecycle_purged",
  lifecycleTransitionInvalid: "lifecycle_transition_invalid",
  discoveryEnrollmentPending: "discovery_enrollment_pending",
  discoveryEnrollmentSuspended: "discovery_enrollment_suspended",
  discoveryEnrollmentRevoked: "discovery_enrollment_revoked",
  discoveryCredentialExpired: "discovery_credential_expired",
  discoveryLifecycleTransitionInvalid: "discovery_lifecycle_transition_invalid",
  sharingEnrollmentPending: "sharing_enrollment_pending",
  sharingEnrollmentSuspended: "sharing_enrollment_suspended",
  sharingEnrollmentRevoked: "sharing_enrollment_revoked",
  sharingCredentialExpired: "sharing_credential_expired",
  sharingLifecycleTransitionInvalid: "sharing_lifecycle_transition_invalid",
  sharingActivationCodeInvalid: "sharing_activation_code_invalid",
  sharingActivationCodeExpired: "sharing_activation_code_expired",
  sharingActivationCodeUsed: "sharing_activation_code_used",
  sharingBindingMismatch: "sharing_binding_mismatch",
  membershipSnapshotUnavailable: "membership_snapshot_unavailable",
  membershipSnapshotInvalid: "membership_snapshot_invalid",
  membershipSnapshotUnsupportedVersion: "membership_snapshot_unsupported_version",
  membershipSnapshotTenantMismatch: "membership_snapshot_tenant_mismatch",
  membershipSnapshotRolledBack: "membership_snapshot_rolled_back",
  membershipSnapshotExpired: "membership_snapshot_expired",
  membershipNotFound: "membership_not_found",
  entitlementSnapshotRolledBack: "entitlement_snapshot_rolled_back",
  entitlementClockRegression: "entitlement_clock_regression",
  trialExpired: "trial_expired",
  aiPolicyRequired: "ai_policy_required",
  aiProviderUnavailable: "ai_provider_unavailable"
} as const;

export const DISCOVERY_AUDIT_VOCABULARY = {
  enrollmentCreateAction: "fabric.discovery.enrollment.create",
  enrollmentActivateAction: "fabric.discovery.enrollment.activate",
  credentialRotateAction: "fabric.discovery.credential.rotate",
  enrollmentSuspendAction: "fabric.discovery.enrollment.suspend",
  enrollmentRevokeAction: "fabric.discovery.enrollment.revoke",
  ingestionAcceptAction: "atlas.discovery.ingestion.accept",
  ingestionDenyAction: "atlas.discovery.ingestion.deny"
} as const;

export const DATA_SHARING_AUDIT_VOCABULARY = {
  enrollmentCreateAction: "fabric.sharing.enrollment.create",
  enrollmentActivateAction: "fabric.sharing.enrollment.activate",
  credentialRotateAction: "fabric.sharing.credential.rotate",
  enrollmentSuspendAction: "fabric.sharing.enrollment.suspend",
  enrollmentRevokeAction: "fabric.sharing.enrollment.revoke",
  pushAcceptAction: "atlas.landscape.share.push.accept",
  pushDenyAction: "atlas.landscape.share.push.deny"
} as const;

export const ATLAS_DISCOVERY_EVENT_TYPES = {
  serverCreated: "eu.vev.atlas.server.created.v1",
  serverUpdated: "eu.vev.atlas.server.updated.v1",
  applicationCreated: "eu.vev.atlas.application.created.v1",
  applicationUpdated: "eu.vev.atlas.application.updated.v1"
} as const;
