"use client";
import type { MailItem, MailAttachment } from '../../functional/types';
import { EmailCard } from './EmailCard';
import LoadingSpinner from "@/components/atoms/LoadingSpinner";

interface EmailListProps {
  emails: MailItem[];
  providerLabel: string;
  isFetching?: boolean;
  onEmailClick: (email: MailItem) => void;
  onDownloadAttachment: (attachment: MailAttachment) => void;
}

export const EmailList = ({ 
  emails, 
  providerLabel, 
  isFetching = false,
  onEmailClick, 
  onDownloadAttachment 
}: EmailListProps) => {
  return (
    <div className="mt-12 relative">
      {/* Loading Overlay - Only show when fetching and emails exist (pagination) */}
      {isFetching && (
        <div className="absolute h-[70vh] inset-0 bg-white/60 backdrop-blur-sm z-10 flex items-center justify-center">
          <LoadingSpinner text="Loading next page..." />
        </div>
      )}
      <ul className={`grid gap-5 xl:grid-cols-4 sm:grid-cols-3 grid-cols-1 ${isFetching ? 'opacity-50' : ''}`}>
        {emails.map((email: MailItem, idx: number) => (
          <EmailCard
            key={email.id || idx}
            email={email}
            providerLabel={providerLabel}
            onClick={onEmailClick}
            onDownloadAttachment={onDownloadAttachment}
            variant="default"
          />
        ))}
      </ul>
    </div>
  );
};

