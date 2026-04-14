import { toast } from "react-hot-toast";
import { API_URL_NOT_CONFIGURED_MESSAGE, getOptionalApiBaseUrl } from "@/configs/appConfig";
import { apiFetch } from "@/libs/utils/apiFetch";
import { authErrorMessageFromBody } from "@/libs/utils/authFormApi";
import {
  getGmailConnectedEmailKey,
  GMAIL_CONNECTED_EMAIL_PENDING_KEY,
} from "@/utils/localStorageHelper";

type UserIdLike = string | number | null | undefined;

export function getConnectedGmailEmail(userId: UserIdLike): string | null {
  if (userId === undefined || userId === null || userId === "") return null;
  if (typeof window === "undefined") return null;
  const emailKey = getGmailConnectedEmailKey(userId);
  let connectedEmail = localStorage.getItem(emailKey);
  if (!connectedEmail?.trim()) {
    // OAuth callback may have saved to pending before user was loaded; move to user-scoped key
    const pending = localStorage.getItem(GMAIL_CONNECTED_EMAIL_PENDING_KEY);
    if (pending?.trim()) {
      localStorage.setItem(emailKey, pending.trim());
      localStorage.removeItem(GMAIL_CONNECTED_EMAIL_PENDING_KEY);
      connectedEmail = pending.trim();
    }
  }
  return connectedEmail?.trim() ? connectedEmail : null;
}

export async function startGmailOAuth(): Promise<void> {
  const baseUrl = getOptionalApiBaseUrl();
  if (!baseUrl) {
    toast.error(API_URL_NOT_CONFIGURED_MESSAGE);
    return;
  }

  toast.success("Redirecting to Google authentication...", { duration: 2000 });

  try {
    const res = await apiFetch(`${baseUrl}/api/GmailAuth/connect-url`, {
      method: "GET",
    });
    const data = await res.json();
    if (res.ok && typeof data?.url === "string") {
      window.location.href = data.url;
      return;
    }
    toast.error(authErrorMessageFromBody(data, "Failed to get Google sign-in URL."));
  } catch {
    toast.error("Failed to start Google sign-in. Please try again.");
  }
}

