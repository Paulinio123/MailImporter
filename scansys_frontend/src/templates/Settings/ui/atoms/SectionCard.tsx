"use client";

export const SectionCard = ({ children }: { children: React.ReactNode }) => (
  <div className="bg-white rounded-2xl border border-gray-200 shadow-sm p-6 sm:p-8">
    {children}
  </div>
);
