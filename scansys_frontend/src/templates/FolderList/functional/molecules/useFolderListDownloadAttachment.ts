'use client';

import { toast } from 'react-hot-toast';
import { getImapAttachmentUrl } from '@/store/features/imap/ImapApi';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { apiFetch } from '@/libs/utils/apiFetch';
import type { MailAttachment, MailItem, Provider } from '../types';

export interface UseFolderListDownloadAttachmentParams {
  /** Backend base URL; empty string when unset (same as `getOptionalApiBaseUrl()`). */
  apiBaseUrl: string;
  scopedMailboxEmail: string;
  provider: Provider;
  selectedFolderId: string;
  selectedEmail: MailItem | null;
}

export function useFolderListDownloadAttachment({
  apiBaseUrl,
  scopedMailboxEmail,
  provider,
  selectedFolderId,
  selectedEmail,
}: UseFolderListDownloadAttachmentParams) {
  const handleDownloadAttachment = async (attachment: MailAttachment, emailContext?: MailItem) => {
    try {
      if (attachment.base64Content) {
        const link = document.createElement('a');
        link.href = `data:${attachment.contentType || 'application/octet-stream'};base64,${attachment.base64Content}`;
        link.download = attachment.filename || attachment.name || 'attachment';
        link.click();
        toast.success('Attachment downloaded successfully!');
        return;
      }

      if (provider === 'imap') {
        const userEmail = scopedMailboxEmail;
        const email = emailContext ?? selectedEmail;
        if (!userEmail || !email?.id || !selectedFolderId) {
          toast.error('Email or folder information not available for download.');
          return;
        }
        const attachmentIndex = attachment.id ?? attachment.url ?? '0';
        const downloadApiUrl = getImapAttachmentUrl(
          apiBaseUrl,
          userEmail,
          selectedFolderId,
          email.id,
          String(attachmentIndex)
        );
        try {
          const res = await apiFetch(downloadApiUrl, {
            method: 'GET',
            headers: { 'ngrok-skip-browser-warning': 'true' },
          });
          if (!res.ok) throw new Error(`Download failed: ${res.status}`);
          const blob = await res.blob();
          const blobUrl = window.URL.createObjectURL(blob);
          const a = document.createElement('a');
          a.href = blobUrl;
          a.download = attachment.filename || attachment.name || 'attachment';
          document.body.appendChild(a);
          a.click();
          a.remove();
          window.URL.revokeObjectURL(blobUrl);
          toast.success('Attachment downloaded successfully!');
        } catch (err: unknown) {
          console.error('Microsoft Exchange Server attachment download error:', err);
          toast.error('Failed to download attachment.');
        }
        return;
      }

      if (provider === 'outlook') {
        try {
          const userEmail = scopedMailboxEmail;
          if (!userEmail) {
            toast.error('Scoped mailbox email is not available.');
            return;
          }

          const email = emailContext ?? selectedEmail;

          const byIdUrl = attachment.downloadUrl || attachment.url;
          const isByIdEndpoint = typeof byIdUrl === 'string' && byIdUrl.includes('by-id');
          if (isByIdEndpoint && apiBaseUrl) {
            const fullByIdUrl = byIdUrl.startsWith('http')
              ? byIdUrl
              : `${apiBaseUrl.replace(/\/$/, '')}${byIdUrl.startsWith('/') ? '' : '/'}${byIdUrl}`;
            try {
              const res = await fetch(fullByIdUrl, {
                method: 'GET',
                headers: { 'ngrok-skip-browser-warning': 'true' },
                mode: 'cors',
                credentials: 'include',
              });
              if (!res.ok) {
                const errBody = await res.json().catch(() => ({}));
                const msg =
                  errBody?.message ??
                  (res.status === 404 ? 'Attachment not found.' : `Download failed: ${res.status}`);
                toast.error(msg);
                return;
              }
              const blob = await res.blob();
              const blobUrl = window.URL.createObjectURL(blob);
              const a = document.createElement('a');
              a.href = blobUrl;
              a.download = attachment.filename || attachment.name || 'attachment';
              document.body.appendChild(a);
              a.click();
              a.remove();
              window.URL.revokeObjectURL(blobUrl);
              toast.success('Attachment downloaded successfully!');
              return;
            } catch (err) {
              console.error('Outlook by-id attachment download error:', err);
              toast.error('Failed to download attachment.');
              return;
            }
          }

          if (!email || !email.id) {
            toast.error('Email information not available for download.');
            return;
          }

          let url = attachment.downloadUrl || attachment.url;
          if (!url && attachment.id && apiBaseUrl) {
            url = `${apiBaseUrl}/api/Outlook/attachment/${encodeURIComponent(userEmail)}/${encodeURIComponent(email.id)}/${encodeURIComponent(attachment.id)}`;
          }
          if (!url) {
            toast.error('No download URL available for this attachment');
            return;
          }
          if (typeof url === 'string' && url.startsWith('/attachments/') && apiBaseUrl) {
            url = apiBaseUrl.replace(/\/$/, '') + url;
          }

          let downloadApiUrl = url;

          if (url.includes('/attachments/') && (url.startsWith('http://') || url.startsWith('https://'))) {
            try {
              const directResponse = await fetch(url, {
                method: 'GET',
                mode: 'cors',
                headers: jsonHeaders(),
              });

              if (directResponse.ok) {
                const blob = await directResponse.blob();
                const blobUrl = window.URL.createObjectURL(blob);
                const a = document.createElement('a');
                a.href = blobUrl;
                a.download = attachment.filename || attachment.name || 'attachment';
                document.body.appendChild(a);
                a.click();
                a.remove();
                window.URL.revokeObjectURL(blobUrl);
                toast.success('Attachment downloaded successfully!');
                return;
              }
            } catch (directError) {
              console.warn('Direct fetch failed, trying alternative method:', directError);
            }

            const a = document.createElement('a');
            a.href = url;
            a.download = attachment.filename || attachment.name || 'attachment';
            a.target = '_blank';
            a.rel = 'noopener noreferrer';
            document.body.appendChild(a);
            a.click();
            a.remove();
            toast.success('Download started!');
            return;
          } else if (url.includes('graph.microsoft.com')) {
            downloadApiUrl = `${apiBaseUrl}/api/Outlook/download-attachment?url=${encodeURIComponent(url)}&userEmail=${encodeURIComponent(userEmail)}`;
          } else {
            const attachmentId = attachment.id || url.split('/').pop() || url;
            downloadApiUrl = `${apiBaseUrl}/api/Outlook/attachment/${encodeURIComponent(userEmail)}/${encodeURIComponent(email.id)}/${encodeURIComponent(attachmentId)}`;
          }

          console.log('Downloading attachment from:', downloadApiUrl);

          let response: Response;
          try {
            response = await fetch(downloadApiUrl, {
              method: 'GET',
              headers: jsonHeaders(),
              mode: 'cors',
            });
          } catch (fetchError) {
            console.error('Fetch error:', fetchError);
            toast.error('Could not download attachment. Try again or check your connection.');
            return;
          }

          if (!response.ok && url.includes('graph.microsoft.com')) {
            const alternativeUrl = `${apiBaseUrl}/api/Outlook/download-attachment?url=${encodeURIComponent(url)}&userEmail=${encodeURIComponent(userEmail)}`;
            try {
              response = await fetch(alternativeUrl, {
                method: 'GET',
                headers: jsonHeaders(),
                mode: 'cors',
              });
            } catch (altError) {
              console.error('Alternative fetch error:', altError);
              throw new Error(
                `Failed to download: ${altError instanceof Error ? altError.message : 'Unknown error'}`
              );
            }
          }

          if (!response.ok) {
            const errorText = await response.text().catch(() => 'Unknown error');
            console.error('Download failed:', response.status, errorText);
            throw new Error(`Failed to download attachment: ${response.status} ${response.statusText}`);
          }

          const contentType = response.headers.get('content-type');
          let blob: Blob;

          if (contentType && contentType.includes('application/json')) {
            const data = await response.json();
            if (data.base64Content || data.contentBytes) {
              const base64 = data.base64Content || data.contentBytes;
              const binaryString = atob(base64);
              const bytes = new Uint8Array(binaryString.length);
              for (let i = 0; i < binaryString.length; i++) {
                bytes[i] = binaryString.charCodeAt(i);
              }
              blob = new Blob([bytes], { type: attachment.contentType || 'application/octet-stream' });
            } else {
              throw new Error('Response does not contain attachment data');
            }
          } else {
            blob = await response.blob();
          }

          const blobUrl = window.URL.createObjectURL(blob);

          const a = document.createElement('a');
          a.href = blobUrl;
          a.download = attachment.filename || attachment.name || 'attachment';
          document.body.appendChild(a);
          a.click();
          a.remove();

          window.URL.revokeObjectURL(blobUrl);

          toast.success('Attachment downloaded successfully!');
        } catch (error) {
          console.error('Error downloading Outlook attachment:', error);
          toast.error('Failed to download attachment. Please try again.');
        }
        return;
      }

      const url = attachment.downloadUrl || attachment.url;
      if (!url) {
        toast.error('No download URL available for this attachment');
        return;
      }
      const a = document.createElement('a');
      a.href = url;
      a.download = attachment?.filename || attachment?.name || 'attachment';
      a.target = '_blank';
      a.rel = 'noopener noreferrer';
      document.body.appendChild(a);
      a.click();
      a.remove();
      toast.success('Download started!');
    } catch (error) {
      console.error('Error downloading attachment:', error);
      const errorMessage = error instanceof Error ? error.message : 'Failed to download attachment';

      if (errorMessage.includes('Failed to fetch') || errorMessage.includes('Network error')) {
        toast.error('Cannot download attachment. This may be a CORS issue. Please contact support.');
      } else {
        toast.error(errorMessage);
      }
    }
  };

  return { handleDownloadAttachment };
}
