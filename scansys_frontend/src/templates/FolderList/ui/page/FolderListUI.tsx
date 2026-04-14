"use client";
import type { UseFolderListPageReturn } from '../../functional/types';
import { HeaderSection } from '../molecules';
import { EmailDetailModal } from '../molecules/EmailDetailModal';
import { MailboxFolderSettingsModal } from '../../combined/molecules/MailboxFolderSettingsModal';
import { AppInlineError } from '@/components/feedback';
import { FoldersLoadingMessage } from '../atoms/FoldersLoadingMessage';
import { EmailSections } from '../atoms/EmailSections';
import { GmailReconnectModal } from '../atoms/GmailReconnectModal';

export type FolderListUIProps = UseFolderListPageReturn;

export const FolderListUI = ({
  handleEmailClick,
  handleDownloadAttachment,
  handleFolderChange,
  handleGmailConnect,
  handleGmailModalCancel,
  mailState,
  mailboxUserEmail,
  providerLabel,
  folderOptions,
  selectedFolderOption,
  actionOptions,
  headerActionSelection,
  onHeaderActionSelection,
  showGmailModal,
  isGmailConnecting,
  showMailboxFolderSettingsModal,
  closeMailboxFolderSettings,
  handleFolderSettingsSaved,
}: FolderListUIProps) => {
  return (
    <div className="min-h-screen bg-gray-50 py-2">
      <div className="max-w-full mx-auto px-4 space-y-2">
        <HeaderSection
          providerLabel={providerLabel}
          isConnected={mailState.isConnected}
          selectedFolderLabel={selectedFolderOption?.label}
          folderOptions={folderOptions}
          selectedFolderOption={selectedFolderOption}
          actionOptions={actionOptions}
          onFolderChange={handleFolderChange}
          foldersCount={mailState.folders.length}
          provider={mailState.provider}
          headerActionSelection={headerActionSelection}
          onHeaderActionSelection={onHeaderActionSelection}
        />

        <AppInlineError message={mailState.error} />
        <FoldersLoadingMessage
          isLoading={mailState.isLoading}
          provider={mailState.provider}
        />

        <section className="overflow-hidden">
          <EmailSections
          mailState={mailState}
          providerLabel={providerLabel}
          onEmailClick={handleEmailClick}
          onDownloadAttachment={handleDownloadAttachment}
        />
        </section>

        {/* Email Detail Modal */}
        {mailState.selectedEmail && (
          <EmailDetailModal
            email={mailState.selectedEmail}
            onClose={() => handleEmailClick(null)}
            onDownloadAttachment={handleDownloadAttachment}
          />
        )}

        {/* Gmail Connection Modal */}
        <GmailReconnectModal
          isOpen={showGmailModal && mailState.provider === 'gmail'}
          isLoading={isGmailConnecting}
          onConnect={handleGmailConnect}
          onCancel={handleGmailModalCancel}
        />

        <MailboxFolderSettingsModal
          isOpen={showMailboxFolderSettingsModal && !!mailboxUserEmail}
          provider={mailState.provider}
          userEmail={mailboxUserEmail ?? ''}
          onClose={closeMailboxFolderSettings}
          onSaved={handleFolderSettingsSaved}
        />
      </div>
    </div>
  );
};
