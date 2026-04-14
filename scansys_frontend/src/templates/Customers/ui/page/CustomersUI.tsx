"use client";
import React from 'react';
import {
  FiRefreshCw,
  FiUsers,
  FiEdit2,
  FiTrash2,
  FiUserPlus,
  FiMail,
  FiRotateCcw,
} from 'react-icons/fi';
import type {
  CustomersUIProps,
  CustomerPlatformRole,
  CustomerListScope,
} from '../../functional/types';
import {
  PAGE_SIZE_OPTIONS,
  SEARCH_PLACEHOLDER,
  EMPTY_STATE_TITLE,
  EMPTY_STATE_SUBTITLE,
  EMPTY_STATE_TITLE_DELETED,
  EMPTY_STATE_SUBTITLE_DELETED,
  CUSTOMER_LIST_SCOPE_LABEL,
  CUSTOMER_LIST_SCOPE_OPTIONS,
  CUSTOMER_ROLE_OPTIONS,
  CUSTOMER_TABLE_HEADS,
} from '../../functional/constants';
import { Button } from '@/components/atoms/Button';
import { Alert } from '@/components/atoms/Alert';
import { FilterDropdown } from '@/components/molecules/filters/FilterDropdown';
import { ContentCard } from '@/components/molecules/Card/ContentCard';
import { SearchInput } from '@/components/molecules/filters/SearchInput';
import { EntityPaginationBar } from '@/components/molecules/pagination/EntityPaginationBar';
import { InlineLoadingNotice } from '@/components/atoms/InlineLoadingNotice';
import { CustomersModals } from '../molecules/CustomersModals';

export type { CustomersUIProps };

