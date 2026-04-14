import { apiFetch } from '@/libs/utils/apiFetch';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody } from '@/libs/utils/authFormApi';
import type {
  OrganizationInvitation,
  OrganizationUser,
  OrganizationUserRole,
} from '@/templates/OrganizationSettings/functional/types';
import { normalizeInvitation, normalizeOrganizationUser } from './organizationSettingsApi.normalize';
import { organizationSettingsApiBaseUrl } from './organizationSettingsApi.shared';
import type {
  AcceptOrganizationInvitationPayload,
  AssignOrganizationUserRolePayload,
  CreateOrganizationInvitationPayload,
  InvitationPreviewResponse,
} from './organizationSettingsApi.types';

export async function fetchOrganizationInvitationsApi(): Promise<OrganizationInvitation[]> {
  const res = await apiFetch(`${organizationSettingsApiBaseUrl()}/api/organization/invitations`, {
    method: 'GET',
    headers: jsonHeaders(),
  });

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load invitations (${res.status})`));
  }

  const items: unknown[] =
    Array.isArray(data) ? data : Array.isArray(data?.items) ? data.items : [];
  return items
    .map((item: unknown) => normalizeInvitation(item))
    .filter((item: OrganizationInvitation | null): item is OrganizationInvitation => Boolean(item));
}

export async function createOrganizationInvitationApi(
  payload: CreateOrganizationInvitationPayload
): Promise<OrganizationInvitation | null> {
  const res = await apiFetch(`${organizationSettingsApiBaseUrl()}/api/organization/invitations`, {
    method: 'POST',
    headers: jsonHeaders(),
    body: JSON.stringify(payload),
  });

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to send invitation (${res.status})`));
  }

  return normalizeInvitation(data);
}

export async function fetchOrganizationUsersApi(): Promise<OrganizationUser[]> {
  const res = await apiFetch(`${organizationSettingsApiBaseUrl()}/api/organization/users`, {
    method: 'GET',
    headers: jsonHeaders(),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load organization users (${res.status})`));
  }

  const items: unknown[] =
    Array.isArray(data) ? data : Array.isArray(data?.items) ? data.items : [];
  return items
    .map((item: unknown) => normalizeOrganizationUser(item))
    .filter((item: OrganizationUser | null): item is OrganizationUser => Boolean(item));
}

export async function assignOrganizationUserRoleApi(
  userId: string,
  role: OrganizationUserRole
): Promise<{ message?: string }> {
  const payload: AssignOrganizationUserRolePayload = { role };
  const res = await apiFetch(
    `${organizationSettingsApiBaseUrl()}/api/organization/users/${encodeURIComponent(userId)}/role`,
    {
      method: 'PUT',
      headers: jsonHeaders(),
      body: JSON.stringify(payload),
    }
  );
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to update user role (${res.status})`));
  }
  return data as { message?: string };
}

export async function acceptOrganizationInvitationApi(
  payload: AcceptOrganizationInvitationPayload
): Promise<{ message?: string; activeAdministrationId?: number }> {
  const res = await apiFetch(`${organizationSettingsApiBaseUrl()}/api/organization/invitations/accept`, {
    method: 'POST',
    headers: jsonHeaders(),
    body: JSON.stringify(payload),
  });

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to accept invitation (${res.status})`));
  }
  return data as { message?: string; activeAdministrationId?: number };
}

export async function fetchInvitationPreviewApi(token: string): Promise<InvitationPreviewResponse> {
  const q = new URLSearchParams({ token }).toString();
  const res = await apiFetch(`${organizationSettingsApiBaseUrl()}/api/organization/invitations/preview?${q}`, {
    method: 'GET',
    headers: jsonHeaders(),
  });

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load invitation details (${res.status})`));
  }
  return data as InvitationPreviewResponse;
}
