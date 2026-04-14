'use client';

import { useCallback, type MutableRefObject } from 'react';
import type { AppDispatch } from '@/store';
import {
  setSelectedFolderId,
  setEmails,
  setRealTimeEmails,
  setAllEmails,
  setEmailSource,
  setIsRealTimeMode,
  resetPagination,
} from '@/store/mailSlice';
import type { MailItem, Provider } from '../types';

export function useFolderListFolderChange(
  dispatch: AppDispatch,
  mailProvider: Provider,
  pageTokenCacheRef: MutableRefObject<Map<number, string | null>>,
  pageEmailsCacheRef: MutableRefObject<Map<number, MailItem[]>>
) {
  return useCallback(
    (folderId: string) => {
      dispatch(setSelectedFolderId(folderId));
      dispatch(setEmails([]));
      dispatch(setRealTimeEmails([]));
      dispatch(setAllEmails([]));
      dispatch(setEmailSource('none'));
      dispatch(setIsRealTimeMode(false));
      dispatch(resetPagination());

      pageTokenCacheRef.current.clear();
      pageEmailsCacheRef.current.clear();

      if (mailProvider === 'outlook') {
        localStorage.setItem('outlookSelectedFolder', folderId);
        localStorage.removeItem('outlookEmails');
        localStorage.removeItem('outlookAllEmails');
        localStorage.removeItem('outlookRealTimeEmails');
      } else if (mailProvider === 'imap') {
        if (folderId) localStorage.setItem('imapSelectedFolder', folderId);
      } else {
        if (folderId) {
          localStorage.setItem('gmailSelectedFolder', folderId);
        }
        localStorage.removeItem('gmailEmails');
        localStorage.removeItem('gmailNextPageToken');
      }
    },
    [dispatch, mailProvider, pageTokenCacheRef, pageEmailsCacheRef]
  );
}
