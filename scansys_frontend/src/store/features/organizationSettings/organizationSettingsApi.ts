/**
 * Organization / platform / invitations HTTP API — split into modules by concern.
 * Import from this barrel to keep call sites stable.
 */
export type {
  AcceptOrganizationInvitationPayload,
  AssignOrganizationUserRolePayload,
  CreateAdministrationPayload,
  CreateOrganizationInvitationPayload,
  InvitationPreviewResponse,
  OrganizationContextResponse,
  OrganizationSettingsApiModel,
  PlatformOrganizationListQuery,
  PlatformOrganizationListResponse,
  PlatformOrganizationSummary,
  SwitchAdministrationPayload,
  SwitchAdministrationResponse,
  UpsertOrganizationSettingsPayload,
} from './organizationSettingsApi.types';

export {
  fetchOrganizationSettingsApi,
  createOrganizationSettingsApi,
  updateOrganizationSettingsApi,
} from './organizationSettingsApi.settings';

export {
  fetchOrganizationAdministrationsApi,
  createOrganizationAdministrationApi,
  switchOrganizationAdministrationApi,
  fetchOrganizationContextApi,
} from './organizationSettingsApi.administrations';

export {
  fetchPlatformOrganizationsPagedApi,
  fetchPlatformOrganizationsApi,
  switchPlatformOrganizationApi,
  deletePlatformOrganization,
  restorePlatformOrganization,
} from './organizationSettingsApi.platform';

export {
  fetchOrganizationInvitationsApi,
  createOrganizationInvitationApi,
  fetchOrganizationUsersApi,
  assignOrganizationUserRoleApi,
  acceptOrganizationInvitationApi,
  fetchInvitationPreviewApi,
} from './organizationSettingsApi.invitationsUsers';
