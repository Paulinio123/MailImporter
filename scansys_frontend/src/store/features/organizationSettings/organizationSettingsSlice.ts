import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import { logout } from '@/store/authSlice';
import { EMPTY_ORGANIZATION_STEP_ONE_FORM } from '@/templates/OrganizationSettings/functional/constants';
import type {
  OrganizationAdministration,
  OrganizationInvitation,
  OrganizationUser,
  OrganizationStepOneFieldKey,
  OrganizationStepOneFormData,
} from '@/templates/OrganizationSettings/functional/types';
import {
  acceptOrganizationInvitationThunk,
  assignOrganizationUserRoleThunk,
  createOrganizationAdministrationThunk,
  createOrganizationInvitationThunk,
  fetchOrganizationAdministrationsThunk,
  fetchOrganizationContextThunk,
  fetchOrganizationInvitationsThunk,
  fetchOrganizationStepOneThunk,
  fetchOrganizationUsersThunk,
  switchOrganizationAdministrationThunk,
  upsertOrganizationStepOneThunk,
} from './organizationSettingsThunks';

interface OrganizationSettingsState {
  stepOneForm: OrganizationStepOneFormData;
  /** Bumps on each step-one fetch start and on successful save so late GET responses cannot overwrite newer state. */
  stepOneFetchGeneration: number;
  stepOneFetchInFlight: number;
  isLoading: boolean;
  isSaving: boolean;
  recordExists: boolean;
  lastSavedAt: string | null;
  administrations: OrganizationAdministration[];
  isLoadingAdministrations: boolean;
  isAddingAdministration: boolean;
  invitations: OrganizationInvitation[];
  users: OrganizationUser[];
  isLoadingInvitations: boolean;
  isLoadingUsers: boolean;
  isSendingInvitation: boolean;
  isUpdatingUserRole: boolean;
  isAcceptingInvitation: boolean;
  activeAdministrationId: number | null;
  isSwitchingAdministration: boolean;
  error: string | null;
}

const emptyStepOneForm = (): OrganizationStepOneFormData => ({
  ...EMPTY_ORGANIZATION_STEP_ONE_FORM,
});

function createOrganizationSettingsInitialState(): OrganizationSettingsState {
  return {
    stepOneForm: emptyStepOneForm(),
    stepOneFetchGeneration: 0,
    stepOneFetchInFlight: 0,
    isLoading: false,
    isSaving: false,
    recordExists: false,
    lastSavedAt: null,
    administrations: [],
    isLoadingAdministrations: false,
    isAddingAdministration: false,
    invitations: [],
    users: [],
    isLoadingInvitations: false,
    isLoadingUsers: false,
    isSendingInvitation: false,
    isUpdatingUserRole: false,
    isAcceptingInvitation: false,
    activeAdministrationId: null,
    isSwitchingAdministration: false,
    error: null,
  };
}

const initialState = createOrganizationSettingsInitialState();

