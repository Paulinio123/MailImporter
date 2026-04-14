 "use client";
import React from "react";
import { FiChevronLeft, FiChevronRight } from "react-icons/fi";
import { Button } from "@/components/atoms/Button";

export type PaginationBarProps = {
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

export const PaginationBar: React.FC<PaginationBarProps> = ({
  page,
  totalPages,
  pageSize,
  pageSizeOptions,
  totalCount,
  currentCount,
  entityLabel = "customer",
  onPageChange,
  onPageSizeChange,
}) => {
  if (totalCount === 0) return null;

  return (
    <div className="flex flex-wrap items-center justify-between gap-3 px-5 py-4 border-t border-gray-100 bg-gray-50/50">
      <span className="text-sm text-gray-500">
        Showing{" "}
        <span className="font-semibold text-gray-800">{currentCount}</span> of{" "}
        <span className="font-semibold text-gray-800">{totalCount}</span>{" "}
        {entityLabel}{totalCount !== 1 ? "s" : ""}
      </span>
      <div className="flex flex-wrap items-center gap-3">
        <div className="flex items-center gap-2">
          <span className="text-sm text-gray-500">Per page</span>
          <select
            value={pageSize}
            onChange={(e) => {
              onPageSizeChange(Number(e.target.value));
              onPageChange(1);
            }}
            className="rounded-lg border border-gray-200 bg-white px-2.5 py-1.5 text-sm text-gray-700 focus:border-teal-500 focus:ring-1 focus:ring-teal-500/20 outline-none"
          >
            {pageSizeOptions.map((n) => (
              <option key={n} value={n}>
                {n}
              </option>
            ))}
          </select>
        </div>
        {totalPages > 1 && (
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
            <span className="text-sm text-gray-600 px-2">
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
        )}
      </div>
    </div>
  );
};

