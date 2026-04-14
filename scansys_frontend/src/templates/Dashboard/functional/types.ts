import type React from 'react';
import type {
  DashboardStats,
  ProviderSplitData,
  VolumeDataset,
} from '@/store/features/dashboard/dashboardApi';
import type { MailProvider } from '@/libs/utils/providerConnection';

// ─── StatsRow ─────────────────────────────────────────────────────────────────

export interface StatCardProps {
  icon: React.ReactNode;
  label: string;
  value: string;
  sub: string;
  iconBg: string;
  iconColor: string;
  trend?: { value: string; positive: boolean };
  /** Overrides default numeric-sized value line (e.g. provider name). */
  valueClassName?: string;
  /** Overrides sub line (e.g. allow wrap). */
  subClassName?: string;
}

export interface StatsRowProps {
  activeConnectedProvider: MailProvider | null;
  stats: DashboardStats | null;
  isLoading: boolean;
}

// ─── EmailVolumeChart ─────────────────────────────────────────────────────────

export interface EmailVolumeChartProps {
  activeConnectedProvider: MailProvider | null;
  isLoading: boolean;
  volumeForActive: { labels: string[]; datasets: VolumeDataset[] } | null;
  chartData: Record<string, string | number>[];
  anyConnected: boolean;
}

// ─── ProviderDonutChart ───────────────────────────────────────────────────────

export interface ProviderDonutChartProps {
  activeConnectedProvider: MailProvider | null;
  data: ProviderSplitData | null;
  isLoading: boolean;
}

// ─── Chart tooltip props ──────────────────────────────────────────────────────

export interface VolumeTooltipProps {
  active?: boolean;
  payload?: { color: string; name: string; value: number }[];
  label?: string;
}

export interface DonutTooltipProps {
  active?: boolean;
  payload?: { name: string; value: number; payload: { color: string } }[];
}
