"use client";
import React from 'react';
import { FiMail } from 'react-icons/fi';
import type { MailProvider } from '@/libs/utils/providerConnection';
import { getProviderLabel } from '@/libs/utils/providerConnection';

const PROVIDER_DOT: Record<MailProvider, string> = {
  gmail: '#EA4335',
  outlook: '#0078D4',
  imap: '#10B981',
};

export interface StatsBarProps {
  activeConnectedProvider: MailProvider | null;
}

export const StatsBar: React.FC<StatsBarProps> = ({ activeConnectedProvider }) => {
  const connected = activeConnectedProvider != null;

  const iconBg = connected ? '#dcfce7' : '#f3f4f6';
  const iconColor = connected ? '#16a34a' : '#9ca3af';
  const title = connected ? 'Mailbox connected' : 'No mailbox connected';
  const subtitle = activeConnectedProvider
    ? `${getProviderLabel(activeConnectedProvider)} is active for imports`
    : 'Connect one provider below to import mail';

  return (
    <div className="flex items-center justify-between gap-3 bg-white border border-gray-100 rounded-2xl px-4 py-3 sm:px-5 sm:py-4 shadow-sm">
      <div className="flex items-center gap-2 min-w-0">
        <div
          className="flex-shrink-0 w-8 h-8 rounded-lg flex items-center justify-center"
          style={{ background: iconBg }}
        >
          <FiMail size={14} style={{ color: iconColor }} />
        </div>
        <div className="min-w-0">
          <p className="text-xs sm:text-sm font-semibold text-gray-800">{title}</p>
          <p className="text-[10px] sm:text-xs text-gray-400 mt-0.5 leading-snug">{subtitle}</p>
        </div>
      </div>

      {activeConnectedProvider ? (
        <div className="flex items-center gap-1.5 flex-shrink-0 rounded-full border border-gray-100 bg-gray-50/80 px-2.5 py-1">
          <span
            className="w-2 h-2 rounded-full flex-shrink-0"
            style={{ background: PROVIDER_DOT[activeConnectedProvider] }}
            aria-hidden
          />
          <span className="text-[10px] sm:text-xs font-medium text-gray-700 whitespace-nowrap">
            {getProviderLabel(activeConnectedProvider)}
          </span>
        </div>
      ) : null}
    </div>
  );
};
