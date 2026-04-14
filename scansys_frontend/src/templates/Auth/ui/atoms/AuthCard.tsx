"use client";

import type { ReactNode } from "react";

/** Elevated panel (e.g. login 2FA step). */
export function AuthCard({ children }: { children: ReactNode }) {
  return (
    <div className="overflow-hidden rounded-2xl border border-gray-100 bg-white shadow-xl shadow-gray-200/40">
      <div className="p-6 sm:p-8">{children}</div>
    </div>
  );
}
