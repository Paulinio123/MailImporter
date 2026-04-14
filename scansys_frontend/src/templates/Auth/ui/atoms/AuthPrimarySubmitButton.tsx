"use client";

import { Button } from "@/components/atoms/Button";

const MD =
  "w-full rounded-xl py-3.5 text-base font-medium shadow-md transition-all hover:shadow-lg";
const LG =
  "w-full rounded-xl py-4 text-base font-semibold shadow-lg transition-all hover:shadow-xl disabled:opacity-70";

export function AuthPrimarySubmitButton({
  label,
  disabled,
  size = "md",
}: {
  label: string;
  disabled?: boolean;
  size?: "md" | "lg";
}) {
  return (
    <Button
      label={label}
      className={size === "lg" ? LG : MD}
      type="submit"
      disabled={disabled}
    />
  );
}
