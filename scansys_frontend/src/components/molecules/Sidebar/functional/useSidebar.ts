import { useRouter, usePathname } from 'next/navigation';
import { useAuthContext } from '@/contexts/AuthContext';
import { useAppDispatch } from '@/store/hooks';
import { logout } from '@/store/authSlice';
import { ROUTES, platformOrganizationDetail } from '@/configs/urlConstants';
import type { SidebarProps } from './types';

/**
 * Sidebar navigation only (no mail-provider / folder-list shortcuts — connect mail under Organization Settings).
 */
export const useSidebar = ({ onMenuItemClick }: Pick<SidebarProps, 'onMenuItemClick'>) => {
  const router = useRouter();
  const pathname = usePathname();
  const dispatch = useAppDispatch();
  const { user } = useAuthContext();

  const isDashboardActive = pathname === ROUTES.DASHBOARD;
  const isSettingsActive = pathname === ROUTES.SETTINGS;
  const isOrganizationSettingsActive = pathname === ROUTES.ORGANIZATION_SETTINGS;
  const isCustomersActive = pathname === ROUTES.DASHBOARD_CUSTOMERS;
  const homeOrganizationId = user?.homeOrganizationId?.trim() ?? '';
  const currentOrganizationId = user?.organizationId?.trim() ?? '';
  const isViewingOtherOrganization =
    user?.isSuperAdmin === true &&
    Boolean(homeOrganizationId) &&
    Boolean(currentOrganizationId) &&
    homeOrganizationId !== currentOrganizationId;
  const myOrganizationPath = homeOrganizationId
    ? platformOrganizationDetail(homeOrganizationId)
    : '';
  const isMyOrganizationActive =
    Boolean(myOrganizationPath) && pathname === myOrganizationPath;

  const isPlatformOrganizationsActive =
    pathname === ROUTES.PLATFORM_ORGANIZATIONS ||
    (pathname.startsWith(`${ROUTES.PLATFORM_ORGANIZATIONS}/`) && !isMyOrganizationActive);

  const handleDashboardClick = () => {
    router.push(ROUTES.DASHBOARD);
    onMenuItemClick();
  };
  const handleSettingsClick = () => {
    router.push(ROUTES.SETTINGS);
    onMenuItemClick();
  };
  const handleOrganizationSettingsClick = () => {
    router.push(ROUTES.ORGANIZATION_SETTINGS);
    onMenuItemClick();
  };
  const handleCustomersClick = () => {
    router.push(ROUTES.DASHBOARD_CUSTOMERS);
    onMenuItemClick();
  };
  const handlePlatformOrganizationsClick = () => {
    router.push(ROUTES.PLATFORM_ORGANIZATIONS);
    onMenuItemClick();
  };
  const handleBackToMyOrganizationClick = () => {
    if (!homeOrganizationId) return;
    router.push(platformOrganizationDetail(homeOrganizationId));
    onMenuItemClick();
  };
  const handleLogout = () => {
    dispatch(logout());
    router.push(ROUTES.LOGIN);
  };

  const userInitials = (user?.email ?? 'U').slice(0, 2).toUpperCase();

  return {
    userEmail: user?.email,
    userInitials,
    isDashboardActive,
    isSettingsActive,
    isOrganizationSettingsActive,
    isCustomersActive,
    isPlatformOrganizationsActive,
    isSuperAdmin: user?.isSuperAdmin === true,
    isViewingOtherOrganization,
    isMyOrganizationActive,
    handleDashboardClick,
    handleSettingsClick,
    handleOrganizationSettingsClick,
    handleCustomersClick,
    handlePlatformOrganizationsClick,
    handleBackToMyOrganizationClick,
    handleLogout,
  };
};

export type UseSidebarReturn = ReturnType<typeof useSidebar>;
