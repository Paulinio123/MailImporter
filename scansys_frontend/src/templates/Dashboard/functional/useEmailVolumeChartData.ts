'use client';

import { useMemo } from 'react';
import type { MailProvider } from '@/libs/utils/providerConnection';
import type { EmailVolumeData } from '@/store/features/dashboard/dashboardApi';
import {
  buildEmailVolumeChartRows,
  filterEmailVolumeForActiveProvider,
} from './emailVolumeChartModel';

export function useEmailVolumeChartData(
  data: EmailVolumeData | null,
  activeConnectedProvider: MailProvider | null
) {
  const volumeForActive = useMemo(
    () => filterEmailVolumeForActiveProvider(data, activeConnectedProvider),
    [data, activeConnectedProvider]
  );

  const chartData = useMemo(
    () => buildEmailVolumeChartRows(volumeForActive),
    [volumeForActive]
  );

  const anyConnected = activeConnectedProvider != null;

  return { volumeForActive, chartData, anyConnected };
}
