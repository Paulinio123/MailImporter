"use client";
import { usePathname } from "next/navigation";
import Language from "../common/Language";
import DashboardProfileDropdown from "./DashboardProfileDropdown";
import AdministratorSwitcher from "./AdministratorSwitcher";
import { ROUTES } from "@/configs/urlConstants";
import { RiDashboard2Line } from "react-icons/ri";
import { FiSettings, FiMail, FiMenu, FiX } from "react-icons/fi";

// ─── Page meta ────────────────────────────────────────────────────────────────

const PAGE_META: Record<string, { title: string; subtitle: string; icon: React.ReactNode }> = {
  [ROUTES.DASHBOARD]: {
    title: "Integrations",
    subtitle: "Connect and manage your mail providers",
    icon: <RiDashboard2Line className="w-4 h-4 sm:w-5 sm:h-5" />,
  },
  [ROUTES.SETTINGS]: {
    title: "Account Settings",
    subtitle: "Manage your profile and security",
    icon: <FiSettings className="w-4 h-4 sm:w-5 sm:h-5" />,
  },
  [ROUTES.FOLDER_LIST]: {
    title: "Emails",
    subtitle: "Browse and manage your mailbox",
    icon: <FiMail className="w-4 h-4 sm:w-5 sm:h-5" />,
  },
};

const DEFAULT_META = {
  title: "Dashboard",
  subtitle: "Welcome back",
  icon: <RiDashboard2Line className="w-4 h-4 sm:w-5 sm:h-5" />,
};

// ─── Props ────────────────────────────────────────────────────────────────────

interface HeaderProps {
  /** Mobile only — passed from DashboardLayout */
  isSidebarOpen?: boolean;
  onMenuToggle?: () => void;
}

// ─── Component ────────────────────────────────────────────────────────────────

export default function Header({ isSidebarOpen, onMenuToggle }: HeaderProps) {
  const path = usePathname();
  const meta = (path ? PAGE_META[path] : null) ?? DEFAULT_META;

  return (
    <header className="sticky top-0 z-20 bg-white border-b border-gray-100 shadow-sm">
      <div className="flex items-center min-h-14 sm:min-h-16 py-2 px-3 sm:px-4 md:px-8 gap-2 sm:gap-3">

        {/* ── Hamburger (mobile only) ─────────────────────────────── */}
        <button
          type="button"
          onClick={onMenuToggle}
          aria-label={isSidebarOpen ? 'Close menu' : 'Open menu'}
          className="md:hidden flex-shrink-0 flex items-center justify-center
                     w-9 h-9 rounded-xl border border-gray-200 bg-gray-50
                     text-gray-600 hover:bg-gray-100 hover:text-gray-900
                     transition-colors"
        >
          {isSidebarOpen
            ? <FiX size={18} />
            : <FiMenu size={18} />}
        </button>

        {/* ── Brand icon + title ──────────────────────────────────── */}
        <div className="flex items-center gap-2 sm:gap-3 min-w-0 flex-1">
          {/* Icon pill */}
          <div className="flex-shrink-0 w-8 h-8 sm:w-9 sm:h-9 rounded-lg sm:rounded-xl
                          bg-brand flex items-center justify-center text-white shadow-sm">
            {meta.icon}
          </div>

          {/* Title + subtitle */}
          <div className="min-w-0">
            <h1 className="text-sm sm:text-base font-semibold text-gray-900 leading-none truncate">
              {meta.title}
            </h1>
            <p className="text-xs text-gray-400 mt-0.5 truncate">{meta.subtitle}</p>
          </div>
        </div>

        {/* ── Right actions ───────────────────────────────────────── */}
        <div className="flex items-center gap-1 sm:gap-2 flex-shrink-0">
          <AdministratorSwitcher />
          <span className="hidden md:block h-5 w-px bg-gray-200 mx-1" aria-hidden />
          <div className="hidden md:flex items-center">
            <Language />
          </div>
          <span className="hidden md:block h-5 w-px bg-gray-200 mx-1" aria-hidden />
          <DashboardProfileDropdown />
        </div>

      </div>
    </header>
  );
}
