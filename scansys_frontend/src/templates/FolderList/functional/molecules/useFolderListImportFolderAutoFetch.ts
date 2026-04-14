'use client';

import { useEffect, type MutableRefObject } from 'react';
import type { AppDispatch } from '@/store';
import { setSelectedFolderId } from '@/store/mailSlice';
import type { Provider } from '../types';

export interface UseFolderListImportFolderAutoFetchParams {
  /** Normalized import folder id (`null` from API → pass `undefined`). */
  importFolderId: string | undefined;
  mailboxUserEmail: string | null;
  userId: string | null | undefined;
  urlProvider: Provider;
  mailSelectedFolderId: string;
  mailIsLoading: boolean;
  mailIsFetchingEmails: boolean;
  dispatch: AppDispatch;
  handleFetchMailsRef: MutableRefObject<(folderId?: string) => Promise<void>>;
  hasAutoSelectedImportFolderRef: MutableRefObject<string | false>;
}

/** After settings load, select configured import folder and fetch its emails once per session. */
export function useFolderListImportFolderAutoFetch({
  importFolderId,
  mailboxUserEmail,
  userId,
  urlProvider,
  mailSelectedFolderId,
  mailIsLoading,
  mailIsFetchingEmails,
  dispatch,
  handleFetchMailsRef,
  hasAutoSelectedImportFolderRef,
}: UseFolderListImportFolderAutoFetchParams): void {
  useEffect(() => {
    if (!importFolderId || !mailboxUserEmail || !userId) return;
    if (mailIsLoading || mailIsFetchingEmails) return;

    const sessionKey = `import-${urlProvider}-${userId}`;
    if (hasAutoSelectedImportFolderRef.current === sessionKey) return;
    hasAutoSelectedImportFolderRef.current = sessionKey;

    if (mailSelectedFolderId !== importFolderId) {
      dispatch(setSelectedFolderId(importFolderId));
      const storageKey =
        urlProvider === 'gmail'
          ? 'gmailSelectedFolder'
          : urlProvider === 'outlook'
            ? 'outlookSelectedFolder'
            : 'imapSelectedFolder';
      localStorage.setItem(storageKey, importFolderId);
    }

    setTimeout(() => void handleFetchMailsRef.current(importFolderId), 400);
  }, [
    importFolderId,
    mailboxUserEmail,
    userId,
    urlProvider,
    mailSelectedFolderId,
    mailIsLoading,
    mailIsFetchingEmails,
    dispatch,
    handleFetchMailsRef,
    hasAutoSelectedImportFolderRef,
  ]);
}
