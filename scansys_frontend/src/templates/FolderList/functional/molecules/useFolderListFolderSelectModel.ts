'use client';

import { useMemo } from 'react';
import type { MailState } from '@/store/mailSlice';
import type { FolderSelectOption, Provider } from '../types';
import { foldersToFolderSelectOptions, mailProviderDisplayLabel } from '../utils/folderListUiModel';

export interface UseFolderListFolderSelectModelReturn {
  providerLabel: string;
  folderOptions: FolderSelectOption[];
  selectedFolderOption: FolderSelectOption | null;
}

/** Provider label string + react-select options derived from Redux folders. */
export function useFolderListFolderSelectModel(
  provider: Provider,
  folders: MailState['folders'],
  selectedFolderId: string
): UseFolderListFolderSelectModelReturn {
  const providerLabel = useMemo(() => mailProviderDisplayLabel(provider), [provider]);

  const folderOptions = useMemo<FolderSelectOption[]>(
    () => foldersToFolderSelectOptions(provider, folders),
    [folders, provider]
  );

  const selectedFolderOption = useMemo(
    () => folderOptions.find((option) => option.value === selectedFolderId) ?? null,
    [folderOptions, selectedFolderId]
  );

  return { providerLabel, folderOptions, selectedFolderOption };
}
