"use client";

export const SectionLabel = ({ label, expanded }: { label: string; expanded: boolean }) =>
  expanded ? (
    <p className="px-3 mb-2 text-[10px] font-semibold tracking-widest uppercase text-white/30 select-none">
      {label}
    </p>
  ) : (
    <div className="my-1 border-t border-white/10" />
  );
