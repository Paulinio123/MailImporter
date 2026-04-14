'use client';

import { useAttachmentDownloadState } from '../../functional/molecules/useAttachmentDownloadState';
import { AttachmentBadgeView } from '../../ui/molecules/AttachmentBadgeView';
import type { MailAttachment } from '../../functional/types';

export interface AttachmentBadgeProps {
  attachment: MailAttachment;
  onDownload: (attachment: MailAttachment) => void | Promise<void>;
  variant?: 'badge' | 'card';
}

export function AttachmentBadge({ attachment, onDownload, variant = 'badge' }: AttachmentBadgeProps) {
  const { isDownloading, runDownload } = useAttachmentDownloadState();

  const onDownloadClick = (e: React.MouseEvent) => {
    e.stopPropagation();
    void runDownload(() => onDownload(attachment));
  };

  return (
    <AttachmentBadgeView
      attachment={attachment}
      variant={variant}
      isDownloading={isDownloading}
      onDownloadClick={onDownloadClick}
    />
  );
}
