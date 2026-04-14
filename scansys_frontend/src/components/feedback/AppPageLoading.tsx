"use client";

import { AppSpinner } from "./AppSpinner";

type Variant = "fullscreen" | "narrow";

/**
 * Full-viewport loading state for Suspense fallbacks and route-level waits.
 * Keeps one layout across login, register, settings, invitations, etc.
 */
export function AppPageLoading({
  title,
  message = "Loading...",
  variant = "fullscreen",
}: {
  /** Optional heading (e.g. page name while suspense resolves). */
  title?: string;
  message?: string;
  /** `narrow` matches centered auth-style pages (max width). */
  variant?: Variant;
}) {
  const body = (
    <>
      <AppSpinner className="h-10 w-10" />
      {title ? (
        <h1 className="text-2xl font-semibold tracking-tight text-gray-900">{title}</h1>
      ) : null}
      <p className={`text-sm text-gray-600 ${title ? "mt-1" : ""}`}>{message}</p>
    </>
  );

  if (variant === "narrow") {
    return (
      <main className="mx-auto flex min-h-screen w-full max-w-xl flex-col items-center justify-center gap-4 px-6 text-center">
        {body}
      </main>
    );
  }

  return (
    <section className="flex min-h-screen items-center justify-center bg-gray-50">
      <div className="flex flex-col items-center gap-3 px-6 text-center">{body}</div>
    </section>
  );
}
