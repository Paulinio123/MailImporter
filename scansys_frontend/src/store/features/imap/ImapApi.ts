import type { Folder, MailItem } from "@/templates/FolderList/functional/types";
import { saveEmailsToLocalStorage } from "@/utils/localStorageHelper";

import { requireApiBaseUrlOrThrow } from '@/configs/appConfig';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { apiFetch } from '@/libs/utils/apiFetch';
import { readServiceErrorMessage } from '@/services/serviceApi.utils';
import type {
  ImapEmailDto,
  ImapFolderDto,
} from './ImapApi.types';
export type {
  ImapEmailAttachmentDto,
  ImapEmailDto,
  ImapFolderDto,
  ImapRegisterMailboxBody,
  ImapRegisterMailboxResponse,
} from './ImapApi.types';

const normalizeFolder = (f: ImapFolderDto): Folder => ({
  id: f.id,
  displayName: f.displayName ?? f.id,
  name: f.displayName ?? f.id,
  totalItemCount: f.totalItemCount,
  unreadItemCount: f.unreadItemCount,
});

const normalizeEmail = (e: ImapEmailDto): MailItem => {
  const receivedAt = e.receivedAt || e.receivedDateTime || e.date || null;

  return {
    id: e.id,
    subject: e.subject,
    from: e.from,
    message: e.message,
    receivedAt,
    attachments: (e.attachments ?? []).map((a) => ({
      id: a.id,
      name: a.name,
      filename: a.name,
      contentType: a.contentType,
      size: a.size,
    })),
  };
};

export async function fetchImapFoldersApi(userEmail: string): Promise<Folder[]> {
  const baseUrl = requireApiBaseUrlOrThrow();
  const url = `${baseUrl}/api/Imap/folders/${encodeURIComponent(userEmail)}`;
  const res = await apiFetch(url, {
    method: "GET",
    headers: jsonHeaders(),
  });
  if (!res.ok) {
    throw new Error(
      await readServiceErrorMessage(res, `Failed to fetch folders: ${res.status}`)
    );
  }
  const data = await res.json();
  const raw = Array.isArray(data) ? data : data?.value ?? data?.folders ?? [];
  const folders = raw.map((f: ImapFolderDto) => normalizeFolder(f));
  localStorage.setItem("imapFolders", JSON.stringify(folders));
  return folders;
}

export async function fetchImapEmailsApi(
  userEmail: string,
  folderId: string,
  top: number = 20
): Promise<MailItem[]> {
  const baseUrl = requireApiBaseUrlOrThrow();
  const encodedEmail = encodeURIComponent(userEmail);
  const encodedFolderId = encodeURIComponent(folderId);
  const url = `${baseUrl}/api/Imap/emails/${encodedEmail}/${encodedFolderId}?top=${top}`;
  const res = await apiFetch(url, {
    method: "GET",
    headers: jsonHeaders(),
  });
  if (!res.ok) {
    throw new Error(
      await readServiceErrorMessage(res, `Failed to fetch emails: ${res.status}`)
    );
  }
  const data = await res.json();
  const raw = Array.isArray(data) ? data : data?.emails ?? data?.value ?? [];
  const emails = raw
    .filter((e: ImapEmailDto) => e && (e.subject != null || e.from != null))
    .map(normalizeEmail);
  const storageKey = `imapEmails_${userEmail.toLowerCase()}`;
  saveEmailsToLocalStorage(storageKey, emails);
  localStorage.setItem("imapSelectedFolder", folderId);
  return emails;
}

/** Build attachment download URL for IMAP / Exchange attachments. */
export function getImapAttachmentUrl(
  baseUrl: string,
  userEmail: string,
  folderId: string,
  messageId: string,
  attachmentIndex: string | number
): string {
  const encodedEmail = encodeURIComponent(userEmail);
  const encodedFolderId = encodeURIComponent(folderId);
  const encodedMessageId = encodeURIComponent(messageId);
  const encodedIndex = encodeURIComponent(String(attachmentIndex));
  const base = (baseUrl || "").replace(/\/$/, "");

  return `${base}/api/Imap/attachment/${encodedEmail}/${encodedFolderId}/${encodedMessageId}/${encodedIndex}`;
}

