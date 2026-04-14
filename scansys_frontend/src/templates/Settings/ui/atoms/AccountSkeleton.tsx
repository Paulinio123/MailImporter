"use client";
import { SectionCard } from './SectionCard';

export const AccountSkeleton = () => (
  <SectionCard>
    <div className="flex items-start gap-4 mb-6">
      <div className="w-11 h-11 rounded-xl bg-gray-100 animate-pulse" />
      <div className="space-y-2 flex-1">
        <div className="h-5 w-32 bg-gray-100 rounded animate-pulse" />
        <div className="h-4 w-56 bg-gray-100 rounded animate-pulse" />
      </div>
    </div>
    <div className="space-y-4">
      {[1, 2].map((i) => (
        <div key={i}>
          <div className="h-4 w-20 bg-gray-100 rounded animate-pulse mb-1.5" />
          <div className="h-10 bg-gray-100 rounded-lg animate-pulse" />
        </div>
      ))}
    </div>
  </SectionCard>
);
