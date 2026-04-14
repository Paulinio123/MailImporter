'use client';

import { useMemo } from 'react';
import type { useRouter } from 'next/navigation';
import { ROUTES } from '@/configs/urlConstants';
import {
  OUTLOOK_ACTION_CONFIGS,
  IMAP_ACTION_CONFIGS,
  GMAIL_ACTION_CONFIGS,
} from '../configs/actionConfigs';
import type { ActionSelectOption, Provider } from '../types';

export interface UseFolderListMailActionOptionsParams {
  mailProvider: Provider;
  selectedFolderId: string;
  isRealTimeMode: boolean;
  isFetchingEmails: boolean;
  isFetchingAll: boolean;
  handleGetOutlookFolders: () => Promise<void>;
  handleGetImapFolders: () => Promise<void>;
  handleGetGmailFolders: () => Promise<void>;
  handleFetchMails: (folderId?: string) => Promise<void>;
  handleFetchAllMails: () => Promise<void>;
  setShowMailboxFolderSettingsModal: (open: boolean) => void;
  router: ReturnType<typeof useRouter>;
}

/** Builds quick-action dropdown options and disabled states for the current provider. */
export function useFolderListMailActionOptions({
  mailProvider,
  selectedFolderId,
  isRealTimeMode,
  isFetchingEmails,
  isFetchingAll,
  handleGetOutlookFolders,
  handleGetImapFolders,
  handleGetGmailFolders,
  handleFetchMails,
  handleFetchAllMails,
  setShowMailboxFolderSettingsModal,
  router,
}: UseFolderListMailActionOptionsParams): ActionSelectOption[] {
  return useMemo<ActionSelectOption[]>(() => {
    const baseConfigs =
      mailProvider === 'outlook'
        ? OUTLOOK_ACTION_CONFIGS
        : mailProvider === 'imap'
          ? IMAP_ACTION_CONFIGS
          : GMAIL_ACTION_CONFIGS;

    const base: ActionSelectOption[] = baseConfigs.map((config) => {
      let action: () => void;

      switch (config.value) {
        case 'getFolders':
          action = handleGetOutlookFolders;
          break;
        case 'getImapFolders':
          action = handleGetImapFolders;
          break;
        case 'getGmailFolders':
          action = handleGetGmailFolders;
          break;
        case 'fetchMails':
          action = () => void handleFetchMails();
          break;
        case 'fetchAll':
          action = handleFetchAllMails;
          break;
        case 'folderSettings':
          action = () => setShowMailboxFolderSettingsModal(true);
          break;
        case 'backSettings':
          action = () => router.push(ROUTES.SETTINGS);
          break;
        default:
          action = () => undefined;
      }

      return {
        value: config.value,
        label: config.label,
        action,
      };
    });

    return base.map((option) => {
      if (option.value === 'startRealtime') {
        return {
          ...option,
          disabled: !selectedFolderId || isRealTimeMode,
        };
      }
      if (option.value === 'stopRealtime') {
        return {
          ...option,
          disabled: !isRealTimeMode,
        };
      }
      if (option.value === 'fetchMails') {
        return {
          ...option,
          disabled: isFetchingEmails || isRealTimeMode || !selectedFolderId,
        };
      }
      if (option.value === 'fetchAll') {
        return {
          ...option,
          disabled: isFetchingAll || mailProvider !== 'outlook',
        };
      }
      return option;
    });
  }, [
    mailProvider,
    selectedFolderId,
    isRealTimeMode,
    isFetchingEmails,
    isFetchingAll,
    handleGetOutlookFolders,
    handleGetImapFolders,
    handleGetGmailFolders,
    handleFetchMails,
    handleFetchAllMails,
    setShowMailboxFolderSettingsModal,
    router,
  ]);
}
