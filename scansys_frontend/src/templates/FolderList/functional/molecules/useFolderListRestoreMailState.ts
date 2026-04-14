'use client';

import { useEffect, type MutableRefObject } from 'react';
import type { ReadonlyURLSearchParams } from 'next/navigation';
import type { AppDispatch } from '@/store';
import {
  setFolders,
  setSelectedFolderId,
  setEmails,
  setRealTimeEmails,
  setAllEmails,
  setEmailSource,
} from '@/store/mailSlice';
import {
  mailProviderFromQueryParam,
  readProviderQueryFromBrowser,
} from '../utils/folderListProvider';
import type { Folder, Provider } from '../types';

export interface UseFolderListRestoreMailStateParams {
  userId: string | null | undefined;
  dispatch: AppDispatch;
  provider: Provider;
  selectedFolderId: string;
  searchParams: ReadonlyURLSearchParams;
  hasRestoredStateRef: MutableRefObject<string | false>;
}

/** Restores folders / selected folder / emails from localStorage once per provider session. */
export function useFolderListRestoreMailState({
  userId,
  dispatch,
  provider,
  selectedFolderId,
  searchParams,
  hasRestoredStateRef,
}: UseFolderListRestoreMailStateParams): void {
  useEffect(() => {
    if (!userId) return;

    const urlProviderParam =
      searchParams.get('provider') ?? readProviderQueryFromBrowser();
    const urlProv = mailProviderFromQueryParam(urlProviderParam);
    if (urlProv !== provider) return;

    const restoreKey = `${provider}-${userId}`;
    if (hasRestoredStateRef.current === restoreKey) return;

    hasRestoredStateRef.current = restoreKey;

    const savedFolders = localStorage.getItem(`${provider}Folders`);
    let restoredFolders: Folder[] = [];
    if (savedFolders) {
      try {
        restoredFolders = JSON.parse(savedFolders);
        dispatch(setFolders(restoredFolders));
      } catch (e) {
        console.error('Error restoring folders:', e);
      }
    }

    const savedFolderId = localStorage.getItem(`${provider}SelectedFolder`);
    let shouldSelectInbox = true;

    if (savedFolderId) {
      if (provider === 'outlook') {
        if (savedFolderId.length < 10) {
          console.warn('Invalid Outlook folder ID in localStorage (too short), clearing:', savedFolderId);
          localStorage.removeItem(`${provider}SelectedFolder`);
        } else {
          shouldSelectInbox = true;
        }
      } else if (provider === 'gmail') {
        if ((savedFolderId.startsWith('AAMk') || savedFolderId.startsWith('AAMK')) && savedFolderId.length > 50) {
          console.warn(
            'Invalid Gmail folder ID in localStorage (appears to be Outlook folder ID), clearing:',
            savedFolderId
          );
          localStorage.removeItem(`${provider}SelectedFolder`);
        } else if (savedFolderId.toUpperCase() === 'INBOX') {
          shouldSelectInbox = true;
        } else {
          shouldSelectInbox = true;
        }
      }
    }

    if (shouldSelectInbox && restoredFolders.length > 0 && !selectedFolderId) {
      const preferredOrder = ['INBOX', 'Inbox'];
      const inboxFolder =
        restoredFolders.find((folder: Folder) => {
          const folderName = (folder.displayName || folder.name || folder.label || folder.id || '').toUpperCase();
          return preferredOrder.some((match) => folderName === match);
        }) || restoredFolders[0];

      if (inboxFolder) {
        const inboxId = inboxFolder.id || inboxFolder.name || inboxFolder.label;
        if (inboxId) {
          dispatch(setSelectedFolderId(inboxId));
          localStorage.setItem(`${provider}SelectedFolder`, inboxId);
        }
      }
    }

    const savedEmails = localStorage.getItem(`${provider}Emails`);
    if (savedEmails) {
      try {
        dispatch(setEmails(JSON.parse(savedEmails)));
      } catch (e) {
        console.error('Error restoring emails:', e);
      }
    } else if (provider === 'imap') {
      dispatch(setEmails([]));
    }

    if (provider === 'outlook') {
      const savedAllEmails = localStorage.getItem('outlookAllEmails');
      if (savedAllEmails) {
        try {
          const parsed = JSON.parse(savedAllEmails);
          dispatch(setAllEmails(parsed));
          if (parsed.length > 0) {
            dispatch(setEmailSource('manual'));
          }
        } catch (e) {
          console.error('Error restoring all emails:', e);
        }
      }

      const savedRealTimeEmails = localStorage.getItem('outlookRealTimeEmails');
      if (savedRealTimeEmails) {
        try {
          dispatch(setRealTimeEmails(JSON.parse(savedRealTimeEmails)));
        } catch (e) {
          console.error('Error restoring real-time emails:', e);
        }
      }
    }

    // eslint-disable-next-line react-hooks/exhaustive-deps -- omit selectedFolderId; same behavior as in-page restore effect
  }, [userId, dispatch, provider, searchParams]);
}
