import type { Folder, MailItem, MailAttachment } from "@/templates/FolderList/functional/types";
import { saveEmailsToLocalStorage } from "@/utils/localStorageHelper";

import { requireApiBaseUrlOrThrow } from '@/configs/appConfig';
import { jsonHeadersWithAuth } from '@/libs/utils/apiHeaders';
import {
  ensureJsonContentType,
  getArrayFromPayload,
} from '@/store/features/mailApi.utils';
import { extractAndNormalizeMailProviderEmails } from '@/store/features/mailProviderApi.utils';
import type {
  FetchGmailEmailsParams,
  FetchGmailEmailsResult,
  GmailAttachmentResponse,
  GmailEmailResponse,
} from './GmailApi.types';
export type {
  FetchGmailEmailsParams,
  FetchGmailEmailsResult,
  GmailAttachmentResponse,
  GmailEmailResponse,
} from './GmailApi.types';

const normalizeGmailAttachment = (
  attachment: GmailAttachmentResponse
): MailAttachment => ({
  filename:
    attachment.filename ||
    attachment.name ||
    attachment.Filename ||
    attachment.Name,
  contentType: attachment.contentType || attachment.ContentType,
  size: attachment.size || attachment.Size,
  base64Content: attachment.base64Content || attachment.Base64Content,
  downloadUrl:
    attachment.downloadUrl ||
    attachment.DownloadUrl ||
    attachment.url ||
    attachment.Url,
});

const normalizeGmailEmail = (email: GmailEmailResponse): MailItem => {
  const receivedAt =
    email.receivedAt ||
    email.ReceivedAt ||
    email.receivedDateTime ||
    email.ReceivedDateTime ||
    email.date ||
    email.Date ||
    null;

  return {
    id: email.id || email.Id || crypto.randomUUID(),
    subject: email.subject || email.Subject || "No subject",
    from: email.from || email.From || email.sender || "Unknown sender",
    message: email.message || email.Message || email.body || email.Body || "",
    receivedAt,
    attachments: Array.isArray(email.attachments)
      ? email.attachments.map(normalizeGmailAttachment)
      : [],
  };
};

export async function fetchGmailFoldersApi(
  email: string,
  accessToken: string
): Promise<Folder[]> {
  const baseUrl = requireApiBaseUrlOrThrow();

  const res = await fetch(
    `${baseUrl}/api/GmailAuth/labels/${encodeURIComponent(email)}`,
    {
      method: "GET",
      headers: jsonHeadersWithAuth(accessToken),
    }
  );

  await ensureJsonContentType(res, {
    url: `${baseUrl}/api/GmailAuth/labels/${encodeURIComponent(email)}`,
    notFoundMessage: `API endpoint not found (404): ${baseUrl}/api/GmailAuth/labels/${encodeURIComponent(
      email
    )}. Please check if the endpoint exists on the server.`,
  });

  if (!res.ok) {
    if (res.status === 404) {
      throw new Error(
        `API endpoint not found (404): ${baseUrl}/api/GmailAuth/labels/${encodeURIComponent(
          email
        )}. Please check if the endpoint exists on the server.`
      );
    }

    try {
      const err = await res.json();
      throw new Error(
        err.message ||
          `Failed to fetch Gmail folders: ${res.status} ${res.statusText}`
      );
    } catch {
      throw new Error(
        `Failed to fetch Gmail folders: ${res.status} ${res.statusText}`
      );
    }
  }

  const data = await res.json();
  const normalized = getArrayFromPayload<Folder>(data, ["labels"]);

  // Cache folders (non-sensitive)
  localStorage.setItem("gmailFolders", JSON.stringify(normalized));

  return normalized;
}

export async function fetchGmailEmailsApi(
  params: FetchGmailEmailsParams
): Promise<FetchGmailEmailsResult> {
  const {
    email,
    folderId,
    accessToken,
    page = 1,
    pageSize = 20,
    pageToken,
  } = params;

  if (!folderId) {
    throw new Error("No folder selected");
  }

  if (!accessToken) {
    throw new Error("No access token");
  }

  const baseUrl = requireApiBaseUrlOrThrow();

  let queryParams = `page=${page}&pageSize=${pageSize}`;
  if (pageToken && page > 1) {
    queryParams += `&pageToken=${encodeURIComponent(pageToken)}`;
  }

  const url = `${baseUrl}/api/GmailAuth/emails/${encodeURIComponent(
    email
  )}/${encodeURIComponent(folderId)}?${queryParams}`;

  const res = await fetch(url, {
    method: "GET",
    headers: jsonHeadersWithAuth(accessToken),
  });

  const contentType = res.headers.get("content-type");
  const isJson = Boolean(contentType && contentType.includes("application/json"));

  if (!res.ok) {
    let errorMessage = `Failed to fetch Gmail emails: ${res.status} ${res.statusText}`;

    try {
      if (isJson) {
        const err = await res.json();
        errorMessage = err.message || errorMessage;
      } else {
        const text = await res.text();
        if (
          text.includes("invalid authentication credentials") ||
          text.includes("Unauthorized") ||
          text.includes("OAuth 2 access token") ||
          res.status === 401 ||
          res.status === 403
        ) {
          errorMessage =
            "Gmail access token is expired or invalid. Please reconnect your Gmail account.";
        } else {
          errorMessage = text.substring(0, 200) || errorMessage;
        }
      }
    } catch {
      if (res.status === 401 || res.status === 403) {
        errorMessage =
          "Gmail access token is expired or invalid. Please reconnect your Gmail account.";
      }
    }

    throw new Error(errorMessage);
  }

  if (!isJson) {
    await ensureJsonContentType(res, { url });
  }

  const data = await res.json();
  const validEmails = extractAndNormalizeMailProviderEmails<GmailEmailResponse>(
    data,
    ["emails", "messages"],
    normalizeGmailEmail
  );

  // Cache emails keyed by Gmail mailbox
  const emailsKey = `gmailEmails_${email.toLowerCase()}`;
  saveEmailsToLocalStorage(emailsKey, validEmails);
  localStorage.setItem("gmailSelectedFolder", folderId);
  if (data.nextPageToken) {
    localStorage.setItem("gmailNextPageToken", data.nextPageToken);
  }

  return { emails: validEmails, nextPageToken: data.nextPageToken || null };
}

