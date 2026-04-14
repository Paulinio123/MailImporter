"use client";

/**
 * Inline error surface (page sections, mail list, platform admin, modals).
 * One visual language instead of repeating red box markup.
 */
export function AppInlineError({
  message,
  className = "",
}: {
  message: string | undefined | null;
  className?: string;
}) {
  const text = typeof message === "string" ? message.trim() : "";
  if (!text) return null;

  return (
    <div
      role="alert"
      className={`rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800 ${className}`}
    >
      {text}
    </div>
  );
}
