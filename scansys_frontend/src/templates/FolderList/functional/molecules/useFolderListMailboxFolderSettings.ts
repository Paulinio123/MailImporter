'use client';

import { useCallback, useEffect, useState, type MutableRefObject } from 'react';
import type { ReadonlyURLSearchParams } from 'next/navigation';
import type { AppDispatch } from '@/store';
import { setSelectedFolderId } from '@/store/mailSlice';
import {
  getMailboxFolderSettings,
  type MailboxFolderSettings,
} from '@/services/mailboxFolderSettingsApi';
import type { Provider } from '../types';

export interface UseFolderListMailboxFolderSettingsParams {
  user: { scopedUserEmail?: string | null } | null | undefined;
  scopedMailboxEmail: string;
  searchParams: ReadonlyURLSearchParams;
  urlProvider: Provider;
  mailProvider: Provider;
  dispatch: AppDispatch;
  handleFetchMailsRef: MutableRefObject<(folderId?: string) => Promise<void>>;
  setShowMailboxFolderSettingsModal: (open: boolean) => void;
}

export interface UseFolderListMailboxFolderSettingsReturn {
  mailboxUserEmail: string | null;
  setMailboxUserEmail: (email: string | null) => void;
  mailboxFolderSettings: MailboxFolderSettings | null;
  refreshMailboxFolderSettings: () => Promise<void>;
  handleFolderSettingsSaved: (
    importFolderId: string,
    processedFolderId: string
  ) => Promise<void>;
}

/** Resolves mailbox user email, opens folder-settings from URL, loads saved folder settings. */
export function useFolderListMailboxFolderSettings({
  user,
  scopedMailboxEmail,
  searchParams,
  urlProvider,
  mailProvider,
  dispatch,
  handleFetchMailsRef,
  setShowMailboxFolderSettingsModal,
}: UseFolderListMailboxFolderSettingsParams): UseFolderListMailboxFolderSettingsReturn {
  const [mailboxUserEmail, setMailboxUserEmail] = useState<string | null>(null);
  const [mailboxFolderSettings, setMailboxFolderSettings] =
    useState<MailboxFolderSettings | null>(null);

  useEffect(() => {
    if (!user) {
      setMailboxUserEmail(null);
      return;
    }
    setMailboxUserEmail(scopedMailboxEmail || null);
  }, [scopedMailboxEmail, user]);

  useEffect(() => {
    const hasFlag = () => {
      const fromSearchParams = searchParams.get('showFolderSettings');
      const fromWindow =
        typeof window !== 'undefined'
          ? new URLSearchParams(window.location.search).get('showFolderSettings')
          : null;
      return fromSearchParams === '1' || fromWindow === '1';
    };

    if (!hasFlag()) return;
    if (!mailboxUserEmail) return;
    setShowMailboxFolderSettingsModal(true);
    if (typeof window !== 'undefined') {
      const params = new URLSearchParams(window.location.search);
      params.delete('showFolderSettings');
      const qs = params.toString();
      const cleanUrl = qs ? `${window.location.pathname}?${qs}` : window.location.pathname;
      window.history.replaceState({}, document.title, cleanUrl);
    }
  }, [searchParams, mailboxUserEmail, mailProvider, setShowMailboxFolderSettingsModal]);

  const refreshMailboxFolderSettings = useCallback(async () => {
    if (!mailboxUserEmail) return;
    try {
      const settings = await getMailboxFolderSettings(urlProvider, mailboxUserEmail);
      setMailboxFolderSettings(settings);
    } catch (e) {
      console.error('Failed to load mailbox folder settings:', e);
      setMailboxFolderSettings(null);
    }
  }, [urlProvider, mailboxUserEmail]);

  useEffect(() => {
    if (!mailboxUserEmail) return;
    void refreshMailboxFolderSettings();
  }, [mailboxUserEmail, refreshMailboxFolderSettings]);

  const handleFolderSettingsSaved = useCallback(
    async (importFolderId: string, processedFolderId: string) => {
      setMailboxFolderSettings({ importFolderId, processedFolderId });
      dispatch(setSelectedFolderId(importFolderId));
      if (typeof window !== 'undefined') {
        if (mailProvider === 'gmail') {
          localStorage.setItem('gmailSelectedFolder', importFolderId);
        } else if (mailProvider === 'outlook') {
          localStorage.setItem('outlookSelectedFolder', importFolderId);
        } else if (mailProvider === 'imap') {
          localStorage.setItem('imapSelectedFolder', importFolderId);
        }
      }
      await refreshMailboxFolderSettings();
      setTimeout(() => void handleFetchMailsRef.current(importFolderId), 100);
    },
    [dispatch, mailProvider, refreshMailboxFolderSettings, handleFetchMailsRef]
  );

  return {
    mailboxUserEmail,
    setMailboxUserEmail,
    mailboxFolderSettings,
    refreshMailboxFolderSettings,
    handleFolderSettingsSaved,
  };
}
