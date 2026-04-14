"use client";
import type { MailItem, MailAttachment } from "../../functional/types";
import { formatDateLabel, getFolderInitials } from "./utils";
import { AttachmentBadge } from "../../combined/molecules/AttachmentBadge";

const MAX_VISIBLE_ATTACHMENTS = 4;

interface EmailCardProps {
  email: MailItem;
  providerLabel: string;
  onClick: (email: MailItem) => void;
  onDownloadAttachment: (attachment: MailAttachment, email?: MailItem) => void;
  variant?: "default" | "realtime" | "all";
}

function AttachmentsRow({
  attachments,
  email,
  onDownloadAttachment,
}: {
  attachments: MailAttachment[];
  email: MailItem;
  onDownloadAttachment: (att: MailAttachment, email?: MailItem) => void;
}) {
  const visible = attachments.slice(0, MAX_VISIBLE_ATTACHMENTS);
  const rest = attachments.length - visible.length;
  return (
    <div className="flex flex-wrap items-center gap-1.5 mt-3 min-h-0">
      {visible.map((att, aIdx) => (
        <AttachmentBadge
          key={aIdx}
          attachment={att}
          onDownload={(a) => onDownloadAttachment(a, email)}
          variant="badge"
        />
      ))}
      {rest > 0 && (
        <span className="text-xs text-gray-400 px-2 py-0.5">+{rest} more</span>
      )}
    </div>
  );
}

export const EmailCard = ({
  email,
  providerLabel,
  onClick,
  onDownloadAttachment,
  variant = "default",
}: EmailCardProps) => {
  const subject = email.subject || "No subject";
  const from = email.from || "Unknown sender";

  if (variant === "realtime") {
    const attachments = Array.isArray(email.attachments) ? email.attachments : [];
    return (
      <li
        className="bg-white border border-gray-200 rounded-xl p-4 hover:border-gray-300 cursor-pointer transition-colors duration-200 flex flex-col min-h-[11rem]"
        onClick={() => onClick(email)}
      >
        <div className="flex items-start justify-between gap-3 flex-1 min-w-0">
          <div className="min-w-0 flex-1">
            <div className="flex items-center gap-2 mb-1">
              <span className="text-sm font-medium text-gray-700">{formatDateLabel(email)}</span>
              <span className="text-[10px] px-2 py-0.5 rounded-full bg-green-50 text-green-600 font-medium">
                LIVE
              </span>
            </div>
            <p className="font-semibold text-gray-900 truncate">{subject}</p>
            <p className="text-sm text-gray-500 truncate">{from}</p>
          </div>
          <svg className="w-5 h-5 text-gray-300 flex-shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden>
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 5l7 7-7 7" />
          </svg>
        </div>
        {attachments.length > 0 && (
          <AttachmentsRow attachments={attachments} email={email} onDownloadAttachment={onDownloadAttachment} />
        )}
      </li>
    );
  }

  if (variant === "all") {
    const attachments = Array.isArray(email.attachments) ? email.attachments : [];
    return (
      <li
        className="bg-white border border-gray-200 rounded-xl p-4 hover:border-gray-300 cursor-pointer transition-colors duration-200 flex flex-col min-h-[11rem]"
        onClick={() => onClick(email)}
      >
        <div className="flex items-center justify-between gap-2 mb-2">
          <span className="text-sm font-medium text-gray-700">{formatDateLabel(email)}</span>
          <span className="text-xs text-gray-400">{providerLabel}</span>
        </div>
        <div className="flex items-center gap-3 flex-1 min-w-0">
          <div className="w-10 h-10 rounded-full bg-gray-800 text-white flex items-center justify-center text-sm font-semibold flex-shrink-0">
            {getFolderInitials(from)}
          </div>
          <div className="min-w-0 flex-1">
            <p className="text-sm text-gray-500 truncate">{from}</p>
            <p className="font-semibold text-gray-900 truncate">{subject}</p>
          </div>
          <svg className="w-5 h-5 text-gray-300 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden>
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 5l7 7-7 7" />
          </svg>
        </div>
        {attachments.length > 0 && (
          <AttachmentsRow attachments={attachments} email={email} onDownloadAttachment={onDownloadAttachment} />
        )}
      </li>
    );
  }

  // Default variant
  const attachments = Array.isArray(email.attachments) ? email.attachments : [];
  return (
    <li
      className="bg-white border border-gray-200 rounded-xl p-4 hover:border-gray-300 cursor-pointer transition-colors duration-200 flex flex-col min-h-[11rem]"
      onClick={() => onClick(email)}
    >
      <div className="flex items-center justify-between gap-2 mb-2">
        <span className="text-sm font-medium text-gray-700">{formatDateLabel(email)}</span>
        <span className="text-xs text-gray-400">{providerLabel}</span>
      </div>
      <div className="flex items-center gap-3 flex-1 min-w-0">
        <div className="w-10 h-10 rounded-full bg-gray-800 text-white flex items-center justify-center text-sm font-semibold flex-shrink-0">
          {getFolderInitials(from)}
        </div>
        <div className="min-w-0 flex-1 text-sm">
          <p className="text-gray-500 truncate">{from}</p>
          <p className="font-medium text-gray-900 truncate">{subject}</p>
        </div>
        <svg className="w-5 h-5 text-gray-300 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24" aria-hidden>
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 5l7 7-7 7" />
        </svg>
      </div>
      {attachments.length > 0 && (
        <AttachmentsRow attachments={attachments} email={email} onDownloadAttachment={onDownloadAttachment} />
      )}
    </li>
  );
};
