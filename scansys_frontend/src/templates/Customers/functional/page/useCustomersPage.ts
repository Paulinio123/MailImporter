'use client';

import { useEffect, useState, useCallback } from 'react';
import { useAuthContext } from '@/contexts/AuthContext';
import {
  updateCustomerPlatformRole,
  fetchCustomers,
  updateCustomer,
  deleteCustomer,
  restoreCustomer,
  registerCustomer,
} from '@/store/features/auth/authApi';
import { showError, showSuccess } from '@/libs/utils/notifications';
import type {
  CustomerDto,
  CustomerListScope,
  CustomerPlatformRole,
  CustomersViewerScope,
  CustomerUpdateBody,
  RegisterCustomerBody,
  UseCustomersPageReturn,
} from '../types';
import { DEFAULT_PAGE_SIZE, SEARCH_DEBOUNCE_MS } from '../constants';
import { useCustomersUIState } from './useCustomersUIState';

export type { UseCustomersPageReturn };

export function useCustomersPage(): UseCustomersPageReturn {
  const { user } = useAuthContext();
  const isPlatformWideAdmin =
    user?.isSuperAdmin === true ||
    String(user?.role ?? '').toLowerCase() === 'administrator';
  const isOrganizationAdministrator =
    String(user?.organizationRole ?? '').toLowerCase() === 'administrator';
  const canManageCustomers = isPlatformWideAdmin || isOrganizationAdministrator;
  const viewerScope: CustomersViewerScope = isPlatformWideAdmin
    ? 'platform'
    : isOrganizationAdministrator
      ? 'organization'
      : 'member';
  const canViewCustomers =
    !!user && (isPlatformWideAdmin || !!user.organizationId);
  const canInviteCustomer = canViewCustomers && !canManageCustomers;

  const [customers, setCustomers] = useState<CustomerDto[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(DEFAULT_PAGE_SIZE);
  const [totalPages, setTotalPages] = useState(0);
  const [search, setSearch] = useState('');
  const [searchApplied, setSearchApplied] = useState('');
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [editingCustomer, setEditingCustomer] = useState<CustomerDto | null>(null);
  const [listScope, setListScopeState] = useState<CustomerListScope>('active');

  const setListScope = useCallback((scope: CustomerListScope) => {
    setListScopeState(scope);
    setPage(1);
  }, []);

  useEffect(() => {
    if (!canManageCustomers && listScope === 'deleted') {
      setListScopeState('active');
      setPage(1);
    }
  }, [canManageCustomers, listScope]);

  const load = useCallback(async () => {
    if (!canViewCustomers) return;
    setIsLoading(true);
    setError(null);
    try {
      const res = await fetchCustomers({
        search: searchApplied || undefined,
        page,
        pageSize,
        ...(listScope === 'deleted' ? { status: 'deleted' as const } : {}),
      });
      setCustomers(res.items);
      setTotalCount(res.totalCount);
      setPage(res.page);
      setTotalPages(res.totalPages);
    } catch (e) {
      const msg = e instanceof Error ? e.message : 'Failed to load customers';
      setError(msg);
      showError(msg);
    } finally {
      setIsLoading(false);
    }
  }, [canViewCustomers, searchApplied, page, pageSize, listScope]);

  useEffect(() => {
    if (!user) return;
    void load();
  }, [user, load]);

  useEffect(() => {
    const timer = setTimeout(() => {
      setSearchApplied(search.trim());
      setPage(1);
    }, SEARCH_DEBOUNCE_MS);
    return () => clearTimeout(timer);
  }, [search]);

  const applySearch = useCallback((value: string) => {
    setSearch(value.trim());
    setSearchApplied(value.trim());
    setPage(1);
  }, []);

  const updateCustomerSubmit = useCallback(
    async (id: string, body: CustomerUpdateBody) => {
      if (!canManageCustomers) {
        showError('Only administrators can update customer records.');
        return;
      }
      try {
        const updated = await updateCustomer(id, body);
        setCustomers((prev) => prev.map((c) => (c.id === id ? updated : c)));
        setEditingCustomer(null);
        showSuccess('Customer updated.');
        // Refresh from backend to ensure latest data is shown
        void load();
      } catch (e) {
        showError(e instanceof Error ? e.message : 'Update failed.');
      }
    },
    [canManageCustomers, load]
  );

  const deleteCustomerConfirm = useCallback(async (id: string) => {
    if (!canManageCustomers) {
      showError('Only administrators can delete customer records.');
      return;
    }
    try {
      await deleteCustomer(id);
      await load();
      setEditingCustomer(null);
      showSuccess('Customer deactivated.');
    } catch (e) {
      showError(e instanceof Error ? e.message : 'Delete failed.');
      throw e;
    }
  }, [canManageCustomers, load]);

  const restoreCustomerConfirm = useCallback(
    async (id: string) => {
      if (!canManageCustomers) {
        showError('Only administrators can restore customer records.');
        return;
      }
      try {
        await restoreCustomer(id);
        setEditingCustomer(null);
        showSuccess('Customer restored.');
        void load();
      } catch (e) {
        showError(e instanceof Error ? e.message : 'Restore failed.');
        throw e;
      }
    },
    [canManageCustomers, load]
  );

  const updateCustomerRoleSubmit = useCallback(
    async (id: string, role: CustomerPlatformRole) => {
      if (!canManageCustomers) {
        showError('Only administrators can update customer roles.');
        return;
      }
      try {
        await updateCustomerPlatformRole(id, role);
        setCustomers((prev) => prev.map((c) => (c.id === id ? { ...c, role } : c)));
        showSuccess('Customer role updated.');
        void load();
      } catch (e) {
        showError(e instanceof Error ? e.message : 'Role update failed.');
      }
    },
    [canManageCustomers, load]
  );

  const registerCustomerSubmit = useCallback(
    async (body: RegisterCustomerBody) => {
      if (!canManageCustomers) {
        showError('Only administrators can add customers.');
        return;
      }
      try {
        await registerCustomer(body);
        showSuccess('Customer added.');
        void load();
      } catch (e) {
        showError(e instanceof Error ? e.message : 'Failed to add customer.');
      }
    },
    [canManageCustomers, load]
  );

  const ui = useCustomersUIState({
    editingCustomer,
    onEdit: setEditingCustomer,
    onUpdate: updateCustomerSubmit,
    onRegister: registerCustomerSubmit,
    onDelete: deleteCustomerConfirm,
    onRestore: restoreCustomerConfirm,
    applySearch,
    search,
  });

  return {
    canViewCustomers,
    isPlatformWideAdmin,
    isOrganizationAdministrator,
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
    applySearch,
    listScope,
    setListScope,
    isLoading,
    error,
    refetch: load,
    editingCustomer,
    setEditingCustomer,
    updateCustomerSubmit,
    updateCustomerRoleSubmit,
    deleteCustomerConfirm,
    restoreCustomerConfirm,
    registerCustomerSubmit,
    ...ui,
  };
}
