/**
 * Auth API for super-admin-only endpoints.
 * All requests use apiFetch so the HttpOnly auth_token cookie is sent.
 * Backend returns 403 if the authenticated user is not a super admin.
 */
import { requireApiBaseUrlOrThrow } from '@/configs/appConfig';
import { apiFetch } from '@/libs/utils/apiFetch';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody } from '@/libs/utils/authFormApi';

const base = () => requireApiBaseUrlOrThrow();

// ─── Types ───────────────────────────────────────────────────────────────────

export interface CustomerDto {
  id: string;
  email: string;
  companyName?: string;
  role?: 'Administrator' | 'User' | string;
  organizationRole?: string;
  organizationId?: string;
  /** When true, the customer’s organization is soft-deleted (if the API exposes it). */
  isDeleted?: boolean;
  deletedAt?: string | null;
  organization?: {
    name?: string;
    status?: string;
  } | null;
  createdByUserId?: string;
  createdBy?: {
    email?: string;
    companyName?: string;
    role?: string;
  } | null;
  createdAt?: string;
}

export interface CustomerUpdateBody {
  email?: string;
  companyName?: string;
  newPassword?: string;
}

export type CustomerPlatformRole = 'Administrator' | 'User';

// ─── Super admin: current user (optional backend endpoint) ───────────────────

export interface AuthMeResponse {
  userId: string;
  email: string;
  name?: string;
  organizationId?: string;
  activeAdministrationId?: number | null;
  scopedUserId?: string | null;
  scopedUserEmail?: string;
  organizationRole?: string;
  role?: string;
  isSuperAdmin?: boolean;
  twoFactorEnabled?: boolean;
  expiresIn?: number;
}

// ─── Two-factor authentication (2FA / TOTP) ─────────────────────────────────

export interface VerifyTwoFactorRequest {
  tempToken: string;
  code: string;
}

export interface VerifyTwoFactorResponse {
  message: string;
  userId: string;
  expiresIn?: number;
  isSuperAdmin?: boolean;
}

/** Call after login when response has requiresTwoFactor + tempToken. Sets auth cookie on success. */
export async function verifyTwoFactor(body: VerifyTwoFactorRequest): Promise<VerifyTwoFactorResponse> {
  const res = await fetch(`${base()}/api/Auth/verify-2fa`, {
    method: 'POST',
    headers: jsonHeaders(),
    credentials: 'include',
    body: JSON.stringify(body),
  });
  const data = (await res.json().catch(() => ({}))) as VerifyTwoFactorResponse & { message?: string };
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, 'Verification failed'));
  }
  return data as VerifyTwoFactorResponse;
}

export interface TwoFactorSetupResponse {
  secretBase32: string;
  qrCodeUrl: string;
}

/** Normalize 2FA setup response (backend may return PascalCase or camelCase). */
function normalizeTwoFactorSetup(data: Record<string, unknown>): TwoFactorSetupResponse {
  return {
    secretBase32: (data.secretBase32 ?? data.SecretBase32 ?? '') as string,
    qrCodeUrl: (data.qrCodeUrl ?? data.QrCodeUrl ?? '') as string,
  };
}

/** Get secret and QR URL for setting up authenticator app. Requires auth cookie. */
export async function getTwoFactorSetup(): Promise<TwoFactorSetupResponse> {
  const res = await apiFetch(`${base()}/api/Auth/2fa/setup`, {
    method: 'GET',
    headers: jsonHeaders(),
  });
  const data = await res.json().catch(() => ({})) as Record<string, unknown>;
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, 'Failed to load 2FA setup'));
  }
  const normalized = normalizeTwoFactorSetup(data);
  if (!normalized.secretBase32 || !normalized.qrCodeUrl) {
    throw new Error('Invalid 2FA setup response: missing secret or QR URL');
  }
  return normalized;
}

/** Enable 2FA after user has added the account in authenticator app. Requires auth cookie. */
export async function enableTwoFactor(code: string): Promise<void> {
  const res = await apiFetch(`${base()}/api/Auth/2fa/enable`, {
    method: 'POST',
    headers: jsonHeaders(),
    body: JSON.stringify({ code: code.trim() }),
  });
  if (!res.ok) {
    const data = await res.json().catch(() => ({}));
    throw new Error(authErrorMessageFromBody(data, 'Failed to enable 2FA'));
  }
}

/** Disable 2FA for the current user. Requires auth cookie. */
export async function disableTwoFactor(): Promise<void> {
  const res = await apiFetch(`${base()}/api/Auth/2fa/disable`, {
    method: 'POST',
    headers: jsonHeaders(),
  });
  if (!res.ok) {
    const data = await res.json().catch(() => ({}));
    throw new Error(authErrorMessageFromBody(data, 'Failed to disable 2FA'));
  }
}

