"use client";

import React from "react";
import { PiMicrosoftOutlookLogo } from "react-icons/pi";
import { OUTLOOK_FIELD_CONFIGS } from "@/configs/mailIntegrationFields";
import type { OutlookCredentials } from "@/store/integrationsSlice";
import { MailCredentialIntegrationModal } from "./MailCredentialIntegrationModal";

export interface OutlookModalProps {
  outlookCredentials: OutlookCredentials;
  isLoading: boolean;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  onCancel: () => void;
  setOutlookCredentials: (creds: Partial<OutlookCredentials>) => void;
}

export const OutlookModal: React.FC<OutlookModalProps> = ({
  outlookCredentials,
  isLoading,
  onSubmit,
  onCancel,
  setOutlookCredentials,
}) => (
  <MailCredentialIntegrationModal
    fields={OUTLOOK_FIELD_CONFIGS}
    credentialValues={outlookCredentials}
    onFieldChange={(key, value) =>
      setOutlookCredentials({ [key]: value } as Partial<OutlookCredentials>)
    }
    headerIcon={<PiMicrosoftOutlookLogo className="w-6 h-6 text-white" />}
    title="Outlook Integration"
    subtitle="Enter your Azure app credentials"
    headerClass="bg-gradient-to-r from-blue-600 to-blue-700"
    isLoading={isLoading}
    onSubmit={onSubmit}
    onCancel={onCancel}
    submitLabel="Save Credentials"
    loadingLabel="Saving…"
    accentClass="bg-blue-600 hover:bg-blue-700"
  />
);
