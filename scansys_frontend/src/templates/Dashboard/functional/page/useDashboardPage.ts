// Dashboard page business logic (NO JSX)
import { useEffect, useState } from 'react';
import { useAuthContext } from '@/contexts/AuthContext';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import {
  fetchDashboardStatsThunk,
  fetchEmailVolumeThunk,
  fetchProviderSplitThunk,
} from '@/store/features/dashboard/dashboardSlice';
import { fetchOrganizationAdministrationsThunk } from '@/store/features/organizationSettings/organizationSettingsSlice';
import {
  selectDashboardStats,
  selectEmailVolume,
  selectProviderSplit,
  selectIsLoadingStats,
  selectIsLoadingVolume,
  selectIsLoadingSplit,
} from '@/store/features/dashboard/dashboardSelectors';
import {
  selectOrganizationAdministrations,
  selectOrganizationAdministrationsIsLoading,
} from '@/store/features/organizationSettings/organizationSettingsSelectors';
import { useIntegrationsPage } from '@/templates/Integrations/functional/page/useIntegrationsPage';
import type { UseIntegrationsPageReturn } from '@/templates/Integrations/functional/types';
import type { DashboardStats, EmailVolumeData, ProviderSplitData } from '@/store/features/dashboard/dashboardApi';
import { getActiveConnectedProvider, type MailProvider } from '@/libs/utils/providerConnection';
import { useEmailVolumeChartData } from '@/templates/Dashboard/functional/useEmailVolumeChartData';
import type { VolumeDataset } from '@/store/features/dashboard/dashboardApi';

// ─── Return type ──────────────────────────────────────────────────────────────

export interface UseDashboardPageReturn {
  integrationsProps: UseIntegrationsPageReturn;
  activeConnectedProvider: MailProvider | null;
  stats: DashboardStats | null;
  emailVolume: EmailVolumeData | null;
  emailVolumeChart: {
    volumeForActive: { labels: string[]; datasets: VolumeDataset[] } | null;
    chartData: Record<string, string | number>[];
    anyConnected: boolean;
  };
  providerSplit: ProviderSplitData | null;
  isLoadingStats: boolean;
  isLoadingVolume: boolean;
  isLoadingSplit: boolean;
  needsOrganizationSetup: boolean;
  showOrganizationSetupModal: boolean;
  dismissOrganizationSetupModal: () => void;
}

// ─── Hook ─────────────────────────────────────────────────────────────────────

export const useDashboardPage = (): UseDashboardPageReturn => {
  const dispatch = useAppDispatch();
  const { user } = useAuthContext();
  const integrationsProps = useIntegrationsPage();

  // Dashboard analytics state
  const stats           = useAppSelector(selectDashboardStats);
  const emailVolume     = useAppSelector(selectEmailVolume);
  const providerSplit   = useAppSelector(selectProviderSplit);
  const isLoadingStats  = useAppSelector(selectIsLoadingStats);
  const isLoadingVolume = useAppSelector(selectIsLoadingVolume);
  const isLoadingSplit  = useAppSelector(selectIsLoadingSplit);
  const integrationStatus = useAppSelector((state) => state.integrationStatus);
  const activeConnectedProvider = getActiveConnectedProvider(integrationStatus);
  const administrations = useAppSelector(selectOrganizationAdministrations);
  const isLoadingAdministrations = useAppSelector(selectOrganizationAdministrationsIsLoading);
  const [showOrganizationSetupModal, setShowOrganizationSetupModal] = useState(false);

  const needsOrganizationSetup =
    !!user && !isLoadingAdministrations && administrations.length === 0;

  const emailVolumeChart = useEmailVolumeChartData(emailVolume, activeConnectedProvider);

  // Fetch all three dashboard endpoints on mount / userId change
  useEffect(() => {
    if (!user) return;
    void dispatch(fetchDashboardStatsThunk());
    void dispatch(fetchEmailVolumeThunk({ days: 7 }));
    void dispatch(fetchProviderSplitThunk());
    void dispatch(fetchOrganizationAdministrationsThunk());
  }, [dispatch, user]);

  useEffect(() => {
    if (!needsOrganizationSetup || !user?.id) return;
    if (typeof window === 'undefined') return;

    const promptKey = `org-setup-prompt-shown-${user.id}`;
    const alreadyShown = sessionStorage.getItem(promptKey) === '1';
    if (!alreadyShown) {
      setShowOrganizationSetupModal(true);
      sessionStorage.setItem(promptKey, '1');
    }
  }, [needsOrganizationSetup, user?.id]);

  const dismissOrganizationSetupModal = () => {
    setShowOrganizationSetupModal(false);
  };

  return {
    integrationsProps,
    activeConnectedProvider,
    stats,
    emailVolume,
    emailVolumeChart,
    providerSplit,
    isLoadingStats,
    isLoadingVolume,
    isLoadingSplit,
    needsOrganizationSetup,
    showOrganizationSetupModal,
    dismissOrganizationSetupModal,
  };
};
