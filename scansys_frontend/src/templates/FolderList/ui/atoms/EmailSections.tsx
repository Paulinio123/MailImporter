"use client";

import type { MailItem, MailAttachment } from "../../functional/types";
import type { MailState } from "@/store/mailSlice";
import { RealTimeEmailList } from "../molecules/RealTimeEmailList";
import { AllEmailsList } from "../molecules/AllEmailsList";
import { EmailList } from "../molecules/EmailList";
import { EmptyState } from "../molecules/EmptyState";
import LoadingSpinner from "@/components/atoms/LoadingSpinner";
import { ConnectionStatusPill } from "@/components/molecules/ConnectionStatusPill";

interface EmailSectionsProps {
  mailState: MailState;
  providerLabel: string;
  onEmailClick: (email: MailItem | null) => void;
  onDownloadAttachment: (attachment: MailAttachment, email?: MailItem) => void;
}

export const EmailSections: React.FC<EmailSectionsProps> = ({
  mailState,
  providerLabel,
  onEmailClick,
  onDownloadAttachment,
}) => {
  const hasFetchedEmails =
    (mailState.provider === "gmail" && mailState.emails.length > 0) ||
    (mailState.provider === "outlook" &&
      mailState.emails.length > 0 &&
      !mailState.isRealTimeMode) ||
    (mailState.provider === "imap" && mailState.emails.length > 0);

  const showEmptyState =
    !mailState.isFetchingEmails &&
    ((mailState.provider === "outlook" &&
      mailState.realTimeEmails.length === 0 &&
      mailState.allEmails.length === 0 &&
      mailState.emails.length === 0) ||
      (mailState.provider === "gmail" && mailState.emails.length === 0) ||
      (mailState.provider === "imap" && mailState.emails.length === 0));

  return (
    <>
      {/* Outlook: Real-Time Emails Section */}
      {mailState.provider === "outlook" &&
        mailState.realTimeEmails.length > 0 && (
          <RealTimeEmailList
            emails={mailState.realTimeEmails}
            isConnected={mailState.isConnected}
            onEmailClick={onEmailClick}
            onDownloadAttachment={onDownloadAttachment}
          />
        )}

      {/* Outlook: All Emails Section */}
      {mailState.provider === "outlook" && mailState.allEmails.length > 0 && (
        <AllEmailsList
          emails={mailState.allEmails}
          hasRealTimeEmails={mailState.realTimeEmails.length > 0}
          onEmailClick={onEmailClick}
          onDownloadAttachment={onDownloadAttachment}
        />
      )}

      {/* Gmail / Outlook / IMAP fetched emails */}
      {hasFetchedEmails ? (
        <>
          <div className="mt-2">
            <div className="flex items-center justify-between mb-4">
              {mailState.isRealTimeMode ? (
                <ConnectionStatusPill connected={mailState.isConnected} />
              ) : null}
            </div>
          </div>
          <EmailList
            emails={mailState.emails}
            providerLabel={providerLabel}
            isFetching={mailState.isFetchingEmails}
            onEmailClick={onEmailClick}
            onDownloadAttachment={onDownloadAttachment}
          />
        </>
      ) : mailState.isFetchingEmails ? (
        <LoadingSpinner
          text={`Retrieving messages from ${providerLabel}. Hang tight!`}
        />
      ) : showEmptyState ? (
        <EmptyState provider={mailState.provider} />
      ) : null}
    </>
  );
};

