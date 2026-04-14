"use client";
import React from 'react';
import type { ProviderCardProps } from '../../functional/types';

const ToggleSwitch = ({ connected }: { connected: boolean }) => (
  <div
    className={`relative inline-flex items-center w-11 h-6 rounded-full transition-colors duration-300 flex-shrink-0 ${
      connected ? 'bg-green-500' : 'bg-gray-300'
    }`}
  >
    <span
      className={`absolute top-0.5 left-0.5 w-5 h-5 bg-white rounded-full shadow-md transform transition-transform duration-300 ${
        connected ? 'translate-x-5' : 'translate-x-0'
      }`}
    />
  </div>
);

export const ProviderCard: React.FC<ProviderCardProps> = ({
  label,
  description,
  icon,
  connected,
  onConnect,
  accentColor = '#6b7280',
}) => (
  <div
    className="group relative flex flex-col rounded-2xl bg-white border border-gray-100 shadow-sm hover:shadow-xl hover:-translate-y-0.5 transition-all duration-300 overflow-hidden"
    style={{ borderTop: `3px solid ${accentColor}` }}
  >
    {/* Status badge */}
    <div className="absolute top-3 right-3">
      {connected ? (
        <span className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-green-50 border border-green-200 text-green-700 text-[10px] font-semibold uppercase tracking-wide">
          <span className="w-1.5 h-1.5 rounded-full bg-green-500 animate-pulse" />
          Live
        </span>
      ) : (
        <span className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-gray-100 border border-gray-200 text-gray-400 text-[10px] font-semibold uppercase tracking-wide">
          <span className="w-1.5 h-1.5 rounded-full bg-gray-400" />
          Offline
        </span>
      )}
    </div>

    {/* Icon + info */}
    <div className="pt-6 pb-5 px-5 flex items-center gap-4">
      <div
        className="flex-shrink-0 w-14 h-14 rounded-xl flex items-center justify-center border border-gray-100 shadow-sm"
        style={{ background: `${accentColor}18` }}
      >
        <span className="scale-[1.4] block">{icon}</span>
      </div>
      <div className="min-w-0 pr-14">
        <p className="text-sm font-semibold text-gray-900 leading-snug truncate">{label}</p>
        <p className="text-xs text-gray-400 mt-0.5 truncate">{description}</p>
      </div>
    </div>

    {/* Divider */}
    <div className="mx-5 border-t border-gray-100" />

    {/* Connect row */}
    <button
      onClick={onConnect}
      className="flex items-center justify-between px-5 py-3.5 hover:bg-gray-50/60 transition-colors w-full"
      aria-pressed={connected}
      aria-label={connected ? `Manage ${label}` : `Connect ${label}`}
    >
      <span className={`text-xs font-medium ${connected ? 'text-green-600' : 'text-gray-500'}`}>
        {connected ? 'Connected — manage' : 'Click to connect'}
      </span>
      <ToggleSwitch connected={connected} />
    </button>
  </div>
);
