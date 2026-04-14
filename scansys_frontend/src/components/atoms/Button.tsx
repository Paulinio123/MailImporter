// Button component
"use client";
import React from "react";

type ButtonVariant =
  | "primary"
  | "secondary"
  | "danger"
  | "outline"
  | "outlineDanger"
  | "dark"
  | "ghost"
  | "ghostDanger";

type ButtonSize = "sm" | "md" | "icon";

const baseClasses =
  "inline-flex items-center justify-center gap-2 rounded-lg cursor-pointer text-sm font-medium transition-colors focus:outline-none focus:ring-2 focus:ring-teal-500/30 disabled:opacity-50 disabled:pointer-events-none";

const sizeClasses: Record<ButtonSize, string> = {
  sm: "px-3 py-2",
  md: "px-4 py-2.5",
  icon: "h-8 w-8 p-0",
};

const variantClasses: Record<ButtonVariant, string> = {
  primary: "bg-teal-600 text-white hover:bg-teal-700 shadow-sm",
  secondary:
    "border border-gray-200 bg-white text-gray-700 hover:bg-gray-50 hover:border-gray-300 shadow-sm",
  danger: "bg-red-500 text-white hover:bg-red-600 shadow-sm",
  outline:
    "border border-gray-200 bg-white text-gray-700 hover:bg-gray-50 hover:border-gray-300",
  outlineDanger:
    "border border-red-200 bg-red-50 text-red-700 hover:bg-red-100 hover:border-red-300 shadow-sm",
  dark: "bg-gray-800 text-white hover:bg-gray-900",
  ghost: "bg-transparent text-slate-600 hover:bg-slate-100 hover:text-slate-800",
  ghostDanger: "bg-transparent text-red-500 hover:bg-red-50 hover:text-red-600",
};

function classNames(...classes: Array<string | false | null | undefined>) {
  return classes.filter(Boolean).join(" ");
}

export type ButtonProps = React.ButtonHTMLAttributes<HTMLButtonElement> & {
  /** Optional label prop for legacy usages; if children are provided, children win. */
  label?: string;
  variant?: ButtonVariant;
  size?: ButtonSize;
  fullWidth?: boolean;
};

export const Button: React.FC<ButtonProps> = ({
  variant = "primary",
  size = "md",
  fullWidth,
  className,
  label,
  children,
  ...rest
}) => {
  return (
    <button
      {...rest}
      className={classNames(
        baseClasses,
        sizeClasses[size],
        variantClasses[variant],
        fullWidth && "w-full",
        className
      )}
    >
      {children ?? label}
    </button>
  );
};

