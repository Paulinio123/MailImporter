'use client';

import { useEffect, useState } from 'react';
import type { SingleValue } from 'react-select';
import type { Provider, FolderSelectOption } from '../types';
import {
  fetchMailboxFolders,
  getMailboxFolderSettings,
  updateMailboxFolderSettings,
  type MailboxFolderSettings,
} from '@/services/mailboxFolderSettingsApi';
import { mailProviderDisplayLabel } from '../utils/folderListUiModel';

export interface FolderOption extends FolderSelectOption {
  rawId: string;
}

export interface UseMailboxFolderSettingsModalParams {
  provider: Provider;
  userEmail: string;
  isOpen: boolean;
  onClose: () => void;
  onSaved: (importFolderId: string, processedFolderId: string) => void;
}

export interface MailboxFolderSettingsModalViewModel {
  loading: boolean;
  saving: boolean;
  error: string | null;
  folderOptions: FolderOption[];
  importValue: SingleValue<FolderOption>;
  processedValue: SingleValue<FolderOption>;
  handleImportChange: (option: SingleValue<FolderOption>) => void;
  handleProcessedChange: (option: SingleValue<FolderOption>) => void;
  handleSave: () => Promise<void>;
  providerLabel: string;
  canSave: boolean;
  menuPortalTarget: HTMLElement | null;
}

export type MailboxFolderSettingsModalViewProps = {
  isOpen: boolean;
  userEmail: string;
  connectSuccessBanner?: string;
  onClose: () => void;
} & MailboxFolderSettingsModalViewModel;

export function useMailboxFolderSettingsModal({
  provider,
  userEmail,
  isOpen,
  onClose,
  onSaved,
}: UseMailboxFolderSettingsModalParams): MailboxFolderSettingsModalViewModel {
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [folderOptions, setFolderOptions] = useState<FolderOption[]>([]);
  const [importFolderId, setImportFolderId] = useState<string>('');
  const [processedFolderId, setProcessedFolderId] = useState<string>('');

  useEffect(() => {
    if (!isOpen || !userEmail) return;

    let cancelled = false;
    const load = async () => {
      try {
        setLoading(true);
        setError(null);

        const [settings, folders] = await Promise.all([
          getMailboxFolderSettings(provider, userEmail).catch(() => null),
          fetchMailboxFolders(provider, userEmail),
        ]);

        if (cancelled) return;

        const options: FolderOption[] = folders.map((f) => {
          const id = f.id || f.name || f.displayName || f.label || '';
          const labelSource =
            f.displayName || f.name || f.label || id || 'Unnamed folder';
          return {
            value: id,
            rawId: id,
            label: labelSource,
          };
        });

        setFolderOptions(options);

        const resolved: MailboxFolderSettings | null = settings ?? {
          importFolderId: null,
          processedFolderId: null,
        };

        if (resolved.importFolderId) {
          setImportFolderId(resolved.importFolderId);
        } else if (options.length > 0) {
          const preferred =
            options.find(
              (o) => o.label.toUpperCase() === 'INBOX' || o.value.toUpperCase() === 'INBOX',
            ) ?? options[0];
          setImportFolderId(preferred.value);
        } else {
          setImportFolderId('');
        }

        if (resolved.processedFolderId) {
          setProcessedFolderId(resolved.processedFolderId);
        } else if (options.length > 0) {
          const preferred =
            options.find(
              (o) => o.label.toUpperCase() === 'INBOX' || o.value.toUpperCase() === 'INBOX',
            ) ?? options[0];
          setProcessedFolderId(preferred.value);
        } else {
          setProcessedFolderId('');
        }
      } catch (err) {
        if (cancelled) return;
        const message =
          err instanceof Error ? err.message : 'Failed to load folder settings.';
        setError(message);
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    };

    void load();

    return () => {
      cancelled = true;
    };
  }, [isOpen, provider, userEmail]);

  const handleImportChange = (option: SingleValue<FolderOption>) => {
    if (option) {
      setImportFolderId(option.value);
    }
  };

  const handleProcessedChange = (option: SingleValue<FolderOption>) => {
    if (option) {
      setProcessedFolderId(option.value);
    }
  };

  const handleSave = async () => {
    if (!importFolderId || !processedFolderId) return;
    try {
      setSaving(true);
      setError(null);
      await updateMailboxFolderSettings({
        provider,
        userEmail,
        importFolderId,
        processedFolderId,
      });
      onSaved(importFolderId, processedFolderId);
      onClose();
    } catch (err) {
      const message =
        err instanceof Error ? err.message : 'Failed to save folder settings.';
      setError(message);
    } finally {
      setSaving(false);
    }
  };

  const providerLabel = mailProviderDisplayLabel(provider);
  const importValue = folderOptions.find((o) => o.value === importFolderId) ?? null;
  const processedValue = folderOptions.find((o) => o.value === processedFolderId) ?? null;
  const canSave = !!importFolderId && !!processedFolderId && !saving;
  const menuPortalTarget = typeof window !== 'undefined' ? document.body : null;

  return {
    loading,
    saving,
    error,
    folderOptions,
    importValue,
    processedValue,
    handleImportChange,
    handleProcessedChange,
    handleSave,
    providerLabel,
    canSave,
    menuPortalTarget,
  };
}