export async function fetchAuthMe(): Promise<AuthMeResponse | null> {
  // Session probe: 401 is expected when not logged in — must not trigger global
  // logout + window.location to /login (causes infinite reload on login page).
  const res = await apiFetch(`${base()}/api/Auth/me`, {
    method: 'GET',
    headers: jsonHeaders(),
    skipAuthHandling: true,
  });
  if (!res.ok) return null;
  const data = await res.json().catch(() => null);
  return data as AuthMeResponse;
}

// ─── Super admin: customer management ─────────────────────────────────────────

export interface CustomersListParams {
  search?: string;
  page?: number;
  pageSize?: number;
  /**
   * Filter listing: active tenants only vs soft-deleted only vs all.
   * Backend must support the chosen value; unknown values are ignored server-side.
   */
  status?: 'active' | 'deleted' | 'all';
  /** Some backends use this flag instead of or in addition to `status`. */
  includeDeleted?: boolean;
}

export interface CustomersListResponse {
  items: CustomerDto[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export async function fetchCustomers(params?: CustomersListParams): Promise<CustomersListResponse> {
  const search = params?.search?.trim();
  const page = params?.page ?? 1;
  const pageSize = params?.pageSize ?? 10;
  const q = new URLSearchParams();
  if (search) q.set('search', search);
  q.set('page', String(page));
  q.set('pageSize', String(pageSize));
  if (params?.status) q.set('status', params.status);
  if (params?.includeDeleted === true) q.set('includeDeleted', 'true');
  const url = `${base()}/api/Auth/customers?${q.toString()}`;
  const res = await apiFetch(url, {
    method: 'GET',
    headers: jsonHeaders(),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to list customers (${res.status})`));
  }
  const items = Array.isArray(data?.items) ? data.items : [];
  return {
    items: items as CustomerDto[],
    totalCount: Number(data?.totalCount) ?? 0,
    page: Number(data?.page) ?? page,
    pageSize: Number(data?.pageSize) ?? pageSize,
    totalPages: Number(data?.totalPages) ?? 0,
  };
}

export interface RegisterCustomerBody {
  email: string;
  companyName: string;
  password: string;
  confirmPassword: string;
}

export interface RegisterCustomerResponse {
  message: string;
  userId: string;
  userEmail: string;
  companyName: string;
}

/** Super admin only: register a new customer (company). Sends password to customer email. */
export async function registerCustomer(body: RegisterCustomerBody): Promise<RegisterCustomerResponse> {
  const res = await apiFetch(`${base()}/api/Auth/register`, {
    method: 'POST',
    headers: jsonHeaders(),
    body: JSON.stringify(body),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to register customer (${res.status})`));
  }
  return data as RegisterCustomerResponse;
}

export async function fetchCustomerById(id: string): Promise<CustomerDto> {
  const res = await apiFetch(`${base()}/api/Auth/customers/${id}`, {
    method: 'GET',
    headers: jsonHeaders(),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to get customer (${res.status})`));
  }
  return data as CustomerDto;
}

export async function updateCustomer(
  id: string,
  body: CustomerUpdateBody
): Promise<CustomerDto> {
  const res = await apiFetch(`${base()}/api/Auth/customers/${id}`, {
    method: 'PUT',
    headers: jsonHeaders(),
    body: JSON.stringify(body),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to update customer (${res.status})`));
  }
  return data as CustomerDto;
}

export async function deleteCustomer(id: string): Promise<void> {
  const res = await apiFetch(`${base()}/api/Auth/customers/${id}`, {
    method: 'DELETE',
    headers: jsonHeaders(),
  });
  if (!res.ok) {
    const data = await res.json().catch(() => ({}));
    throw new Error(authErrorMessageFromBody(data, `Failed to delete customer (${res.status})`));
  }
}

/** Super admin: restore a soft-deleted customer / organization tenant. */
export async function restoreCustomer(id: string): Promise<void> {
  const res = await apiFetch(`${base()}/api/Auth/customers/${encodeURIComponent(id)}/restore`, {
    method: 'POST',
    headers: jsonHeaders(),
  });
  if (!res.ok) {
    const data = await res.json().catch(() => ({}));
    throw new Error(authErrorMessageFromBody(data, `Failed to restore customer (${res.status})`));
  }
}

export async function updateCustomerPlatformRole(
  id: string,
  role: CustomerPlatformRole
): Promise<{ message?: string }> {
  const res = await apiFetch(`${base()}/api/Auth/customers/${id}/platform-role`, {
    method: 'PUT',
    headers: jsonHeaders(),
    body: JSON.stringify({ role }),
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(authErrorMessageFromBody(data, `Failed to update customer role (${res.status})`));
  }
  return data as { message?: string };
}
