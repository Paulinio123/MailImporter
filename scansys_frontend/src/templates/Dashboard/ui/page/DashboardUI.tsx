"use client";
import React from 'react';
import dynamic from 'next/dynamic';
import { FiAlertTriangle } from 'react-icons/fi';
import { AppModal } from '@/components/atoms/AppModal';
import { Button } from '@/components/atoms/Button';
import { StatsRow } from '../atoms/StatsRow';
import { EmailVolumeChartSkeleton, ProviderDonutChartSkeleton } from '../atoms/Skeletons';

const EmailVolumeChart = dynamic(
  () => import('../atoms/EmailVolumeChart').then((m) => m.EmailVolumeChart),
  { loading: () => <EmailVolumeChartSkeleton />, ssr: false }
);

const ProviderDonutChart = dynamic(
  () => import('../atoms/ProviderDonutChart').then((m) => m.ProviderDonutChart),
  { loading: () => <ProviderDonutChartSkeleton />, ssr: false }
);
import type {
  DashboardStats,
  ProviderSplitData,
  VolumeDataset,
} from '@/store/features/dashboard/dashboardApi';
import type { MailProvider } from '@/libs/utils/providerConnection';

export type DashboardUIProps = {
  integrationsSlot: React.ReactNode;
  activeConnectedProvider: MailProvider | null;
  stats: DashboardStats | null;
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
  onDismissOrganizationSetupModal: () => void;
  onOpenOrganizationSettings: () => void;
};

export const DashboardUI: React.FC<DashboardUIProps> = ({
  integrationsSlot,
  activeConnectedProvider,
  stats,
  emailVolumeChart,
  providerSplit,
  isLoadingStats,
  isLoadingVolume,
  isLoadingSplit,
  needsOrganizationSetup,
  showOrganizationSetupModal,
  onDismissOrganizationSetupModal,
  onOpenOrganizationSettings,
}) => {
  return (
    <div className="min-h-screen bg-gray-50/50">
      <div className="max-w-5xl mx-auto px-3 sm:px-6 lg:px-8 py-5 sm:py-8 space-y-5 sm:space-y-8">
        {needsOrganizationSetup && (
          <div className="rounded-xl border border-amber-200 bg-amber-50 px-4 py-3">
            <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
              <div className="flex items-start gap-2">
                <FiAlertTriangle className="mt-0.5 text-amber-600" size={18} />
                <p className="text-sm text-amber-900">
                  First complete your organization setup before continuing with dashboard data.
                </p>
              </div>
              <Button type="button" size="sm" onClick={onOpenOrganizationSettings}>
                Setup Organization
              </Button>
            </div>
          </div>
        )}

        {integrationsSlot}

        {/* ── KPI cards ─────────────────────────────────────────── */}
        <StatsRow
          activeConnectedProvider={activeConnectedProvider}
          stats={stats}
          isLoading={isLoadingStats}
        />

        {/* ── Charts row ────────────────────────────────────────── */}
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-5">
          <div className="lg:col-span-2">
            <EmailVolumeChart
              activeConnectedProvider={activeConnectedProvider}
              isLoading={isLoadingVolume}
              volumeForActive={emailVolumeChart.volumeForActive}
              chartData={emailVolumeChart.chartData}
              anyConnected={emailVolumeChart.anyConnected}
            />
          </div>
          <div className="lg:col-span-1">
            <ProviderDonutChart
              activeConnectedProvider={activeConnectedProvider}
              data={providerSplit}
              isLoading={isLoadingSplit}
            />
          </div>
        </div>

      </div>

      <AppModal
        isOpen={showOrganizationSetupModal}
        onClose={onDismissOrganizationSetupModal}
        panelClassName="max-w-lg"
      >
        <div className="px-6 py-5 border-b border-gray-100">
          <h2 className="text-lg font-semibold text-gray-900">Organization setup required</h2>
          <p className="mt-2 text-sm text-gray-600">
            No administration is configured yet. First complete organization settings to continue.
          </p>
        </div>
        <div className="px-6 py-4 flex items-center justify-end gap-2">
          <Button type="button" variant="secondary" onClick={onDismissOrganizationSetupModal}>
            Later
          </Button>
          <Button type="button" onClick={onOpenOrganizationSettings}>
            Open Organization Settings
          </Button>
        </div>
      </AppModal>
    </div>
  );
};
