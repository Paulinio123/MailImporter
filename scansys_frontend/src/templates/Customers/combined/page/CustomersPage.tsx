"use client";
import { useRouter } from 'next/navigation';
import { organizationSettingsWithStep } from '@/configs/urlConstants';
import { useCustomersPage } from '../../functional/page/useCustomersPage';
import { CustomersUI } from '../../ui/page/CustomersUI';

export function CustomersPage() {
  const router = useRouter();
  const pageState = useCustomersPage();
  const {
    canViewCustomers,
    viewerScope,
    canManageCustomers,
    canInviteCustomer,
    customers,
    totalCount,
    page,
    pageSize,
    totalPages,
    search,
    setSearch,
    setPage,
    setPageSize,
    isLoading,
    error,
    refetch,
    editingCustomer,
    setEditingCustomer,
    updateCustomerRoleSubmit,
    listScope,
    setListScope,
    ...uiState
  } = pageState;

  if (!canViewCustomers) {
    return null;
  }

  return (
    <CustomersUI
      canManageCustomers={canManageCustomers}
      canInviteCustomer={canInviteCustomer}
      viewerScope={viewerScope}
      customers={customers}
      totalCount={totalCount}
      page={page}
      pageSize={pageSize}
      totalPages={totalPages}
      search={search}
      setSearch={setSearch}
      setPage={setPage}
      setPageSize={setPageSize}
      isLoading={isLoading}
      error={error}
      onRefetch={refetch}
      editingCustomer={editingCustomer}
      onEdit={setEditingCustomer}
      onUpdateRole={updateCustomerRoleSubmit}
      listScope={listScope}
      setListScope={setListScope}
      onOpenInviteSettings={() => router.push(organizationSettingsWithStep(2))}
      {...uiState}
    />
  );
}
