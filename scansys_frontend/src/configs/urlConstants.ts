/**
 * Centralized URL/route constants for the application.
 * Use these instead of hardcoded path strings for navigation and links.
 */
export const ROUTES = {
  HOME: '/',
  LOGIN: '/login',
  ACCEPT_INVITATION: '/accept-invitation',
  REGISTER: '/register',
  DASHBOARD: '/dashboard',
  DASHBOARD_CUSTOMERS: '/dashboard/customers',
  /** Platform admin: list all tenants; detail at /platform/organizations/[id] */
  PLATFORM_ORGANIZATIONS: '/platform/organizations',
  SETTINGS: '/settings',
  ORGANIZATION_SETTINGS: '/organization-settings',
  /** Optional full mail UI; app flow no longer navigates here after connect (see sidebar / integrations). */
  FOLDER_LIST: '/folder-list',
  /** Canonical “forgot password” path (kebab-case; legacy `/forget_pass` redirects here). */
  FORGET_PASS: '/forget-password',
  RESET_PASS: '/reset-password',
  CHANGE_PASS: '/change_pass',
  ACCOUNT_RECOVERY: '/account_recovery',
  PRIVACY_POLICY: '/privacy-policy',
  COOKIE_SETTINGS: '/cookie-settings',
  REGISTER_SUCCESS: '/registersuccess',
} as const;

export type RoutePath = (typeof ROUTES)[keyof typeof ROUTES];

/**
 * `/folder-list` URL helpers — kept for the mail browser page, deep links, and future navigation.
 * Product flow: connect providers from Organization Settings / Integrations; success is toast-only (no redirect here).
 */
export function folderListWithProvider(
  provider: 'gmail' | 'outlook' | 'imap'
): string {
  return `${ROUTES.FOLDER_LIST}?provider=${provider}`;
}

/** Same as `folderListWithProvider` plus `showFolderSettings=1` for the folder-settings modal on folder-list. */
export function folderListWithFolderSettings(
  provider: 'gmail' | 'outlook' | 'imap'
): string {
  return `${ROUTES.FOLDER_LIST}?provider=${provider}&showFolderSettings=1`;
}

/** Build organization-settings URL with step query */
export function organizationSettingsWithStep(step: number): string {
  return `${ROUTES.ORGANIZATION_SETTINGS}?step=${step}`;
}

/** Platform admin: organization detail (applies server context for that tenant). */
export function platformOrganizationDetail(organizationId: string): string {
  const id = organizationId.trim();
  return `${ROUTES.PLATFORM_ORGANIZATIONS}/${encodeURIComponent(id)}`;
}

/** Check if path is register success (path can start with /registersuccess) */
export function isRegisterSuccessPath(path: string | null): boolean {
  return path?.startsWith(ROUTES.REGISTER_SUCCESS) ?? false;
}

/** Routes that do not require authentication (redirect to login should NOT happen on these) */
export const PUBLIC_ROUTES = [
  ROUTES.HOME,
  ROUTES.LOGIN,
  ROUTES.ACCEPT_INVITATION,
  ROUTES.REGISTER,
  ROUTES.FORGET_PASS,
  '/forget_pass',
  ROUTES.RESET_PASS,
  ROUTES.CHANGE_PASS,
  ROUTES.ACCOUNT_RECOVERY,
  ROUTES.PRIVACY_POLICY,
  ROUTES.COOKIE_SETTINGS,
] as const;

export function isPublicRoute(path: string | null): boolean {
  if (!path) return false;
  if (isRegisterSuccessPath(path)) return true;
  return PUBLIC_ROUTES.some((route) => path === route);
}
