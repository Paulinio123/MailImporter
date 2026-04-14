"use client";
import React from 'react';
import type { VolumeTooltipProps, DonutTooltipProps } from '@/templates/Dashboard/functional/types';

// ─── Email volume area-chart tooltip ─────────────────────────────────────────

export const VolumeChartTooltip: React.FC<VolumeTooltipProps> = ({ active, payload, label }) => {
  if (!active || !payload?.length) return null;
  return (
    <div className="bg-white border border-gray-100 rounded-xl shadow-lg px-4 py-3 text-xs">
      <p className="font-semibold text-gray-700 mb-2">{label}</p>
      {payload.map((p) => (
        <div key={p.name} className="flex items-center gap-2 mb-1">
          <span className="w-2 h-2 rounded-full flex-shrink-0" style={{ background: p.color }} />
          <span className="text-gray-500">{p.name}:</span>
          <span className="font-semibold text-gray-800">{p.value}</span>
        </div>
      ))}
    </div>
  );
};

// ─── Provider donut-chart tooltip ─────────────────────────────────────────────

export const DonutChartTooltip: React.FC<DonutTooltipProps> = ({ active, payload }) => {
  if (!active || !payload?.length) return null;
  const item = payload[0];
  return (
    <div className="bg-white border border-gray-100 rounded-xl shadow-lg px-4 py-3 text-xs">
      <div className="flex items-center gap-2">
        <span className="w-2 h-2 rounded-full" style={{ background: item.payload.color }} />
        <span className="font-semibold text-gray-800">{item.name}</span>
      </div>
      <p className="text-gray-500 mt-1">{item.value.toLocaleString()} emails</p>
    </div>
  );
};
