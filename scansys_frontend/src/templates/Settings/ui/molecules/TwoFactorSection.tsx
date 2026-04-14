"use client";

import { FiShield } from 'react-icons/fi';
import type { UseSettingsPageReturn } from '../../functional/types';
import { SectionCard } from '../atoms/SectionCard';
import { SectionHeader } from '../atoms/SectionHeader';
import { Button } from '@/components/atoms/Button';
import { ConfirmModal } from '@/components/atoms/ConfirmModal';
import { TwoFactorSetupBlock } from '../../combined/molecules/TwoFactorSetupBlock';

type TwoFactorSectionProps = Pick<
  UseSettingsPageReturn,
  | 'twoFactorEnabled'
  | 'twoFactorSetup'
  | 'isLoading2FASetup'
  | 'isEnabling2FA'
  | 'isDisabling2FA'
  | 'twoFactorEnableCode'
  | 'twoFactorEnableError'
  | 'handleStart2FASetup'
  | 'handle2FAEnableCodeChange'
  | 'handleEnable2FA'
  | 'handleDisable2FA'
  | 'clear2FASetup'
  | 'showDisable2FAConfirm'
  | 'openDisable2FAConfirm'
  | 'closeDisable2FAConfirm'
>;

export const TwoFactorSection: React.FC<TwoFactorSectionProps> = ({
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
}) => (
  <>
  <SectionCard>
    <SectionHeader
      icon={<FiShield size={20} />}
      title="Two-factor authentication"
      subtitle="Add an extra layer of security using an authenticator app (e.g. Google Authenticator, Microsoft Authenticator)"
    />

    {twoFactorEnabled ? (
      <div className="space-y-4">
        <div className="flex items-center gap-2 rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-800">
          <FiShield className="h-5 w-5 shrink-0 text-emerald-600" />
          Two-factor authentication is enabled. You will be asked for a code when signing in.
        </div>
        <div>
          <Button
            variant="outlineDanger"
            size="sm"
            label="Disable 2FA"
            onClick={openDisable2FAConfirm}
            disabled={isDisabling2FA}
          />
        </div>
      </div>
    ) : (
      <div className="space-y-4">
        {!twoFactorSetup ? (
          <div>
            <Button
              variant="outline"
              size="sm"
              label={isLoading2FASetup ? 'Loading…' : 'Enable two-factor authentication'}
              onClick={() => void handleStart2FASetup()}
              disabled={isLoading2FASetup}
            />
          </div>
        ) : (
          <TwoFactorSetupBlock
            setup={twoFactorSetup}
            code={twoFactorEnableCode}
            error={twoFactorEnableError}
            onCodeChange={handle2FAEnableCodeChange}
            onEnable={handleEnable2FA}
            onCancel={clear2FASetup}
            isEnabling={isEnabling2FA}
          />
        )}
      </div>
    )}
  </SectionCard>

  <ConfirmModal
    isOpen={showDisable2FAConfirm}
    onClose={closeDisable2FAConfirm}
    title="Disable two-factor authentication"
    description="Your account will be less secure. You will no longer need a code from your authenticator app when signing in."
    confirmLabel="Disable 2FA"
    cancelLabel="Cancel"
    onConfirm={handleDisable2FA}
    variant="danger"
    icon={<FiShield size={20} />}
  />
  </>
);
