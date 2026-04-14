// Provider integrations page logic – Gmail / Outlook / IMAP connect (NO JSX)
import { useState, useEffect, useCallback } from 'react';
import { usePathname } from 'next/navigation';
import { toast } from 'react-hot-toast';
import { useAuthContext } from '@/contexts/AuthContext';
import type { GmailCredentials, OutlookCredentials } from '@/store/integrationsSlice';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { fetchIntegrationStatusThunk } from '@/store/integrationStatusSlice';
import { startGmailOAuth } from '@/services/gmailIntegration';
import { saveOutlookCredentials } from '@/services/outlookIntegration';
import { registerImapMailbox } from '@/services/imapIntegration';
import { getActiveConnectedProvider, getProviderLabel, type MailProvider } from '@/libs/utils/providerConnection';
import type {
  ImapCredentials,
  MailboxFolderSettingsSessionState,
  UseIntegrationsPageReturn,
} from '../types';
import { useIntegrationsDisconnectFlow } from '../molecules/useIntegrationsDisconnectFlow';

const FOLDER_SETTINGS_AFTER_CONNECT_HINT =
  'Choose your import and archive folders below. You can change these later from this page when the provider is connected.';

export const useIntegrationsPage = (): UseIntegrationsPageReturn => {
  const pathname = usePathname();
  const isOrganizationSettingsRoute = pathname === '/organization-settings';
  const showProviderSwitchBanner = !isOrganizationSettingsRoute;
  const forceShowAllProviders = isOrganizationSettingsRoute;

  const { user } = useAuthContext();
  const dispatch = useAppDispatch();
  const integrationStatus = useAppSelector((state) => state.integrationStatus);

  const [showGmailForm, setShowGmailForm] = useState(false);
  const [showGmailConnect, setShowGmailConnect] = useState(false);
  const [gmailCredentials, setGmailCredentialsState] = useState<GmailCredentials>({
    clientId: '',
    clientSecret: '',
    email: '',
  });

  const [showOutlookForm, setShowOutlookForm] = useState(false);
  const [outlookCredentials, setOutlookCredentialsState] = useState<OutlookCredentials>({
    clientId: '',
    clientSecret: '',
    tenantId: '',
    userEmail: '',
  });

  const [showImapForm, setShowImapForm] = useState(false);
  const [imapCredentials, setImapCredentialsState] = useState<ImapCredentials>({
    mailboxEmail: '',
    imapHost: '',
    imapPort: 993,
    imapUsername: '',
    imapPassword: '',
  });

  const [isLoading, setIsLoading] = useState(false);
  const [mailboxFolderSettingsSession, setMailboxFolderSettingsSession] =
    useState<MailboxFolderSettingsSessionState | null>(null);
  const activeConnectedProvider = getActiveConnectedProvider(integrationStatus);

  const {
    disconnectActiveProvider,
    showDisconnectConfirmModal,
    openDisconnectConfirmModal,
    closeDisconnectConfirmModal,
    confirmDisconnectActiveProvider,
    isDisconnecting,
  } = useIntegrationsDisconnectFlow(dispatch, activeConnectedProvider);

  const closeMailboxFolderSettings = useCallback(() => {
    setMailboxFolderSettingsSession(null);
  }, []);

  const openMailboxFolderSettings = useCallback(
    (provider: MailProvider, userEmail: string, successBanner: string | null) => {
      const email = userEmail?.trim();
      if (!email) {
        toast.error('Mailbox email is not available. Try refreshing the page.');
        return;
      }
      setMailboxFolderSettingsSession({ provider, userEmail: email, successBanner });
    },
    []
  );

  const isConnectBlocked = (targetProvider: MailProvider) => {
    if (!activeConnectedProvider || activeConnectedProvider === targetProvider) return false;
    toast.error(
      `Only one provider can be connected. Disconnect ${getProviderLabel(activeConnectedProvider)} first.`
    );
    return true;
  };

  useEffect(() => {
    const urlParams = new URLSearchParams(window.location.search);
    const error = urlParams.get('error');
    if (error) {
      toast.error(`Gmail connection failed: ${error}`);
      window.history.replaceState({}, document.title, window.location.pathname);
    } else if (urlParams.get('code')) {
      window.history.replaceState({}, document.title, window.location.pathname);
    }
  }, []);

  useEffect(() => {
    if (showOutlookForm && user?.id) {
      setOutlookCredentialsState((prev) => ({
        ...prev,
        userEmail: integrationStatus.emails.outlook || '',
      }));
    }
  }, [showOutlookForm, user?.id, integrationStatus.emails.outlook]);

  useEffect(() => {
    if (showImapForm && user?.id) {
      setImapCredentialsState((prev) => ({
        ...prev,
        mailboxEmail: prev.mailboxEmail || integrationStatus.emails.imap || '',
      }));
    }
  }, [showImapForm, user?.id, integrationStatus.emails.imap]);

  const handleGmailConnect = async () => {
    if (isConnectBlocked('gmail')) return;
    if (integrationStatus.gmailConnected) {
      const email = integrationStatus.emails.gmail;
      if (email) {
        openMailboxFolderSettings('gmail', email, null);
      } else {
        toast.error('Gmail is connected but no mailbox email is on file. Refresh and try again.');
      }
      return;
    }
    await startGmailOAuth();
  };

  const handleGmailSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    handleGmailConnect();
  };

  const handleGmailCancel = () => {
    setShowGmailForm(false);
    setShowGmailConnect(false);
    setGmailCredentialsState({ clientId: '', clientSecret: '', email: '' });
  };

  const handleGmailAccountConnect = () => handleGmailConnect();
  const handleBackToIntegrations = () => { setShowGmailConnect(false); setShowGmailForm(false); };

  const handleOutlookConnect = () => {
    if (isConnectBlocked('outlook')) return;
    if (integrationStatus.outlookConnected) {
      const email = integrationStatus.emails.outlook;
      if (email) {
        openMailboxFolderSettings('outlook', email, null);
      } else {
        toast.error('Outlook is connected but no mailbox email is on file. Refresh and try again.');
      }
      return;
    }
    setShowOutlookForm(true);
  };

  const handleOutlookSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsLoading(true);
    const mailboxForFolders = outlookCredentials.userEmail.trim();
    try {
      if (isConnectBlocked('outlook')) return;
      await saveOutlookCredentials({
        clientId: outlookCredentials.clientId,
        clientSecret: outlookCredentials.clientSecret,
        tenantId: outlookCredentials.tenantId,
        userEmail: outlookCredentials.userEmail,
      });
      toast.success('Outlook connected successfully.');
      setShowOutlookForm(false);
      setOutlookCredentialsState({ clientId: '', clientSecret: '', tenantId: '', userEmail: '' });
      await dispatch(fetchIntegrationStatusThunk()).unwrap();
      openMailboxFolderSettings('outlook', mailboxForFolders, FOLDER_SETTINGS_AFTER_CONNECT_HINT);
    } catch (error: unknown) {
      const message = error instanceof Error ? error.message : 'Failed to save credentials';
      toast.error(message, { duration: 3000 });
    } finally {
      setIsLoading(false);
    }
  };

  const handleOutlookCancel = () => {
    setShowOutlookForm(false);
    setOutlookCredentialsState({ clientId: '', clientSecret: '', tenantId: '', userEmail: '' });
  };

  const handleImapConnect = () => {
    if (isConnectBlocked('imap')) return;
    if (!user?.id) { toast.error('Please log in to connect Exchange Server'); return; }
    if (integrationStatus.imapConnected) {
      const email = integrationStatus.emails.imap;
      if (email) {
        openMailboxFolderSettings('imap', email, null);
      } else {
        toast.error('Exchange Server is connected but no mailbox email is on file. Refresh and try again.');
      }
      return;
    }
    setShowImapForm(true);
  };

  const handleImapSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!user?.id) return;
    setIsLoading(true);
    const mailboxForFolders = imapCredentials.mailboxEmail.trim();
    try {
      if (isConnectBlocked('imap')) return;
      await registerImapMailbox({
        mailboxEmail: imapCredentials.mailboxEmail,
        imapHost: imapCredentials.imapHost,
        imapPort: 993,
        imapUsername: imapCredentials.mailboxEmail,
        imapPassword: imapCredentials.imapPassword,
      });
      toast.success('Exchange Server connected successfully.');
      setShowImapForm(false);
      setImapCredentialsState({ mailboxEmail: '', imapHost: '', imapPort: 993, imapUsername: '', imapPassword: '' });
      await dispatch(fetchIntegrationStatusThunk()).unwrap();
      openMailboxFolderSettings('imap', mailboxForFolders, FOLDER_SETTINGS_AFTER_CONNECT_HINT);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Failed to register mailbox';
      toast.error(message, { duration: 3000 });
    } finally {
      setIsLoading(false);
    }
  };

  const handleImapCancel = () => {
    setShowImapForm(false);
    setImapCredentialsState({ mailboxEmail: '', imapHost: '', imapPort: 993, imapUsername: '', imapPassword: '' });
  };

  const notifyMailboxFolderSettingsSaved = useCallback(() => {
    toast.success('Folder settings saved.');
  }, []);

  return {
    gmailConnected: integrationStatus.gmailConnected,
    outlookConnected: integrationStatus.outlookConnected,
    imapConnected: integrationStatus.imapConnected,
    activeConnectedProvider,
    showProviderSwitchBanner,
    forceShowAllProviders,
    gmailEmail: integrationStatus.emails.gmail,
    outlookEmail: integrationStatus.emails.outlook,
    imapEmail: integrationStatus.emails.imap,
    showGmailForm, showGmailConnect, gmailCredentials,
    showOutlookForm, outlookCredentials,
    showImapForm, imapCredentials,
    isLoading: isLoading || isDisconnecting,
    handleGmailConnect, handleGmailSubmit, handleGmailCancel,
    handleGmailAccountConnect, handleBackToIntegrations,
    handleOutlookConnect, handleOutlookSubmit, handleOutlookCancel,
    handleImapConnect, handleImapSubmit, handleImapCancel,
    handleDisconnectActiveProvider: disconnectActiveProvider,
    showDisconnectConfirmModal,
    openDisconnectConfirmModal,
    closeDisconnectConfirmModal,
    confirmDisconnectActiveProvider,
    setImapCredentials: (c) => setImapCredentialsState((p) => ({ ...p, ...c })),
    setGmailCredentials: (c) => setGmailCredentialsState((p) => ({ ...p, ...c })),
    setOutlookCredentials: (c) => setOutlookCredentialsState((p) => ({ ...p, ...c })),
    mailboxFolderSettingsSession,
    closeMailboxFolderSettings,
    notifyMailboxFolderSettingsSaved,
  };
};
