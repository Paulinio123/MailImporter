"use client";
import { FiLock } from 'react-icons/fi';
import type { UseSettingsPageReturn } from '../../functional/types';
import { PASSWORD_FIELD_CONFIGS } from '../../functional/constants';
import { SectionCard } from './SectionCard';
import { SectionHeader } from './SectionHeader';
import { EyeToggle } from './EyeToggle';
import { SettingsField } from './SettingsField';

type PasswordSectionProps = Pick<
  UseSettingsPageReturn,
  | 'passwordForm'
  | 'passwordErrors'
  | 'isChangingPassword'
  | 'showCurrentPassword'
  | 'showNewPassword'
  | 'showConfirmPassword'
  | 'handlePasswordFormChange'
  | 'handleChangePassword'
  | 'toggleShowCurrentPassword'
  | 'toggleShowNewPassword'
  | 'toggleShowConfirmPassword'
>;

type VisibilityMap = {
  show: Record<string, boolean>;
  toggle: Record<string, () => void>;
};

export const PasswordSection: React.FC<PasswordSectionProps> = ({
  passwordForm,
  passwordErrors,
  isChangingPassword,
  showCurrentPassword,
  showNewPassword,
  showConfirmPassword,
  handlePasswordFormChange,
  handleChangePassword,
  toggleShowCurrentPassword,
  toggleShowNewPassword,
  toggleShowConfirmPassword,
}) => {
  const visibility: VisibilityMap = {
    show:   { current: showCurrentPassword, new: showNewPassword, confirm: showConfirmPassword },
    toggle: { current: toggleShowCurrentPassword, new: toggleShowNewPassword, confirm: toggleShowConfirmPassword },
  };

  return (
    <SectionCard>
      <SectionHeader
        icon={<FiLock size={20} />}
        title="Change Password"
        subtitle="Update your password to keep your account secure"
      />

      <div className="space-y-4">
        {PASSWORD_FIELD_CONFIGS.map((cfg) => (
          <SettingsField
            key={cfg.id}
            id={cfg.id}
            label={cfg.label}
            type={visibility.show[cfg.visibilityKey] ? 'text' : 'password'}
            value={passwordForm[cfg.field]}
            placeholder={cfg.placeholder}
            error={passwordErrors[cfg.field]}
            onChange={(v) => handlePasswordFormChange(cfg.field, v)}
            rightSlot={
              <EyeToggle
                visible={visibility.show[cfg.visibilityKey]}
                onToggle={visibility.toggle[cfg.visibilityKey]}
              />
            }
          />
        ))}

        <div className="pt-2">
          <button
            onClick={() => void handleChangePassword()}
            disabled={isChangingPassword}
            className="inline-flex items-center gap-2 px-5 py-2 rounded-lg text-sm font-medium text-white transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
            style={{ background: 'var(--brand)' }}
            onMouseEnter={(e) => { if (!isChangingPassword) e.currentTarget.style.background = 'var(--brand-dark)'; }}
            onMouseLeave={(e) => (e.currentTarget.style.background = 'var(--brand)')}
          >
            <FiLock size={14} />
            {isChangingPassword ? 'Changing…' : 'Change Password'}
          </button>
        </div>
      </div>
    </SectionCard>
  );
};
