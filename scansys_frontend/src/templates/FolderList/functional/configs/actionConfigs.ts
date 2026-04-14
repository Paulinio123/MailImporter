import type { ActionValue } from "../types";

export interface BaseActionConfig {
  value: ActionValue;
  label: string;
}

export const OUTLOOK_ACTION_CONFIGS: BaseActionConfig[] = [
  { value: "getFolders", label: "Get folders" },
  { value: "fetchMails", label: "Fetch mails" },
  { value: "fetchAll", label: "View all mails" },
  { value: "folderSettings", label: "Folder settings" },
  { value: "backSettings", label: "Back to settings" },
];

export const IMAP_ACTION_CONFIGS: BaseActionConfig[] = [
  { value: "getImapFolders", label: "Get folders" },
  { value: "fetchMails", label: "Fetch mails" },
  { value: "folderSettings", label: "Folder settings" },
  { value: "backSettings", label: "Back to settings" },
];

export const GMAIL_ACTION_CONFIGS: BaseActionConfig[] = [
  { value: "getGmailFolders", label: "Get labels" },
  { value: "fetchMails", label: "Fetch mails" },
  { value: "folderSettings", label: "Folder settings" },
  { value: "backSettings", label: "Back to settings" },
];

