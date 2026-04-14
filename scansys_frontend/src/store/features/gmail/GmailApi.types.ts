import type { MailItem } from "@/templates/FolderList/functional/types";

export interface GmailEmailResponse {
  id?: string;
  Id?: string;
  subject?: string;
  Subject?: string;
  from?: string;
  From?: string;
  sender?: string;
  message?: string;
  Message?: string;
  body?: string;
  Body?: string;
  receivedAt?: string;
  ReceivedAt?: string;
  receivedDateTime?: string;
  ReceivedDateTime?: string;
  date?: string;
  Date?: string;
  attachments?: GmailAttachmentResponse[];
}

export interface GmailAttachmentResponse {
  filename?: string;
  name?: string;
  Filename?: string;
  Name?: string;
  contentType?: string;
  ContentType?: string;
  size?: number;
  Size?: number;
  base64Content?: string;
  Base64Content?: string;
  downloadUrl?: string;
  DownloadUrl?: string;
  url?: string;
  Url?: string;
}

export interface FetchGmailEmailsParams {
  email: string;
  folderId: string;
  accessToken: string;
  page?: number;
  pageSize?: number;
  pageToken?: string | null;
}

export interface FetchGmailEmailsResult {
  emails: MailItem[];
  nextPageToken?: string | null;
}
