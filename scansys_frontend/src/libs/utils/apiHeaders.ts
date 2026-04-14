/**
 * Shared request headers for API calls. Use these instead of repeating header objects.
 */

export const JSON_HEADERS: Record<string, string> = {
  'Content-Type': 'application/json',
};

/**
 * Headers for JSON request body. Use for POST/PUT/PATCH with JSON.stringify(body).
 */
export function jsonHeaders(): Record<string, string> {
  return { ...JSON_HEADERS };
}

/**
 * JSON headers with Bearer token for authenticated requests.
 */
export function jsonHeadersWithAuth(accessToken: string): Record<string, string> {
  return {
    ...JSON_HEADERS,
    Authorization: `Bearer ${accessToken}`,
  };
}
