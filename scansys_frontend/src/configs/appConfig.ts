/**
 * Centralized app configuration.
 * Single source for env-based and app-wide constants.
 */

/** API base URL for backend. Use this instead of process.env.NEXT_PUBLIC_BASE_URL everywhere. */
export function getApiBaseUrl(): string {
  return process.env.NEXT_PUBLIC_BASE_URL ?? '';
}

/** Trimmed base URL or empty string (no throw). Prefer over repeating `getApiBaseUrl()?.trim() ?? ''`. */
export function getOptionalApiBaseUrl(): string {
  return getApiBaseUrl()?.trim() ?? '';
}

/** Whether the API is configured (non-empty base URL after trim). */
export function isApiConfigured(): boolean {
  return getOptionalApiBaseUrl().length > 0;
}

/** Single user-facing message when `NEXT_PUBLIC_BASE_URL` is missing (toasts, `showError`, `throw`). */
export const API_URL_NOT_CONFIGURED_MESSAGE =
  'API URL is not configured. Please check your environment variables.';

/** Use in API/service layers instead of repeating `getApiBaseUrl` + throw. */
export function requireApiBaseUrlOrThrow(): string {
  const url = getOptionalApiBaseUrl();
  if (!url) throw new Error(API_URL_NOT_CONFIGURED_MESSAGE);
  return url;
}

/** Default toast duration in ms (success/info). */
export const DEFAULT_TOAST_DURATION_MS = 2000;

/** Longer duration for error toasts. */
export const TOAST_DURATION_ERROR_MS = 3000;
