import type { GmailCredentials, OutlookCredentials } from '@/store/integrationsSlice';
import type { MailProvider } from '@/libs/utils/providerConnection';
import type { ImapRegisterMailboxBody } from '@/store/features/imap/ImapApi.types';

// ─── IMAP / Exchange credentials ─────────────────────────────────────────────

export type ImapCredentials = ImapRegisterMailboxBody;

/** Opens `MailboxFolderSettingsModal` on the integrations / org email step (no folder-list redirect). */
export interface MailboxFolderSettingsSessionState {
  provider: MailProvider;
  userEmail: string;
  /** Shown under “Connected successfully”; null when opening for an already-connected mailbox. */
  successBanner: string | null;
}

// ─── Hook return type ─────────────────────────────────────────────────────────

export interface UseIntegrationsPageReturn {
  // Connection status
  gmailConnected: boolean;
  outlookConnected: boolean;
  imapConnected: boolean;
  gmailEmail: string | null;
  outlookEmail: string | null;
  imapEmail: string | null;
  activeConnectedProvider: MailProvider | null;
  /** Dashboard shows switch banner; organization-settings route shows all provider cards. */
  showProviderSwitchBanner: boolean;
  forceShowAllProviders: boolean;
  // Form visibility
  showGmailForm: boolean;
  showGmailConnect: boolean;
  gmailCredentials: GmailCredentials;
  showOutlookForm: boolean;
  outlookCredentials: OutlookCredentials;
  showImapForm: boolean;
  imapCredentials: ImapCredentials;
  isLoading: boolean;
  handleGmailConnect: () => void;
  handleGmailSubmit: (e: React.FormEvent) => Promise<void>;
  handleGmailCancel: () => void;
  handleGmailAccountConnect: () => void;
  handleBackToIntegrations: () => void;
  handleOutlookConnect: () => void;
  handleOutlookSubmit: (e: React.FormEvent) => Promise<void>;
  handleOutlookCancel: () => void;
  handleImapConnect: () => void;
  handleImapSubmit: (e: React.FormEvent) => Promise<void>;
  handleImapCancel: () => void;
  handleDisconnectActiveProvider: () => Promise<void>;
  showDisconnectConfirmModal: boolean;
  openDisconnectConfirmModal: () => void;
  closeDisconnectConfirmModal: () => void;
  confirmDisconnectActiveProvider: () => Promise<void>;
  setImapCredentials: (creds: Partial<ImapCredentials>) => void;
  setGmailCredentials: (creds: Partial<GmailCredentials>) => void;
  setOutlookCredentials: (creds: Partial<OutlookCredentials>) => void;
  mailboxFolderSettingsSession: MailboxFolderSettingsSessionState | null;
  closeMailboxFolderSettings: () => void;
  /** Call after mailbox folder settings are persisted (toast / analytics live in the hook). */
  notifyMailboxFolderSettingsSaved: () => void;
}

// ─── ProviderCard props ───────────────────────────────────────────────────────

export interface ProviderCardProps {
  label: string;
  description: string;
  icon: React.ReactNode;
  connected: boolean;
  onConnect: () => void;
  /** Hex color used for the top accent border and icon background tint */
  accentColor?: string;
}
