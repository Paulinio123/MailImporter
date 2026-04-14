"use client";

import type { ReactNode } from "react";

/**
 * Field-level validation / API errors under inputs (forms, modals, settings).
 * Use `AppInlineError` for full-width section alerts instead.
 */
export function AppFieldError({
  message,
  className = "",
  size = "sm",
  icon,
}: {
  message: string | undefined | null;
  className?: string;
  /** `sm` = compact under inputs; `md` = slightly larger (e.g. verification code). */
  size?: "sm" | "md";
  icon?: ReactNode;
}) {
  const text = typeof message === "string" ? message.trim() : "";
  if (!text) return null;

  const sizeClass = size === "md" ? "mt-2 text-sm" : "mt-1 text-xs";

  return (
    <p
      role="alert"
      className={`flex items-center gap-1.5 text-red-600 ${sizeClass} ${className}`}
    >
      {icon ? <span className="inline-flex shrink-0">{icon}</span> : null}
      <span>{text}</span>
    </p>
  );
}
