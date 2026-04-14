import { jsonHeaders } from "@/libs/utils/apiHeaders";
import { apiFetch } from "@/libs/utils/apiFetch";
import { getImapMailboxKey, getStoredAuthUserId } from "@/utils/localStorageHelper";
import type { ImapRegisterMailboxBody } from "@/store/features/imap/ImapApi.types";
import { readServiceErrorMessage, serviceApiBaseUrl } from "@/services/serviceApi.utils";

export type ImapRegisterPayload = ImapRegisterMailboxBody;

export async function registerImapMailbox(
  payload: ImapRegisterPayload
): Promise<void> {
  const baseUrl = serviceApiBaseUrl();

  const mailboxEmail = payload.mailboxEmail.trim();
  const body = {
    mailboxEmail,
    imapHost: payload.imapHost.trim(),
    imapPort: payload.imapPort,
    imapUsername: payload.imapUsername.trim(),
    imapPassword: payload.imapPassword,
  };

  const res = await apiFetch(`${baseUrl}/api/Imap/register-mailbox`, {
    method: "POST",
    headers: jsonHeaders(),
    body: JSON.stringify(body),
  });

  if (!res.ok) {
    const message = await readServiceErrorMessage(res, "Failed to register mailbox");
    throw new Error(message);
  }
  const data = await res.json();

  const savedEmail = data.email ?? data.mailboxEmail ?? mailboxEmail;
  const authUserId = getStoredAuthUserId();
  if (authUserId !== null) {
    const mailboxKey = getImapMailboxKey(authUserId);
    localStorage.setItem(mailboxKey, savedEmail);
  }
}

