import { jsonHeaders } from "@/libs/utils/apiHeaders";
import { apiFetch } from "@/libs/utils/apiFetch";
import { getOutlookCredentialsKey, getStoredAuthUserId } from "@/utils/localStorageHelper";
import type { OutlookCredentials } from "@/store/integrationsSlice";
import { readServiceErrorMessage, serviceApiBaseUrl } from "@/services/serviceApi.utils";

export type OutlookCredentialsPayload = OutlookCredentials;

export async function saveOutlookCredentials(
  payload: OutlookCredentialsPayload
): Promise<void> {
  const baseUrl = serviceApiBaseUrl();

  const creds = {
    clientId: payload.clientId.trim(),
    clientSecret: payload.clientSecret.trim(),
    tenantId: payload.tenantId.trim(),
    userEmail: payload.userEmail.trim(),
  };

  const response = await apiFetch(`${baseUrl}/api/Outlook/set-credentials`, {
    method: "POST",
    headers: jsonHeaders(),
    body: JSON.stringify(creds),
  });

  if (!response.ok) {
    const message = await readServiceErrorMessage(response, "Failed to save credentials");
    throw new Error(message);
  }

  const authUserId = getStoredAuthUserId();
  if (authUserId !== null) {
    const credsKey = getOutlookCredentialsKey(authUserId);
    // Store ONLY non-sensitive info on the client. Full credentials live in backend/DB.
    localStorage.setItem(
      credsKey,
      JSON.stringify({ userEmail: creds.userEmail })
    );
  }
}

