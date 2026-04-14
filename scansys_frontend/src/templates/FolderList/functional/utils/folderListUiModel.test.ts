import { describe, expect, it } from 'vitest';
import { mailProviderDisplayLabel, foldersToFolderSelectOptions } from './folderListUiModel';
import type { Folder } from '../types';

describe('mailProviderDisplayLabel', () => {
  it('returns labels for each provider', () => {
    expect(mailProviderDisplayLabel('gmail')).toBe('Gmail');
    expect(mailProviderDisplayLabel('outlook')).toBe('Outlook');
    expect(mailProviderDisplayLabel('imap')).toBe('Microsoft Exchange Server');
  });
});

describe('foldersToFolderSelectOptions', () => {
  const base: Folder = { id: 'inbox-1', name: 'INBOX' };

  it('builds value and label for Gmail using messagesUnread', () => {
    const opts = foldersToFolderSelectOptions('gmail', [{ ...base, messagesUnread: 2 }]);
    expect(opts[0]?.value).toBe('inbox-1');
    expect(opts[0]?.label).toContain('2 unread');
  });

  it('uses unreadItemCount for Outlook', () => {
    const opts = foldersToFolderSelectOptions(
      'outlook',
      [{ id: 'x', displayName: 'Inbox', unreadItemCount: 1 }]
    );
    expect(opts[0]?.label).toContain('1 unread');
  });

  it('omits unread suffix when zero', () => {
    const opts = foldersToFolderSelectOptions('gmail', [{ ...base, messagesUnread: 0 }]);
    expect(opts[0]?.label).toBe('INBOX');
  });
});
