import type { OutlookCredentials } from '@/store/integrationsSlice';
import type { ImapCredentials } from '@/templates/Integrations/functional/types';

/** Shared shape for mail credential modals (Outlook / IMAP field lists). */
export interface MailCredentialFieldConfig<K extends string = string> {
  id: string;
  label: string;
  type: string;
  placeholder: string;
  key: K;
  /** When true, updating this field also sets `imapUsername` (IMAP mailbox email). */
  mirrorToUsername?: boolean;
}

export type OutlookFieldKey = keyof Pick<
  OutlookCredentials,
  'clientId' | 'clientSecret' | 'tenantId' | 'userEmail'
>;

export type OutlookFieldConfig = MailCredentialFieldConfig<OutlookFieldKey>;

export const OUTLOOK_FIELD_CONFIGS: OutlookFieldConfig[] = [
  {
    id: 'outlookClientId',
    label: 'Client ID',
    type: 'text',
    placeholder: 'Enter your Client ID',
    key: 'clientId',
  },
  {
    id: 'outlookClientSecret',
    label: 'Client Secret',
    type: 'password',
    placeholder: 'Enter your Client Secret',
    key: 'clientSecret',
  },
  {
    id: 'outlookTenantId',
    label: 'Tenant ID',
    type: 'text',
    placeholder: 'Enter your Tenant ID',
    key: 'tenantId',
  },
  {
    id: 'outlookEmail',
    label: 'Outlook Email',
    type: 'email',
    placeholder: 'Enter your Outlook email address',
    key: 'userEmail',
  },
];

export type ImapFieldKey = keyof Pick<
  ImapCredentials,
  'imapHost' | 'mailboxEmail' | 'imapPassword'
>;

export type ImapFieldConfig = MailCredentialFieldConfig<ImapFieldKey>;

export const IMAP_FIELD_CONFIGS: ImapFieldConfig[] = [
  {
    id: 'imapHost',
    label: 'Host',
    type: 'text',
    placeholder: 'mail.company.com',
    key: 'imapHost',
  },
  {
    id: 'imapMailboxEmail',
    label: 'Email',
    type: 'email',
    placeholder: 'user@company.com',
    key: 'mailboxEmail',
    mirrorToUsername: true,
  },
  {
    id: 'imapPassword',
    label: 'Password',
    type: 'password',
    placeholder: '•••••••••••',
    key: 'imapPassword',
  },
];

