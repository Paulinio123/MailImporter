'use client';

import { useMemo } from 'react';
import {
  MAIL_PROVIDER_CONNECT_SUBTITLE,
  MAIL_PROVIDER_ORDER,
} from '@/configs/mailProviderPresentation';
import { useIntegrationsPage } from '@/templates/Integrations/functional/page/useIntegrationsPage';
import type { UseIntegrationsPageReturn } from '@/templates/Integrations/functional/types';
import { getProviderLabel, type MailProvider } from '@/libs/utils/providerConnection';

export interface OrganizationEmailProviderRow {
  key: MailProvider;
  title: string;
  subtitle: string;
  connected: boolean;
  connectedEmail: string | null;
  onClick: () => void;
}

export type OrganizationEmailSettingsStepViewProps = UseIntegrationsPageReturn & {
  providers: OrganizationEmailProviderRow[];
};

export function useOrganizationEmailSettingsStep() {
  const integrations = useIntegrationsPage();

  const stateByProvider: Record<
    MailProvider,
    { connected: boolean; email: string | null }
  > = useMemo(
    () => ({
      gmail: { connected: integrations.gmailConnected, email: integrations.gmailEmail },
      outlook: { connected: integrations.outlookConnected, email: integrations.outlookEmail },
      imap: { connected: integrations.imapConnected, email: integrations.imapEmail },
    }),
    [
      integrations.gmailConnected,
      integrations.outlookConnected,
      integrations.imapConnected,
      integrations.gmailEmail,
      integrations.outlookEmail,
      integrations.imapEmail,
    ]
  );

  const providers: OrganizationEmailProviderRow[] = useMemo(
    () =>
      MAIL_PROVIDER_ORDER.map((key) => {
        const { connected, email } = stateByProvider[key];
        const onClick =
          key === 'gmail'
            ? integrations.handleGmailConnect
            : key === 'outlook'
              ? integrations.handleOutlookConnect
              : integrations.handleImapConnect;
        return {
          key,
          title: getProviderLabel(key),
          subtitle: MAIL_PROVIDER_CONNECT_SUBTITLE[key],
          connected,
          connectedEmail: email,
          onClick,
        };
      }),
    [
      stateByProvider,
      integrations.handleGmailConnect,
      integrations.handleOutlookConnect,
      integrations.handleImapConnect,
    ]
  );

  return { ...integrations, providers };
}
