import type { PlatformOrganizationSummary } from '@/store/features/organizationSettings/organizationSettingsApi.types';
import type { PlatformOrgColumnKey } from "./constants";

export type PlatformOrganizationsCellValue =
  | { type: "text"; value: string; mono?: boolean; strong?: boolean }
  | { type: "status"; value: string; className: string }
  | { type: "action"; organizationId: string; label: string };

export interface UsePlatformOrganizationsListPageReturn {
  loading: boolean;
  err: string | null;
  rows: PlatformOrganizationSummary[];
  paginatedRows: PlatformOrganizationSummary[];
  totalCount: number;
  statusOptions: string[];
  roleOptions: string[];
  search: string;
  statusFilter: string;
  roleFilter: string;
  page: number;
  totalPages: number;
  pageSize: number;
  setSearch: (value: string) => void;
  setStatusFilter: (value: string) => void;
  setRoleFilter: (value: string) => void;
  setPage: (value: number) => void;
  setPageSize: (value: number) => void;
  getCellValue: (org: PlatformOrganizationSummary, key: PlatformOrgColumnKey) => PlatformOrganizationsCellValue;
}

