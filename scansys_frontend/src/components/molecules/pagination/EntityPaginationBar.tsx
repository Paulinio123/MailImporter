"use client";

import { FiChevronLeft, FiChevronRight } from "react-icons/fi";
import { Button } from "@/components/atoms/Button";

export type EntityPaginationBarProps = {
  page: number;
  totalPages: number;
  pageSize: number;
  pageSizeOptions: readonly number[];
  totalCount: number;
  currentCount: number;
  entityLabel?: string;
  onPageChange: (page: number) => void;
  onPageSizeChange: (size: number) => void;
};

export function EntityPaginationBar({
  page,
  totalPages,
  pageSize,
  pageSizeOptions,
  totalCount,
  currentCount,
  entityLabel = "item",
  onPageChange,
  onPageSizeChange,
}: EntityPaginationBarProps) {
  if (totalCount === 0) return null;

  return (
    <div className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-200 bg-slate-50/60 px-5 py-4">
      <span className="text-sm text-slate-600">
        Showing <span className="font-semibold text-slate-800">{currentCount}</span> of{" "}
        <span className="font-semibold text-slate-800">{totalCount}</span>{" "}
        {entityLabel}
        {totalCount !== 1 ? "s" : ""}
      </span>
      <div className="flex flex-wrap items-center gap-3">
        <div className="flex items-center gap-2">
          <span className="text-sm text-slate-600">Per page</span>
          <select
            value={pageSize}
            onChange={(e) => {
              onPageSizeChange(Number(e.target.value));
              onPageChange(1);
            }}
            className="rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-sm text-slate-700 outline-none focus:border-[var(--app-primary)] focus:ring-1 focus:ring-[color:rgb(var(--brand-rgb)/0.2)]"
          >
            {pageSizeOptions.map((n) => (
              <option key={n} value={n}>
                {n}
              </option>
            ))}
          </select>
        </div>
        {totalPages > 1 ? (
          <div className="flex items-center gap-2">
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={() => onPageChange(Math.max(1, page - 1))}
              disabled={page <= 1}
            >
              <FiChevronLeft size={18} />
              Previous
            </Button>
            <span className="px-2 text-sm text-slate-600">
              Page {page} of {totalPages}
            </span>
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={() => onPageChange(Math.min(totalPages, page + 1))}
              disabled={page >= totalPages}
            >
              Next
              <FiChevronRight size={18} />
            </Button>
          </div>
        ) : null}
      </div>
    </div>
  );
}

