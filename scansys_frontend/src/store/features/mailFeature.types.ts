import type { MailItem } from '@/templates/FolderList/functional/types';

export interface MailFeatureLoadingState {
  isLoadingFolders: boolean;
  isLoadingEmails: boolean;
  error?: string;
}

export interface UseMailSignalRProps {
  isRealTimeMode: boolean;
  onEmailReceived: (email: MailItem) => void;
  onConnectionChange: (connected: boolean) => void;
}
