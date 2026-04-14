"use client";
import { FiPaperclip } from "react-icons/fi";
import type { MailItem, MailAttachment } from '../../functional/types';
import { getFolderInitials } from './utils';
import { AttachmentBadge } from '../../combined/molecules/AttachmentBadge';
import { AppModal } from "@/components/atoms/AppModal";

interface EmailDetailModalProps {
  email: MailItem;
  onClose: () => void;
  onDownloadAttachment: (attachment: MailAttachment) => void;
}

export const EmailDetailModal = ({ 
  email, 
  onClose, 
  onDownloadAttachment 
}: EmailDetailModalProps) => {
  return (
    <AppModal
      isOpen
      onClose={onClose}
      panelClassName="max-w-4xl rounded-lg shadow-2xl max-h-[90vh] flex flex-col"
    >
        {/* Header Bar */}
        <div className="flex items-center justify-between px-6 py-4 border-b border-gray-200 bg-gray-50">
          <div className="flex items-center gap-3 flex-1 min-w-0">
            <button
              onClick={onClose}
              className="p-2 hover:bg-gray-200 rounded-full transition-colors flex-shrink-0"
              title="Close"
            >
              <svg className="w-5 h-5 text-gray-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
            <div className="flex-1 min-w-0">
              <h2 className="text-lg font-semibold text-gray-900 truncate">
                {email.subject || 'No Subject'}
              </h2>
            </div>
          </div>
          <div className="flex items-center gap-2">
            {/* Action buttons can be added here (Reply, Forward, etc.) */}
          </div>
        </div>

        {/* Email Content */}
        <div className="flex-1 overflow-y-auto">
          <div className="px-6 py-4">
            {/* Sender Info Header */}
            <div className="flex items-start justify-between mb-4 pb-4 ">
              <div className="flex items-start gap-4 flex-1 min-w-0">
                {/* Avatar */}
                <div className="w-10 h-10 rounded-full bg-gradient-to-br from-blue-500 to-purple-600 text-white flex items-center justify-center text-sm font-semibold flex-shrink-0">
                  {getFolderInitials(email.from || 'U')}
                </div>
                
                {/* Sender Details */}
                <div className="flex-1 min-w-0">
                  <div className="flex items-center gap-2 mb-1">
                    <span className="text-sm font-semibold text-gray-900">
                      {email.from?.split('<')[0]?.trim() || email.from || 'Unknown Sender'}
                    </span>
                    {email.from?.includes('<') && (
                      <span className="text-sm text-gray-500">
                        &lt;{email.from.match(/<([^>]+)>/)?.[1]}&gt;
                      </span>
                    )}
                  </div>
                  <div className="flex items-center gap-2 text-xs text-gray-500">
                    {email.receivedAt ? (
                      <>
                        {/* <span>to me</span>
                        <span>•</span> */}
                        <span>
                          {new Date(email.receivedAt).toLocaleDateString('en-US', {
                            month: 'short',
                            day: 'numeric',
                            year: 'numeric',
                            hour: 'numeric',
                            minute: '2-digit'
                          })}
                        </span>
                      </>
                    ) : (
                      <span>Date not available</span>
                    )}
                  </div>
                </div>
              </div>
            </div>

            {/* Subject Line */}
            {/* <div className="mb-4">
              <h1 className="text-xl font-normal text-gray-900">
                {email.subject || 'No Subject'}
              </h1>
            </div> */}

            {/* Email body removed – backend no longer provides message content */}

            {/* Attachments */}
            {email.attachments && email.attachments.length > 0 && (
              <div className=" mt-6">
                <div className="flex items-center gap-2 mb-3">
                  <FiPaperclip className="w-4 h-4 text-gray-500" />
                  <span className="text-sm font-medium text-gray-700">
                    {email.attachments.length} {email.attachments.length === 1 ? 'attachment' : 'attachments'}
                  </span>
                </div>
                <div className="space-y-2">
                  {email.attachments.map((attachment, idx: number) => (
                    <AttachmentBadge
                      key={idx}
                      attachment={attachment}
                      onDownload={onDownloadAttachment}
                      variant="card"
                    />
                  ))}
                </div>
              </div>
            )}
          </div>
        </div>

        {/* Footer Actions */}
        <div className="border-t border-gray-200 px-6 py-3 bg-gray-50">
          <div className="flex items-center justify-end gap-2">
            <button
              onClick={onClose}
              className="px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-200 rounded-md transition-colors"
            >
              Close
            </button>
          </div>
        </div>
    </AppModal>
  );
};

