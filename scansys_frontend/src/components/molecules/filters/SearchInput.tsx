"use client";

import { FiSearch } from "react-icons/fi";

type SearchInputProps = {
  value: string;
  placeholder?: string;
  onChange: (value: string) => void;
  className?: string;
};

export function SearchInput({
  value,
  placeholder = "Search...",
  onChange,
  className = "",
}: SearchInputProps) {
  return (
    <label className={`relative block ${className}`}>
      <FiSearch
        size={15}
        className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
      />
      <input
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder={placeholder}
        className="h-11 w-full capitalize md:w-1/2 rounded-full border border-slate-300 bg-white pl-9 pr-3 text-sm text-slate-800 outline-none transition placeholder:text-slate-400 focus:border-[var(--app-primary)] focus:ring-2 focus:ring-[color:rgb(var(--brand-rgb)/0.18)]"
      />
    </label>
  );
}

