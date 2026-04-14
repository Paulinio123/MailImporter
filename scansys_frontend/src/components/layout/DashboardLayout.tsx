"use client";
import { useState } from "react";
import Sidebar from "@/components/molecules/Sidebar";
import { ROUTES, isRegisterSuccessPath } from "@/configs/urlConstants";
import Header from "@/components/molecules/Header";
import GlobalBreadcrumbBar from "@/components/molecules/GlobalBreadcrumbBar";
import { usePathname } from "next/navigation";

interface DashboardLayoutProps {
  children: React.ReactNode;
}

const DashboardLayout: React.FC<DashboardLayoutProps> = ({ children }) => {
  const path = usePathname();
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);
  const [isExpanded,    setIsExpanded]    = useState(false);

  const toggleExpanded      = () => setIsExpanded((p) => !p);
  const toggleSidebar       = () => setIsSidebarOpen((p) => !p);
  const handleMenuItemClick = () => { setIsSidebarOpen(false); setIsExpanded(false); };

  const isAuthPage =
    path === ROUTES.HOME              ||
    path === ROUTES.LOGIN             ||
    path === ROUTES.FORGET_PASS       ||
    path === '/forget_pass'           ||
    path === ROUTES.RESET_PASS        ||
    path === ROUTES.CHANGE_PASS       ||
    path === ROUTES.ACCOUNT_RECOVERY  ||
    path === ROUTES.REGISTER          ||
    path === ROUTES.PRIVACY_POLICY    ||
    path === ROUTES.COOKIE_SETTINGS   ||
    isRegisterSuccessPath(path);

  if (isAuthPage) return <>{children}</>;

  return (
    <div className="h-screen overflow-hidden">

      {/* Mobile backdrop — tap to close */}
      {isSidebarOpen && (
        <div
          className="fixed inset-0 z-30 bg-black/40 md:hidden"
          onClick={() => setIsSidebarOpen(false)}
        />
      )}

      {/* Sidebar — fixed, always on top */}
      <Sidebar
        isOpen={isSidebarOpen}
        isExpanded={isExpanded}
        toggleExpanded={toggleExpanded}
        onMenuItemClick={handleMenuItemClick}
      />

      {/*
        Main content — full viewport width, PADDING-left = sidebar width.
        Using padding (not margin) avoids the "flex-1 width + margin = overflow" trap
        caused by the fixed sidebar being out of flex flow.

        Sidebar is always visible at md+ (768 px):
          collapsed → md:pl-[72px]
          expanded  → md:pl-[260px]
      */}
      <main
        className={`
          w-full h-screen overflow-y-auto flex flex-col
          transition-[padding] duration-300
          ${isExpanded ? 'md:pl-[260px]' : 'md:pl-[72px]'}
        `}
      >
        <Header isSidebarOpen={isSidebarOpen} onMenuToggle={toggleSidebar} />
        <GlobalBreadcrumbBar />
        <div className="flex-1 min-h-0">
          {children}
        </div>
      </main>

    </div>
  );
};

export default DashboardLayout;
