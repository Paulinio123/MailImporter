"use client";

import Link from "next/link";
import { ROUTES } from "@/configs/urlConstants";

/**
 * Shared “page not found” / missing resource UI (app `not-found`, invalid links, etc.).
 */
export function AppPageNotFound({
  title = "Page not found",
  description = "The page you're looking for doesn't exist or may have been moved.",
  homeHref = ROUTES.DASHBOARD,
  homeLabel = "Go to dashboard",
}: {
  title?: string;
  description?: string;
  homeHref?: string;
  homeLabel?: string;
}) {
  return (
    <main className="flex min-h-[60vh] flex-col items-center justify-center px-6 py-16 text-center">
      <h1 className="text-2xl font-semibold tracking-tight text-gray-900">{title}</h1>
      <p className="mt-3 max-w-md text-sm text-gray-600">{description}</p>
      <Link
        href={homeHref}
        className="mt-8 text-sm font-semibold text-[var(--brand)] hover:text-[var(--brand-dark)] hover:underline"
      >
        {homeLabel}
      </Link>
    </main>
  );
}
