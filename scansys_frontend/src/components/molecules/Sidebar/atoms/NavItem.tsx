"use client";
import React from 'react';
import { StatusDot } from './StatusDot';

interface NavItemProps {
  icon: React.ReactNode;
  label: string;
  onClick: () => void;
  isExpanded: boolean;
  active?: boolean;
  connected?: boolean;
  email?: string | null;
}

export const NavItem: React.FC<NavItemProps> = ({
  icon, label, onClick, isExpanded, active, connected, email,
}) => (
  <li>
    <button
      onClick={onClick}
      title={!isExpanded ? label : undefined}
      className={`w-full flex items-center gap-3 px-3 py-2.5 rounded-xl text-sm font-medium transition-all duration-200 group relative
        ${active ? 'bg-white/15 text-white shadow-sm' : 'text-white/60 hover:text-white hover:bg-white/10'}`}
    >
      {active && (
        <span className="absolute left-0 top-1/2 -translate-y-1/2 w-1 h-5 bg-emerald-400 rounded-r-full" />
      )}
      <span className={`flex-shrink-0 text-xl ${active ? 'text-white' : 'text-white/50 group-hover:text-white/80'}`}>
        {icon}
      </span>
      {isExpanded && (
        <>
          <span className="flex-1 text-left leading-none">{label}</span>
          {email && (
            <span className="text-[10px] text-white/40 truncate max-w-[90px] leading-none">{email}</span>
          )}
          {connected !== undefined && <StatusDot connected={connected} />}
        </>
      )}
    </button>
  </li>
);
