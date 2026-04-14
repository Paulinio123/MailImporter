'use client';

import { useMailboxFolderSettingsModal } from '../../functional/molecules/useMailboxFolderSettingsModal';
import type { UseMailboxFolderSettingsModalParams } from '../../functional/molecules/useMailboxFolderSettingsModal';
import { MailboxFolderSettingsModalView } from '../../ui/molecules/MailboxFolderSettingsModalView';

export type MailboxFolderSettingsModalConnectedProps = UseMailboxFolderSettingsModalParams & {
  connectSuccessBanner?: string;
};

export function MailboxFolderSettingsModal({
  connectSuccessBanner,
  ...hookParams
}: MailboxFolderSettingsModalConnectedProps) {
  const vm = useMailboxFolderSettingsModal(hookParams);
  return (
    <MailboxFolderSettingsModalView
      isOpen={hookParams.isOpen}
      userEmail={hookParams.userEmail}
      connectSuccessBanner={connectSuccessBanner}
      onClose={hookParams.onClose}
      {...vm}
    />
  );
}
