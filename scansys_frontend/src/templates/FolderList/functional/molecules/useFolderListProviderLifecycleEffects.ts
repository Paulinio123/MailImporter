'use client';

import { useEffect, type MutableRefObject } from 'react';
import type { ReadonlyURLSearchParams } from 'next/navigation';
import type { AppDispatch } from '@/store';
import {
  setProvider,
  setFolders,
  setSelectedFolderId,
  setEmails,
  setRealTimeEmails,
  setAllEmails,
  setEmailSource,
  setIsRealTimeMode,
  setIsLoading,
  setIsFetchingEmails,
  setNextPageToken,
  resetPagination,
} from '@/store/mailSlice';
import {
  mailProviderFromQueryParam,
  readProviderQueryFromBrowser,
} from '../utils/folderListProvider';
import type { Provider } from '../types';

export interface UseFolderListProviderLifecycleEffectsParams {
  userId: string | null | undefined;
  searchParams: ReadonlyURLSearchParams;
  mailProvider: Provider;
  dispatch: AppDispatch;
  gmailConnected: boolean;
  outlookConnected: boolean;
  imapConnected: boolean;
  setShowGmailModal: (open: boolean) => void;
  hasRestoredStateRef: MutableRefObject<string | false>;
  hasAutoFetchedFoldersRef: MutableRefObject<string | false>;
  hasAutoFetchedEmailsRef: MutableRefObject<string | false>;
  hasAutoSelectedImportFolderRef: MutableRefObject<string | false>;
  lastFetchedKeyRef: MutableRefObject<string | null>;
  lastAutoOpenedConnectRef: MutableRefObject<string | null>;
}

/** User-change reset, URL→Redux provider sync, and auto-open connect flows. */
export function useFolderListProviderLifecycleEffects({
  userId,
  searchParams,
  mailProvider,
  dispatch,
  gmailConnected,
  outlookConnected,
  imapConnected,
  setShowGmailModal,
  hasRestoredStateRef,
  hasAutoFetchedFoldersRef,
  hasAutoFetchedEmailsRef,
  hasAutoSelectedImportFolderRef,
  lastFetchedKeyRef,
  lastAutoOpenedConnectRef,
}: UseFolderListProviderLifecycleEffectsParams): void {
  useEffect(() => {
    hasRestoredStateRef.current = false;
    hasAutoFetchedFoldersRef.current = false;
    hasAutoFetchedEmailsRef.current = false;
    hasAutoSelectedImportFolderRef.current = false;
    lastFetchedKeyRef.current = null;
  }, [userId, hasRestoredStateRef, hasAutoFetchedFoldersRef, hasAutoFetchedEmailsRef, hasAutoSelectedImportFolderRef, lastFetchedKeyRef]);

  useEffect(() => {
    const providerParam =
      searchParams.get('provider') ?? readProviderQueryFromBrowser();
    const currentProvider = mailProviderFromQueryParam(providerParam);
    if (currentProvider !== mailProvider) {
      dispatch(setProvider(currentProvider));
      dispatch(setFolders([]));
      dispatch(setSelectedFolderId(''));
      dispatch(setEmails([]));
      dispatch(setRealTimeEmails([]));
      dispatch(setAllEmails([]));
      dispatch(setEmailSource('none'));
      dispatch(setIsRealTimeMode(false));
      dispatch(setIsLoading(false));
      dispatch(setIsFetchingEmails(false));
      dispatch(resetPagination());
      dispatch(setNextPageToken(null));
      lastFetchedKeyRef.current = null;
      hasRestoredStateRef.current = false;
      hasAutoFetchedFoldersRef.current = false;
      hasAutoFetchedEmailsRef.current = false;
      hasAutoSelectedImportFolderRef.current = false;

      localStorage.removeItem('gmailSelectedFolder');
      localStorage.removeItem('outlookSelectedFolder');
      localStorage.removeItem('imapSelectedFolder');

      if (currentProvider !== 'gmail') {
        setShowGmailModal(false);
      }
    }
  }, [
    searchParams,
    mailProvider,
    dispatch,
    setShowGmailModal,
    lastFetchedKeyRef,
    hasRestoredStateRef,
    hasAutoFetchedFoldersRef,
    hasAutoFetchedEmailsRef,
    hasAutoSelectedImportFolderRef,
  ]);

  useEffect(() => {
    if (!userId) return;

    if (lastAutoOpenedConnectRef.current !== mailProvider) {
      lastAutoOpenedConnectRef.current = null;
    }

    if (mailProvider === 'gmail') {
      if (!gmailConnected) {
        setShowGmailModal(true);
        lastAutoOpenedConnectRef.current = 'gmail';
      } else {
        setShowGmailModal(false);
      }
      return;
    }

    if (mailProvider === 'outlook') {
      if (!outlookConnected) {
        if (lastAutoOpenedConnectRef.current !== 'outlook') {
          lastAutoOpenedConnectRef.current = 'outlook';
          window.dispatchEvent(new CustomEvent('openConnectModal', { detail: { provider: 'outlook' } }));
        }
      }
      return;
    }

    if (mailProvider === 'imap') {
      if (!imapConnected) {
        if (lastAutoOpenedConnectRef.current !== 'imap') {
          lastAutoOpenedConnectRef.current = 'imap';
          window.dispatchEvent(new CustomEvent('openConnectModal', { detail: { provider: 'imap' } }));
        }
      }
    }
  }, [
    gmailConnected,
    imapConnected,
    outlookConnected,
    mailProvider,
    userId,
    setShowGmailModal,
    lastAutoOpenedConnectRef,
  ]);
}
