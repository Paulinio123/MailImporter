// Settings page – account info + change password logic (NO JSX)
import { useState, useEffect, useCallback } from 'react';
import { toast } from 'react-hot-toast';
import { useAuthContext } from '@/contexts/AuthContext';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import {
  fetchAccountThunk,
  updateAccountThunk,
  changePasswordThunk,
} from '@/store/features/settings/settingsSlice';
import {
  getTwoFactorSetup,
  enableTwoFactor,
  disableTwoFactor,
} from '@/store/features/auth/authApi';
import { setUser } from '@/store/authSlice';
import {
  selectAccountInfo,
  selectIsLoadingAccount,
  selectIsUpdatingAccount,
  selectIsChangingPassword,
} from '@/store/features/settings/settingsSelectors';
import {
  validateEmail,
  validatePassword as validatePasswordField,
} from '@/libs/utils/regex.validations';
import type {
  AccountFormData,
  PasswordFormData,
  AccountFormErrors,
  PasswordFormErrors,
  UseSettingsPageReturn,
  TwoFactorSetupData,
} from '../types';
import {
  EMPTY_ACCOUNT_FORM,
  EMPTY_PASSWORD_FORM,
  PASS_VISIBILITY_INIT,
} from '../constants';

// Re-export so consumers can import everything from this hook file if needed
export type { AccountFormData, PasswordFormData, AccountFormErrors, PasswordFormErrors, UseSettingsPageReturn };

// ─── Helpers (private) ────────────────────────────────────────────────────────

const hasErrors = (errors: object) => Object.values(errors).some(Boolean);

const validateAccount = (form: AccountFormData): AccountFormErrors => ({
  email: validateEmail(form.email),
  companyName: form.companyName.trim() ? undefined : 'Company name is required.',
});

const validatePasswordForm = (form: PasswordFormData): PasswordFormErrors => ({
  currentPassword: validatePasswordField(form.currentPassword),
  newPassword: validatePasswordField(form.newPassword),
  confirmNewPassword: !form.confirmNewPassword
    ? 'Please confirm your new password.'
    : form.newPassword !== form.confirmNewPassword
    ? 'Passwords do not match.'
    : undefined,
});

// ─── Hook ─────────────────────────────────────────────────────────────────────

