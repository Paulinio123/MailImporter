"use client";

import React from "react";

export interface MailProviderCalloutProps {
  children: React.ReactNode;
  className?: string;
}

/**
 * Amber notice used when a mail provider is active (switch / disconnect messaging).
 */
export function MailProviderCallout({ children, className }: MailProviderCalloutProps) {
  return (
    <div
      className={["rounded-xl border border-amber-200 bg-amber-50 px-4 py-3", className]
        .filter(Boolean)
        .join(" ")}
    >
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        {children}
      </div>
    </div>
  );
}