export function CustomersUI({
  canManageCustomers,
  canInviteCustomer,
  viewerScope,
  customers,
  totalCount,
  page,
  pageSize,
  totalPages,
  search,
  setSearch,
  setPage,
  setPageSize,
  listScope,
  setListScope,
  isLoading,
  error,
  onRefetch,
  editingCustomer,
  onEdit,
  onUpdateRole,
  onOpenInviteSettings,
  deleteTarget,
  setDeleteTarget,
  isDeleteSubmitting,
  restoreTarget,
  setRestoreTarget,
  isRestoreSubmitting,
  editForm,
  setEditForm,
  isSubmitting,
  isAddModalOpen,
  openAddCustomer,
  closeAddCustomer,
  addForm,
  setAddForm,
  addFormErrors,
  isAddSubmitting,
  handleAddSubmit,
  handleUpdateSubmit,
  handleSearchSubmit,
  handleDeleteConfirm,
  handleRestoreConfirm,
}: CustomersUIProps) {
  const isDeletedView = listScope === 'deleted';
  const listScopeLabel =
    listScope === 'deleted'
      ? CUSTOMER_LIST_SCOPE_LABEL.deleted
      : CUSTOMER_LIST_SCOPE_LABEL.active;

  const setListScopeFromLabel = (label: string) => {
    const next: CustomerListScope =
      label === CUSTOMER_LIST_SCOPE_LABEL.deleted ? 'deleted' : 'active';
    setListScope(next);
  };

  const customersSubtitle =
    viewerScope === 'platform'
      ? 'You see all users across organizations. Super admins manage platform roles; organization admins manage users in their tenant.'
      : viewerScope === 'organization'
        ? 'You see every user in your organization. You can manage members in your organization.'
        : 'You can view users in your organization. Only administrators can edit, deactivate, or restore.';

  const listScopeFilterOptions = canManageCustomers
    ? [...CUSTOMER_LIST_SCOPE_OPTIONS]
    : [CUSTOMER_LIST_SCOPE_LABEL.active];

  return (
    <div className="min-h-screen bg-slate-50 px-4 py-10">
      <div className="mx-auto max-w-7xl">
        <ContentCard
          title="Customers"
          subtitle={customersSubtitle}
          className="rounded-lg"
          toolbar={
            <div className="flex items-center gap-2">
              {canManageCustomers ? (
                <Button
                  type="button"
                  variant="primary"
                  onClick={() => openAddCustomer()}
                >
                  <FiUserPlus size={16} />
                  Add customer
                </Button>
              ) : canInviteCustomer ? (
                <Button
                  type="button"
                  variant="primary"
                  onClick={onOpenInviteSettings}
                >
                  <FiMail size={16} />
                  Invite customer
                </Button>
              ) : null}
              <Button
                type="button"
                variant="secondary"
                onClick={() => void onRefetch()}
                disabled={isLoading}
              >
                <FiRefreshCw size={16} className={isLoading ? 'animate-spin' : ''} />
                Refresh
              </Button>
            </div>
          }
        >
          <div className="border-b border-slate-200 bg-slate-50/50 px-4 py-4 sm:px-6">
            <form onSubmit={handleSearchSubmit}>
              <div className="grid gap-3 md:grid-cols-[minmax(0,1fr)_220px]">
                <SearchInput
                  value={search}
                  placeholder={SEARCH_PLACEHOLDER}
                  onChange={setSearch}
                />
                <FilterDropdown
                  value={listScopeLabel}
                  options={listScopeFilterOptions}
                  onChange={setListScopeFromLabel}
                  disabled={!canManageCustomers}
                  className="w-full md:max-w-[220px]"
                />
              </div>
            </form>
          </div>

          {error ? (
            <div className="px-4 py-5 sm:px-6">
              <Alert
                variant="error"
                title="Could not load customers"
                description={error}
              />
            </div>
          ) : null}

          <div className="overflow-x-auto">
            <table className="w-full min-w-[980px] text-left">
              <thead className="border-b border-slate-200 bg-slate-50">
                <tr className="text-xs uppercase tracking-wide text-slate-500">
                    {CUSTOMER_TABLE_HEADS.map((head) => (
                      <th
                        key={head.key}
                        className={`px-5 py-4 font-semibold ${
                          head.align === 'right' ? 'text-right' : 'text-left'
                        } ${head.className ?? ''}`}
                      >
                        {head.label}
                      </th>
                    ))}
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                  {isLoading ? (
                    <tr>
                      <td colSpan={CUSTOMER_TABLE_HEADS.length} className="px-5 py-4">
                        <InlineLoadingNotice message="Loading customers..." className="mb-0" />
                      </td>
                    </tr>
                  ) : customers.length === 0 ? (
                    <tr>
                      <td colSpan={CUSTOMER_TABLE_HEADS.length} className="px-5 py-12 text-center">
                        <FiUsers className="mx-auto mb-3 text-slate-300" size={40} />
                        <p className="text-sm font-medium text-slate-600">
                          {isDeletedView ? EMPTY_STATE_TITLE_DELETED : EMPTY_STATE_TITLE}
                        </p>
                        <p className="mt-1 text-xs text-slate-500">
                          {isDeletedView ? EMPTY_STATE_SUBTITLE_DELETED : EMPTY_STATE_SUBTITLE}
                        </p>
                      </td>
                    </tr>
                  ) : (
                    customers.map((c, index) => {
                      const serial = (page - 1) * pageSize + index + 1;
                      return (
                      <tr
                        key={c.id}
                        className={`transition-colors hover:bg-slate-50 ${index % 2 === 1 ? 'bg-slate-50/30' : ''}`}
                      >
                        <td className="px-5 py-4">
                          <span className="inline-flex h-7 min-w-[2rem] items-center justify-center rounded-lg bg-slate-100 text-xs font-semibold text-slate-700">
                            {serial}
                          </span>
                        </td>
                        <td className="px-5 py-4">
                          <span className="text-sm font-medium text-slate-900">{c.email}</span>
                        </td>
                        <td className="px-5 py-4">
                          <span className="text-sm text-slate-600">{c.companyName ?? '—'}</span>
                        </td>
                        <td className="px-5 py-4">
                          <div className="text-sm text-slate-700">
                            {c.organization?.name ?? c.organizationId ?? '—'}
                          </div>
                          {c.organization?.status ? (
                            <div className="mt-0.5 text-xs capitalize text-slate-500">
                              {c.organization.status}
                            </div>
                          ) : null}
                        </td>
                        <td className="px-5 py-4">
                          <div className="text-sm text-slate-700">
                            {c.createdBy?.email ?? c.createdBy?.companyName ?? '—'}
                          </div>
                          {c.createdBy?.role ? (
                            <div className="mt-0.5 text-xs text-slate-500">
                              {c.createdBy.role}
                            </div>
                          ) : null}
                        </td>
                        <td className="px-5 py-4">
                          <FilterDropdown
                            value={(c.role as CustomerPlatformRole) ?? 'User'}
                            options={[...CUSTOMER_ROLE_OPTIONS]}
                            onChange={(nextRole) =>
                              void onUpdateRole(c.id, nextRole as CustomerPlatformRole)
                            }
                            disabled={!canManageCustomers || isDeletedView}
                            className="min-w-[170px]"
                          />
                        </td>
                        <td className="px-5 py-4">
                          <div className="flex items-center justify-end gap-2">
                            {canManageCustomers ? (
                              isDeletedView ? (
                                <Button
                                  type="button"
                                  onClick={() => setRestoreTarget(c)}
                                  title="Restore customer"
                                  aria-label="Restore customer"
                                  variant="ghost"
                                  size="icon"
                                >
                                  <FiRotateCcw size={16} />
                                </Button>
                              ) : (
                              <>
                                <Button
                                  type="button"
                                  onClick={() => onEdit(c)}
                                  title="Edit"
                                  aria-label="Edit customer"
                                  variant="ghost"
                                  size="icon"
                                >
                                  <FiEdit2 size={16} />
                                </Button>
                                <Button
                                  type="button"
                                  onClick={() => setDeleteTarget(c)}
                                  title="Deactivate"
                                  aria-label="Deactivate Customer"
                                  variant="ghostDanger"
                                  size="icon"
                                >
                                  <FiTrash2 size={16} />
                                </Button>
                              </>
                              )
                            ) : (
                              <span className="text-xs text-slate-400">Read only</span>
                            )}
                          </div>
                        </td>
                      </tr>
                    );
                  })
                  )}
              </tbody>
            </table>
          </div>

          {!isLoading && !error ? (
            <EntityPaginationBar
              page={page}
              totalPages={totalPages}
              pageSize={pageSize}
              pageSizeOptions={PAGE_SIZE_OPTIONS}
              totalCount={totalCount}
              currentCount={customers.length}
              entityLabel="customer"
              onPageChange={setPage}
              onPageSizeChange={setPageSize}
            />
          ) : null}
        </ContentCard>

        <CustomersModals
          editingCustomer={editingCustomer}
          onEdit={onEdit}
          deleteTarget={deleteTarget}
          setDeleteTarget={setDeleteTarget}
          isDeleteSubmitting={isDeleteSubmitting}
          restoreTarget={restoreTarget}
          setRestoreTarget={setRestoreTarget}
          isRestoreSubmitting={isRestoreSubmitting}
          editForm={editForm}
          setEditForm={setEditForm}
          isSubmitting={isSubmitting}
          isAddModalOpen={isAddModalOpen}
          closeAddCustomer={closeAddCustomer}
          addForm={addForm}
          setAddForm={setAddForm}
          addFormErrors={addFormErrors}
          isAddSubmitting={isAddSubmitting}
          handleAddSubmit={handleAddSubmit}
          handleUpdateSubmit={handleUpdateSubmit}
          handleDeleteConfirm={handleDeleteConfirm}
          handleRestoreConfirm={handleRestoreConfirm}
        />
      </div>
    </div>
  );
}
