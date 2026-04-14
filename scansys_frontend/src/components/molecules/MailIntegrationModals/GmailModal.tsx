"use client";

import React from "react";
import { BiLogoGmail } from "react-icons/bi";
import { Alert } from "@/components/atoms/Alert";
import { FormActions } from "@/templates/Integrations/ui/atoms/FormActions";
import { MailIntegrationModalShell } from "./MailIntegrationModalShell";

export interface GmailModalProps {
  isLoading: boolean;
  onConnect: () => void;
  onCancel: () => void;
}

export const GmailModal: React.FC<GmailModalProps> = ({
  isLoading,
  onConnect,
  onCancel,
}) => (
  <MailIntegrationModalShell
    onClose={onCancel}
    headerIcon={<BiLogoGmail className="w-6 h-6 text-white" />}
    title="Connect Gmail"
    subtitle="Authorise via Google OAuth — no credentials stored"
    headerClass="bg-gradient-to-r from-red-500 to-red-600"
  >
    <div className="mb-6">
      <Alert
        variant="info"
        title="Before you connect"
        description="You will be redirected to Google to grant read access to your mailbox. Mail Merger never stores your Google password."
        className="!mb-0"
      />
    </div>
    <form
      onSubmit={(e) => {
        e.preventDefault();
        onConnect();
      }}
    >
      <FormActions
        onCancel={onCancel}
        submitLabel="Connect Gmail"
        loadingLabel="Connecting…"
        isLoading={isLoading}
        accentClass="bg-red-500 hover:bg-red-600"
        submitIcon={<BiLogoGmail size={16} aria-hidden />}
      />
    </form>
  </MailIntegrationModalShell>
);
