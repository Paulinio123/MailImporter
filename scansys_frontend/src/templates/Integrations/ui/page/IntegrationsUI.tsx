import React from 'react';
import { AppModal } from '@/components/atoms/AppModal';
import { Button } from '@/components/atoms/Button';
import { MailProviderCallout } from '@/components/molecules/MailProviderCallout';
import { MailboxFolderSettingsModal } from '@/templates/FolderList/combined/molecules/MailboxFolderSettingsModal';
import type { UseIntegrationsPageReturn } from '../../functional/types';
import { getProviderLabel } from '@/libs/utils/providerConnection';
import { ProvidersHeader }   from '../atoms/ProvidersHeader';
import { StatsBar }          from '../atoms/StatsBar';
import { ProviderCardsGrid } from '../atoms/ProviderCardsGrid';
import { MailProviderConnectModals } from '@/components/molecules/MailIntegrationModals';

type IntegrationsUIProps = UseIntegrationsPageReturn & {
  hideProviderCards?: boolean;
};

export const IntegrationsUI: React.FC<IntegrationsUIProps> = ({
  hideProviderCards = false,
  gmailConnected, outlookConnected, imapConnected,
  activeConnectedProvider,
  showProviderSwitchBanner,
  forceShowAllProviders,
  gmailEmail, outlookEmail, imapEmail,
  showGmailForm, showOutlookForm, showImapForm,
  outlookCredentials, imapCredentials, isLoading,
  handleGmailConnect, handleGmailCancel,
  handleOutlookConnect, handleOutlookSubmit, handleOutlookCancel,
  handleImapConnect, handleImapSubmit, handleImapCancel,
  setOutlookCredentials, setImapCredentials,
  mailboxFolderSettingsSession,
  closeMailboxFolderSettings,
  notifyMailboxFolderSettingsSaved,
  showDisconnectConfirmModal,
  openDisconnectConfirmModal,
  closeDisconnectConfirmModal,
  confirmDisconnectActiveProvider,
}) => {
  return (
  <div className="w-full">

    <div className="flex flex-col lg:flex-row lg:items-center lg:justify-between gap-4 mb-6 sm:mb-8">
      <div className="min-w-0 flex-1">
        <ProvidersHeader />
      </div>
      <div className="w-full lg:w-auto lg:flex-shrink-0 lg:max-w-xs">
        <StatsBar activeConnectedProvider={activeConnectedProvider} />
      </div>
    </div>

    {showProviderSwitchBanner && activeConnectedProvider ? (
      <MailProviderCallout className="mb-4">
        <p className="text-sm text-amber-900">
          {getProviderLabel(activeConnectedProvider)} is connected for this administration.
          Disconnect it first to switch provider.
        </p>
        <Button
          type="button"
          variant="secondary"
          onClick={openDisconnectConfirmModal}
          disabled={isLoading}
        >
          Disconnect {getProviderLabel(activeConnectedProvider)}
        </Button>
      </MailProviderCallout>
    ) : null}

    {!hideProviderCards ? (
      <ProviderCardsGrid
        gmailConnected={gmailConnected}
        outlookConnected={outlookConnected}
        imapConnected={imapConnected}
        activeConnectedProvider={activeConnectedProvider}
        forceShowAllProviders={forceShowAllProviders}
        gmailEmail={gmailEmail}
        outlookEmail={outlookEmail}
        imapEmail={imapEmail}
        handleGmailConnect={handleGmailConnect}
        handleOutlookConnect={handleOutlookConnect}
        handleImapConnect={handleImapConnect}
      />
    ) : null}

    <MailProviderConnectModals
      showGmailForm={showGmailForm}
      showOutlookForm={showOutlookForm}
      showImapForm={showImapForm}
      isLoading={isLoading}
      outlookCredentials={outlookCredentials}
      imapCredentials={imapCredentials}
      handleGmailConnect={handleGmailConnect}
      handleGmailCancel={handleGmailCancel}
      handleOutlookSubmit={handleOutlookSubmit}
      handleOutlookCancel={handleOutlookCancel}
      handleImapSubmit={handleImapSubmit}
      handleImapCancel={handleImapCancel}
      setOutlookCredentials={setOutlookCredentials}
      setImapCredentials={setImapCredentials}
    />

    {mailboxFolderSettingsSession ? (
      <MailboxFolderSettingsModal
        provider={mailboxFolderSettingsSession.provider}
        userEmail={mailboxFolderSettingsSession.userEmail}
        isOpen
        onClose={closeMailboxFolderSettings}
        connectSuccessBanner={
          mailboxFolderSettingsSession.successBanner ?? undefined
        }
        onSaved={notifyMailboxFolderSettingsSaved}
      />
    ) : null}

    <AppModal
      isOpen={showDisconnectConfirmModal}
      onClose={closeDisconnectConfirmModal}
      closeOnOverlay={!isLoading}
      panelClassName="max-w-md"
    >
      <div className="px-6 py-5 border-b border-gray-100">
        <h3 className="text-lg font-semibold text-gray-900">Disconnect provider?</h3>
        <p className="mt-1 text-sm text-gray-600">
          {activeConnectedProvider
            ? `This will disconnect ${getProviderLabel(activeConnectedProvider)} for this administration. You can connect a different provider afterwards.`
            : 'This will disconnect the current mailbox for this administration. You can connect a different provider afterwards.'}
        </p>
      </div>
      <div className="px-6 py-4 flex items-center justify-end gap-2">
        <Button
          type="button"
          variant="secondary"
          onClick={closeDisconnectConfirmModal}
          disabled={isLoading}
        >
          Cancel
        </Button>
        <Button
          type="button"
          onClick={() => void confirmDisconnectActiveProvider()}
          disabled={isLoading}
        >
          {isLoading ? 'Disconnecting...' : 'Yes, Disconnect'}
        </Button>
      </div>
    </AppModal>

  </div>
  );
};
