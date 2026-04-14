/**
 * Drop-in fetch wrapper that:
 *  1. Always sends cookies (credentials: 'include') so the HttpOnly session cookie is forwarded.
 *  2. Automatically logs the user out and redirects to /login on clear auth/session failures.
 *     - 401: always treated as unauthenticated/expired session.
 *     - 403: only treated as auth failure when response payload indicates token/session issues.
 *       (Many APIs return 403 for permission/scope rules, which should NOT force logout.)
 *
 * Usage: replace bare fetch(...) calls with apiFetch(...) for all authenticated API calls.
 * The signature is identical to window.fetch.
 */

import { ROUTES } from '@/configs/urlConstants';

type ApiFetchInit = RequestInit & {
  /**
   * Opt-out of global auth handling for this request.
   * Useful for endpoints that intentionally return 401/403 for UX flows.
   */
  skipAuthHandling?: boolean;
  /**
   * Force logout behavior for 403 on this specific request.
   * Keep false by default because 403 often means authorization (not authentication).
   */
  logoutOn403?: boolean;
};

let isHandlingAuthFailure = false; // guard: only fire once per auth failure burst

const AUTH_ERROR_HINTS = [
  'notauthenticated',
  'unauthorized',
  'invalidtoken',
  'tokenexpired',
  'sessionexpired',
  'authrequired',
];

const hasAuthErrorHint = (value: unknown): boolean => {
  if (typeof value !== 'string') return false;
  const normalized = value.toLowerCase().replace(/[^a-z]/g, '');
  return AUTH_ERROR_HINTS.some((hint) => normalized.includes(hint));
};

const shouldLogoutFor403 = async (response: Response): Promise<boolean> => {
  const contentType = response.headers.get('content-type')?.toLowerCase() || '';
  if (!contentType.includes('application/json')) return false;

  try {
    const payload = (await response.clone().json()) as
      | { code?: unknown; errorCode?: unknown; message?: unknown; error?: unknown }
      | null;

    if (!payload || typeof payload !== 'object') return false;

    return (
      hasAuthErrorHint(payload.code) ||
      hasAuthErrorHint(payload.errorCode) ||
      hasAuthErrorHint(payload.error) ||
      hasAuthErrorHint(payload.message)
    );
  } catch {
    return false;
  }
};

export async function apiFetch(
  input: RequestInfo | URL,
  init?: ApiFetchInit,
): Promise<Response> {
  const { skipAuthHandling, logoutOn403, ...requestInit } = init ?? {};

  const mergedInit: RequestInit = {
    credentials: 'include', // always forward the HttpOnly session cookie
    ...requestInit,
  };

  const response = await fetch(input, mergedInit);

  if (skipAuthHandling) return response;

  const is401 = response.status === 401;
  const is403AuthFailure =
    response.status === 403 &&
    (logoutOn403 === true || (await shouldLogoutFor403(response)));

  if ((is401 || is403AuthFailure) && !isHandlingAuthFailure) {
    isHandlingAuthFailure = true;

    // Lazy imports avoid circular dependency during store bootstrap.
    // This is only needed when session has expired.
    const [{ default: store }, { logout }] = await Promise.all([
      import('@/store/index'),
      import('@/store/authSlice'),
    ]);

    // Clear Redux + localStorage session
    store.dispatch(logout());

    // Redirect to login (works outside React components)
    if (typeof window !== 'undefined') {
      window.location.href = ROUTES.LOGIN;
    }

    // Reset guard after a tick so subsequent legitimate calls in a new session work
    setTimeout(() => {
      isHandlingAuthFailure = false;
    }, 3000);
  }

  return response;
}
