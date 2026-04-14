"use client";

import type { ReactNode } from "react";

/**
 * Profile / account dropdown row (settings vs destructive actions share one layout).
 */
export function DropdownMenuRow({
  icon,
  label,
  onClick,
  variant = "default",
}: {
  icon: ReactNode;
  label: string;
  onClick: () => void;
  variant?: "default" | "danger";
}) {
  const iconWrap =
    variant === "danger"
      ? "flex h-7 w-7 shrink-0 items-center justify-center rounded-lg bg-red-50"
      : "flex h-7 w-7 shrink-0 items-center justify-center rounded-lg bg-gray-100";
  const row =
    variant === "danger"
      ? "flex w-full items-center gap-3 px-4 py-2.5 text-sm text-red-600 transition-colors hover:bg-red-50"
      : "flex w-full items-center gap-3 px-4 py-2.5 text-sm text-gray-700 transition-colors hover:bg-gray-50 hover:text-gray-900";

  return (
    <button type="button" onClick={onClick} className={row}>
      <span className={iconWrap}>{icon}</span>
      <span className="font-medium">{label}</span>
    </button>
  );
}
