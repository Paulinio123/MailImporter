"use client";

import React from "react";
import { BiLogoGmail } from "react-icons/bi";
import { IoMail } from "react-icons/io5";
import { PiMicrosoftOutlookLogo } from "react-icons/pi";
import type { MailProvider } from "@/libs/utils/providerConnection";

/** Canonical order for Gmail → Outlook → IMAP in grids and lists. */
export const MAIL_PROVIDER_ORDER: readonly MailProvider[] = [
  "gmail",
  "outlook",
  "imap",
];

/** Top border / accent for integration provider cards (hex). */
export const MAIL_PROVIDER_ACCENTS: Record<MailProvider, string> = {
  gmail: "#EA4335",
  outlook: "#0078D4",
  imap: "#10B981",
};

/** Secondary line on provider cards when not showing a connected email. */
export const MAIL_PROVIDER_CARD_FALLBACK: Record<MailProvider, string> = {
  gmail: "Google Gmail",
  outlook: "Microsoft Outlook",
  imap: "On-Premise Exchange",
};

/** Subtitle under each provider in compact “pick a provider” lists (e.g. org settings). */
export const MAIL_PROVIDER_CONNECT_SUBTITLE: Record<MailProvider, string> = {
  gmail: "Google OAuth connection",
  outlook: "Microsoft 365 mailbox",
  imap: "On-premise IMAP mailbox",
};

export type MailProviderIconVariant = "card" | "row";

export function MailProviderIcon({
  provider,
  variant,
}: {
  provider: MailProvider;
  variant: MailProviderIconVariant;
}) {
  if (variant === "card") {
    switch (provider) {
      case "gmail":
        return <BiLogoGmail className="w-6 h-6 text-red-500" />;
      case "outlook":
        return <PiMicrosoftOutlookLogo className="w-6 h-6 text-blue-600" />;
      case "imap":
        return <IoMail className="w-6 h-6 text-emerald-600" />;
    }
  }
  switch (provider) {
    case "gmail":
      return <BiLogoGmail className="text-red-500" size={20} />;
    case "outlook":
      return <PiMicrosoftOutlookLogo className="text-blue-600" size={20} />;
    case "imap":
      return <IoMail className="text-emerald-600" size={20} />;
  }
}
