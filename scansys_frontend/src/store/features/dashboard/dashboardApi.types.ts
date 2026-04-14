export interface DashboardStats {
  totalEmails: number;
  thisWeekEmails: number;
  weeklyGrowth: number;
  successRate: number;
  successRateGrowth: number;
  totalInvoices: number;
  successfulInvoices: number;
}

export interface VolumeDataset {
  provider: string;
  label: string;
  data: number[];
}

export interface EmailVolumeData {
  labels: string[];
  datasets: VolumeDataset[];
}

export interface ProviderSplitItem {
  name: string;
  label: string;
  count: number;
  percentage: number;
}

export interface ProviderSplitData {
  total: number;
  providers: ProviderSplitItem[];
}
