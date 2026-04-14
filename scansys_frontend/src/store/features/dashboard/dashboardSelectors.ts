import type { RootState } from '@/store';

export const selectDashboardStats       = (state: RootState) => state.dashboard.stats;
export const selectEmailVolume          = (state: RootState) => state.dashboard.emailVolume;
export const selectProviderSplit        = (state: RootState) => state.dashboard.providerSplit;
export const selectIsLoadingStats       = (state: RootState) => state.dashboard.isLoadingStats;
export const selectIsLoadingVolume      = (state: RootState) => state.dashboard.isLoadingVolume;
export const selectIsLoadingSplit       = (state: RootState) => state.dashboard.isLoadingSplit;
export const selectDashboardError       = (state: RootState) => state.dashboard.error;
