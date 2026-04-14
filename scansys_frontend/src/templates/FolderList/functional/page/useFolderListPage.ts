/**
 * Folder-list page controller: composes feature hooks in dependency order.
 *
 * Order (why it matters):
 * 1. Params + lifecycle + restore — URL/provider sync before mailbox + fetch.
 * 2. Mailbox folder settings — state consumed by fetch + import-folder effect.
 * 3. `useFolderListFetchMails` — assigns `handleFetchMailsRef` during render for timeouts/OAuth.
 * 4. Import-folder auto-fetch — runs after ref is wired.
 * 5. Provider folders + Gmail OAuth callback — OAuth needs `handleGetGmailFolders`.
 * 6. Auto-fetch folders/emails — depends on folder handlers + `handleFetchMails`.
 * 7. UI handlers, attachment download, folder change, top count + refetch.
 * 8. Folder select model + action options — derived UI state last.
 *
 * Redux holds mail listing state (provider, folders, emails, tokens); local React state holds
 * modals and non-persisted UI. See `mailSlice.ts` module comment for details.
 */
"use client";

import { useRef, useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { useAuthContext } from '@/contexts/AuthContext';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { useHeaderSectionActionSelect } from "../molecules/useHeaderSectionActionSelect";
import { useFolderListGmailTokens } from '../molecules/useFolderListGmailTokens';
import { useFolderListGmailOAuthCallback } from '../molecules/useFolderListGmailOAuthCallback';
import { useFolderListFetchMails } from '../molecules/useFolderListFetchMails';
import { useFolderListProviderFolders } from '../molecules/useFolderListProviderFolders';
import { useFolderListDownloadAttachment } from '../molecules/useFolderListDownloadAttachment';
import { useFolderListMailboxFolderSettings } from '../molecules/useFolderListMailboxFolderSettings';
import { useFolderListRestoreMailState } from '../molecules/useFolderListRestoreMailState';
import { useFolderListImportFolderAutoFetch } from '../molecules/useFolderListImportFolderAutoFetch';
import { useFolderListAutoFetch } from '../molecules/useFolderListAutoFetch';
import { useFolderListFetchAllOutlookMails } from '../molecules/useFolderListFetchAllOutlookMails';
import { useFolderListProviderLifecycleEffects } from '../molecules/useFolderListProviderLifecycleEffects';
import { useFolderListMailActionOptions } from '../molecules/useFolderListMailActionOptions';
import { useFolderListRefetchOnTopCountChange } from '../molecules/useFolderListRefetchOnTopCountChange';
import { useFolderListMailUiHandlers } from '../molecules/useFolderListMailUiHandlers';
import { useFolderListFolderChange } from '../molecules/useFolderListFolderChange';
import { useFolderListPageParams } from '../molecules/useFolderListPageParams';
import { useFolderListFolderSelectModel } from '../molecules/useFolderListFolderSelectModel';
import { useFolderListTopCountChange } from '../molecules/useFolderListTopCountChange';
import type { MailItem, UseFolderListPageReturn } from '../types';

export const useFolderListPage = (): UseFolderListPageReturn => {
  const router = useRouter();
  const searchParams = useSearchParams();
  const { user } = useAuthContext();
  const dispatch = useAppDispatch();

  const { apiBaseUrl, scopedMailboxEmail, urlProvider } = useFolderListPageParams(
    searchParams,
    user?.scopedUserEmail
  );

  const mailState = useAppSelector((state) => state.mail);
  const { ensureValidGmailToken } = useFolderListGmailTokens(
    dispatch,
    apiBaseUrl,
    user?.id,
    mailState.gmailAccessToken,
    mailState.gmailTokenExpiry
  );
  const integrationStatus = useAppSelector((state) => state.integrationStatus);

  const [showGmailModal, setShowGmailModal] = useState(false);
  const [isGmailConnecting, setIsGmailConnecting] = useState(false);
  const [showMailboxFolderSettingsModal, setShowMailboxFolderSettingsModal] = useState(false);
  const { actionSelection: headerActionSelection, handleActionSelection: onHeaderActionSelection } =
    useHeaderSectionActionSelect();
  const processedOAuthCodeRef = useRef<string | null>(null);
  const lastAutoOpenedConnectRef = useRef<string | null>(null);

  const hasRestoredStateRef = useRef<string | false>(false);
  const hasAutoFetchedFoldersRef = useRef<string | false>(false);
  const lastFetchedKeyRef = useRef<string | null>(null);
  const hasAutoFetchedEmailsRef = useRef<string | false>(false);
  const handleFetchMailsRef = useRef<(folderId?: string) => Promise<void>>(() => Promise.resolve());
  const hasAutoSelectedImportFolderRef = useRef<string | false>(false);

  const pageTokenCacheRef = useRef<Map<number, string | null>>(new Map());
  const pageEmailsCacheRef = useRef<Map<number, MailItem[]>>(new Map());

  const handleFetchAllMails = useFolderListFetchAllOutlookMails(dispatch, scopedMailboxEmail);

  useFolderListProviderLifecycleEffects({
    userId: user?.id,
    searchParams,
    mailProvider: mailState.provider,
    dispatch,
    gmailConnected: integrationStatus.gmailConnected,
    outlookConnected: integrationStatus.outlookConnected,
    imapConnected: integrationStatus.imapConnected,
    setShowGmailModal,
    hasRestoredStateRef,
    hasAutoFetchedFoldersRef,
    hasAutoFetchedEmailsRef,
    hasAutoSelectedImportFolderRef,
    lastFetchedKeyRef,
    lastAutoOpenedConnectRef,
  });

  useFolderListRestoreMailState({
    userId: user?.id,
    dispatch,
    provider: mailState.provider,
    selectedFolderId: mailState.selectedFolderId,
    searchParams,
    hasRestoredStateRef,
  });

  const {
    mailboxUserEmail,
    setMailboxUserEmail,
    mailboxFolderSettings,
    refreshMailboxFolderSettings,
    handleFolderSettingsSaved,
  } = useFolderListMailboxFolderSettings({
    user,
    scopedMailboxEmail,
    searchParams,
    urlProvider,
    mailProvider: mailState.provider,
    dispatch,
    handleFetchMailsRef,
    setShowMailboxFolderSettingsModal,
  });

  const handleFetchMails = useFolderListFetchMails({
    dispatch,
    mailStateSlice: {
      provider: mailState.provider,
      selectedFolderId: mailState.selectedFolderId,
      topCount: mailState.topCount,
      isRealTimeMode: mailState.isRealTimeMode,
    },
    lastFetchedKeyRef,
    handleFetchMailsRef,
    ensureValidGmailToken,
    scopedMailboxEmail,
    mailboxFolderSettings,
    mailboxUserEmail,
  });

  useFolderListImportFolderAutoFetch({
    importFolderId: mailboxFolderSettings?.importFolderId ?? undefined,
    mailboxUserEmail,
    userId: user?.id,
    urlProvider,
    mailSelectedFolderId: mailState.selectedFolderId,
    mailIsLoading: mailState.isLoading,
    mailIsFetchingEmails: mailState.isFetchingEmails,
    dispatch,
    handleFetchMailsRef,
    hasAutoSelectedImportFolderRef,
  });

  const { handleGetGmailFolders, handleGetOutlookFolders, handleGetImapFolders } =
    useFolderListProviderFolders({
      dispatch,
      ensureValidGmailToken,
      scopedMailboxEmail,
      userId: user?.id,
      handleFetchMailsRef,
      hasAutoSelectedImportFolderRef,
      hasAutoFetchedFoldersRef,
      setShowGmailModal,
    });

  useFolderListGmailOAuthCallback({
    apiBaseUrl,
    dispatch,
    userId: user?.id,
    processedOAuthCodeRef,
    setMailboxUserEmail,
    setShowMailboxFolderSettingsModal,
    handleGetGmailFolders,
    imapIntegrationEmail: integrationStatus.emails.imap,
    outlookIntegrationEmail: integrationStatus.emails.outlook,
  });

  useFolderListAutoFetch({
    urlProvider,
    userId: user?.id,
    scopedMailboxEmail,
    mailFoldersLength: mailState.folders.length,
    mailProvider: mailState.provider,
    mailIsLoading: mailState.isLoading,
    mailEmailsLength: mailState.emails.length,
    mailIsFetchingEmails: mailState.isFetchingEmails,
    mailSelectedFolderId: mailState.selectedFolderId,
    hasAutoFetchedFoldersRef,
    hasAutoFetchedEmailsRef,
    handleGetOutlookFolders,
    handleGetGmailFolders,
    handleGetImapFolders,
    handleFetchMails,
  });

  const {
    handleRealTimeMode,
    handleStopRealTime,
    handleEmailClick,
    handleGmailConnect,
    handleGmailModalCancel,
  } = useFolderListMailUiHandlers(dispatch, mailState.provider, setIsGmailConnecting, setShowGmailModal);

  const { handleDownloadAttachment } = useFolderListDownloadAttachment({
    apiBaseUrl,
    scopedMailboxEmail,
    provider: mailState.provider,
    selectedFolderId: mailState.selectedFolderId,
    selectedEmail: mailState.selectedEmail,
  });

  const handleFolderChange = useFolderListFolderChange(
    dispatch,
    mailState.provider,
    pageTokenCacheRef,
    pageEmailsCacheRef
  );

  const handleTopCountChange = useFolderListTopCountChange(dispatch);

  useFolderListRefetchOnTopCountChange({
    userToken: user?.token,
    selectedFolderId: mailState.selectedFolderId,
    isRealTimeMode: mailState.isRealTimeMode,
    provider: mailState.provider,
    topCount: mailState.topCount,
    lastFetchedKeyRef,
    handleFetchMails,
  });

  const { providerLabel, folderOptions, selectedFolderOption } = useFolderListFolderSelectModel(
    mailState.provider,
    mailState.folders,
    mailState.selectedFolderId
  );

  const actionOptions = useFolderListMailActionOptions({
    mailProvider: mailState.provider,
    selectedFolderId: mailState.selectedFolderId,
    isRealTimeMode: mailState.isRealTimeMode,
    isFetchingEmails: mailState.isFetchingEmails,
    isFetchingAll: mailState.isFetchingAll,
    handleGetOutlookFolders,
    handleGetImapFolders,
    handleGetGmailFolders,
    handleFetchMails,
    handleFetchAllMails,
    setShowMailboxFolderSettingsModal,
    router,
  });

  return {
    handleGetGmailFolders,
    handleGetOutlookFolders,
    handleGetImapFolders,
    handleFetchMails,
    handleFetchAllMails,
    handleRealTimeMode,
    handleStopRealTime,
    handleEmailClick,
    handleDownloadAttachment,
    handleFolderChange,
    handleTopCountChange,
    handleGmailConnect,
    handleGmailModalCancel,
    mailState,
    mailboxUserEmail,
    providerLabel,
    folderOptions,
    selectedFolderOption,
    actionOptions,
    headerActionSelection,
    onHeaderActionSelection,
    showGmailModal,
    isGmailConnecting,
    showMailboxFolderSettingsModal,
    openMailboxFolderSettings: () => setShowMailboxFolderSettingsModal(true),
    closeMailboxFolderSettings: () => setShowMailboxFolderSettingsModal(false),
    refreshMailboxFolderSettings,
    handleFolderSettingsSaved,
  };
};
