export type MailProvider = 'gmail' | 'outlook' | 'imap';

export interface ProviderConnectionState {
  gmailConnected: boolean;
  outlookConnected: boolean;
  imapConnected: boolean;
}

export const getActiveConnectedProvider = (
  status: ProviderConnectionState
): MailProvider | null => {
  if (status.gmailConnected) return 'gmail';
  if (status.outlookConnected) return 'outlook';
  if (status.imapConnected) return 'imap';
  return null;
};

export const getProviderLabel = (provider: MailProvider): string => {
  if (provider === 'gmail') return 'Gmail';
  if (provider === 'outlook') return 'Outlook';
  return 'Exchange Server';
};
