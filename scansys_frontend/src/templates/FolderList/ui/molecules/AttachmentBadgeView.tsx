"use client";
import { getAttachmentColor, getAttachmentIcon } from "./attachmentAppearance";
import type { MailAttachment } from '../../functional/types';

export interface AttachmentBadgeViewProps {
  attachment: MailAttachment;
  variant?: 'badge' | 'card';
  isDownloading: boolean;
  onDownloadClick: (e: React.MouseEvent) => void;
}

function DownloadSpinner({ className }: { className?: string }) {
  return (
    <svg
      className={`animate-spin ${className ?? 'w-4 h-4'}`}
      xmlns="http://www.w3.org/2000/svg"
      fill="none"
      viewBox="0 0 24 24"
      aria-hidden
    >
      <circle
        className="opacity-25"
        cx="12"
        cy="12"
        r="10"
        stroke="currentColor"
        strokeWidth="4"
      />
      <path
        className="opacity-75"
        fill="currentColor"
        d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"
      />
    </svg>
  );
}

export function AttachmentBadgeView({
  attachment,
  variant = 'badge',
  isDownloading,
  onDownloadClick,
}: AttachmentBadgeViewProps) {
  const colors = getAttachmentColor(attachment.filename || attachment.name);

  if (variant === 'card') {
    return (
      <div className="flex items-center gap-3 p-3 border border-gray-200 rounded-lg hover:bg-gray-50 transition-colors group">
        <div className={`flex items-center justify-center w-10 h-10 ${colors.bg} rounded group-hover:opacity-80 transition-all flex-shrink-0`}>
          <span className={colors.text}>
            {getAttachmentIcon(attachment.filename || attachment.name, colors.text)}
          </span>
        </div>
        <div className="flex-1 min-w-0">
          <p className="text-sm font-medium text-gray-900 truncate">
            {attachment.filename || attachment.name || 'Attachment'}
          </p>
          {attachment.size && (
            <p className="text-xs text-gray-500">
              {(attachment.size / 1024).toFixed(1)} KB
            </p>
          )}
        </div>
        <button
          type="button"
          onClick={onDownloadClick}
          disabled={isDownloading}
          className={`flex items-center gap-1.5 px-4 py-2 ${colors.button} text-white text-sm rounded-md transition-colors flex-shrink-0 shadow-sm disabled:opacity-70 disabled:cursor-wait min-w-[7rem] justify-center`}
        >
          {isDownloading ? (
            <>
              <DownloadSpinner />
              <span>Downloading...</span>
            </>
          ) : (
            <>
              <svg className="w-4 h-4 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" />
              </svg>
              <span>Download</span>
            </>
          )}
        </button>
      </div>
    );
  }

  return (
    <button
      type="button"
      onClick={onDownloadClick}
      disabled={isDownloading}
      className={`flex items-center gap-1.5 px-3 py-1.5 ${colors.bg} ${colors.text} text-xs rounded-lg border border-transparent transition-all duration-150 hover:shadow-sm active:scale-95 disabled:opacity-70 disabled:cursor-wait disabled:active:scale-100 min-w-0`}
      title={attachment.filename || attachment.name || "Attachment"}
    >
      {isDownloading ? (
        <DownloadSpinner className="w-3.5 h-3.5 flex-shrink-0" />
      ) : (
        <span className="flex-shrink-0">
          {getAttachmentIcon(attachment.filename || attachment.name, colors.text)}
        </span>
      )}
      <span className="truncate max-w-[120px] font-medium">
        {isDownloading ? 'Downloading...' : (attachment.filename || attachment.name)}
      </span>
    </button>
  );
}
