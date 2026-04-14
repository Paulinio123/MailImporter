export type PlatformOrgColumnKey =
  | 'index'
  | 'name'
  | 'userCount'
  | 'administrationCount'
  | 'role'
  | 'status'
  | 'action';

export const PLATFORM_ORG_TABLE_COLUMNS: ReadonlyArray<{
  key: PlatformOrgColumnKey;
  label: string;
  align?: 'left' | 'right' | 'center';
}> = [
  { key: 'index', label: 'S.No', align: 'left' },
  { key: 'name', label: 'Organization Name', align: 'left' },
  { key: 'userCount', label: 'Users', align: 'right' },
  { key: 'administrationCount', label: 'Administrations', align: 'right' },
  { key: 'role', label: 'Role', align: 'left' },
  { key: 'status', label: 'Status', align: 'left' },
  { key: 'action', label: 'Action', align: 'right' },
];

export const PLATFORM_ORG_PAGE_SIZE_OPTIONS = [10, 20, 50] as const;

export const PLATFORM_ORG_FILTERS = {
  allStatuses: 'All statuses',
  allRoles: 'All roles',
  searchPlaceholder: 'Search by organization name...',
} as const;

export const PLATFORM_ORG_ROLE_FILTER_OPTIONS = [
  PLATFORM_ORG_FILTERS.allRoles,
  'Administrator',
  'User',
] as const;

export const PLATFORM_ORG_STATUS_FILTER_OPTIONS = [
  PLATFORM_ORG_FILTERS.allStatuses,
  'active',
  'inactive',
  'suspended',
  /** When backend supports it: list soft-deleted organizations for restore. */
  'deleted',
] as const;

