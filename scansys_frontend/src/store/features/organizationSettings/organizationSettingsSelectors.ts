import type { RootState } from '@/store';

export const selectOrganizationStepOneForm = (state: RootState) =>
  state.organizationSettings.stepOneForm;
export const selectOrganizationStepOneIsLoading = (state: RootState) =>
  state.organizationSettings.isLoading;
export const selectOrganizationStepOneIsSaving = (state: RootState) =>
  state.organizationSettings.isSaving;
export const selectOrganizationStepOneRecordExists = (state: RootState) =>
  state.organizationSettings.recordExists;
export const selectOrganizationStepOneLastSavedAt = (state: RootState) =>
  state.organizationSettings.lastSavedAt;
export const selectOrganizationAdministrations = (state: RootState) =>
  state.organizationSettings.administrations;
export const selectOrganizationAdministrationsIsLoading = (state: RootState) =>
  state.organizationSettings.isLoadingAdministrations;
export const selectOrganizationAdministrationIsAdding = (state: RootState) =>
  state.organizationSettings.isAddingAdministration;
export const selectOrganizationInvitations = (state: RootState) =>
  state.organizationSettings.invitations;
export const selectOrganizationInvitationsIsLoading = (state: RootState) =>
  state.organizationSettings.isLoadingInvitations;
export const selectOrganizationUsers = (state: RootState) =>
  state.organizationSettings.users;
export const selectOrganizationUsersIsLoading = (state: RootState) =>
  state.organizationSettings.isLoadingUsers;
export const selectOrganizationInvitationIsSending = (state: RootState) =>
  state.organizationSettings.isSendingInvitation;
export const selectOrganizationUserRoleIsUpdating = (state: RootState) =>
  state.organizationSettings.isUpdatingUserRole;
export const selectOrganizationInvitationIsAccepting = (state: RootState) =>
  state.organizationSettings.isAcceptingInvitation;
export const selectActiveAdministrationId = (state: RootState) =>
  state.organizationSettings.activeAdministrationId;
export const selectIsSwitchingAdministration = (state: RootState) =>
  state.organizationSettings.isSwitchingAdministration;
export const selectOrganizationStepOneError = (state: RootState) =>
  state.organizationSettings.error;
