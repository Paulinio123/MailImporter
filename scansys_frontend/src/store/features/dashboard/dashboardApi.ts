import { requireApiBaseUrlOrThrow } from '@/configs/appConfig';
import { apiFetch } from '@/libs/utils/apiFetch';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody } from '@/libs/utils/authFormApi';
import type { DashboardStats, EmailVolumeData, ProviderSplitData } from './dashboardApi.types';
export type {
  DashboardStats,
  VolumeDataset,
  EmailVolumeData,
  ProviderSplitItem,
  ProviderSplitData,
} from './dashboardApi.types';

const base = () => requireApiBaseUrlOrThrow();

// ─── API functions ────────────────────────────────────────────────────────────

export async function fetchDashboardStatsApi(): Promise<DashboardStats> {
  const res = await apiFetch(`${base()}/api/dashboard/stats`, {
    method: 'GET',
    headers: jsonHeaders(),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load dashboard stats (${res.status})`));
  }
  return data as DashboardStats;
}

export async function fetchEmailVolumeApi(
  days = 7,
): Promise<EmailVolumeData> {
  const res = await apiFetch(
    `${base()}/api/dashboard/email-volume?days=${days}`,
    { method: 'GET', headers: jsonHeaders() },
  );
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load email volume (${res.status})`));
  }
  return data as EmailVolumeData;
}

export async function fetchProviderSplitApi(): Promise<ProviderSplitData> {
  const res = await apiFetch(`${base()}/api/dashboard/provider-split`, {
    method: 'GET',
    headers: jsonHeaders(),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load provider split (${res.status})`));
  }
  return data as ProviderSplitData;
}
