"use client";
import React from 'react';

// ─── StatsRow skeleton ────────────────────────────────────────────────────────

const SkeletonCard = () => (
  <div className="bg-white rounded-2xl border border-gray-100 shadow-sm px-3 py-3 sm:px-5 sm:py-4 flex items-start gap-3 animate-pulse">
    <div className="flex-shrink-0 w-9 h-9 sm:w-11 sm:h-11 rounded-xl bg-gray-100" />
    <div className="flex-1 space-y-2 pt-1">
      <div className="h-2.5 w-20 bg-gray-100 rounded" />
      <div className="h-5 w-16 bg-gray-100 rounded" />
      <div className="h-2 w-24 bg-gray-100 rounded" />
    </div>
  </div>
);

export const StatsRowSkeleton = () => (
  <div className="grid grid-cols-2 lg:grid-cols-4 gap-3 sm:gap-4 mb-6">
    {Array.from({ length: 4 }).map((_, i) => <SkeletonCard key={i} />)}
  </div>
);

// ─── EmailVolumeChart skeleton ────────────────────────────────────────────────

export const EmailVolumeChartSkeleton = () => (
  <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-4 sm:p-5 min-h-[260px] sm:min-h-[300px] animate-pulse">
    <div className="flex items-center gap-3 mb-5">
      <div className="w-9 h-9 rounded-xl bg-gray-100" />
      <div className="space-y-2">
        <div className="h-3 w-28 bg-gray-100 rounded" />
        <div className="h-2 w-36 bg-gray-100 rounded" />
      </div>
    </div>
    <div className="h-[180px] bg-gray-50 rounded-xl" />
  </div>
);

// ─── ProviderDonutChart skeleton ──────────────────────────────────────────────

export const ProviderDonutChartSkeleton = () => (
  <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-4 sm:p-5 animate-pulse">
    <div className="flex items-center gap-3 mb-5">
      <div className="w-9 h-9 rounded-xl bg-gray-100" />
      <div className="space-y-2">
        <div className="h-3 w-24 bg-gray-100 rounded" />
        <div className="h-2 w-32 bg-gray-100 rounded" />
      </div>
    </div>
    <div className="w-[140px] h-[140px] rounded-full bg-gray-100 mx-auto my-4" />
    <div className="space-y-2 mt-3">
      {[1, 2, 3].map((i) => (
        <div key={i} className="flex justify-between">
          <div className="h-2.5 w-16 bg-gray-100 rounded" />
          <div className="h-2.5 w-10 bg-gray-100 rounded" />
        </div>
      ))}
    </div>
  </div>
);
