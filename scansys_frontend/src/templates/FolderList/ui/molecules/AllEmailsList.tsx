"use client";
import type { MailItem, MailAttachment } from '../../functional/types';
import { EmailCard } from './EmailCard';

interface AllEmailsListProps {
  emails: MailItem[];
  hasRealTimeEmails: boolean;
  onEmailClick: (email: MailItem) => void;
  onDownloadAttachment: (attachment: MailAttachment) => void;
}

export const AllEmailsList = ({ 
  emails, 
  hasRealTimeEmails,
  onEmailClick, 
  onDownloadAttachment 
}: AllEmailsListProps) => {
  return (
    <div className={`p-2 ${hasRealTimeEmails ? "" : "p-4"}`}>
      <div className="flex items-center justify-between mb-2">
        <span className="text-sm text-gray-500">{emails.length} entries</span>
      </div>
      <ul className="grid gap-5 xl:grid-cols-4 sm:grid-cols-3 grid-cols-1">
        {emails.map((email: MailItem, idx: number) => (
          <EmailCard
            key={email.id || `all-${idx}`}
            email={email}
            providerLabel="Outlook"
            onClick={onEmailClick}
            onDownloadAttachment={onDownloadAttachment}
            variant="all"
          />
        ))}
      </ul>
    </div>
  );
};

