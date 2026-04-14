"use client";

import type { ReactNode } from "react";

/** Centered column shell for all auth forms (login, register, password flows). */
export function AuthFormLayout({ children }: { children: ReactNode }) {
  return (
    <div className="flex min-h-screen w-full flex-col justify-center">
      <div className="mx-auto w-full max-w-[420px] px-6 py-12 sm:px-10 sm:py-16">{children}</div>
    </div>
  );
}
