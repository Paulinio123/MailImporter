"use client";
import React from 'react';
import { PieChart, Pie, Cell, Tooltip, ResponsiveContainer } from 'recharts';
import { FiPieChart } from 'react-icons/fi';
import type { ProviderDonutChartProps } from '@/templates/Dashboard/functional/types';
import { buildProviderDonutChartData } from '@/templates/Dashboard/functional/providerDonutChartModel';
import { DonutChartTooltip } from './ChartTooltips';
import { ProviderDonutChartSkeleton } from './Skeletons';

// ─── Component ────────────────────────────────────────────────────────────────

export const ProviderDonutChart: React.FC<ProviderDonutChartProps> = ({
  activeConnectedProvider,
  data,
  isLoading,
}) => {
  if (isLoading) return <ProviderDonutChartSkeleton />;

  const chartData = buildProviderDonutChartData(data, activeConnectedProvider);
  const total = chartData.reduce((sum, p) => sum + p.value, 0);

  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-4 sm:p-5 flex flex-col">
      {/* Header */}
      <div className="flex items-center justify-between mb-5">
        <div className="flex items-center gap-3">
          <div className="w-9 h-9 rounded-xl bg-blue-50 flex items-center justify-center">
            <FiPieChart size={16} className="text-blue-500" />
          </div>
          <div>
            <p className="text-sm font-semibold text-gray-800">Imported emails</p>
            <p className="text-xs text-gray-400">Your connected mailbox</p>
          </div>
        </div>
        <span className="text-[10px] font-semibold px-2.5 py-1 rounded-full bg-blue-50 text-blue-600 uppercase tracking-wide">
          All time
        </span>
      </div>

      {chartData.length > 0 ? (
        <>
          <div className="relative">
            <ResponsiveContainer width="100%" height={180}>
              <PieChart>
                <Pie
                  data={chartData}
                  cx="50%"
                  cy="50%"
                  innerRadius={52}
                  outerRadius={80}
                  paddingAngle={3}
                  dataKey="value"
                  strokeWidth={0}
                >
                  {chartData.map((entry) => (
                    <Cell key={entry.name} fill={entry.color} />
                  ))}
                </Pie>
                <Tooltip content={<DonutChartTooltip />} />
              </PieChart>
            </ResponsiveContainer>
            {/* Centre label */}
            <div className="absolute inset-0 flex flex-col items-center justify-center pointer-events-none">
              <p className="text-xl font-bold text-gray-900">{total.toLocaleString()}</p>
              <p className="text-[10px] text-gray-400 font-medium">total</p>
            </div>
          </div>

          {/* Legend rows */}
          <div className="mt-3 space-y-2">
            {chartData.map((p) => (
              <div key={p.name} className="flex items-center justify-between text-xs">
                <div className="flex items-center gap-2">
                  <span className="w-2.5 h-2.5 rounded-full flex-shrink-0" style={{ background: p.color }} />
                  <span className="text-gray-600 font-medium">{p.name}</span>
                </div>
                <div className="flex items-center gap-3">
                  <span className="text-gray-400">{p.value.toLocaleString()}</span>
                  <span
                    className="text-[10px] font-semibold px-2 py-0.5 rounded-full text-white"
                    style={{ background: p.color }}
                  >
                    {p.percentage.toFixed(1)}%
                  </span>
                </div>
              </div>
            ))}
          </div>
        </>
      ) : (
        <div className="flex-1 flex flex-col items-center justify-center py-10 text-center">
          <div className="w-12 h-12 rounded-full bg-gray-100 flex items-center justify-center mb-3">
            <FiPieChart size={20} className="text-gray-400" />
          </div>
          <p className="text-sm font-medium text-gray-500">No mailbox data yet</p>
          <p className="text-xs text-gray-400 mt-1">
            Connect a provider above to see imported email totals
          </p>
        </div>
      )}
    </div>
  );
};