export const useSettingsPage = (): UseSettingsPageReturn => {
  const dispatch = useAppDispatch();
  const { user } = useAuthContext();

  // Redux state
  const accountInfo        = useAppSelector(selectAccountInfo);
  const isLoadingAccount   = useAppSelector(selectIsLoadingAccount);
  const isSavingAccount    = useAppSelector(selectIsUpdatingAccount);
  const isChangingPassword = useAppSelector(selectIsChangingPassword);

  // Local UI state
  const [isEditingAccount, setIsEditingAccount] = useState(false);
  const [accountForm,   setAccountForm]   = useState<AccountFormData>(EMPTY_ACCOUNT_FORM);
  const [accountErrors, setAccountErrors] = useState<AccountFormErrors>({});
  const [passwordForm,   setPasswordForm]   = useState<PasswordFormData>(EMPTY_PASSWORD_FORM);
  const [passwordErrors, setPasswordErrors] = useState<PasswordFormErrors>({});
  const [passVisibility, setPassVisibility] = useState(PASS_VISIBILITY_INIT);

  // 2FA state
  const [twoFactorSetup, setTwoFactorSetup] = useState<TwoFactorSetupData | null>(null);
  const [isLoading2FASetup, setIsLoading2FASetup] = useState(false);
  const [isEnabling2FA, setIsEnabling2FA] = useState(false);
  const [isDisabling2FA, setIsDisabling2FA] = useState(false);
  const [twoFactorEnableCode, setTwoFactorEnableCode] = useState('');
  const [twoFactorEnableError, setTwoFactorEnableError] = useState<string | null>(null);
  const [showDisable2FAConfirm, setShowDisable2FAConfirm] = useState(false);

  // Load account on mount / userId change
  useEffect(() => {
    if (!user) return;
    void dispatch(fetchAccountThunk()).unwrap()
      .then((info) => setAccountForm({ email: info.email, companyName: info.companyName }))
      .catch((msg: string) => toast.error(msg));
  }, [dispatch, user]);

  // ── Account handlers ────────────────────────────────────────────────────────

  const resetAccountForm = useCallback(() => {
    setAccountForm(accountInfo
      ? { email: accountInfo.email, companyName: accountInfo.companyName }
      : EMPTY_ACCOUNT_FORM,
    );
    setAccountErrors({});
  }, [accountInfo]);

  const handleEditAccount = useCallback(() => { resetAccountForm(); setIsEditingAccount(true);  }, [resetAccountForm]);
  const handleCancelEdit  = useCallback(() => { resetAccountForm(); setIsEditingAccount(false); }, [resetAccountForm]);

  const handleAccountFormChange = useCallback((field: keyof AccountFormData, value: string) => {
    setAccountForm((prev) => ({ ...prev, [field]: value }));
    setAccountErrors((prev) => ({ ...prev, [field]: undefined }));
  }, []);

  const handleSaveAccount = useCallback(async () => {
    const errors = validateAccount(accountForm);
    if (hasErrors(errors)) { setAccountErrors(errors); return; }

    const result = await dispatch(updateAccountThunk({
      email: accountForm.email.trim(),
      companyName: accountForm.companyName.trim(),
    }));

    if (updateAccountThunk.fulfilled.match(result)) {
      setIsEditingAccount(false);
      toast.success('Account updated successfully.');
    } else {
      toast.error((result.payload as string) || 'Failed to update account.');
    }
  }, [dispatch, accountForm]);

  // ── Password handlers ───────────────────────────────────────────────────────

  const handlePasswordFormChange = useCallback((field: keyof PasswordFormData, value: string) => {
    setPasswordForm((prev) => ({ ...prev, [field]: value }));
    setPasswordErrors((prev) => ({ ...prev, [field]: undefined }));
  }, []);

  const handleChangePassword = useCallback(async () => {
    const errors = validatePasswordForm(passwordForm);
    if (hasErrors(errors)) { setPasswordErrors(errors); return; }

    const result = await dispatch(changePasswordThunk(passwordForm));

    if (changePasswordThunk.fulfilled.match(result)) {
      setPasswordForm(EMPTY_PASSWORD_FORM);
      setPasswordErrors({});
      toast.success('Password changed successfully.');
    } else {
      toast.error((result.payload as string) || 'Failed to change password.');
    }
  }, [dispatch, passwordForm]);

  // ── Password visibility (single state + single toggle fn) ───────────────────

  const togglePassField = useCallback(
    (key: keyof typeof PASS_VISIBILITY_INIT) =>
      setPassVisibility((v) => ({ ...v, [key]: !v[key] })),
    [],
  );

  const toggleShowCurrentPassword = useCallback(() => togglePassField('current'), [togglePassField]);
  const toggleShowNewPassword      = useCallback(() => togglePassField('new'),     [togglePassField]);
  const toggleShowConfirmPassword  = useCallback(() => togglePassField('confirm'), [togglePassField]);

  // ── Two-factor authentication ───────────────────────────────────────────

  const twoFactorEnabled = user?.twoFactorEnabled === true;

  const handleStart2FASetup = useCallback(async () => {
    setTwoFactorEnableError(null);
    setTwoFactorSetup(null);
    setIsLoading2FASetup(true);
    try {
      const data = await getTwoFactorSetup();
      setTwoFactorSetup(data);
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Failed to load 2FA setup');
    } finally {
      setIsLoading2FASetup(false);
    }
  }, []);

  const handle2FAEnableCodeChange = useCallback((code: string) => {
    setTwoFactorEnableCode(code.replace(/\D/g, '').slice(0, 6));
    setTwoFactorEnableError(null);
  }, []);

  const handleEnable2FA = useCallback(async () => {
    const code = twoFactorEnableCode.trim();
    if (code.length !== 6) {
      setTwoFactorEnableError('Please enter the 6-digit code from your authenticator app.');
      return;
    }
    setTwoFactorEnableError(null);
    setIsEnabling2FA(true);
    try {
      await enableTwoFactor(code);
      setTwoFactorSetup(null);
      setTwoFactorEnableCode('');
      if (user) {
        dispatch(setUser({ ...user, twoFactorEnabled: true }));
      }
      toast.success('Two-factor authentication has been enabled.');
    } catch (err) {
      setTwoFactorEnableError(err instanceof Error ? err.message : 'Failed to enable 2FA');
    } finally {
      setIsEnabling2FA(false);
    }
  }, [twoFactorEnableCode, user, dispatch]);

  const handleDisable2FA = useCallback(async () => {
    setIsDisabling2FA(true);
    try {
      await disableTwoFactor();
      if (user) {
        dispatch(setUser({ ...user, twoFactorEnabled: false }));
      }
      toast.success('Two-factor authentication has been disabled.');
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Failed to disable 2FA');
    } finally {
      setIsDisabling2FA(false);
    }
  }, [user, dispatch]);

  const openDisable2FAConfirm = useCallback(() => setShowDisable2FAConfirm(true), []);
  const closeDisable2FAConfirm = useCallback(() => setShowDisable2FAConfirm(false), []);

  const clear2FASetup = useCallback(() => {
    setTwoFactorSetup(null);
    setTwoFactorEnableCode('');
    setTwoFactorEnableError(null);
  }, []);

  return {
    accountInfo,
    isLoadingAccount,
    isEditingAccount,
    accountForm,
    accountErrors,
    isSavingAccount,
    handleEditAccount,
    handleCancelEdit,
    handleAccountFormChange,
    handleSaveAccount,
    passwordForm,
    passwordErrors,
    isChangingPassword,
    showCurrentPassword: passVisibility.current,
    showNewPassword:     passVisibility.new,
    showConfirmPassword: passVisibility.confirm,
    handlePasswordFormChange,
    handleChangePassword,
    toggleShowCurrentPassword,
    toggleShowNewPassword,
    toggleShowConfirmPassword,
    twoFactorEnabled,
    twoFactorSetup,
    isLoading2FASetup,
    isEnabling2FA,
    isDisabling2FA,
    twoFactorEnableCode,
    twoFactorEnableError,
    handleStart2FASetup,
    handle2FAEnableCodeChange,
    handleEnable2FA,
    handleDisable2FA,
    clear2FASetup,
    showDisable2FAConfirm,
    openDisable2FAConfirm,
    closeDisable2FAConfirm,
  };
};
