"use client";
import type { UseSettingsPageReturn } from '../../functional/types';
import { AccountSection } from '../atoms/AccountSection';
import { PasswordSection } from '../atoms/PasswordSection';
import { TwoFactorSection } from '../molecules/TwoFactorSection';

export const SettingsUI: React.FC<UseSettingsPageReturn> = (props) => (
  <div className="min-h-full bg-gray-50 py-6 sm:py-8">
    <div className="max-w-2xl mx-auto px-4 sm:px-6">
      <div className="mb-8">
        <h1 className="text-2xl sm:text-3xl font-bold text-gray-900">Account Settings</h1>
        <p className="text-gray-500 mt-1 text-sm sm:text-base">
          Manage your profile information and security preferences.
        </p>
      </div>

      <div className="space-y-6">
        <AccountSection
          accountInfo={props.accountInfo}
          isLoadingAccount={props.isLoadingAccount}
          isEditingAccount={props.isEditingAccount}
          accountForm={props.accountForm}
          accountErrors={props.accountErrors}
          isSavingAccount={props.isSavingAccount}
          handleEditAccount={props.handleEditAccount}
          handleCancelEdit={props.handleCancelEdit}
          handleAccountFormChange={props.handleAccountFormChange}
          handleSaveAccount={props.handleSaveAccount}
        />
        <PasswordSection
          passwordForm={props.passwordForm}
          passwordErrors={props.passwordErrors}
          isChangingPassword={props.isChangingPassword}
          showCurrentPassword={props.showCurrentPassword}
          showNewPassword={props.showNewPassword}
          showConfirmPassword={props.showConfirmPassword}
          handlePasswordFormChange={props.handlePasswordFormChange}
          handleChangePassword={props.handleChangePassword}
          toggleShowCurrentPassword={props.toggleShowCurrentPassword}
          toggleShowNewPassword={props.toggleShowNewPassword}
          toggleShowConfirmPassword={props.toggleShowConfirmPassword}
        />
        <TwoFactorSection
          twoFactorEnabled={props.twoFactorEnabled}
          twoFactorSetup={props.twoFactorSetup}
          isLoading2FASetup={props.isLoading2FASetup}
          isEnabling2FA={props.isEnabling2FA}
          isDisabling2FA={props.isDisabling2FA}
          twoFactorEnableCode={props.twoFactorEnableCode}
          twoFactorEnableError={props.twoFactorEnableError}
          handleStart2FASetup={props.handleStart2FASetup}
          handle2FAEnableCodeChange={props.handle2FAEnableCodeChange}
          handleEnable2FA={props.handleEnable2FA}
          handleDisable2FA={props.handleDisable2FA}
          clear2FASetup={props.clear2FASetup}
          showDisable2FAConfirm={props.showDisable2FAConfirm}
          openDisable2FAConfirm={props.openDisable2FAConfirm}
          closeDisable2FAConfirm={props.closeDisable2FAConfirm}
        />
      </div>
    </div>
  </div>
);
