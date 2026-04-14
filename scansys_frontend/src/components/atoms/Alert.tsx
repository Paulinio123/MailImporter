"use client";
import React from "react";
import { FiAlertCircle, FiCheckCircle } from "react-icons/fi";

type AlertVariant = "error" | "success" | "info";

export type AlertProps = {
  variant?: AlertVariant;
  title: string;
  description?: string;
  className?: string;
};

const variantClasses: Record<AlertVariant, string> = {
  error: "border-red-100 bg-red-50 text-red-800",
  success: "border-emerald-100 bg-emerald-50 text-emerald-800",
  info: "border-blue-100 bg-blue-50 text-blue-800",
};

const iconMap: Record<AlertVariant, React.ReactNode> = {
  error: <FiAlertCircle className="text-red-500" size={20} />,
  success: <FiCheckCircle className="text-emerald-500" size={20} />,
  info: <FiAlertCircle className="text-blue-500" size={20} />,
};

export const Alert: React.FC<AlertProps> = ({
  variant = "info",
  title,
  description,
  className,
}) => (
  <div
    className={`mb-4 rounded-2xl border px-5 py-4 flex items-start gap-3 shadow-sm ${variantClasses[variant]} ${
      className ?? ""
    }`}
  >
    <div className="mt-0.5 shrink-0">{iconMap[variant]}</div>
    <div>
      <p className="text-sm font-medium">{title}</p>
      {description && (
        <p className="text-sm mt-0.5 opacity-90">{description}</p>
      )}
    </div>
  </div>
);

