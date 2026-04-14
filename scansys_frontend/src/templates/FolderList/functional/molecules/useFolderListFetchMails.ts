'use client';

import { useCallback, type MutableRefObject } from 'react';
import { toast } from 'react-hot-toast';
import type { AppDispatch } from '@/store';
import type { MailState } from '@/store/mailSlice';
import {
  setCurrentPage,
  setEmails,
  setEmailSource,
  setGmailAccessToken,
  setIsFetchingEmails,
  setIsRealTimeMode,
  setNextPageToken,
  setSelectedFolderId,
  resetPagination,
} from '@/store/mailSlice';
import { fetchGmailEmailsThunk } from '@/store/features/gmail/gmailSlice';
import { fetchOutlookEmailsThunk } from '@/store/features/outlook/outlookSlice';
import { fetchImapEmailsThunk } from '@/store/features/imap/imapSlice';
import {
  fetchUnprocessedMailboxEmails,
  type MailboxFolderSettings,
} from '@/services/mailboxFolderSettingsApi';

export interface UseFolderListFetchMailsParams {
  dispatch: AppDispatch;
  mailStateSlice: Pick<
    MailState,
    'provider' | 'selectedFolderId' | 'topCount' | 'isRealTimeMode'
  >;
  lastFetchedKeyRef: MutableRefObject<string | null>;
  handleFetchMailsRef: MutableRefObject<(folderId?: string) => Promise<void>>;
  ensureValidGmailToken: () => Promise<string | null>;
  scopedMailboxEmail: string;
  mailboxFolderSettings: MailboxFolderSettings | null;
  mailboxUserEmail: string | null;
}

