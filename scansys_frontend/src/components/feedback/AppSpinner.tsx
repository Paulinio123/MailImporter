"use client";

import { RiLoader2Line } from "react-icons/ri";

/** Shared spinner icon (brand color). Use inside `AppPageLoading`, lists, modals, etc. */
export function AppSpinner({ className = "h-8 w-8" }: { className?: string }) {
  return (
    <RiLoader2Line
      className={`animate-spin text-[var(--brand)] ${className}`}
      aria-hidden
    />
  );
}
