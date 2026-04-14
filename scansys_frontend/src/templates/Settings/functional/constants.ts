import type { AccountFormData, PasswordFormData } from './types';

// ─── Form defaults ────────────────────────────────────────────────────────────

export const EMPTY_ACCOUNT_FORM: AccountFormData = { email: '', companyName: '' };

export const EMPTY_PASSWORD_FORM: PasswordFormData = {
  currentPassword: '',
  newPassword: '',
  confirmNewPassword: '',
};

export const PASS_VISIBILITY_INIT = { current: false, new: false, confirm: false };

// ─── Field configs ────────────────────────────────────────────────────────────

export interface AccountFieldConfig {
  id: string;
  label: string;
  type: string;
  field: keyof AccountFormData;
  placeholder: string;
}

export interface PasswordFieldConfig {
  id: string;
  label: string;
  field: keyof PasswordFormData;
  placeholder: string;
  visibilityKey: keyof typeof PASS_VISIBILITY_INIT;
}

export const ACCOUNT_FIELD_CONFIGS: AccountFieldConfig[] = [
  {
    id: 'account-email',
    label: 'Email address',
    type: 'email',
    field: 'email',
    placeholder: 'you@example.com',
  },
  {
    id: 'account-company',
    label: 'Company name',
    type: 'text',
    field: 'companyName',
    placeholder: 'Your company name',
  },
];

export const PASSWORD_FIELD_CONFIGS: PasswordFieldConfig[] = [
  {
    id: 'current-password',
    label: 'Current password',
    field: 'currentPassword',
    placeholder: 'Enter current password',
    visibilityKey: 'current',
  },
  {
    id: 'new-password',
    label: 'New password',
    field: 'newPassword',
    placeholder: 'At least 6 characters',
    visibilityKey: 'new',
  },
  {
    id: 'confirm-password',
    label: 'Confirm new password',
    field: 'confirmNewPassword',
    placeholder: 'Re-enter new password',
    visibilityKey: 'confirm',
  },
];
