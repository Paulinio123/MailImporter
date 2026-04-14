"use client";

import React from "react";
import { IoMail } from "react-icons/io5";
import { IMAP_FIELD_CONFIGS } from "@/configs/mailIntegrationFields";
import type { ImapCredentials } from "@/templates/Integrations/functional/types";
import { MailCredentialIntegrationModal } from "./MailCredentialIntegrationModal";

export interface ImapModalProps {
  imapCredentials: ImapCredentials;
  isLoading: boolean;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  onCancel: () => void;
  setImapCredentials: (creds: Partial<ImapCredentials>) => void;
}

export const ImapModal: React.FC<ImapModalProps> = ({
  imapCredentials,
  isLoading,
  onSubmit,
  onCancel,
  setImapCredentials,
}) => (
  <MailCredentialIntegrationModal
    fields={IMAP_FIELD_CONFIGS}
    credentialValues={imapCredentials}
    onFieldChange={(key, value, field) => {
      if (field.key === "mailboxEmail" && field.mirrorToUsername) {
        setImapCredentials({ mailboxEmail: value, imapUsername: value });
      } else {
        setImapCredentials({ [key]: value } as Partial<ImapCredentials>);
      }
    }}
    headerIcon={<IoMail className="w-6 h-6 text-white" />}
    title="Exchange Server"
    subtitle="Enter your on-premise server details"
    headerClass="bg-gradient-to-r from-emerald-500 to-emerald-600"
    isLoading={isLoading}
    onSubmit={onSubmit}
    onCancel={onCancel}
    submitLabel="Connect Mailbox"
    loadingLabel="Connecting…"
    accentClass="bg-emerald-500 hover:bg-emerald-600"
  />
);
