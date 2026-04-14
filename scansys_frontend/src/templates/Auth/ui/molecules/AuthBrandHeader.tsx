"use client";

import Image from "next/image";

const LOGO_ALT = "Mail Merger";

export function AuthBrandHeader({
  title,
  subtitle,
  className = "mb-10",
}: {
  title: string;
  subtitle: string;
  /** Bottom margin before form (Register uses slightly tighter spacing). */
  className?: string;
}) {
  return (
    <div className={`flex flex-col items-center gap-4 ${className}`}>
      <div className="flex h-12 w-12 items-center justify-center rounded-xl bg-[var(--brand)] shadow-lg shadow-[var(--brand)]/20">
        <Image
          src="/images/logo.png"
          alt={LOGO_ALT}
          width={28}
          height={28}
          className="brightness-0 invert"
        />
      </div>
      <div className="text-center">
        <h1 className="text-2xl font-semibold tracking-tight text-gray-900 sm:text-3xl">{title}</h1>
        <p className="mt-1 text-sm text-gray-500">{subtitle}</p>
      </div>
    </div>
  );
}
