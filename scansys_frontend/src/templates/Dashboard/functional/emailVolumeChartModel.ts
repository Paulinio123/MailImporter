import type { MailProvider } from '@/libs/utils/providerConnection';
import type { EmailVolumeData } from '@/store/features/dashboard/dashboardApi';
import { dashboardDatasetKeysForProvider } from './constants';

export function filterEmailVolumeForActiveProvider(
  data: EmailVolumeData | null,
  activeConnectedProvider: MailProvider | null
): Pick<EmailVolumeData, 'labels' | 'datasets'> | null {
  if (!data?.labels?.length || !activeConnectedProvider) return null;
  const keys = new Set(dashboardDatasetKeysForProvider(activeConnectedProvider));
  const datasets = data.datasets.filter((ds) => keys.has(ds.provider));
  if (!datasets.length) return null;
  return { labels: data.labels, datasets };
}

export function buildEmailVolumeChartRows(
  volumeForActive: Pick<EmailVolumeData, 'labels' | 'datasets'> | null
): Record<string, string | number>[] {
  if (!volumeForActive?.labels?.length) return [];
  return volumeForActive.labels.map((label, i) => {
    const row: Record<string, string | number> = { day: label };
    volumeForActive.datasets.forEach((ds) => {
      row[ds.label] = ds.data[i] ?? 0;
    });
    return row;
  });
}
