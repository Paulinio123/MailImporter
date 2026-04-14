"use client";

import type { ReactNode } from "react";

export function AuthFormFooter({ children }: { children: ReactNode }) {
  return <p className="pt-2 text-center text-sm text-gray-500">{children}</p>;
}
