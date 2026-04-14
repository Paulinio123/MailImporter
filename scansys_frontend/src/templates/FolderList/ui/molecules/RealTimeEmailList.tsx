"use client";
import type { MailItem, MailAttachment } from '../../functional/types';
import { ConnectionStatusPill } from "@/components/molecules/ConnectionStatusPill";
import { EmailCard } from "./EmailCard";

interface RealTimeEmailListProps {
  emails: MailItem[];
  isConnected: boolean;
  onEmailClick: (email: MailItem) => void;
  onDownloadAttachment: (attachment: MailAttachment) => void;
}

export const RealTimeEmailList = ({ 
  emails, 
  isConnected, 
  onEmailClick, 
  onDownloadAttachment 
}: RealTimeEmailListProps) => {
  return (
    <div className="mt-12">
      <div className="flex items-center justify-between mb-4">
        <div>
          <p className="text-sm text-gray-500">Live stream</p>
          <h2 className="text-2xl font-semibold text-gray-900">Incoming Outlook emails</h2>
        </div>
        <ConnectionStatusPill connected={isConnected} />
      </div>
      <ul className="grid gap-4 xl:grid-cols-4 sm:grid-cols-3 grid-cols-1">
        {emails.map((email: MailItem, idx: number) => (
          <EmailCard
            key={email.id || idx}
            email={email}
            providerLabel="Outlook"
            onClick={onEmailClick}
            onDownloadAttachment={onDownloadAttachment}
            variant="realtime"
          />
        ))}
      </ul>
    </div>
  );
};

