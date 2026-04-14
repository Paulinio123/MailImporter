import { apiFetch } from '@/libs/utils/apiFetch';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody } from '@/libs/utils/authFormApi';
import { organizationSettingsApiBaseUrl } from './organizationSettingsApi.shared';
import type { OrganizationSettingsApiModel, UpsertOrganizationSettingsPayload } from './organizationSettingsApi.types';

const settingsEndpoint = (organizationId: string) =>
  `${organizationSettingsApiBaseUrl()}/api/OrganizationalSettings/${organizationId}`;

export async function fetchOrganizationSettingsApi(
  organizationId: string
): Promise<OrganizationSettingsApiModel | null> {
  const res = await apiFetch(settingsEndpoint(organizationId), {
    method: 'GET',
    headers: jsonHeaders(),
  });

  if (res.status === 404) return null;

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load organization settings (${res.status})`));
  }
  return data as OrganizationSettingsApiModel;
}

export async function createOrganizationSettingsApi(
  organizationId: string,
  payload: UpsertOrganizationSettingsPayload
): Promise<OrganizationSettingsApiModel> {
  const res = await apiFetch(settingsEndpoint(organizationId), {
    method: 'POST',
    headers: jsonHeaders(),
    body: JSON.stringify(payload),
  });

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to create organization settings (${res.status})`));
  }
  return data as OrganizationSettingsApiModel;
}

export async function updateOrganizationSettingsApi(
  organizationId: string,
  payload: UpsertOrganizationSettingsPayload
): Promise<OrganizationSettingsApiModel> {
  const res = await apiFetch(settingsEndpoint(organizationId), {
    method: 'PUT',
    headers: jsonHeaders(),
    body: JSON.stringify(payload),
  });

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to update organization settings (${res.status})`));
  }
  return data as OrganizationSettingsApiModel;
}
