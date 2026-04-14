'use client';

import { useCallback, type MutableRefObject } from 'react';
import { toast } from 'react-hot-toast';
import type { AppDispatch } from '@/store';
import {
  setError,
  setFolders,
  setIsLoading,
  setSelectedFolderId,
} from '@/store/mailSlice';
import { fetchGmailFoldersThunk } from '@/store/features/gmail/gmailSlice';
import { fetchOutlookFoldersThunk } from '@/store/features/outlook/outlookSlice';
import { fetchImapFoldersThunk } from '@/store/features/imap/imapSlice';
import { getMailboxFolderSettings } from '@/services/mailboxFolderSettingsApi';
import type { Folder } from '../types';

export interface UseFolderListProviderFoldersParams {
  dispatch: AppDispatch;
  ensureValidGmailToken: () => Promise<string | null>;
  scopedMailboxEmail: string;
  userId: string | undefined;
  handleFetchMailsRef: MutableRefObject<(folderId?: string) => Promise<void>>;
  hasAutoSelectedImportFolderRef: MutableRefObject<string | false>;
  hasAutoFetchedFoldersRef: MutableRefObject<string | false>;
  setShowGmailModal: (open: boolean) => void;
}

export interface UseFolderListProviderFoldersReturn {
  handleGetGmailFolders: () => Promise<void>;
  handleGetOutlookFolders: () => Promise<void>;
  handleGetImapFolders: () => Promise<void>;
}

