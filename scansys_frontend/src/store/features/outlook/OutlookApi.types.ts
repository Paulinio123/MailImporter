export interface OutlookEmailResponse {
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
  attachments?: OutlookAttachmentResponse[];
  Attachments?: OutlookAttachmentResponse[];
}

export interface OutlookAttachmentResponse {
  id?: string;
  Id?: string;
  name?: string;
  Name?: string;
  contentType?: string;
  ContentType?: string;
  size?: number;
  Size?: number;
  url?: string;
  Url?: string;
  downloadUrl?: string;
  DownloadUrl?: string;
  fileUrl?: string;
  FileUrl?: string;
  contentBytes?: string;
  ContentBytes?: string;
  isInline?: boolean;
}
