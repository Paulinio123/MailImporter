import type { MailProvider } from '@/libs/utils/providerConnection';
import type { ProviderSplitData } from '@/store/features/dashboard/dashboardApi';
import {
  PROVIDER_COLORS,
  FALLBACK_CHART_COLOR,
  dashboardDatasetKeysForProvider,
} from './constants';

export interface DonutChartRow {
  name: string;
  value: number;
  percentage: number;
  color: string;
}

export function buildProviderDonutChartData(
  data: ProviderSplitData | null,
  activeConnectedProvider: MailProvider | null
): DonutChartRow[] {
  const keySet =
    activeConnectedProvider != null
      ? new Set(dashboardDatasetKeysForProvider(activeConnectedProvider))
      : null;
  const providers = (data?.providers ?? []).filter(
    (p) => keySet != null && keySet.has(p.name) && p.count > 0
  );
  const total = providers.reduce((sum, p) => sum + p.count, 0);
  return providers.map((p) => ({
    name: p.label,
    value: p.count,
    percentage: total > 0 ? (p.count / total) * 100 : 0,
    color: PROVIDER_COLORS[p.name] ?? FALLBACK_CHART_COLOR,
  }));
}
