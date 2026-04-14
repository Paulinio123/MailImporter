"use client";
import React from 'react';
import { FiMail, FiTrendingUp, FiLink, FiCheckCircle } from 'react-icons/fi';
import type { StatCardProps, StatsRowProps } from '@/templates/Dashboard/functional/types';
import { getProviderLabel } from '@/libs/utils/providerConnection';
import { StatsRowSkeleton } from './Skeletons';

// ─── Stat card ────────────────────────────────────────────────────────────────

const StatCard: React.FC<StatCardProps> = ({
  icon,
  label,
  value,
  sub,
  iconBg,
  iconColor,
  trend,
  valueClassName = 'text-lg sm:text-2xl font-bold text-gray-900 mt-0.5 leading-none',
  subClassName = 'text-[10px] sm:text-xs text-gray-400 truncate',
}) => (
  <div className="bg-white rounded-2xl border border-gray-100 shadow-sm px-3 py-3 sm:px-5 sm:py-4 flex items-start gap-3 hover:shadow-md transition-shadow">
    <div className={`flex-shrink-0 w-9 h-9 sm:w-11 sm:h-11 rounded-xl flex items-center justify-center ${iconBg}`}>
      <span className={iconColor}>{icon}</span>
    </div>
    <div className="min-w-0 flex-1">
      <p className="text-[10px] sm:text-xs text-gray-400 font-medium uppercase tracking-wide truncate">{label}</p>
      <p className={valueClassName}>{value}</p>
      <div className="flex items-center gap-1.5 mt-1 flex-wrap">
        <p className={subClassName}>{sub}</p>
        {trend && (
          <span className={`text-[10px] font-semibold px-1.5 py-0.5 rounded-full flex-shrink-0 ${
            trend.positive ? 'bg-green-50 text-green-600' : 'bg-red-50 text-red-500'
          }`}>
            {trend.positive ? '↑' : '↓'} {trend.value}
          </span>
        )}
      </div>
    </div>
  </div>
);

// ─── StatsRow ─────────────────────────────────────────────────────────────────

export const StatsRow: React.FC<StatsRowProps> = ({ activeConnectedProvider, stats, isLoading }) => {
  if (isLoading || !stats) return <StatsRowSkeleton />;

  const cards: StatCardProps[] = [
    {
      icon: <FiMail size={16} />,
      label: 'Total Emails',
      value: stats.totalEmails.toLocaleString(),
      sub: 'All time imported',
      iconBg: 'bg-blue-50',
      iconColor: 'text-blue-500',
      trend: stats.weeklyGrowth !== 0
        ? { value: `${Math.abs(stats.weeklyGrowth)}%`, positive: stats.weeklyGrowth > 0 }
        : undefined,
    },
    {
      icon: <FiTrendingUp size={16} />,
      label: 'This Week',
      value: stats.thisWeekEmails.toLocaleString(),
      sub: 'Emails imported',
      iconBg: 'bg-violet-50',
      iconColor: 'text-violet-500',
      trend: stats.weeklyGrowth !== 0
        ? { value: `${Math.abs(stats.weeklyGrowth)}%`, positive: stats.weeklyGrowth > 0 }
        : undefined,
    },
    {
      icon: <FiLink size={16} />,
      label: 'Mail provider',
      value: activeConnectedProvider ? getProviderLabel(activeConnectedProvider) : 'None',
      sub: activeConnectedProvider ? 'Connected mailbox' : 'Connect a provider above',
      iconBg: activeConnectedProvider ? 'bg-green-50' : 'bg-gray-100',
      iconColor: activeConnectedProvider ? 'text-green-500' : 'text-gray-400',
      valueClassName:
        'text-base sm:text-xl font-bold text-gray-900 mt-0.5 leading-tight break-words',
      subClassName: 'text-[10px] sm:text-xs text-gray-400 leading-snug',
    },
    {
      icon: <FiCheckCircle size={16} />,
      label: 'Success Rate',
      value: `${stats.successRate.toFixed(1)}%`,
      sub: `${stats.successfulInvoices.toLocaleString()} / ${stats.totalInvoices.toLocaleString()} invoices`,
      iconBg: 'bg-emerald-50',
      iconColor: 'text-emerald-500',
      trend: stats.successRateGrowth !== 0
        ? { value: `${Math.abs(stats.successRateGrowth)}%`, positive: stats.successRateGrowth > 0 }
        : undefined,
    },
  ];

  return (
    <div className="grid grid-cols-2 lg:grid-cols-4 gap-3 sm:gap-4 mb-6">
      {cards.map((s) => <StatCard key={s.label} {...s} />)}
    </div>
  );
};
