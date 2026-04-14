"use client";

import { usePathname } from "next/navigation";
import DashboardLayout from "./DashboardLayout";
import { ROUTES, isRegisterSuccessPath } from "@/configs/urlConstants";
import { useIntegrationsInit } from "@/hooks/useIntegrationsInit";
import { useAuthInit } from "@/hooks/useAuthInit";

export default function AppLayoutWrapper({
  children,
}: {
  children: React.ReactNode;
}) {
  const path = usePathname();
  
  // Initialize auth state from backend on app load
  useAuthInit();
  
  // Initialize integration credentials from localStorage to Redux
  useIntegrationsInit();

  // Routes that should NOT use the dashboard layout
  const excludedPaths = [
    ROUTES.HOME,
    ROUTES.LOGIN,
    ROUTES.ACCEPT_INVITATION,
    ROUTES.FORGET_PASS,
    '/forget_pass',
    ROUTES.RESET_PASS,
    ROUTES.CHANGE_PASS,
    ROUTES.ACCOUNT_RECOVERY,
    ROUTES.REGISTER,
    ROUTES.PRIVACY_POLICY,
    ROUTES.COOKIE_SETTINGS,
  ];

  const isExcluded = excludedPaths.some(
    (p) => path === p || isRegisterSuccessPath(path)
  );

  // If excluded → render children directly
  // Else → wrap in DashboardLayout
  return isExcluded ? <>{children}</> : <DashboardLayout>{children}</DashboardLayout>;
}
