"use client";

import React from "react";

type ContentCardProps = {
  title?: string;
  subtitle?: string;
  toolbar?: React.ReactNode;
  className?: string;
  bodyClassName?: string;
  children: React.ReactNode;
};

export function ContentCard({
  title,
  subtitle,
  toolbar,
  className = "",
  bodyClassName = "",
  children,
}: ContentCardProps) {
  return (
    <section className={`overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm ${className}`}>
      {(title || subtitle || toolbar) && (
        <header className="border-b border-slate-200 px-6 py-4">
          <div className="flex items-start justify-between gap-4">
            <div className="min-w-0">
              {title ? <h2 className="text-base font-semibold text-slate-900">{title}</h2> : null}
              {subtitle ? <p className="mt-1 text-sm text-slate-600">{subtitle}</p> : null}
            </div>
            {toolbar ? <div className="shrink-0">{toolbar}</div> : null}
          </div>
        </header>
      )}
      <div className={bodyClassName}>{children}</div>
    </section>
  );
}

