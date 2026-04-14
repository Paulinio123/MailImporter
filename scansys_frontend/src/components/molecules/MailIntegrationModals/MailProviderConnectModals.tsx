"use client";

import React from "react";
import type { UseIntegrationsPageReturn } from "@/templates/Integrations/functional/types";
import { GmailModal } from "./GmailModal";
import { ImapModal } from "./ImapModal";
import { OutlookModal } from "./OutlookModal";

export type MailProviderConnectModalsProps = Pick<
  UseIntegrationsPageReturn,
  | "showGmailForm"
  | "showOutlookForm"
  | "showImapForm"
  | "isLoading"
  | "outlookCredentials"
  | "imapCredentials"
  | "handleGmailConnect"
  | "handleGmailCancel"
  | "handleOutlookSubmit"
  | "handleOutlookCancel"
  | "handleImapSubmit"
  | "handleImapCancel"
  | "setOutlookCredentials"
  | "setImapCredentials"
>;

export const MailProviderConnectModals: React.FC<MailProviderConnectModalsProps> = ({
  showGmailForm,
  showOutlookForm,
  showImapForm,
  isLoading,
  outlookCredentials,
  imapCredentials,
  handleGmailConnect,
  handleGmailCancel,
  handleOutlookSubmit,
  handleOutlookCancel,
  handleImapSubmit,
  handleImapCancel,
  setOutlookCredentials,
  setImapCredentials,
}) => (
  <>
    {showGmailForm ? (
      <GmailModal
        isLoading={isLoading}
        onConnect={handleGmailConnect}
        onCancel={handleGmailCancel}
      />
    ) : null}
    {showOutlookForm ? (
      <OutlookModal
        outlookCredentials={outlookCredentials}
        isLoading={isLoading}
        onSubmit={handleOutlookSubmit}
        onCancel={handleOutlookCancel}
        setOutlookCredentials={setOutlookCredentials}
      />
    ) : null}
    {showImapForm ? (
      <ImapModal
        imapCredentials={imapCredentials}
        isLoading={isLoading}
        onSubmit={handleImapSubmit}
        onCancel={handleImapCancel}
        setImapCredentials={setImapCredentials}
      />
    ) : null}
  </>
);
