"use client";
import { useDashboardPage } from '../../functional/page/useDashboardPage';
import { IntegrationsUI } from '@/templates/Integrations/ui/page/IntegrationsUI';
import { DashboardUI } from '../../ui/page/DashboardUI';
import { useRouter } from 'next/navigation';
import { ROUTES } from '@/configs/urlConstants';

export const DashboardPage = () => {
  const router = useRouter();
  const {
    integrationsProps,
    activeConnectedProvider,
    stats,
    emailVolumeChart,
    providerSplit,
    isLoadingStats,
    isLoadingVolume,
    isLoadingSplit,
    needsOrganizationSetup,
    showOrganizationSetupModal,
    dismissOrganizationSetupModal,
  } = useDashboardPage();

  return (
    <DashboardUI
      activeConnectedProvider={activeConnectedProvider}
      stats={stats}
      emailVolumeChart={emailVolumeChart}
      providerSplit={providerSplit}
      isLoadingStats={isLoadingStats}
      isLoadingVolume={isLoadingVolume}
      isLoadingSplit={isLoadingSplit}
      needsOrganizationSetup={needsOrganizationSetup}
      showOrganizationSetupModal={showOrganizationSetupModal}
      onDismissOrganizationSetupModal={dismissOrganizationSetupModal}
      onOpenOrganizationSettings={() => router.push(ROUTES.ORGANIZATION_SETTINGS)}
      integrationsSlot={<IntegrationsUI {...integrationsProps} hideProviderCards />}
    />
  );
};
