import type { AccountInfo } from '@/store/features/settings/settingsApi';
import type { ChangePasswordPayload, UpdateAccountPayload } from '@/store/features/settings/settingsApi.types';
import type { TwoFactorSetupResponse } from '@/store/features/auth/authApi';

export type { AccountInfo };

export interface AccountFormData {
  email: string;
  companyName: string;
}

export type PasswordFormData = ChangePasswordPayload;

export type AccountFormErrors = Partial<Record<keyof UpdateAccountPayload, string>>;

export interface PasswordFormErrors {
  currentPassword?: string;
  newPassword?: string;
  confirmNewPassword?: string;
}

export type TwoFactorSetupData = TwoFactorSetupResponse;

export interface UseSettingsPageReturn {
  // Account section
  accountInfo: AccountInfo | null;
  isLoadingAccount: boolean;
  isEditingAccount: boolean;
  accountForm: AccountFormData;
  accountErrors: AccountFormErrors;
  isSavingAccount: boolean;
  handleEditAccount: () => void;
  handleCancelEdit: () => void;
  handleAccountFormChange: (field: keyof AccountFormData, value: string) => void;
  handleSaveAccount: () => Promise<void>;

  // Password section
  passwordForm: PasswordFormData;
  passwordErrors: PasswordFormErrors;
  isChangingPassword: boolean;
  showCurrentPassword: boolean;
  showNewPassword: boolean;
  showConfirmPassword: boolean;
  handlePasswordFormChange: (field: keyof PasswordFormData, value: string) => void;
  handleChangePassword: () => Promise<void>;
  toggleShowCurrentPassword: () => void;
  toggleShowNewPassword: () => void;
  toggleShowConfirmPassword: () => void;

  // Two-factor authentication
  twoFactorEnabled: boolean;
  twoFactorSetup: TwoFactorSetupData | null;
  isLoading2FASetup: boolean;
  isEnabling2FA: boolean;
  isDisabling2FA: boolean;
  twoFactorEnableCode: string;
  twoFactorEnableError: string | null;
  handleStart2FASetup: () => Promise<void>;
  handle2FAEnableCodeChange: (code: string) => void;
  handleEnable2FA: () => Promise<void>;
  handleDisable2FA: () => Promise<void>;
  clear2FASetup: () => void;
  showDisable2FAConfirm: boolean;
  openDisable2FAConfirm: () => void;
  closeDisable2FAConfirm: () => void;
}
