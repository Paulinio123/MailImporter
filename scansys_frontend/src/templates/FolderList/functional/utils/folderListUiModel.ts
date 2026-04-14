import type { Provider, Folder, FolderSelectOption } from '../types';

export function mailProviderDisplayLabel(provider: Provider): string {
  if (provider === 'outlook') return 'Outlook';
  if (provider === 'imap') return 'Microsoft Exchange Server';
  return 'Gmail';
}

export function foldersToFolderSelectOptions(
  provider: Provider,
  folders: Folder[]
): FolderSelectOption[] {
  return folders.map((folder) => {
    const value = folder.id || folder.name || folder.displayName || '';
    const name =
      provider === 'outlook' || provider === 'imap'
        ? folder.displayName || folder.name || 'Unnamed folder'
        : folder.name || folder.displayName || 'Unnamed folder';
    const unread =
      provider === 'outlook' || provider === 'imap'
        ? folder.unreadItemCount || 0
        : folder.messagesUnread || 0;
    return {
      value,
      label: unread > 0 ? `${name} (${unread} unread)` : name,
    };
  });
}
