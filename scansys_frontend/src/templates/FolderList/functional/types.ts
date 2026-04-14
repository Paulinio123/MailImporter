// TypeScript types for FolderList feature
import type { SingleValue } from "react-select";
import type { MailState } from "@/store/mailSlice";

export type Provider = "gmail" | "outlook" | "imap";
export type EmailSource = "none" | "manual" | "realtime";

export interface MailAttachment {
  filename?: string;
  name?: string;
  contentType?: string;
  size?: number;
  url?: string;
  downloadUrl?: string;
  base64Content?: string;
  id?: string; // Attachment ID for Outlook
}

export interface MailItem {
  id: string;
  subject?: string;
  from?: string;
  message?: string;
  receivedAt?: string | null;
  attachments?: MailAttachment[];
}

export interface Folder {
  id: string;
  name?: string;
  displayName?: string;
  label?: string;
  messagesUnread?: number;
  unreadItemCount?: number;
  totalItemCount?: number;
}

// Folder selector options for the UI
export interface FolderSelectOption {
  value: string;
  label: string;
}

// Actions available in the "Quick actions" dropdown
export type ActionValue =
  | "getFolders"
  | "getGmailFolders"
  | "getImapFolders"
  | "startRealtime"
  | "stopRealtime"
  | "fetchMails"
  | "fetchAll"
  | "backSettings"
  | "folderSettings";

export interface ActionSelectOption {
  value: ActionValue;
  label: string;
  action: () => void;
  disabled?: boolean;
}

// Public shape returned by useFolderListPage
export interface UseFolderListPageReturn {
  // Handlers
  handleGetGmailFolders: () => Promise<void>;
  handleGetOutlookFolders: () => Promise<void>;
  handleGetImapFolders: () => Promise<void>;
  handleFetchMails: (folderId?: string, page?: number) => Promise<void>;
  handleFetchAllMails: () => Promise<void>;
  handleRealTimeMode: () => void;
  handleStopRealTime: () => void;
  handleEmailClick: (email: MailItem | null) => void;
  handleDownloadAttachment: (
    attachment: MailAttachment,
    emailContext?: MailItem
  ) => void;
  handleFolderChange: (folderId: string) => void;
  handleTopCountChange: (count: number) => void;
  handleGmailConnect: () => void;
  handleGmailModalCancel: () => void;
  // Derived data for UI
  mailState: MailState;
  mailboxUserEmail: string | null;
  providerLabel: string;
  folderOptions: FolderSelectOption[];
  selectedFolderOption: FolderSelectOption | null;
  actionOptions: ActionSelectOption[];
  headerActionSelection: ActionSelectOption | null;
  onHeaderActionSelection: (option: SingleValue<ActionSelectOption>) => void;
  showGmailModal: boolean;
  isGmailConnecting: boolean;
  showMailboxFolderSettingsModal: boolean;
  openMailboxFolderSettings: () => void;
  closeMailboxFolderSettings: () => void;
  refreshMailboxFolderSettings: () => Promise<void>;
  /** Called when folder settings modal is saved; selects the import folder and fetches its emails. */
  handleFolderSettingsSaved: (importFolderId: string, processedFolderId: string) => Promise<void>;
}
