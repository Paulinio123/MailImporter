"use client";

import { useEffect, useRef, useState } from "react";
import { FiCheck, FiChevronDown } from "react-icons/fi";

type FilterDropdownProps = {
  value: string;
  options: Array<string | { label: string; value: string }>;
  onChange: (value: string) => void;
  className?: string;
  disabled?: boolean;
};

export function FilterDropdown({
  value,
  options,
  onChange,
  className = "",
  disabled = false,
}: FilterDropdownProps) {
  const [isOpen, setIsOpen] = useState(false);
  const wrapperRef = useRef<HTMLDivElement | null>(null);

  useEffect(() => {
    if (!isOpen) return;
    const onPointerDown = (event: MouseEvent) => {
      if (!wrapperRef.current?.contains(event.target as Node)) {
        setIsOpen(false);
      }
    };
    const onEscape = (event: KeyboardEvent) => {
      if (event.key === "Escape") setIsOpen(false);
    };
    document.addEventListener("mousedown", onPointerDown);
    document.addEventListener("keydown", onEscape);
    return () => {
      document.removeEventListener("mousedown", onPointerDown);
      document.removeEventListener("keydown", onEscape);
    };
  }, [isOpen]);

  return (
    <div className={`relative ${className}`} ref={wrapperRef}>
      <button
        type="button"
        onClick={() => {
          if (!disabled) setIsOpen((prev) => !prev);
        }}
        disabled={disabled}
        className="sm:h-10 h-9 w-full capitalize rounded-full border border-slate-300 bg-white px-3 pr-9 text-left text-sm font-medium text-slate-700 outline-none transition hover:border-slate-400 focus:border-[var(--app-primary)] focus:ring-2 focus:ring-[color:rgb(var(--brand-rgb)/0.18)] disabled:cursor-not-allowed disabled:opacity-60"
      >
        <span className="block truncate">
          {options
            .map((option) =>
              typeof option === "string" ? { label: option, value: option } : option
            )
            .find((option) => option.value === value)?.label ?? value}
        </span>
      </button>
      <FiChevronDown
        size={15}
        className={`pointer-events-none absolute right-3 top-1/2 -translate-y-1/2 text-slate-400 transition-transform ${
          isOpen ? "rotate-180" : ""
        }`}
      />

      {isOpen ? (
        <div className="absolute capitalize left-0 right-0 top-full z-30 mt-1.5 max-h-64 overflow-auto rounded-lg border border-slate-200 bg-white p-1.5 shadow-xl">
          {options
            .map((option) =>
              typeof option === "string" ? { label: option, value: option } : option
            )
            .map((option) => {
            const selected = option.value === value;
            return (
              <button
                key={option.value}
                type="button"
                onClick={() => {
                  onChange(option.value);
                  setIsOpen(false);
                }}
                className={`flex capitalize w-full items-center justify-between rounded-md px-3 py-2.5 text-left text-sm transition ${
                  selected
                    ? "bg-[color:rgb(var(--brand-rgb)/0.10)] font-medium text-[var(--app-primary)]"
                    : "text-slate-700 hover:bg-slate-50"
                }`}
              >
                <span className="truncate">{option.label}</span>
                {selected ? <FiCheck size={14} className="shrink-0" /> : null}
              </button>
            );
          })}
        </div>
      ) : null}
    </div>
  );
}

