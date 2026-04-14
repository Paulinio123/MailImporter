import { createAsyncThunk } from '@reduxjs/toolkit';
import type { RootState } from '@/store';
import type {
  OrganizationAdministration,
  OrganizationInvitation,
  OrganizationUser,
  OrganizationUserRole,
  OrganizationStepOneFormData,
} from '@/templates/OrganizationSettings/functional/types';
import {
  acceptOrganizationInvitationApi,
  assignOrganizationUserRoleApi,
  createOrganizationAdministrationApi,
  createOrganizationInvitationApi,
  createOrganizationSettingsApi,
  fetchOrganizationContextApi,
  fetchOrganizationAdministrationsApi,
  fetchOrganizationInvitationsApi,
  fetchOrganizationUsersApi,
  fetchOrganizationSettingsApi,
  switchOrganizationAdministrationApi,
  updateOrganizationSettingsApi,
  type OrganizationContextResponse,
} from './organizationSettingsApi';

export const fetchOrganizationStepOneThunk = createAsyncThunk<
  { data: OrganizationStepOneFormData | null; recordExists: boolean; generation: number },
  string,
  { rejectValue: string; state: RootState }
>('organizationSettings/fetchStepOne', async (organizationId, { rejectWithValue, getState }) => {
  const generation = getState().organizationSettings.stepOneFetchGeneration;
  try {
    const data = await fetchOrganizationSettingsApi(organizationId);
    if (!data) {
      return { data: null, recordExists: false, generation };
    }
    return { data, recordExists: true, generation };
  } catch (error) {
    return rejectWithValue(
      error instanceof Error ? error.message : 'Failed to load organization settings'
    );
  }
});

export const upsertOrganizationStepOneThunk = createAsyncThunk<
  OrganizationStepOneFormData,
  {
    organizationId: string;
    userId: string;
    payload: OrganizationStepOneFormData;
    recordExists: boolean;
  },
  { rejectValue: string }
>(
  'organizationSettings/upsertStepOne',
  async ({ organizationId, userId, payload, recordExists }, { rejectWithValue }) => {
    try {
      const requestPayload = {
        userId,
        ...payload,
      };

      const result = recordExists
        ? await updateOrganizationSettingsApi(organizationId, requestPayload)
        : await createOrganizationSettingsApi(organizationId, requestPayload);

      return result;
    } catch (error) {
      return rejectWithValue(
        error instanceof Error ? error.message : 'Failed to save organization settings'
      );
    }
  }
);

export const fetchOrganizationAdministrationsThunk = createAsyncThunk<
  OrganizationAdministration[],
  void,
  { rejectValue: string }
>('organizationSettings/fetchAdministrations', async (_, { rejectWithValue }) => {
  try {
    return await fetchOrganizationAdministrationsApi();
  } catch (error) {
    return rejectWithValue(
      error instanceof Error ? error.message : 'Failed to load administrations'
    );
  }
});

export const createOrganizationAdministrationThunk = createAsyncThunk<
  OrganizationAdministration,
  { payload: OrganizationStepOneFormData },
  { rejectValue: string }
>('organizationSettings/createAdministration', async ({ payload }, { rejectWithValue }) => {
  try {
    return await createOrganizationAdministrationApi(payload);
  } catch (error) {
    return rejectWithValue(
      error instanceof Error ? error.message : 'Failed to create administration'
    );
  }
});

export const fetchOrganizationInvitationsThunk = createAsyncThunk<
  OrganizationInvitation[],
  void,
  { rejectValue: string }
>('organizationSettings/fetchInvitations', async (_, { rejectWithValue }) => {
  try {
    return await fetchOrganizationInvitationsApi();
  } catch (error) {
    return rejectWithValue(
      error instanceof Error ? error.message : 'Failed to load invitations'
    );
  }
});

export const createOrganizationInvitationThunk = createAsyncThunk<
  OrganizationInvitation | null,
  { email: string },
  { rejectValue: string }
>('organizationSettings/createInvitation', async (payload, { rejectWithValue }) => {
  try {
    return await createOrganizationInvitationApi(payload);
  } catch (error) {
    return rejectWithValue(
      error instanceof Error ? error.message : 'Failed to send invitation'
    );
  }
});

export const fetchOrganizationUsersThunk = createAsyncThunk<
  OrganizationUser[],
  void,
  { rejectValue: string }
>('organizationSettings/fetchUsers', async (_, { rejectWithValue }) => {
  try {
    return await fetchOrganizationUsersApi();
  } catch (error) {
    return rejectWithValue(
      error instanceof Error ? error.message : 'Failed to load users'
    );
  }
});

export const assignOrganizationUserRoleThunk = createAsyncThunk<
  { userId: string; role: OrganizationUserRole; message?: string },
  { userId: string; role: OrganizationUserRole },
  { rejectValue: string }
>('organizationSettings/assignUserRole', async ({ userId, role }, { rejectWithValue }) => {
  try {
    const result = await assignOrganizationUserRoleApi(userId, role);
    return { userId, role, message: result.message };
  } catch (error) {
    return rejectWithValue(
      error instanceof Error ? error.message : 'Failed to update user role'
    );
  }
});

export const acceptOrganizationInvitationThunk = createAsyncThunk<
  { message?: string; activeAdministrationId?: number },
  { token: string },
  { rejectValue: string }
>('organizationSettings/acceptInvitation', async (payload, { rejectWithValue }) => {
  try {
    return await acceptOrganizationInvitationApi(payload);
  } catch (error) {
    return rejectWithValue(
      error instanceof Error ? error.message : 'Failed to accept invitation'
    );
  }
});

export const fetchOrganizationContextThunk = createAsyncThunk<
  OrganizationContextResponse,
  void,
  { rejectValue: string }
>('organizationSettings/fetchOrganizationContext', async (_, { rejectWithValue }) => {
  try {
    return await fetchOrganizationContextApi();
  } catch (error) {
    return rejectWithValue(
      error instanceof Error ? error.message : 'Failed to load organization context'
    );
  }
});

export const switchOrganizationAdministrationThunk = createAsyncThunk<
  { activeAdministrationId: number },
  number,
  { rejectValue: string }
>('organizationSettings/switchAdministration', async (administrationId, { rejectWithValue }) => {
  try {
    return await switchOrganizationAdministrationApi({ administrationId });
  } catch (error) {
    return rejectWithValue(
      error instanceof Error ? error.message : 'Failed to switch administration'
    );
  }
});
