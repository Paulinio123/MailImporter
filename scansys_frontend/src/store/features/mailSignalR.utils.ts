import type { MailItem } from "@/templates/FolderList/functional/types";

/**
 * Minimal hub payload shape (camelCase + PascalCase) for Gmail / Outlook SignalR events.
 */
export interface SignalRIncomingEmailRaw {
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
}

export function mailItemFromSignalRGmailPayload(raw: SignalRIncomingEmailRaw): MailItem {
  return {
    id: raw.id || raw.Id || crypto.randomUUID(),
    subject: raw.subject || raw.Subject || "No subject",
    from: raw.from || raw.From || raw.sender || "Unknown sender",
    message: raw.message || raw.Message || raw.body || raw.Body || "",
    receivedAt:
      raw.receivedAt ||
      raw.ReceivedAt ||
      raw.receivedDateTime ||
      raw.ReceivedDateTime ||
      raw.date ||
      raw.Date ||
      null,
    attachments: [],
  };
}

export function mailItemFromSignalROutlookPayload(raw: SignalRIncomingEmailRaw): MailItem {
  return {
    id: raw.id || raw.Id || crypto.randomUUID(),
    subject: raw.subject || raw.Subject || "",
    from: raw.from || raw.From || "",
    message: raw.body || raw.Body || raw.message || raw.Message || "",
    receivedAt: raw.receivedDateTime || raw.ReceivedDateTime || null,
    attachments: [],
  };
}