/** Fetches folder lists per provider, picks import/INBOX, then triggers email fetch via ref. */
export function useFolderListProviderFolders({
  dispatch,
  ensureValidGmailToken,
  scopedMailboxEmail,
  userId,
  handleFetchMailsRef,
  hasAutoSelectedImportFolderRef,
  hasAutoFetchedFoldersRef,
  setShowGmailModal,
}: UseFolderListProviderFoldersParams): UseFolderListProviderFoldersReturn {
  const handleGetGmailFolders = useCallback(async () => {
    try {
      dispatch(setIsLoading(true));
      dispatch(setError(undefined));

      // Get connected email from localStorage (set after OAuth callback)
      if (!userId) {
        toast.error('Please log in to fetch Gmail folders');
        dispatch(setIsLoading(false));
        return;
      }
      if (!scopedMailboxEmail) {
        toast.error('Scoped mailbox email is not available. Please switch administration again.');
        dispatch(setIsLoading(false));
        return;
      }

      // Ensure we have a valid access token (refresh if needed)
      const accessToken = await ensureValidGmailToken();
      if (!accessToken) {
        // Token refresh failed - ask user to reconnect Gmail
        dispatch(setIsLoading(false));
        setShowGmailModal(true);
        return;
      }

      const [folders, savedSettings] = await Promise.all([
        dispatch(fetchGmailFoldersThunk({ email: scopedMailboxEmail, accessToken })).unwrap(),
        getMailboxFolderSettings('gmail', scopedMailboxEmail).catch(() => null),
      ]);
      dispatch(setFolders(folders));

      const configuredImportFolderId = savedSettings?.importFolderId ?? null;

      let targetFolder: Folder | undefined;
      if (configuredImportFolderId) {
        targetFolder = folders.find(
          (f: Folder) => f.id === configuredImportFolderId || f.name === configuredImportFolderId
        );
      }
      if (!targetFolder) {
        targetFolder =
          folders.find(
            (f: Folder) =>
              (f.name || f.id || '').toUpperCase() === 'INBOX' ||
              (f.label || '').toUpperCase() === 'INBOX'
          ) ?? folders[0];
      }

      if (targetFolder) {
        const folderId = targetFolder.id || targetFolder.name || targetFolder.label;
        if (folderId) {
          // Mark import-folder fetch as handled so the settings useEffect doesn't double-fetch
          hasAutoSelectedImportFolderRef.current = `import-gmail-${userId}`;
          dispatch(setSelectedFolderId(folderId));
          localStorage.setItem('gmailSelectedFolder', folderId);
          setTimeout(() => void handleFetchMailsRef.current(folderId), 300);
        }
      }
    } catch (e: unknown) {
      const error = e as Error;
      console.error('Error fetching Gmail folders:', error);
      dispatch(setError(error?.message || 'Something went wrong'));
      toast.error(error?.message || 'Failed to fetch Gmail folders', { duration: 3000 });
    } finally {
      dispatch(setIsLoading(false));
    }
  }, [
    dispatch,
    ensureValidGmailToken,
    scopedMailboxEmail,
    userId,
    handleFetchMailsRef,
    hasAutoSelectedImportFolderRef,
    setShowGmailModal,
  ]);

  const handleGetOutlookFolders = useCallback(async () => {
    try {
      dispatch(setIsLoading(true));
      dispatch(setError(undefined));

      if (!scopedMailboxEmail) {
        toast.error('Scoped mailbox email is not available. Please switch administration again.');
        return;
      }

      // Clear cached folders to force fresh fetch
      localStorage.removeItem('outlookFolders');

      const [folders, savedSettings] = await Promise.all([
        dispatch(fetchOutlookFoldersThunk(scopedMailboxEmail)).unwrap(),
        getMailboxFolderSettings('outlook', scopedMailboxEmail).catch(() => null),
      ]);
      dispatch(setFolders(folders));
      hasAutoFetchedFoldersRef.current = `outlook-folders-${userId}`;

      const configuredImportFolderId = savedSettings?.importFolderId ?? null;

      let targetFolder: Folder | undefined;
      if (configuredImportFolderId) {
        targetFolder = folders.find((f: Folder) => f.id === configuredImportFolderId);
      }
      if (!targetFolder) {
        const preferredOrder = ['INBOX', 'Inbox'];
        targetFolder =
          folders.find((folder: Folder) =>
            preferredOrder.some(
              (match) =>
                (folder.displayName || folder.name || folder.label || '').toUpperCase() ===
                match.toUpperCase()
            )
          ) ?? folders[0];
      }

      if (targetFolder) {
        if (!targetFolder.id) {
          console.error('Outlook folder missing id field:', targetFolder);
          toast.error('Selected folder is missing required ID. Please select a different folder.');
          return;
        }

        const folderId = targetFolder.id;
        // Mark import-folder fetch as handled so the settings useEffect doesn't double-fetch
        hasAutoSelectedImportFolderRef.current = `import-outlook-${userId}`;
        dispatch(setSelectedFolderId(folderId));
        localStorage.setItem('outlookSelectedFolder', folderId);

        setTimeout(() => {
          void handleFetchMailsRef.current(folderId);
        }, 300);
      }
    } catch (e: unknown) {
      const error = e as Error;
      console.error('Error fetching Outlook folders:', error);
      hasAutoFetchedFoldersRef.current = false;
      dispatch(setError(error?.message || 'Something went wrong'));
      toast.error(error?.message || 'Failed to fetch Outlook folders', { duration: 3000 });
    } finally {
      dispatch(setIsLoading(false));
    }
  }, [
    dispatch,
    scopedMailboxEmail,
    userId,
    handleFetchMailsRef,
    hasAutoFetchedFoldersRef,
    hasAutoSelectedImportFolderRef,
  ]);

  const handleGetImapFolders = useCallback(async () => {
    try {
      dispatch(setIsLoading(true));
      dispatch(setError(undefined));

      if (!scopedMailboxEmail) {
        toast.error('Scoped mailbox email is not available. Please switch administration again.');
        dispatch(setIsLoading(false));
        return;
      }

      // Run folders + settings in parallel to cut total wait time
      const [folders, savedSettings] = await Promise.all([
        dispatch(fetchImapFoldersThunk(scopedMailboxEmail)).unwrap(),
        getMailboxFolderSettings('imap', scopedMailboxEmail).catch(() => null),
      ]);
      dispatch(setFolders(folders));

      const configuredImportFolderId = savedSettings?.importFolderId ?? null;

      // Prefer configured import folder; fall back to INBOX or first folder
      const preferredOrder = ['INBOX', 'Inbox'];
      let targetFolder: Folder | undefined;

      if (configuredImportFolderId) {
        targetFolder = folders.find((f: Folder) => f.id === configuredImportFolderId);
      }
      if (!targetFolder) {
        targetFolder =
          folders.find((f: Folder) =>
            preferredOrder.some(
              (match) => (f.displayName || f.name || f.id || '').toUpperCase() === match.toUpperCase()
            )
          ) || folders[0];
      }

      if (targetFolder?.id) {
        // Mark import-folder fetch as handled so the settings useEffect doesn't double-fetch
        hasAutoSelectedImportFolderRef.current = `import-imap-${userId}`;
        dispatch(setSelectedFolderId(targetFolder.id));
        localStorage.setItem('imapSelectedFolder', targetFolder.id);
        // Only auto-fetch emails when NOT showing the folder-settings modal
        // (if showFolderSettings=1 is in URL the user still needs to pick folders)
        const hasSetupFlag =
          typeof window !== 'undefined'
            ? new URLSearchParams(window.location.search).get('showFolderSettings') === '1'
            : false;
        if (!hasSetupFlag) {
          setTimeout(() => void handleFetchMailsRef.current(targetFolder!.id), 300);
        }
      }
    } catch (e: unknown) {
      const error = e as Error;
      console.error('Error fetching IMAP folders:', error);
      dispatch(setError(error?.message || 'Something went wrong'));
      toast.error(error?.message || 'Failed to fetch IMAP folders', { duration: 3000 });
    } finally {
      dispatch(setIsLoading(false));
    }
  }, [dispatch, userId, scopedMailboxEmail, handleFetchMailsRef, hasAutoSelectedImportFolderRef]);

  return {
    handleGetGmailFolders,
    handleGetOutlookFolders,
    handleGetImapFolders,
  };
}
