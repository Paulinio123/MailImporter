import { API_URL_NOT_CONFIGURED_MESSAGE, getOptionalApiBaseUrl } from '@/configs/appConfig';
import { showError } from '@/libs/utils/notifications';

/**
 * Returns a trimmed base URL for auth form `fetch` calls, or shows a standard toast and returns null.
 */
export function getAuthApiBaseUrlOrShowError(): string | null {
  const url = getOptionalApiBaseUrl();
  if (!url) {
    showError(API_URL_NOT_CONFIGURED_MESSAGE);
    return null;
  }
  return url;
}

type AuthErrorBody = {
  message?: unknown;
  error?: unknown;
  title?: unknown;
  error_description?: unknown;
  errors?: unknown;
};

function messageFromValidationErrors(errors: unknown): string | null {
  if (!errors || typeof errors !== 'object' || Array.isArray(errors)) return null;
  const parts: string[] = [];
  for (const v of Object.values(errors as Record<string, unknown>)) {
    if (Array.isArray(v)) {
      for (const item of v) {
        if (typeof item === 'string' && item.trim()) parts.push(item.trim());
      }
    } else if (typeof v === 'string' && v.trim()) {
      parts.push(v.trim());
    }
  }
  const joined = parts.join(' ').trim();
  return joined || null;
}

/** When `response.json()` was already parsed (auth, integrations, OAuth-style bodies). */
export function authErrorMessageFromBody(body: unknown, fallback: string): string {
  if (!body || typeof body !== 'object') return fallback;
  const d = body as AuthErrorBody;
  if (typeof d.message === 'string' && d.message.trim()) return d.message;
  if (typeof d.error === 'string' && d.error.trim()) return d.error;
  if (typeof d.title === 'string' && d.title.trim()) return d.title;
  if (typeof d.error_description === 'string' && d.error_description.trim()) {
    return d.error_description;
  }
  const fromErrors = messageFromValidationErrors(d.errors);
  if (fromErrors) return fromErrors;
  return fallback;
}

/**
 * Best-effort server error text from a non-OK JSON body (common ASP.NET / custom shapes).
 */
export async function readAuthErrorMessageFromResponse(
  response: Response,
  fallback: string
): Promise<string> {
  const data = (await response.json().catch(() => ({}))) as AuthErrorBody;
  return authErrorMessageFromBody(data, fallback);
}
