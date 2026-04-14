import type { Folder, MailItem, MailAttachment } from "@/templates/FolderList/functional/types";
import { saveEmailsToLocalStorage } from "@/utils/localStorageHelper";

import { requireApiBaseUrlOrThrow } from '@/configs/appConfig';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { apiFetch } from '@/libs/utils/apiFetch';
import {
  ensureJsonContentType,
  getArrayFromPayload,
} from '@/store/features/mailApi.utils';
import { extractAndNormalizeMailProviderEmails } from '@/store/features/mailProviderApi.utils';
import type { OutlookAttachmentResponse, OutlookEmailResponse } from './OutlookApi.types';
export type { OutlookAttachmentResponse, OutlookEmailResponse } from './OutlookApi.types';

const ensureJsonResponse = async (res: Response, url: string): Promise<void> => {
  await ensureJsonContentType(res, {
    url,
    notFoundMessage: `API endpoint not found (404): ${url}. Please confirm the backend route exists.`,
  });
};

/** Shared GET + JSON guard + error handling for Outlook REST endpoints. */
const outlookJsonGet = async (url: string, notOkFallback: string): Promise<Response> => {
  const res = await apiFetch(url, {
    method: "GET",
    headers: jsonHeaders(),
  });

  await ensureJsonResponse(res, url);

  if (!res.ok) {
    if (res.status === 404) {
      throw new Error(
        `API endpoint not found (404): ${url}. Please check if the endpoint exists on the server.`
      );
    }
    let message = notOkFallback;
    try {
      const err = await res.json();
      if (err && typeof err === "object" && typeof (err as { message?: string }).message === "string") {
        message = (err as { message: string }).message || message;
      }
    } catch {
      // keep default message
    }
    throw new Error(message);
  }

  return res;
};

const fetchOutlookEmailList = async (
  url: string,
  fallbackError: string
): Promise<MailItem[]> => {
  const res = await outlookJsonGet(url, fallbackError);
  const data = await res.json();
  return extractAndNormalizeMailProviderEmails<OutlookEmailResponse>(
    data,
    ["emails", "messages"],
    normalizeOutlookEmail
  );
};

const normalizeOutlookAttachment = (
  attachment: OutlookAttachmentResponse
): MailAttachment => ({
  filename: attachment.name || attachment.Name,
  contentType: attachment.contentType || attachment.ContentType,
  size: attachment.size || attachment.Size,
  url:
    attachment.DownloadUrl ||
    attachment.downloadUrl ||
    attachment.fileUrl ||
    attachment.FileUrl ||
    attachment.url ||
    attachment.Url,
  downloadUrl:
    attachment.DownloadUrl ||
    attachment.downloadUrl ||
    attachment.fileUrl ||
    attachment.FileUrl ||
    attachment.url ||
    attachment.Url,
  id: attachment.id ?? attachment.Id,
  base64Content: attachment.contentBytes || attachment.ContentBytes,
});

const normalizeOutlookEmail = (email: OutlookEmailResponse): MailItem => ({
  id: email.id || email.Id || crypto.randomUUID(),
  subject: email.subject || email.Subject || "",
  from: email.from || email.From || "",
  message:
    email.body || email.Body || email.message || email.Message || "",
  receivedAt:
    email.receivedAt ||
    email.ReceivedAt ||
    email.receivedDateTime ||
    email.ReceivedDateTime ||
    null,
  attachments: Array.isArray(email.attachments)
    ? email.attachments.map(normalizeOutlookAttachment)
    : Array.isArray(email.Attachments)
    ? email.Attachments.map(normalizeOutlookAttachment)
    : [],
});

export async function fetchOutlookFoldersApi(
  userEmail: string
): Promise<Folder[]> {
  const baseUrl = requireApiBaseUrlOrThrow();
  const url = `${baseUrl}/api/Outlook/folders/${encodeURIComponent(userEmail)}`;
  const res = await outlookJsonGet(url, "Failed to fetch Outlook folders");
  const data = await res.json();
  const normalized = getArrayFromPayload<Folder>(data, ["folders"]);

  localStorage.setItem("outlookFolders", JSON.stringify(normalized));
  return normalized;
}

export async function fetchOutlookEmailsApi(
  userEmail: string,
  folderId: string,
  top: number
): Promise<MailItem[]> {
  const baseUrl = requireApiBaseUrlOrThrow();

  if (!folderId || folderId.length < 10) {
    throw new Error(
      `Invalid folder ID: "${folderId}". Outlook folder IDs should be long encoded strings. Please select a folder from the dropdown.`
    );
  }

  const query = new URLSearchParams({
    top: String(top),
  }).toString();
  const url = `${baseUrl}/api/Outlook/emails/${encodeURIComponent(
    userEmail
  )}/${encodeURIComponent(folderId)}?${query}`;
  const validEmails = await fetchOutlookEmailList(
    url,
    "Failed to fetch Outlook emails"
  );

  const emailsKey = `outlookEmails_${userEmail.toLowerCase()}`;
  saveEmailsToLocalStorage(emailsKey, validEmails);
  localStorage.setItem("outlookSelectedFolder", folderId);

  return validEmails;
}

export async function fetchAllOutlookEmailsApi(
  userEmail: string
): Promise<MailItem[]> {
  const baseUrl = requireApiBaseUrlOrThrow();

  const url = `${baseUrl}/api/Outlook/all-emails/${encodeURIComponent(
    userEmail
  )}`;
  const validEmails = await fetchOutlookEmailList(
    url,
    "Failed to fetch Outlook emails"
  );

  saveEmailsToLocalStorage("outlookAllEmails", validEmails);

  return validEmails;
}

