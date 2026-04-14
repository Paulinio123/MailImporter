"use client";

import { AppSpinner } from "@/components/feedback/AppSpinner";

interface InlineLoadingNoticeProps {
  message?: string;
  className?: string;
}

export const InlineLoadingNotice: React.FC<InlineLoadingNoticeProps> = ({
  message = "Loading...",
  className = "",
}) => {
  return (
    <div
      className={`mb-5 rounded-xl border border-teal-100 bg-teal-50 px-4 py-3 text-sm text-teal-800 ${className}`}
      role="status"
      aria-live="polite"
    >
      <div className="flex items-center gap-2">
        <AppSpinner className="h-4 w-4" />
        <span>{message}</span>
      </div>
    </div>
  );
};
