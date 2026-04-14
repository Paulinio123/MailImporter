"use client";
import React, { useState, useEffect } from 'react';
import Image from 'next/image';
import { RiDashboard2Line } from 'react-icons/ri';
import { FiCornerUpLeft, FiSettings, FiLogOut } from 'react-icons/fi';
import { LuBuilding2 } from 'react-icons/lu';
import { HiOutlineUserGroup } from 'react-icons/hi';
import { RiOrganizationChart } from 'react-icons/ri';
import { TbLayoutSidebarLeftCollapse, TbLayoutSidebarLeftExpand } from 'react-icons/tb';
import { useSidebar } from './functional/useSidebar';
import { SectionLabel } from './atoms/SectionLabel';
import { NavItem } from './atoms/NavItem';
import type { SidebarProps } from './functional/types';

export default function Sidebar({
  isOpen, toggleExpanded, isExpanded, onMenuItemClick,
}: SidebarProps) {
  const [isMobile, setIsMobile] = useState(false);

  useEffect(() => {
    const handleResize = () => setIsMobile(window.innerWidth < 768);
    window.addEventListener('resize', handleResize);
    handleResize();
    return () => window.removeEventListener('resize', handleResize);
  }, []);

  const sb = useSidebar({ onMenuItemClick });

  return (
    <>
      {/* Sidebar panel */}
      <aside
        className={`fixed left-0 top-0 h-screen flex flex-col transition-all duration-300 z-40 ${
          isOpen || !isMobile ? 'translate-x-0' : '-translate-x-full'
        }`}
        style={{ width: isExpanded ? 260 : 72, background: '#0d1f1e' }}
      >
        <div className="absolute inset-0 bg-gradient-to-b from-white/5 via-transparent to-black/20 pointer-events-none" />

        {/* Logo */}
        <div className={`relative flex items-center px-3 py-5 ${isExpanded ? 'gap-3' : 'justify-center'}`}>
          <div className="flex-shrink-0 w-10 h-10 rounded-xl bg-white/15 flex items-center justify-center">
            <Image src="/images/logo.png" alt="Logo" width={28} height={28} className="object-contain" />
          </div>
          {isExpanded && (
            <div className="min-w-0">
              <p className="text-white font-bold text-sm leading-none truncate">Mail Merger</p>
              <p className="text-white/40 text-[10px] mt-0.5">Email Management</p>
            </div>
          )}
        </div>

        <div className="relative flex-1 overflow-y-auto overflow-x-hidden px-2 pb-2 flex flex-col gap-4">

          {/* Navigation */}
          <div>
            <SectionLabel label="Navigation" expanded={isExpanded} />
            <ul className="space-y-1">
              <NavItem icon={<RiDashboard2Line />} label="Dashboard" isExpanded={isExpanded} onClick={sb.handleDashboardClick} active={sb.isDashboardActive} />
            </ul>
          </div>

          <div className="flex-1" />

          {/* Account */}
          <div>
            <SectionLabel label="Account" expanded={isExpanded} />
            <ul className="space-y-1">
              <NavItem
                icon={<HiOutlineUserGroup className="text-amber-400" />}
                label="Customers"
                isExpanded={isExpanded}
                onClick={sb.handleCustomersClick}
                active={sb.isCustomersActive}
              />
              {sb.isSuperAdmin && (
                <>
                  <NavItem icon={<RiOrganizationChart className="text-amber-300" />} label="Organizations" isExpanded={isExpanded} onClick={sb.handlePlatformOrganizationsClick} active={sb.isPlatformOrganizationsActive} />
                  {sb.isViewingOtherOrganization ? (
                    <NavItem
                      icon={<FiCornerUpLeft className="text-amber-200" />}
                      label="My organization"
                      isExpanded={isExpanded}
                      onClick={sb.handleBackToMyOrganizationClick}
                      active={sb.isMyOrganizationActive}
                    />
                  ) : null}
                </>
              )}
              <NavItem icon={<LuBuilding2 className="text-cyan-300" />}           label="Organization Settings" isExpanded={isExpanded} onClick={sb.handleOrganizationSettingsClick} active={sb.isOrganizationSettingsActive} />
              <NavItem icon={<FiSettings />}                          label="Settings"  isExpanded={isExpanded} onClick={sb.handleSettingsClick} active={sb.isSettingsActive} />
              <NavItem icon={<FiLogOut className="text-red-400" />}   label="Log out"   isExpanded={isExpanded} onClick={sb.handleLogout} />
            </ul>
          </div>

          {/* User profile */}
          <div className={`flex items-center gap-3 px-3 py-3 rounded-xl bg-white/5 border border-white/10 ${!isExpanded && 'justify-center'}`}>
            <div className="flex-shrink-0 w-8 h-8 rounded-full bg-brand flex items-center justify-center text-white text-xs font-bold">
              {sb.userInitials}
            </div>
            {isExpanded && (
              <div className="min-w-0">
                <p className="text-white text-xs font-medium truncate">{sb.userEmail ?? 'User'}</p>
                <p className="text-white/40 text-[10px]">Logged in</p>
              </div>
            )}
          </div>
        </div>

        {/* Collapse toggle */}
        {!isMobile && (
          <div className="border-t border-white/8 p-2.5">
            <button
              onClick={toggleExpanded}
              title={isExpanded ? 'Collapse sidebar' : 'Expand sidebar'}
              className={`group w-full flex items-center rounded-xl py-2 transition-all duration-200
                hover:bg-white/8 active:scale-95
                ${isExpanded ? 'px-2.5 gap-2.5' : 'justify-center px-0'}`}
            >
              <div className="flex-shrink-0 w-7 h-7 rounded-lg flex items-center justify-center
                              bg-gradient-to-br from-teal-500/15 to-teal-700/15
                              border border-teal-500/20
                              group-hover:from-teal-500/25 group-hover:to-teal-700/25
                              group-hover:border-teal-400/35
                              transition-all duration-200 shadow-sm">
                {isExpanded
                  ? <TbLayoutSidebarLeftCollapse size={15} className="text-teal-400 group-hover:text-teal-300 transition-colors" />
                  : <TbLayoutSidebarLeftExpand   size={15} className="text-teal-400 group-hover:text-teal-300 transition-colors" />}
              </div>
              {isExpanded && (
                <span className="text-[11px] font-medium text-white/45 group-hover:text-white/75 transition-colors leading-none">
                  Collapse
                </span>
              )}
            </button>
          </div>
        )}
      </aside>

    </>
  );
}
