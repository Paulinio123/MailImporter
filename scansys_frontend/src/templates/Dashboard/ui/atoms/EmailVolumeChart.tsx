"use client";
import React from 'react';
import {
  AreaChart, Area, XAxis, YAxis, CartesianGrid,
  Tooltip, ResponsiveContainer, Legend,
} from 'recharts';
import { FiTrendingUp } from 'react-icons/fi';
import type { EmailVolumeChartProps } from '@/templates/Dashboard/functional/types';
import { PROVIDER_COLORS, FALLBACK_CHART_COLOR } from '@/templates/Dashboard/functional/constants';
import { VolumeChartTooltip } from './ChartTooltips';
import { EmailVolumeChartSkeleton } from './Skeletons';
import { getProviderLabel } from '@/libs/utils/providerConnection';

export const EmailVolumeChart: React.FC<EmailVolumeChartProps> = ({
  activeConnectedProvider,
  isLoading,
  volumeForActive,
  chartData,
  anyConnected,
}) => {
  if (isLoading) return <EmailVolumeChartSkeleton />;

  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-4 sm:p-5 flex flex-col min-h-[260px] sm:min-h-[300px]">
      <div className="flex items-center justify-between mb-5">
        <div className="flex items-center gap-3">
          <div className="w-9 h-9 rounded-xl bg-violet-50 flex items-center justify-center">
            <FiTrendingUp size={16} className="text-violet-500" />
          </div>
          <div>
            <p className="text-sm font-semibold text-gray-800">Email Volume</p>
            <p className="text-xs text-gray-400">
              {activeConnectedProvider
                ? `Last 7 days · ${getProviderLabel(activeConnectedProvider)}`
                : 'Last 7 days · connect a provider to see volume'}
            </p>
          </div>
        </div>
        <span className="text-[10px] font-semibold px-2.5 py-1 rounded-full bg-violet-50 text-violet-600 uppercase tracking-wide">
          Weekly
        </span>
      </div>

      {anyConnected && chartData.length > 0 ? (
        <ResponsiveContainer width="100%" height="100%" minHeight={160} className="flex-1">
          <AreaChart data={chartData} margin={{ top: 4, right: 4, left: -20, bottom: 0 }}>
            <defs>
              {volumeForActive?.datasets.map((ds) => {
                const color = PROVIDER_COLORS[ds.provider] ?? FALLBACK_CHART_COLOR;
                return (
                  <linearGradient key={ds.provider} id={`grad_${ds.provider}`} x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%"  stopColor={color} stopOpacity={0.18} />
                    <stop offset="95%" stopColor={color} stopOpacity={0} />
                  </linearGradient>
                );
              })}
            </defs>
            <CartesianGrid strokeDasharray="3 3" stroke="#f3f4f6" vertical={false} />
            <XAxis dataKey="day" tick={{ fontSize: 11, fill: '#9ca3af' }} axisLine={false} tickLine={false} />
            <YAxis tick={{ fontSize: 11, fill: '#9ca3af' }} axisLine={false} tickLine={false} />
            <Tooltip content={<VolumeChartTooltip />} />
            <Legend iconType="circle" iconSize={8} wrapperStyle={{ fontSize: 11, color: '#6b7280', paddingTop: 12 }} />
            {volumeForActive?.datasets.map((ds) => {
              const color = PROVIDER_COLORS[ds.provider] ?? FALLBACK_CHART_COLOR;
              return (
                <Area
                  key={ds.provider}
                  type="monotone"
                  dataKey={ds.label}
                  stroke={color}
                  strokeWidth={2}
                  fill={`url(#grad_${ds.provider})`}
                  dot={false}
                  activeDot={{ r: 4, strokeWidth: 0 }}
                />
              );
            })}
          </AreaChart>
        </ResponsiveContainer>
      ) : (
        <div className="flex-1 flex flex-col items-center justify-center py-10 text-center">
          <div className="w-12 h-12 rounded-full bg-gray-100 flex items-center justify-center mb-3">
            <FiTrendingUp size={20} className="text-gray-400" />
          </div>
          <p className="text-sm font-medium text-gray-500">No data yet</p>
          <p className="text-xs text-gray-400 mt-1">Connect a provider to start seeing email volume</p>
        </div>
      )}
    </div>
  );
};
