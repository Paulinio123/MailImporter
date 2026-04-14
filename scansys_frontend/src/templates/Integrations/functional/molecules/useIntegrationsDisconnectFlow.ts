'use client';

import { useState, useCallback } from 'react';
import { toast } from 'react-hot-toast';
import type { AppDispatch } from '@/store';
import { fetchIntegrationStatusThunk } from '@/store/integrationStatusSlice';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { apiFetch } from '@/libs/utils/apiFetch';
import { readServiceErrorMessage, serviceApiBaseUrl } from '@/services/serviceApi.utils';
import { getProviderLabel, type MailProvider } from '@/libs/utils/providerConnection';

export interface UseIntegrationsDisconnectFlowReturn {
  disconnectActiveProvider: () => Promise<void>;
  showDisconnectConfirmModal: boolean;
  openDisconnectConfirmModal: () => void;
  closeDisconnectConfirmModal: () => void;
  confirmDisconnectActiveProvider: () => Promise<void>;
  isDisconnecting: boolean;
}

/** Disconnect active mailbox provider + confirmation modal state (Integrations / org settings). */
export function useIntegrationsDisconnectFlow(
  dispatch: AppDispatch,
  activeConnectedProvider: MailProvider | null
): UseIntegrationsDisconnectFlowReturn {
  const [showDisconnectConfirmModal, setShowDisconnectConfirmModal] = useState(false);
  const [isDisconnecting, setIsDisconnecting] = useState(false);

  const openDisconnectConfirmModal = useCallback(() => {
    setShowDisconnectConfirmModal(true);
  }, []);

  const closeDisconnectConfirmModal = useCallback(() => {
    setShowDisconnectConfirmModal(false);
  }, []);

  const disconnectActiveProvider = useCallback(async () => {
    if (!activeConnectedProvider) {
      toast.error('No connected provider found.');
      return;
    }

    setIsDisconnecting(true);
    try {
      const baseUrl = serviceApiBaseUrl();
      const query = new URLSearchParams({ type: activeConnectedProvider }).toString();
      const res = await apiFetch(`${baseUrl}/api/mailbox/connection?${query}`, {
        method: 'DELETE',
        headers: jsonHeaders(),
      });
      if (!res.ok) {
        throw new Error(
          await readServiceErrorMessage(res, `Failed to disconnect provider (${res.status})`)
        );
      }

      await dispatch(fetchIntegrationStatusThunk()).unwrap();
      toast.success(`${getProviderLabel(activeConnectedProvider)} disconnected successfully.`);
    } catch (error) {
      const message = error instanceof Error ? error.message : 'Failed to disconnect provider';
      toast.error(message);
    } finally {
      setIsDisconnecting(false);
    }
  }, [activeConnectedProvider, dispatch]);

  const confirmDisconnectActiveProvider = useCallback(async () => {
    await disconnectActiveProvider();
    setShowDisconnectConfirmModal(false);
  }, [disconnectActiveProvider]);

  return {
    disconnectActiveProvider,
    showDisconnectConfirmModal,
    openDisconnectConfirmModal,
    closeDisconnectConfirmModal,
    confirmDisconnectActiveProvider,
    isDisconnecting,
  };
}
