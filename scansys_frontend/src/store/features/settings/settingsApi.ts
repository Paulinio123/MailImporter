import { requireApiBaseUrlOrThrow } from '@/configs/appConfig';
import { apiFetch } from '@/libs/utils/apiFetch';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody } from '@/libs/utils/authFormApi';
import type { AccountInfo, ChangePasswordPayload, UpdateAccountPayload } from './settingsApi.types';
export type { AccountInfo, ChangePasswordPayload, UpdateAccountPayload } from './settingsApi.types';

const base = () => requireApiBaseUrlOrThrow();

export async function fetchAccountApi(): Promise<AccountInfo> {
  const res = await apiFetch(`${base()}/api/settings/account`, {
    method: 'GET',
    headers: jsonHeaders(),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to load account (${res.status})`));
  }
  return data as AccountInfo;
}

export async function updateAccountApi(
  payload: UpdateAccountPayload,
): Promise<AccountInfo> {
  const res = await apiFetch(`${base()}/api/settings/account`, {
    method: 'PUT',
    headers: jsonHeaders(),
    body: JSON.stringify(payload),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to update account (${res.status})`));
  }
  return data as AccountInfo;
}

export async function changePasswordApi(
  payload: ChangePasswordPayload,
): Promise<void> {
  const res = await apiFetch(`${base()}/api/settings/change-password`, {
    method: 'POST',
    headers: jsonHeaders(),
    body: JSON.stringify(payload),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to change password (${res.status})`));
  }
}
