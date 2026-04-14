"use client";
import { FiUser, FiMail, FiBriefcase, FiEdit2, FiCheck, FiX } from 'react-icons/fi';
import type { UseSettingsPageReturn } from '../../functional/types';
import { ACCOUNT_FIELD_CONFIGS } from '../../functional/constants';
import { SectionCard } from './SectionCard';
import { SectionHeader } from './SectionHeader';
import { AccountSkeleton } from './AccountSkeleton';
import { SettingsField } from './SettingsField';

type AccountSectionProps = Pick<
  UseSettingsPageReturn,
  | 'accountInfo'
  | 'isLoadingAccount'
  | 'isEditingAccount'
  | 'accountForm'
  | 'accountErrors'
  | 'isSavingAccount'
  | 'handleEditAccount'
  | 'handleCancelEdit'
  | 'handleAccountFormChange'
  | 'handleSaveAccount'
>;

const INFO_ROWS = [
  { icon: FiMail,      label: 'Email',   key: 'email'       as const },
  { icon: FiBriefcase, label: 'Company', key: 'companyName' as const },
];

export const AccountSection: React.FC<AccountSectionProps> = ({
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
}) => {
  if (isLoadingAccount) return <AccountSkeleton />;

  return (
    <SectionCard>
      <SectionHeader
        icon={<FiUser size={20} />}
        title="Account Information"
        subtitle="Manage your email address and company name"
      />

      {!isEditingAccount && accountInfo && (
        <>
          <div className="space-y-3 mb-6">
            {INFO_ROWS.map(({ icon: Icon, label, key }) => (
              <div key={key} className="flex items-center gap-3 p-3 bg-gray-50 rounded-lg">
                <Icon className="text-gray-400 flex-shrink-0" size={16} />
                <div className="min-w-0">
                  <p className="text-xs font-medium text-gray-500 mb-0.5">{label}</p>
                  <p className="text-sm text-gray-900 truncate">{accountInfo[key] || '—'}</p>
                </div>
              </div>
            ))}
          </div>
          <button
            onClick={handleEditAccount}
            className="inline-flex items-center gap-2 px-4 py-2 rounded-lg text-sm font-medium text-white transition-colors"
            style={{ background: 'var(--brand)' }}
            onMouseEnter={(e) => (e.currentTarget.style.background = 'var(--brand-dark)')}
            onMouseLeave={(e) => (e.currentTarget.style.background = 'var(--brand)')}
          >
            <FiEdit2 size={14} /> Edit Account
          </button>
        </>
      )}

      {isEditingAccount && (
        <div className="space-y-4">
          {ACCOUNT_FIELD_CONFIGS.map((cfg) => (
            <SettingsField
              key={cfg.id}
              id={cfg.id}
              label={cfg.label}
              type={cfg.type}
              value={accountForm[cfg.field]}
              placeholder={cfg.placeholder}
              error={accountErrors[cfg.field]}
              onChange={(v) => handleAccountFormChange(cfg.field, v)}
            />
          ))}

          <div className="flex items-center gap-3 pt-2">
            <button
              onClick={() => void handleSaveAccount()}
              disabled={isSavingAccount}
              className="inline-flex items-center gap-2 px-5 py-2 rounded-lg text-sm font-medium text-white transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
              style={{ background: 'var(--brand)' }}
              onMouseEnter={(e) => { if (!isSavingAccount) e.currentTarget.style.background = 'var(--brand-dark)'; }}
              onMouseLeave={(e) => (e.currentTarget.style.background = 'var(--brand)')}
            >
              <FiCheck size={14} />
              {isSavingAccount ? 'Saving…' : 'Save Changes'}
            </button>
            <button
              type="button"
              onClick={handleCancelEdit}
              disabled={isSavingAccount}
              className="inline-flex items-center gap-2 px-5 py-2 rounded-lg text-sm font-medium text-gray-700 bg-gray-100 hover:bg-gray-200 transition-colors disabled:opacity-50"
            >
              <FiX size={14} /> Cancel
            </button>
          </div>
        </div>
      )}
    </SectionCard>
  );
};
