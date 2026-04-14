"use client";

/** Neutral info callout (e.g. invitation context on register). */
export function AuthInfoBanner({ message }: { message: string }) {
  return (
    <div className="rounded-xl border border-blue-200 bg-blue-50 px-4 py-3 text-sm text-blue-700">
      {message}
    </div>
  );
}
