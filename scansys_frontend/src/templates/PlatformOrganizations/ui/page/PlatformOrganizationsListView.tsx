'use client';

import Link from 'next/link';
import { FiArrowUpRight } from 'react-icons/fi';
import { InlineLoadingNotice } from '@/components/atoms/InlineLoadingNotice';
import { AppInlineError } from '@/components/feedback';
import { ContentCard } from '@/components/molecules/Card/ContentCard';
import { SearchInput } from '@/components/molecules/filters/SearchInput';
import { FilterDropdown } from '@/components/molecules/filters/FilterDropdown';
import { EntityPaginationBar } from '@/components/molecules/pagination/EntityPaginationBar';
import { PLATFORM_ORG_PAGE_SIZE_OPTIONS, PLATFORM_ORG_TABLE_COLUMNS, PLATFORM_ORG_FILTERS } from '../../functional/constants';
import type { UsePlatformOrganizationsListPageReturn } from '../../functional/types';

type PlatformOrganizationsListUIProps = UsePlatformOrganizationsListPageReturn;

const alignClass = (align?: 'left' | 'right' | 'center') =>
  align === 'right' ? 'text-right' : align === 'center' ? 'text-center' : 'text-left';

export function PlatformOrganizationsListView({
  loading,
  err,
  rows,
  paginatedRows,
  totalCount,
  statusOptions,
  roleOptions,
  search,
  statusFilter,
  roleFilter,
  page,
  totalPages,
  pageSize,
  setSearch,
  setStatusFilter,
  setRoleFilter,
  setPage,
  setPageSize,
  getCellValue,
}: PlatformOrganizationsListUIProps) {
  const hasActiveFilters =
    search.trim().length > 0 ||
    roleFilter !== PLATFORM_ORG_FILTERS.allRoles ||
    statusFilter !== PLATFORM_ORG_FILTERS.allStatuses;
  const shouldShowDataSection = loading || rows.length > 0 || hasActiveFilters;

  return (
    <section className="min-h-screen bg-slate-50 px-4 py-10">
      <div className="mx-auto max-w-7xl">
        <ContentCard
          title="Organizations"
          subtitle="Open an organization to manage administrations, settings, and email providers."
          className="rounded-lg"
        >
          {err ? (
            <div className="px-4 py-5 sm:px-6">
              <AppInlineError message={err} />
            </div>
          ) : null}
          {!loading && !err && rows.length === 0 && !hasActiveFilters ? (
            <p className="px-4 py-5 text-sm text-slate-600 sm:px-6">No organizations found.</p>
          ) : null}

          {!err && shouldShowDataSection ? (
            <>
            <div className="border-b border-slate-200 bg-slate-50/50 px-4 py-4 sm:px-6">
              <div className="grid gap-3 md:grid-cols-2 lg:grid-cols-[minmax(0,1fr)_220px_220px]">
                <SearchInput
                  value={search}
                  placeholder={PLATFORM_ORG_FILTERS.searchPlaceholder}
                  onChange={(value) => {
                    setSearch(value);
                    setPage(1);
                  }}
                  className="md:col-span-2 lg:col-span-1"
                />
                <FilterDropdown
                  value={roleFilter}
                  options={roleOptions}
                  onChange={(nextRole) => {
                    setRoleFilter(nextRole);
                    setPage(1);
                  }}
                />
                <FilterDropdown
                  value={statusFilter}
                  options={statusOptions}
                  onChange={(nextStatus) => {
                    setStatusFilter(nextStatus);
                    setPage(1);
                  }}
                />
              </div>
            </div>

            <div className="overflow-x-auto">
              <table className="w-full min-w-[980px] text-left">
                <thead className="border-b border-slate-200 bg-slate-50">
                  <tr className="text-xs uppercase tracking-wide text-slate-500">
                    {PLATFORM_ORG_TABLE_COLUMNS.map((column) => (
                      <th key={column.key} className={`px-6 py-3 font-semibold ${alignClass(column.align)}`}>
                        {column.label}
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100 text-sm">
                  {loading ? (
                    <tr>
                      <td colSpan={PLATFORM_ORG_TABLE_COLUMNS.length} className="px-6 py-4">
                        <InlineLoadingNotice message="Loading organizations..." className="mb-0" />
                      </td>
                    </tr>
                  ) : null}
                  {paginatedRows.map((org, rowIndex) => (
                    <tr key={org.id} className="hover:bg-slate-50">
                      {PLATFORM_ORG_TABLE_COLUMNS.map((column) => {
                        if (column.key === 'index') {
                          const serial = (page - 1) * pageSize + rowIndex + 1;
                          return (
                            <td key={`${org.id}-index`} className={`px-6 py-4 ${alignClass(column.align)}`}>
                              <span className="inline-flex min-w-8 items-center justify-center rounded-md bg-slate-100 px-2 py-1 text-xs font-semibold text-slate-700">
                                {serial}
                              </span>
                            </td>
                          );
                        }
                        const cell = getCellValue(org, column.key);
                        return (
                          <td key={`${org.id}-${column.key}`} className={`px-6 py-4 ${alignClass(column.align)}`}>
                            {cell.type === 'status' ? (
                              <span className={`inline-flex rounded-full px-2.5 py-1 text-xs font-semibold capitalize ${cell.className}`}>
                                {cell.value}
                              </span>
                            ) : cell.type === 'action' ? (
                              <Link
                                href={`/platform/organizations/${cell.organizationId}`}
                                className="inline-flex items-center gap-1.5 rounded-md border border-slate-300 px-2.5 py-1.5 text-xs font-semibold text-slate-700 transition hover:bg-slate-100"
                              >
                                {cell.label}
                                <FiArrowUpRight size={12} />
                              </Link>
                            ) : (
                              <span
                                className={`block max-w-[280px] truncate ${
                                  cell.mono ? 'font-mono text-xs text-slate-500' : 'text-slate-700'
                                } ${cell.strong ? 'font-semibold text-slate-900' : ''}`}
                              >
                                {cell.value}
                              </span>
                            )}
                          </td>
                        );
                      })}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>

            <EntityPaginationBar
              page={page}
              totalPages={totalPages}
              pageSize={pageSize}
              pageSizeOptions={PLATFORM_ORG_PAGE_SIZE_OPTIONS}
              totalCount={totalCount}
              currentCount={paginatedRows.length}
              entityLabel="organization"
              onPageChange={setPage}
              onPageSizeChange={setPageSize}
            />
            </>
          ) : null}
        </ContentCard>
      </div>
    </section>
  );
}
