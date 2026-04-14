import { serviceApiBaseUrl } from '@/services/serviceApi.utils';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { apiFetch } from '@/libs/utils/apiFetch';
import type { Provider, Folder } from '@/templates/FolderList/functional/types';
import type { MailItem } from '@/templates/FolderList/functional/types';

export interface MailboxFolderSettings {
  importFolderId: string | null;
  processedFolderId: string | null;
}

function ensureApiUrl(): string {
  return serviceApiBaseUrl();
}

export async function getMailboxFolderSettings(
  provider: Provider,
  userEmail: string,
): Promise<MailboxFolderSettings | null> {
  const baseUrl = ensureApiUrl();
  const url = `${baseUrl}/api/mailbox/folder-settings?type=${encodeURIComponent(
    provider,
  )}&userEmail=${encodeURIComponent(userEmail)}`;

  const res = await apiFetch(url, {
    method: 'GET',
    headers: jsonHeaders(),
  });

  if (res.status === 404) {
    return null;
  }

  if (!res.ok) {
    const text = await res.text().catch(() => '');
    throw new Error(
      text || `Failed to load mailbox folder settings (${res.status} ${res.statusText})`,
    );
  }

  const data = (await res.json()) as {
    importFolderId?: string | null;
    processedFolderId?: string | null;
    archiveFolderId?: string | null;
  } | null;

  return {
    importFolderId: data?.importFolderId ?? null,
    processedFolderId: data?.processedFolderId ?? data?.archiveFolderId ?? null,
  };
}

export async function updateMailboxFolderSettings(options: {
  provider: Provider;
  userEmail: string;
  importFolderId: string;
  processedFolderId: string;
}): Promise<void> {
  const baseUrl = ensureApiUrl();
  const { provider, userEmail, importFolderId, processedFolderId } = options;

  const url = `${baseUrl}/api/mailbox/folder-settings?type=${encodeURIComponent(
    provider,
  )}&userEmail=${encodeURIComponent(userEmail)}`;

  const body = {
    importFolderId,
    archiveFolderId: processedFolderId,
  };

  const res = await apiFetch(url, {
    method: 'PUT',
    headers: jsonHeaders(),
    body: JSON.stringify(body),
  });

  if (!res.ok) {
    const text = await res.text().catch(() => '');
    throw new Error(
      text || `Failed to save mailbox folder settings (${res.status} ${res.statusText})`,
    );
  }
}

export async function fetchMailboxFolders(
  provider: Provider,
  userEmail: string,
): Promise<Folder[]> {
  const baseUrl = ensureApiUrl();

  let path: string;
  switch (provider) {
    case 'gmail':
      path = `/api/gmailauth/labels/${encodeURIComponent(userEmail)}`;
      break;
    case 'outlook':
      path = `/api/Outlook/folders/${encodeURIComponent(userEmail)}`;
      break;
    case 'imap':
      path = `/api/Imap/folders/${encodeURIComponent(userEmail)}`;
      break;
    default:
      throw new Error(`Unsupported provider: ${provider}`);
  }

  const url = `${baseUrl}${path}`;

  const res = await apiFetch(url, {
    method: 'GET',
    headers: jsonHeaders(),
  });

  if (!res.ok) {
    const text = await res.text().catch(() => '');
    throw new Error(text || `Failed to load folders (${res.status} ${res.statusText})`);
  }

  const data = await res.json();
  const raw = Array.isArray(data)
    ? data
    : Array.isArray(data?.folders)
    ? data.folders
    : Array.isArray(data?.labels)
    ? data.labels
    : Array.isArray(data?.value)
    ? data.value
    : [];

  return raw as Folder[];
}

export async function fetchUnprocessedMailboxEmails(options: {
  provider: Provider;
  userEmail: string;
  folderId: string;
  top?: number;
}): Promise<MailItem[]> {
  const baseUrl = ensureApiUrl();
  const { provider, userEmail, folderId, top = 20 } = options;

  if (!folderId) {
    throw new Error('Import folder is not configured.');
  }

  let path: string;
  const query = new URLSearchParams({
    unprocessedOnly: 'true',
    top: String(top),
  }).toString();

  switch (provider) {
    case 'gmail':
      path = `/api/gmailauth/emails/${encodeURIComponent(userEmail)}/${encodeURIComponent(
        folderId,
      )}`;
      break;
    case 'outlook':
      path = `/api/outlook/emails/${encodeURIComponent(userEmail)}/${encodeURIComponent(
        folderId,
      )}`;
      break;
    case 'imap':
      path = `/api/Imap/emails/${encodeURIComponent(userEmail)}/${encodeURIComponent(
        folderId,
      )}`;
      break;
    default:
      throw new Error(`Unsupported provider: ${provider}`);
  }

  const url = `${baseUrl}${path}?${query}`;

  const res = await apiFetch(url, {
    method: 'GET',
    headers: jsonHeaders(),
  });

  if (!res.ok) {
    const text = await res.text().catch(() => '');
    throw new Error(text || `Failed to load emails (${res.status} ${res.statusText})`);
  }

  const data = await res.json();
  const raw = Array.isArray(data)
    ? data
    : Array.isArray(data?.emails)
    ? data.emails
    : Array.isArray(data?.messages)
    ? data.messages
    : Array.isArray(data?.value)
    ? data.value
    : [];

  return raw as MailItem[];
}
