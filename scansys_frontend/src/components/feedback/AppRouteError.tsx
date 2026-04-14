"use client";

import { Button } from "@/components/atoms/Button";
import { AppInlineError } from "./AppInlineError";

/**
 * Recoverable route error (Next.js `app/error.tsx` boundary).
 */
export function AppRouteError({
  message,
  onRetry,
}: {
  message?: string;
  onRetry: () => void;
}) {
  const display =
    message?.trim() ||
    "Something went wrong while loading this page. You can try again.";

  return (
    <div className="mx-auto flex w-full max-w-md flex-col gap-6 text-center">
      <h1 className="text-xl font-semibold text-gray-900">Something went wrong</h1>
      <AppInlineError message={display} />
      <div>
        <Button label="Try again" variant="primary" onClick={onRetry} className="px-6" />
      </div>
    </div>
  );
}
