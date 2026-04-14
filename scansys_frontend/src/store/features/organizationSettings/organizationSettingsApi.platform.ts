import { apiFetch } from '@/libs/utils/apiFetch';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody } from '@/libs/utils/authFormApi';
import { organizationSettingsApiBaseUrl } from './organizationSettingsApi.shared';
import type {
  PlatformOrganizationListQuery,
  PlatformOrganizationListResponse,
  PlatformOrganizationSummary,
} from './organizationSettingsApi.types';

export async function fetchPlatformOrganizationsPagedApi(
  query?: PlatformOrganizationListQuery
): Promise<PlatformOrganizationListResponse> {
  const params = new URLSearchParams();
  if (query?.search?.trim()) params.set('search', query.search.trim());
  if (query?.role?.trim()) params.set('role', query.role.trim());
  if (query?.status?.trim()) params.set('status', query.status.trim());
  if (typeof query?.page === 'number' && Number.isFinite(query.page) && query.page > 0) {
    params.set('page', String(Math.floor(query.page)));
  }
  if (typeof query?.pageSize === 'number' && Number.isFinite(query.pageSize) && query.pageSize > 0) {
    params.set('pageSize', String(Math.floor(query.pageSize)));
  }

  const q = params.toString();
  const res = await apiFetch(
    `${organizationSettingsApiBaseUrl()}/api/organization/platform/organizations${q ? `?${q}` : ''}`,
    {
      method: 'GET',
      headers: jsonHeaders(),
    }
  );
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load organizations (${res.status})`));
  }
  const isLegacyArray = Array.isArray(data);
  const items: unknown[] = isLegacyArray
    ? data
    : Array.isArray((data as { items?: unknown[] })?.items)
      ? (data as { items: unknown[] }).items
      : [];

  const mapped = items.map((raw) => {
    const row = raw as Record<string, unknown>;
    const id = String(row.id ?? row.Id ?? '');
    const name = String(row.name ?? row.Name ?? '');
    return {
      id,
      name,
      role:
        typeof row.role === 'string'
          ? row.role
          : typeof row.organizationRole === 'string'
            ? row.organizationRole
            : undefined,
      status: typeof row.status === 'string' ? row.status : undefined,
      userCount: typeof row.userCount === 'number' ? row.userCount : undefined,
      administrationCount:
        typeof row.administrationCount === 'number' ? row.administrationCount : undefined,
    };
  });

  if (isLegacyArray) {
    const page = typeof query?.page === 'number' && query.page > 0 ? Math.floor(query.page) : 1;
    const pageSize =
      typeof query?.pageSize === 'number' && query.pageSize > 0
        ? Math.floor(query.pageSize)
        : mapped.length || 10;
    return {
      items: mapped,
      totalCount: mapped.length,
      page,
      pageSize,
      totalPages: Math.max(1, Math.ceil(mapped.length / pageSize)),
    };
  }

  const payload = data as Record<string, unknown>;
  const totalCount =
    typeof payload.totalCount === 'number' && Number.isFinite(payload.totalCount)
      ? payload.totalCount
      : mapped.length;
  const page =
    typeof payload.page === 'number' && Number.isFinite(payload.page) && payload.page > 0
      ? payload.page
      : 1;
  const pageSize =
    typeof payload.pageSize === 'number' && Number.isFinite(payload.pageSize) && payload.pageSize > 0
      ? payload.pageSize
      : mapped.length || 10;
  const totalPages =
    typeof payload.totalPages === 'number' && Number.isFinite(payload.totalPages) && payload.totalPages > 0
      ? payload.totalPages
      : Math.max(1, Math.ceil(totalCount / pageSize));

  return {
    items: mapped,
    totalCount,
    page,
    pageSize,
    totalPages,
  };
}

export async function fetchPlatformOrganizationsApi(
  query?: PlatformOrganizationListQuery
): Promise<PlatformOrganizationSummary[]> {
  const result = await fetchPlatformOrganizationsPagedApi(query);
  return result.items;
}

export async function switchPlatformOrganizationApi(organizationId: string): Promise<{
  message?: string;
  organizationId?: string;
  activeAdministrationId?: number;
}> {
  const res = await apiFetch(`${organizationSettingsApiBaseUrl()}/api/organization/platform/switch-organization`, {
    method: 'POST',
    headers: jsonHeaders(),
    body: JSON.stringify({ organizationId }),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to switch organization (${res.status})`));
  }
  return data as { message?: string; organizationId?: string; activeAdministrationId?: number };
}

/** Platform admin: soft-delete an organization (tenant). */
export async function deletePlatformOrganization(organizationId: string): Promise<{ message?: string }> {
  const id = organizationId.trim();
  const res = await apiFetch(
    `${organizationSettingsApiBaseUrl()}/api/organization/platform/organizations/${encodeURIComponent(id)}`,
    {
      method: 'DELETE',
      headers: jsonHeaders(),
    }
  );
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to delete organization (${res.status})`));
  }
  return data as { message?: string };
}

/** Platform admin: restore a soft-deleted organization. */
export async function restorePlatformOrganization(organizationId: string): Promise<{ message?: string }> {
  const id = organizationId.trim();
  const res = await apiFetch(
    `${organizationSettingsApiBaseUrl()}/api/organization/platform/organizations/${encodeURIComponent(id)}/restore`,
    {
      method: 'POST',
      headers: jsonHeaders(),
    }
  );
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to restore organization (${res.status})`));
  }
  return data as { message?: string };
}
