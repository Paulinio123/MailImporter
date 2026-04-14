"use client";

import { useEffect } from "react";
import { AppRouteError } from "@/components/feedback";

export default function GlobalError({
  error,
  reset,
}: {
  error: Error & { digest?: string };
  reset: () => void;
}) {
  useEffect(() => {
    console.error(error);
  }, [error]);

  return (
    <html lang="en">
      <body className="bg-gray-50 antialiased">
        <div className="flex min-h-screen items-center justify-center px-6 py-16">
          <AppRouteError message={error.message} onRetry={reset} />
        </div>
      </body>
    </html>
  );
}
