"use client";

import type { ReactNode } from "react";
import { BannerContainer } from "@/components/atoms/BannerContainer";

/** Login / register / password pages: form column + marketing banner. */
export function AuthMarketingSplitLayout({ children }: { children: ReactNode }) {
  return (
    <section className="flex min-h-screen flex-col-reverse lg:flex-row">
      <div className="min-h-screen w-full bg-gray-50/50 lg:w-1/2">{children}</div>
      <BannerContainer />
    </section>
  );
}
