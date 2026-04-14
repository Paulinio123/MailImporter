import { apiFetch } from '@/libs/utils/apiFetch';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody } from '@/libs/utils/authFormApi';
import type { OrganizationAdministration } from '@/templates/OrganizationSettings/functional/types';
import { organizationSettingsApiBaseUrl } from './organizationSettingsApi.shared';
import type {
  CreateAdministrationPayload,
  OrganizationContextResponse,
  SwitchAdministrationPayload,
  SwitchAdministrationResponse,
} from './organizationSettingsApi.types';

export async function fetchOrganizationAdministrationsApi(): Promise<OrganizationAdministration[]> {
  const res = await apiFetch(`${organizationSettingsApiBaseUrl()}/api/organization/administrations`, {
    method: 'GET',
    headers: jsonHeaders(),
  });

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load administrations (${res.status})`));
  }

  const items = Array.isArray(data) ? data : Array.isArray(data?.items) ? data.items : [];
  return items as OrganizationAdministration[];
}

export async function createOrganizationAdministrationApi(
  payload: CreateAdministrationPayload
): Promise<OrganizationAdministration> {
  const res = await apiFetch(`${organizationSettingsApiBaseUrl()}/api/organization/administrations`, {
    method: 'POST',
    headers: jsonHeaders(),
    body: JSON.stringify(payload),
  });

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to create administration (${res.status})`));
  }

  return data as OrganizationAdministration;
}

export async function switchOrganizationAdministrationApi(
  payload: SwitchAdministrationPayload
): Promise<SwitchAdministrationResponse> {
  const res = await apiFetch(`${organizationSettingsApiBaseUrl()}/api/organization/administrations/switch`, {
    method: 'POST',
    headers: jsonHeaders(),
    body: JSON.stringify(payload),
  });

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to switch administration (${res.status})`));
  }

  return data as SwitchAdministrationResponse;
}

export async function fetchOrganizationContextApi(): Promise<OrganizationContextResponse> {
  const res = await apiFetch(`${organizationSettingsApiBaseUrl()}/api/organization/context`, {
    method: 'GET',
    headers: jsonHeaders(),
  });

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load organization context (${res.status})`));
  }

  return data as OrganizationContextResponse;
}
