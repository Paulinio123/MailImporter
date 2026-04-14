'use client';

import { useCallback, useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { toast } from 'react-hot-toast';
import { useAuthContext } from '@/contexts/AuthContext';
import { ROUTES } from '@/configs/urlConstants';
import {
  deletePlatformOrganization,
  fetchPlatformOrganizationsApi,
  restorePlatformOrganization,
  type PlatformOrganizationSummary,
} from '@/store/features/organizationSettings/organizationSettingsApi';
import { useApplyPlatformOrganizationContext } from './useApplyPlatformOrganizationContext';

export interface PlatformOrganizationDetailPageState {
  /** True until auth is initialized and the user is a super-admin; used by the page shell, not the view. */
  showAccessLoading: boolean;
  ready: boolean;
  error: string | null;
  summary: PlatformOrganizationSummary | null;
  organizationId: string;
  isOrgDeleted: boolean;
  deleteOpen: boolean;
  restoreOpen: boolean;
  orgActionBusy: boolean;
  openDeleteModal: () => void;
  closeDeleteModal: () => void;
  openRestoreModal: () => void;
  closeRestoreModal: () => void;
  confirmDeleteOrganization: () => Promise<void>;
  confirmRestoreOrganization: () => Promise<void>;
}

export function usePlatformOrganizationDetailPage(
  organizationId: string
): PlatformOrganizationDetailPageState {
  const router = useRouter();
  const { user, isInitialized } = useAuthContext();
  const { ready, error } = useApplyPlatformOrganizationContext(organizationId);
  const [summary, setSummary] = useState<PlatformOrganizationSummary | null>(null);
  const [deleteOpen, setDeleteOpen] = useState(false);
  const [restoreOpen, setRestoreOpen] = useState(false);
  const [orgActionBusy, setOrgActionBusy] = useState(false);

  const isOrgDeleted = summary?.status?.toLowerCase() === 'deleted';

  const loadSummary = useCallback(
    (onFetchError: 'clear' | 'keep') => {
      void fetchPlatformOrganizationsApi()
        .then((rows) => setSummary(rows.find((r) => r.id === organizationId) ?? null))
        .catch(() => {
          if (onFetchError === 'clear') {
            setSummary(null);
          }
        });
    },
    [organizationId]
  );

  const refreshSummary = useCallback(() => loadSummary('keep'), [loadSummary]);

  useEffect(() => {
    if (!isInitialized || !user?.isSuperAdmin) return;
    loadSummary('clear');
  }, [isInitialized, user?.isSuperAdmin, organizationId, loadSummary]);

  useEffect(() => {
    if (!isInitialized) return;
    if (!user?.isSuperAdmin) {
      router.replace(ROUTES.DASHBOARD);
    }
  }, [isInitialized, user?.isSuperAdmin, router]);

  const handleDeleteOrganization = useCallback(async () => {
    setOrgActionBusy(true);
    try {
      await deletePlatformOrganization(organizationId);
      toast.success('Organization deactivated.');
      setDeleteOpen(false);
      router.push(ROUTES.PLATFORM_ORGANIZATIONS);
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Failed to delete organization.');
    } finally {
      setOrgActionBusy(false);
    }
  }, [organizationId, router]);

  const handleRestoreOrganization = useCallback(async () => {
    setOrgActionBusy(true);
    try {
      await restorePlatformOrganization(organizationId);
      toast.success('Organization restored.');
      setRestoreOpen(false);
      refreshSummary();
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Failed to restore organization.');
    } finally {
      setOrgActionBusy(false);
    }
  }, [organizationId, refreshSummary]);

  const openDeleteModal = useCallback(() => setDeleteOpen(true), []);
  const closeDeleteModal = useCallback(() => setDeleteOpen(false), []);
  const openRestoreModal = useCallback(() => setRestoreOpen(true), []);
  const closeRestoreModal = useCallback(() => setRestoreOpen(false), []);

  const showAccessLoading = !isInitialized || !user?.isSuperAdmin;

  return {
    showAccessLoading,
    ready,
    error,
    summary,
    organizationId,
    isOrgDeleted,
    deleteOpen,
    restoreOpen,
    orgActionBusy,
    openDeleteModal,
    closeDeleteModal,
    openRestoreModal,
    closeRestoreModal,
    confirmDeleteOrganization: handleDeleteOrganization,
    confirmRestoreOrganization: handleRestoreOrganization,
  };
}
