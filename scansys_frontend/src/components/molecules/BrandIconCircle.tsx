"use client";

import type { ReactNode } from "react";

const toneClass = {
  gmail: "bg-red-50",
  neutral: "bg-gray-100",
  brand: "bg-[var(--brand)]/10",
} as const;

/**
 * Circular backdrop for provider logos in modals (Gmail reconnect, etc.).
 */
export function BrandIconCircle({
  children,
  tone = "neutral",
  size = "md",
  className = "",
}: {
  children: ReactNode;
  tone?: keyof typeof toneClass;
  size?: "md" | "lg";
  className?: string;
}) {
  const dim = size === "lg" ? "h-16 w-16" : "h-12 w-12";
  return (
    <div
      className={`mx-auto flex items-center justify-center rounded-full ${toneClass[tone]} ${dim} ${className}`}
    >
      {children}
    </div>
  );
}
