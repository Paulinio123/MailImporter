import { FiArrowRight } from "react-icons/fi";
import { AppModal } from "@/components/atoms/AppModal";
import { Button } from "@/components/atoms/Button";
import { MailProviderCallout } from "@/components/molecules/MailProviderCallout";
import { MailProviderConnectModals } from "@/components/molecules/MailIntegrationModals";
import type { OrganizationEmailSettingsStepViewProps } from "@/templates/OrganizationSettings/functional/molecules/useOrganizationEmailSettingsStep";
import { MailboxFolderSettingsModal } from "@/templates/FolderList/combined/molecules/MailboxFolderSettingsModal";
import { getProviderLabel } from "@/libs/utils/providerConnection";
import { MailProviderIcon } from "@/configs/mailProviderPresentation";

export function OrganizationEmailSettingsStepView({
  providers,
  activeConnectedProvider,
  isLoading,
  handleGmailConnect,
  handleGmailCancel,
  handleOutlookSubmit,
  handleOutlookCancel,
  handleImapSubmit,
  handleImapCancel,
  showGmailForm,
  showOutlookForm,
  showImapForm,
  outlookCredentials,
  imapCredentials,
  setOutlookCredentials,
  setImapCredentials,
  mailboxFolderSettingsSession,
  closeMailboxFolderSettings,
  notifyMailboxFolderSettingsSaved,
  showDisconnectConfirmModal,
  openDisconnectConfirmModal,
  closeDisconnectConfirmModal,
  confirmDisconnectActiveProvider,
}: OrganizationEmailSettingsStepViewProps) {
  return (
    <>
      <div className="rounded-2xl border border-gray-200 bg-white p-5 sm:p-6 shadow-sm">
        <div className="mx-auto max-w-2xl text-center">
          <h2 className="text-xl font-semibold text-gray-900">Connect Your Email Provider</h2>
          <p className="mt-1 text-sm text-gray-600">
            Configure the provider settings for sending and receiving emails.
          </p>
        </div>

        {activeConnectedProvider ? (
          <MailProviderCallout className="mx-auto mt-4 max-w-2xl">
            <p className="text-sm text-amber-900">
              <span className="font-semibold">{getProviderLabel(activeConnectedProvider)}</span>{" "}
              is currently connected for this administration.
            </p>
            <Button
              type="button"
              variant="secondary"
              onClick={openDisconnectConfirmModal}
              disabled={isLoading}
            >
              Disconnect
            </Button>
          </MailProviderCallout>
        ) : null}

        <div className="mx-auto mt-6 max-w-2xl space-y-3">
          {providers.map((provider) => {
            const blockedByAnotherProvider =
              !!activeConnectedProvider && activeConnectedProvider !== provider.key;
            return (
              <button
                key={provider.key}
                type="button"
                onClick={provider.onClick}
                disabled={isLoading || blockedByAnotherProvider}
                className="flex w-full items-center justify-between rounded-xl border border-gray-200 bg-white px-4 py-3 text-left transition hover:border-gray-300 hover:bg-gray-50 disabled:cursor-not-allowed disabled:opacity-60"
              >
                <div className="flex items-center gap-3">
                  <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-gray-50">
                    <MailProviderIcon provider={provider.key} variant="row" />
                  </div>
                  <div>
                    <p className="text-sm font-semibold text-gray-900">
                      {provider.connected ? `${provider.title} connected` : `Continue with ${provider.title}`}
                    </p>
                    <p className="mt-0.5 text-xs text-gray-500">
                      {provider.connected && provider.connectedEmail
                        ? provider.connectedEmail
                        : blockedByAnotherProvider
                          ? "Disconnect the active provider first"
                          : provider.subtitle}
                    </p>
                  </div>
                </div>
                <FiArrowRight className="text-gray-400" size={16} />
              </button>
            );
          })}
        </div>
      </div>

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
            This will disconnect the current mailbox for this administration. You can connect a
            different provider afterwards.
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
            {isLoading ? "Disconnecting..." : "Yes, Disconnect"}
          </Button>
        </div>
      </AppModal>
    </>
  );
}
