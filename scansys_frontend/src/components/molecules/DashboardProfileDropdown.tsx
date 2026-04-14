"use client";
import { useState, useRef, useEffect } from "react";
import { useRouter } from "next/navigation";
import { useAuthContext } from "@/contexts/AuthContext";
import { ROUTES } from "@/configs/urlConstants";
import { FiSettings, FiLogOut, FiChevronDown } from "react-icons/fi";
import { DropdownMenuRow } from "@/components/molecules/DropdownMenuRow";

export default function DashboardProfileDropdown() {
  const [isOpen, setIsOpen]     = useState(false);
  const { user, handleLogout }  = useAuthContext();
  const dropdownRef             = useRef<HTMLDivElement>(null);
  const router                  = useRouter();

  const userEmail    = user?.email ?? "";
  const userInitials = userEmail.slice(0, 2).toUpperCase() || "U";

  // Close on outside click
  useEffect(() => {
    const handler = (e: MouseEvent) => {
      if (dropdownRef.current && !dropdownRef.current.contains(e.target as Node)) {
        setIsOpen(false);
      }
    };
    document.addEventListener("mousedown", handler);
    return () => document.removeEventListener("mousedown", handler);
  }, []);

  const close = () => setIsOpen(false);

  const goToSettings = () => { close(); router.push(ROUTES.SETTINGS); };
  const onLogout     = () => { close(); handleLogout(); };

  return (
    <div ref={dropdownRef} className="relative">

      {/* Trigger button */}
      <button
        onClick={() => setIsOpen((v) => !v)}
        className="flex items-center gap-2 pl-1 pr-2.5 py-1 rounded-full border border-gray-200 hover:border-gray-300 hover:bg-gray-50 transition-all duration-200 shadow-sm"
      >
        {/* Avatar */}
        <div className="w-8 h-8 rounded-full bg-brand flex items-center justify-center text-white text-xs font-bold flex-shrink-0">
          {userInitials}
        </div>

        {/* Email */}
        <span className="hidden sm:block text-sm font-medium text-gray-700 truncate max-w-[130px]">
          {userEmail || "User"}
        </span>

        <FiChevronDown
          size={14}
          className={`text-gray-400 transition-transform duration-200 ${isOpen ? "rotate-180" : ""}`}
        />
      </button>

      {/* Dropdown panel */}
      {isOpen && (
        <div className="absolute right-0 mt-2 w-64 bg-white rounded-2xl border border-gray-100 shadow-2xl z-50 overflow-hidden">

          {/* User info header */}
          <div className="px-4 py-4 flex items-center gap-3 border-b border-gray-100 bg-gray-50/60">
            <div className="w-10 h-10 rounded-full bg-brand flex items-center justify-center text-white text-sm font-bold flex-shrink-0">
              {userInitials}
            </div>
            <div className="min-w-0">
              <p className="text-sm font-semibold text-gray-900 truncate">{userEmail || "User"}</p>
              <p className="text-xs text-gray-400 mt-0.5">Logged in</p>
            </div>
          </div>

          {/* Menu items */}
          <ul className="py-1.5">
            <li>
              <DropdownMenuRow
                variant="default"
                icon={<FiSettings size={14} className="text-gray-500" />}
                label="Settings"
                onClick={goToSettings}
              />
            </li>

            <li className="mx-3 my-1 border-t border-gray-100" />

            <li>
              <DropdownMenuRow
                variant="danger"
                icon={<FiLogOut size={14} className="text-red-500" />}
                label="Log out"
                onClick={onLogout}
              />
            </li>
          </ul>

          {/* Footer hint */}
          <div className="px-4 py-2.5 border-t border-gray-100 bg-gray-50/60">
            <p className="text-[10px] text-gray-400 text-center">Mail Merger · Account</p>
          </div>
        </div>
      )}
    </div>
  );
}
