"use client";

/** Shows which account is being verified (login 2FA). */
export function AuthEmailPill({ email }: { email: string }) {
  return (
    <div className="flex items-center justify-center gap-2 rounded-xl border border-gray-100 bg-gray-50/80 px-4 py-3">
      <svg
        className="h-4 w-4 shrink-0 text-gray-400"
        fill="none"
        stroke="currentColor"
        viewBox="0 0 24 24"
        aria-hidden
      >
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          strokeWidth={2}
          d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"
        />
      </svg>
      <span className="text-sm text-gray-600">
        Verifying as <span className="font-semibold text-gray-900">{email}</span>
      </span>
    </div>
  );
}