const organizationSettingsSlice = createSlice({
  name: 'organizationSettings',
  initialState,
  reducers: {
    setOrganizationStepOneField: (
      state,
      action: PayloadAction<{ field: OrganizationStepOneFieldKey; value: string }>
    ) => {
      state.stepOneForm[action.payload.field] = action.payload.value;
    },
    setOrganizationStepOneValues: (
      state,
      action: PayloadAction<OrganizationStepOneFormData>
    ) => {
      state.stepOneForm = action.payload;
    },
    resetOrganizationStepOneForm: (state) => {
      state.stepOneForm = emptyStepOneForm();
      state.stepOneFetchGeneration = 0;
      state.stepOneFetchInFlight = 0;
      state.isLoading = false;
      state.isSaving = false;
      state.recordExists = false;
      state.lastSavedAt = null;
      state.administrations = [];
      state.isLoadingAdministrations = false;
      state.isAddingAdministration = false;
      state.invitations = [];
      state.users = [];
      state.isLoadingInvitations = false;
      state.isLoadingUsers = false;
      state.isSendingInvitation = false;
      state.isUpdatingUserRole = false;
      state.isAcceptingInvitation = false;
      state.activeAdministrationId = null;
      state.isSwitchingAdministration = false;
      state.error = null;
    },
    /** Clear tenant-scoped lists so the UI cannot show another org after platform org switch (before refetch completes). */
    clearOrganizationTenantCaches: (state) => {
      state.administrations = [];
      state.invitations = [];
      state.users = [];
      state.isLoadingAdministrations = false;
      state.isLoadingInvitations = false;
      state.isLoadingUsers = false;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchOrganizationStepOneThunk.pending, (state) => {
        state.stepOneFetchGeneration += 1;
        state.stepOneFetchInFlight += 1;
        state.isLoading = true;
        state.error = null;
      })
      .addCase(fetchOrganizationStepOneThunk.fulfilled, (state, action) => {
        state.stepOneFetchInFlight -= 1;
        state.isLoading = state.stepOneFetchInFlight > 0;
        if (action.payload.generation !== state.stepOneFetchGeneration) {
          return;
        }
        state.recordExists = action.payload.recordExists;
        // Always replace form: 404 / no record must clear stale data from a previous user or org.
        state.stepOneForm = action.payload.data
          ? { ...action.payload.data }
          : emptyStepOneForm();
      })
      .addCase(fetchOrganizationStepOneThunk.rejected, (state, action) => {
        state.stepOneFetchInFlight -= 1;
        state.isLoading = state.stepOneFetchInFlight > 0;
        state.error = action.payload ?? 'Failed to load organization settings';
      })
      .addCase(upsertOrganizationStepOneThunk.pending, (state) => {
        state.isSaving = true;
        state.error = null;
      })
      .addCase(upsertOrganizationStepOneThunk.fulfilled, (state, action) => {
        state.isSaving = false;
        state.stepOneFetchGeneration += 1;
        state.recordExists = true;
        state.stepOneForm = action.payload;
        state.lastSavedAt = new Date().toISOString();
      })
      .addCase(upsertOrganizationStepOneThunk.rejected, (state, action) => {
        state.isSaving = false;
        state.error = action.payload ?? 'Failed to save organization settings';
      })
      .addCase(fetchOrganizationAdministrationsThunk.pending, (state) => {
        state.administrations = [];
        state.isLoadingAdministrations = true;
      })
      .addCase(fetchOrganizationAdministrationsThunk.fulfilled, (state, action) => {
        state.isLoadingAdministrations = false;
        state.administrations = action.payload;
      })
      .addCase(fetchOrganizationAdministrationsThunk.rejected, (state, action) => {
        state.isLoadingAdministrations = false;
        state.error = action.payload ?? 'Failed to load administrations';
      })
      .addCase(createOrganizationAdministrationThunk.pending, (state) => {
        state.isAddingAdministration = true;
      })
      .addCase(createOrganizationAdministrationThunk.fulfilled, (state, action) => {
        state.isAddingAdministration = false;
        state.isLoadingAdministrations = false;
        state.administrations = [action.payload, ...state.administrations];
        state.lastSavedAt = new Date().toISOString();
      })
      .addCase(createOrganizationAdministrationThunk.rejected, (state, action) => {
        state.isAddingAdministration = false;
        state.error = action.payload ?? 'Failed to create administration';
      })
      .addCase(fetchOrganizationInvitationsThunk.pending, (state) => {
        state.isLoadingInvitations = true;
      })
      .addCase(fetchOrganizationInvitationsThunk.fulfilled, (state, action) => {
        state.isLoadingInvitations = false;
        state.invitations = action.payload;
      })
      .addCase(fetchOrganizationInvitationsThunk.rejected, (state, action) => {
        state.isLoadingInvitations = false;
        state.error = action.payload ?? 'Failed to load invitations';
      })
      .addCase(fetchOrganizationUsersThunk.pending, (state) => {
        state.isLoadingUsers = true;
      })
      .addCase(fetchOrganizationUsersThunk.fulfilled, (state, action) => {
        state.isLoadingUsers = false;
        state.users = action.payload;
      })
      .addCase(fetchOrganizationUsersThunk.rejected, (state, action) => {
        state.isLoadingUsers = false;
        state.error = action.payload ?? 'Failed to load users';
      })
      .addCase(createOrganizationInvitationThunk.pending, (state) => {
        state.isSendingInvitation = true;
        state.error = null;
      })
      .addCase(createOrganizationInvitationThunk.fulfilled, (state, action) => {
        state.isSendingInvitation = false;
        if (action.payload) {
          state.invitations = [action.payload, ...state.invitations];
        }
      })
      .addCase(createOrganizationInvitationThunk.rejected, (state, action) => {
        state.isSendingInvitation = false;
        state.error = action.payload ?? 'Failed to send invitation';
      })
      .addCase(assignOrganizationUserRoleThunk.pending, (state) => {
        state.isUpdatingUserRole = true;
        state.error = null;
      })
      .addCase(assignOrganizationUserRoleThunk.fulfilled, (state, action) => {
        state.isUpdatingUserRole = false;
        state.users = state.users.map((user) =>
          user.id === action.payload.userId
            ? { ...user, role: action.payload.role }
            : user
        );
      })
      .addCase(assignOrganizationUserRoleThunk.rejected, (state, action) => {
        state.isUpdatingUserRole = false;
        state.error = action.payload ?? 'Failed to update user role';
      })
      .addCase(acceptOrganizationInvitationThunk.pending, (state) => {
        state.isAcceptingInvitation = true;
        state.error = null;
      })
      .addCase(acceptOrganizationInvitationThunk.fulfilled, (state) => {
        state.isAcceptingInvitation = false;
      })
      .addCase(acceptOrganizationInvitationThunk.rejected, (state, action) => {
        state.isAcceptingInvitation = false;
        state.error = action.payload ?? 'Failed to accept invitation';
      })
      .addCase(fetchOrganizationContextThunk.fulfilled, (state, action) => {
        state.activeAdministrationId =
          typeof action.payload.activeAdministrationId === 'number'
            ? action.payload.activeAdministrationId
            : null;
      })
      .addCase(fetchOrganizationContextThunk.rejected, (state, action) => {
        state.error = action.payload ?? 'Failed to load organization context';
      })
      .addCase(switchOrganizationAdministrationThunk.pending, (state) => {
        state.isSwitchingAdministration = true;
        state.error = null;
      })
      .addCase(switchOrganizationAdministrationThunk.fulfilled, (state, action) => {
        state.isSwitchingAdministration = false;
        state.activeAdministrationId = action.payload.activeAdministrationId;
      })
      .addCase(switchOrganizationAdministrationThunk.rejected, (state, action) => {
        state.isSwitchingAdministration = false;
        state.error = action.payload ?? 'Failed to switch administration';
      })
      .addCase(logout, () => createOrganizationSettingsInitialState());
  },
});

export const {
  setOrganizationStepOneField,
  setOrganizationStepOneValues,
  resetOrganizationStepOneForm,
  clearOrganizationTenantCaches,
} = organizationSettingsSlice.actions;

export default organizationSettingsSlice.reducer;

export {
  acceptOrganizationInvitationThunk,
  assignOrganizationUserRoleThunk,
  createOrganizationAdministrationThunk,
  createOrganizationInvitationThunk,
  fetchOrganizationAdministrationsThunk,
  fetchOrganizationContextThunk,
  fetchOrganizationInvitationsThunk,
  fetchOrganizationStepOneThunk,
  fetchOrganizationUsersThunk,
  switchOrganizationAdministrationThunk,
  upsertOrganizationStepOneThunk,
} from './organizationSettingsThunks';
