"use client";

import { FiPaperclip, FiFileText, FiCode } from "react-icons/fi";

/** Shared attachment chip colors (used by `AttachmentBadge` and related UI). */
export const getAttachmentColor = (filename?: string) => {
  if (!filename) {
    return {
      bg: "bg-gray-100",
      text: "text-gray-600",
      button: "bg-gray-600 hover:bg-gray-700",
    };
  }
  const lower = filename.toLowerCase();
  if (lower.endsWith(".pdf")) {
    return {
      bg: "bg-red-100",
      text: "text-red-600",
      button: "bg-red-600 hover:bg-red-700",
    };
  }
  if (lower.endsWith(".xml")) {
    return {
      bg: "bg-amber-100",
      text: "text-amber-600",
      button: "bg-amber-600 hover:bg-amber-700",
    };
  }
  if (lower.endsWith(".doc") || lower.endsWith(".docx")) {
    return {
      bg: "bg-blue-100",
      text: "text-blue-600",
      button: "bg-blue-600 hover:bg-blue-700",
    };
  }
  if (lower.endsWith(".xls") || lower.endsWith(".xlsx")) {
    return {
      bg: "bg-green-100",
      text: "text-green-600",
      button: "bg-green-600 hover:bg-green-700",
    };
  }
  if (
    lower.endsWith(".jpg") ||
    lower.endsWith(".jpeg") ||
    lower.endsWith(".png") ||
    lower.endsWith(".gif") ||
    lower.endsWith(".webp")
  ) {
    return {
      bg: "bg-purple-100",
      text: "text-purple-600",
      button: "bg-purple-600 hover:bg-purple-700",
    };
  }
  return {
    bg: "bg-gray-100",
    text: "text-gray-600",
    button: "bg-gray-600 hover:bg-gray-700",
  };
};

export const getAttachmentIcon = (filename?: string, colorClass?: string) => {
  if (!filename) {
    return <FiPaperclip className={`h-4 w-4 ${colorClass || ""}`} />;
  }
  const lower = filename.toLowerCase();
  if (lower.endsWith(".pdf")) {
    return <FiFileText className={`h-4 w-4 ${colorClass || ""}`} />;
  }
  if (lower.endsWith(".xml")) {
    return <FiCode className={`h-4 w-4 ${colorClass || ""}`} />;
  }
  return <FiPaperclip className={`h-4 w-4 ${colorClass || ""}`} />;
};
