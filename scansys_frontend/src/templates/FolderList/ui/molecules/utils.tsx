"use client";

import type { MailItem } from "../../functional/types";

export { getAttachmentColor, getAttachmentIcon } from "./attachmentAppearance";

/**
 * Get folder initials from name (for avatars)
 */
export const getFolderInitials = (name: string): string => {
  if (!name) return "NA";
  return name
    .split(" ")
    .map((w) => w[0])
    .join("")
    .substring(0, 1)
    .toUpperCase();
};

/**
 * Format date label for email display (date + time).
 * Uses receivedAt, or receivedDateTime/date/Date if present on the payload.
 */
export const formatDateLabel = (email: MailItem): string => {
  const e = email as unknown as Record<string, unknown>;
  const raw =
    email.receivedAt ??
    e.receivedDateTime ??
    e.date ??
    e.Date;
  if (raw && typeof raw === "string") {
    try {
      const date = new Date(raw);
      if (!isNaN(date.getTime())) {
        return date.toLocaleString(undefined, {
          month: "short",
          day: "numeric",
          hour: "numeric",
          minute: "2-digit",
        });
      }
    } catch (e) {
      console.warn("Error parsing date:", raw, e);
    }
  }
  return "—";
};

/**
 * Build a clean text preview from an email message.
 * - Strips HTML tags
 * - Removes inline cid: image references
 * - Normalizes whitespace
 */
export const getEmailPreviewText = (message: string, maxLength: number): string => {
  if (!message) return "";

  let text = message;

  try {
    // Remove style / script blocks completely
    text = text.replace(/<style[\s\S]*?<\/style>/gi, "");
    text = text.replace(/<script[\s\S]*?<\/script>/gi, "");

    // Strip all remaining HTML tags
    text = text.replace(/<[^>]+>/g, " ");

    // Remove inline cid: image references
    text = text.replace(/cid:[^\s'"]+/gi, " ");

    // Decode the most common HTML entities we care about in previews
    text = text
      .replace(/&nbsp;|&#160;/gi, " ")
      .replace(/&amp;/gi, "&")
      .replace(/&lt;/gi, "<")
      .replace(/&gt;/gi, ">")
      .replace(/&quot;/gi, '"')
      .replace(/&#39;/gi, "'");

    // Collapse whitespace
    text = text.replace(/\s+/g, " ").trim();
  } catch {
    // Fallback: just use raw message substring if anything goes wrong
    text = message.substring(0, maxLength);
  }

  if (!text) return "";

  if (text.length <= maxLength) return text;
  return `${text.substring(0, maxLength)}…`;
};

