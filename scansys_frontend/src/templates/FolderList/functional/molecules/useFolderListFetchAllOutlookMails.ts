'use client';

import { useCallback } from 'react';
import { toast } from 'react-hot-toast';
import type { AppDispatch } from '@/store';
import { setAllEmails, setEmailSource, setIsFetchingAll } from '@/store/mailSlice';
import { fetchAllOutlookEmailsThunk } from '@/store/features/outlook/outlookSlice';

/** Fetches every Outlook message for the scoped mailbox (manual / “fetch all” mode). */
export function useFolderListFetchAllOutlookMails(
  dispatch: AppDispatch,
  scopedMailboxEmail: string
) {
  return useCallback(async () => {
    try {
      dispatch(setIsFetchingAll(true));

      if (!scopedMailboxEmail) {
        toast.error('Scoped mailbox email is not available. Please switch administration again.');
        return;
      }

      const emails = await dispatch(
        fetchAllOutlookEmailsThunk(scopedMailboxEmail)
      ).unwrap();
      dispatch(setAllEmails(emails));
      dispatch(setEmailSource('manual'));
    } catch (e: unknown) {
      const error = e as Error;
      console.error('Fetch all emails error:', error);
      toast.error(error?.message || 'Failed to fetch emails');
    } finally {
      dispatch(setIsFetchingAll(false));
    }
  }, [dispatch, scopedMailboxEmail]);
}
