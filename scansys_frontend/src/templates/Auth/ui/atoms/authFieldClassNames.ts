/** Shared auth form input surface (matches brand + error states across Login / Register / etc.). */
export function authInputSurfaceClass(hasError: boolean): string {
  const base =
    "rounded-xl border bg-gray-50/80 px-4 transition-colors placeholder:text-gray-400 focus:bg-white";
  const state = hasError
    ? "border-red-300 focus:border-red-400 focus:ring-red-400/20"
    : "border-gray-200 focus:border-[var(--brand)] focus:ring-[var(--brand)]/20";
  return `${base} ${state}`;
}
