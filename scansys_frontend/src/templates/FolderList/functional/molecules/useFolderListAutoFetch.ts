'use client';

import { useEffect, type MutableRefObject } from 'react';
import type { Provider } from '../types';

export interface UseFolderListAutoFetchParams {
  urlProvider: Provider;
  userId: string | null | undefined;
  scopedMailboxEmail: string;
  mailFoldersLength: number;
  mailProvider: Provider;
  mailIsLoading: boolean;
  mailEmailsLength: number;
  mailIsFetchingEmails: boolean;
  mailSelectedFolderId: string;
  hasAutoFetchedFoldersRef: MutableRefObject<string | false>;
  hasAutoFetchedEmailsRef: MutableRefObject<string | false>;
  handleGetOutlookFolders: () => Promise<void>;
  handleGetGmailFolders: () => Promise<void>;
  handleGetImapFolders: () => Promise<void>;
  handleFetchMails: (folderId?: string) => Promise<void>;
}

/** Auto-loads folder lists per URL provider and emails when a folder is selected with an empty list. */
export function useFolderListAutoFetch({
  urlProvider,
  userId,
  scopedMailboxEmail,
  mailFoldersLength,
  mailProvider,
  mailIsLoading,
  mailEmailsLength,
  mailIsFetchingEmails,
  mailSelectedFolderId,
  hasAutoFetchedFoldersRef,
  hasAutoFetchedEmailsRef,
  handleGetOutlookFolders,
  handleGetGmailFolders,
  handleGetImapFolders,
  handleFetchMails,
}: UseFolderListAutoFetchParams): void {
  useEffect(() => {
    if (urlProvider !== 'outlook' || !userId) return;

    const autoFetchKey = `outlook-folders-${userId}`;
    if (hasAutoFetchedFoldersRef.current === autoFetchKey) return;

    if (!scopedMailboxEmail) return;

    if (mailFoldersLength > 0 && mailProvider === 'outlook') return;

    const timer = setTimeout(() => {
      void handleGetOutlookFolders();
    }, 100);
    return () => clearTimeout(timer);
  }, [
    urlProvider,
    userId,
    mailFoldersLength,
    mailProvider,
    handleGetOutlookFolders,
    scopedMailboxEmail,
    hasAutoFetchedFoldersRef,
  ]);

  useEffect(() => {
    if (urlProvider !== 'gmail' || !userId) return;

    const autoFetchKey = `gmail-folders-${userId}`;
    if (hasAutoFetchedFoldersRef.current === autoFetchKey) return;

    if (!scopedMailboxEmail) return;

    if (mailFoldersLength > 0 && mailProvider === 'gmail') return;
    if (mailIsLoading) return;

    hasAutoFetchedFoldersRef.current = autoFetchKey;
    const timer = setTimeout(() => {
      void handleGetGmailFolders();
    }, 100);
    return () => clearTimeout(timer);
  }, [
    urlProvider,
    userId,
    mailFoldersLength,
    mailProvider,
    mailIsLoading,
    handleGetGmailFolders,
    scopedMailboxEmail,
    hasAutoFetchedFoldersRef,
  ]);

  useEffect(() => {
    if (urlProvider !== 'imap' || !userId) return;

    const autoFetchKey = `imap-folders-${userId}`;
    if (hasAutoFetchedFoldersRef.current === autoFetchKey) return;

    if (!scopedMailboxEmail) return;

    hasAutoFetchedFoldersRef.current = autoFetchKey;
    const timer = setTimeout(() => {
      void handleGetImapFolders();
    }, 100);
    return () => clearTimeout(timer);
  }, [urlProvider, userId, handleGetImapFolders, scopedMailboxEmail, hasAutoFetchedFoldersRef]);

  useEffect(() => {
    if (!userId) return;

    if (mailProvider !== 'gmail' && mailProvider !== 'outlook' && mailProvider !== 'imap') return;

    if (!mailSelectedFolderId) return;

    if (mailEmailsLength > 0 || mailIsFetchingEmails) return;

    const autoKey = `${mailProvider}-emails-${userId}-${mailSelectedFolderId}`;
    if (hasAutoFetchedEmailsRef.current === autoKey) return;
    hasAutoFetchedEmailsRef.current = autoKey;

    const timer = setTimeout(() => {
      void handleFetchMails(mailSelectedFolderId);
    }, 400);

    return () => clearTimeout(timer);
  }, [
    mailProvider,
    mailSelectedFolderId,
    mailEmailsLength,
    mailIsFetchingEmails,
    userId,
    handleFetchMails,
    hasAutoFetchedEmailsRef,
  ]);
}