/** Loads emails for the selected folder (import-folder API, IMAP, Outlook, or Gmail). */
export function useFolderListFetchMails({
  dispatch,
  mailStateSlice,
  lastFetchedKeyRef,
  handleFetchMailsRef,
  ensureValidGmailToken,
  scopedMailboxEmail,
  mailboxFolderSettings,
  mailboxUserEmail,
}: UseFolderListFetchMailsParams): (folderId?: string) => Promise<void> {
  const handleFetchMails = useCallback(
    async (folderId?: string): Promise<void> => {
      const targetFolderId = folderId || mailStateSlice.selectedFolderId;
      if (!targetFolderId) {
        toast.error('Please select a folder first');
        return;
      }

      if (mailStateSlice.isRealTimeMode) {
        dispatch(setIsRealTimeMode(false));
      }

      try {
        dispatch(setIsFetchingEmails(true));

        const fetchKey = `${mailStateSlice.provider}-${targetFolderId}-${mailStateSlice.topCount}`;
        lastFetchedKeyRef.current = fetchKey;

        const useImportFolder =
          mailboxFolderSettings?.importFolderId != null &&
          targetFolderId === mailboxFolderSettings.importFolderId &&
          !!mailboxUserEmail;

        if (useImportFolder) {
          const emails = await fetchUnprocessedMailboxEmails({
            provider: mailStateSlice.provider,
            userEmail: mailboxUserEmail,
            folderId: targetFolderId,
            top: 20,
          });
          dispatch(setEmails(emails));
          dispatch(setEmailSource('manual'));
          dispatch(resetPagination());
          return;
        }

        if (mailStateSlice.provider === 'imap') {
          if (
            targetFolderId &&
            (targetFolderId.startsWith('AAMk') || targetFolderId.startsWith('AAMK')) &&
            targetFolderId.length > 50
          ) {
            console.warn('Invalid IMAP folder ID (appears to be Outlook folder ID), clearing:', targetFolderId);
            dispatch(setSelectedFolderId(''));
            localStorage.removeItem('imapSelectedFolder');
            toast.error('Invalid folder. Please wait for folders to load or refresh.');
            return;
          }
          if (!scopedMailboxEmail) {
            toast.error('Scoped mailbox email is not available. Please switch administration again.');
            return;
          }
          const emails = await dispatch(
            fetchImapEmailsThunk({ userEmail: scopedMailboxEmail, folderId: targetFolderId, top: 20 })
          ).unwrap();
          dispatch(setEmails(emails));
          dispatch(setEmailSource('manual'));
          dispatch(resetPagination());
        } else if (mailStateSlice.provider === 'outlook') {
          if (!targetFolderId || targetFolderId.length < 10) {
            console.warn('Ignoring invalid Outlook folder id:', targetFolderId);
            toast.error('Stored Outlook folder is outdated. Please refresh folders.');
            dispatch(setSelectedFolderId(''));
            localStorage.removeItem('outlookSelectedFolder');
            return;
          }

          if (!scopedMailboxEmail) {
            toast.error('Scoped mailbox email is not available. Please switch administration again.');
            return;
          }

          const emails = await dispatch(
            fetchOutlookEmailsThunk({
              userEmail: scopedMailboxEmail,
              folderId: targetFolderId,
              top: 20,
            })
          ).unwrap();
          dispatch(setEmails(emails));
          dispatch(setEmailSource('manual'));
          dispatch(resetPagination());
        } else {
          if (
            targetFolderId &&
            (targetFolderId.startsWith('AAMk') || targetFolderId.startsWith('AAMK')) &&
            targetFolderId.length > 50
          ) {
            console.warn('Invalid Gmail folder ID (appears to be Outlook folder ID), clearing:', targetFolderId);
            toast.error('Invalid folder detected. Please refresh folders to select INBOX.', { duration: 4000 });
            dispatch(setSelectedFolderId(''));
            localStorage.removeItem('gmailSelectedFolder');
            return;
          }

          if (!scopedMailboxEmail) {
            toast.error('Scoped mailbox email is not available. Please switch administration again.');
            return;
          }

          const accessToken = await ensureValidGmailToken();

          if (!accessToken) {
            toast.error('Gmail is not connected. Please connect your Gmail account first.');
            return;
          }

          const simplePageSize = 20;
          const result = await dispatch(
            fetchGmailEmailsThunk({
              email: scopedMailboxEmail,
              folderId: targetFolderId,
              accessToken,
              page: 1,
              pageSize: simplePageSize,
              pageToken: null,
            })
          ).unwrap();

          dispatch(setEmails(result.emails));
          dispatch(setCurrentPage(1));
          dispatch(setNextPageToken(result.nextPageToken ?? null));
          dispatch(resetPagination());
          dispatch(setEmailSource('manual'));
          return;
        }
      } catch (e: unknown) {
        const error = e as Error;
        console.error('Error fetching mails:', error);

        if (
          mailStateSlice.provider === 'gmail' &&
          (error.message.includes('expired') ||
            error.message.includes('invalid') ||
            error.message.includes('Unauthorized') ||
            error.message.includes('authentication credentials'))
        ) {
          dispatch(setGmailAccessToken(''));
        }

        if (
          mailStateSlice.provider === 'gmail' &&
          (error.message.includes('Invalid label') || error.message.includes('Invalid label:'))
        ) {
          console.warn('Invalid Gmail label error detected - likely Outlook folder ID contamination');
          dispatch(setSelectedFolderId(''));
          localStorage.removeItem('gmailSelectedFolder');
          toast.error('Invalid folder detected. Please refresh folders to select INBOX.', { duration: 4000 });
          return;
        }

        toast.error(error?.message || 'Failed to fetch mails');
      } finally {
        dispatch(setIsFetchingEmails(false));
      }
    },
    [
      dispatch,
      mailStateSlice.provider,
      mailStateSlice.selectedFolderId,
      mailStateSlice.topCount,
      mailStateSlice.isRealTimeMode,
      ensureValidGmailToken,
      scopedMailboxEmail,
      mailboxFolderSettings?.importFolderId,
      mailboxUserEmail,
      lastFetchedKeyRef,
    ]
  );

  handleFetchMailsRef.current = handleFetchMails;
  return handleFetchMails;
}
