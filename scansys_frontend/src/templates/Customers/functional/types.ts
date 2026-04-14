/**
 * Customer template types and interfaces.
 * Re-export API types for local use; define UI-specific types here.
 */
import type React from 'react';
import type {
  CustomerPlatformRole,
  CustomerDto,
  CustomerUpdateBody,
  RegisterCustomerBody,
} from '@/store/features/auth/authApi';

export type { CustomerPlatformRole, CustomerDto, CustomerUpdateBody, RegisterCustomerBody };

// ─── Form field config (dynamic forms) ───────────────────────────────────────

export type InputType = 'text' | 'email' | 'password';

export interface CustomerFormFieldConfig {
  name: string;
  label: string;
  type: InputType;
  required: boolean;
  placeholder?: string;
  /** Icon key for mapping in UI (e.g. 'mail' | 'briefcase' | 'lock') */
  iconKey?: 'mail' | 'briefcase' | 'lock' | 'none';
}

export type AddCustomerFieldName = keyof RegisterCustomerBody;
export type EditCustomerFieldName = keyof CustomerUpdateBody;

// ─── Hook return ────────────────────────────────────────────────────────────

export type CustomerListScope = 'active' | 'deleted';

export type CustomersViewerScope = 'platform' | 'organization' | 'member';

export interface UseCustomersPageReturn {
  canViewCustomers: boolean;
  /** Super admin or platform Administrator — sees all tenants. */
  isPlatformWideAdmin: boolean;
  /** OrganizationRole Administrator (not necessarily platform admin). */
  isOrganizationAdministrator: boolean;
  viewerScope: CustomersViewerScope;
  canManageCustomers: boolean;
  /** Organization (or other) members who can open the invite flow but not register customers directly. */
  canInviteCustomer: boolean;
  customers: CustomerDto[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  search: string;
  setSearch: (v: string) => void;
  setPage: (v: number) => void;
  setPageSize: (v: number) => void;
  applySearch: (value: string) => void;
  listScope: CustomerListScope;
  setListScope: (scope: CustomerListScope) => void;
  isLoading: boolean;
  error: string | null;
  refetch: () => Promise<void>;
  editingCustomer: CustomerDto | null;
  setEditingCustomer: (c: CustomerDto | null) => void;
  updateCustomerSubmit: (id: string, body: CustomerUpdateBody) => Promise<void>;
  updateCustomerRoleSubmit: (id: string, role: CustomerPlatformRole) => Promise<void>;
  deleteCustomerConfirm: (id: string) => Promise<void>;
  restoreCustomerConfirm: (id: string) => Promise<void>;
  registerCustomerSubmit: (body: RegisterCustomerBody) => Promise<void>;
  deleteTarget: CustomerDto | null;
  setDeleteTarget: (c: CustomerDto | null) => void;
  isDeleteSubmitting: boolean;
  restoreTarget: CustomerDto | null;
  setRestoreTarget: (c: CustomerDto | null) => void;
  isRestoreSubmitting: boolean;
  editForm: CustomerUpdateBody;
  setEditForm: React.Dispatch<React.SetStateAction<CustomerUpdateBody>>;
  isSubmitting: boolean;
  isAddModalOpen: boolean;
  openAddCustomer: () => void;
  closeAddCustomer: () => void;
  addForm: RegisterCustomerBody;
  setAddForm: React.Dispatch<React.SetStateAction<RegisterCustomerBody>>;
  addFormErrors: AddFormErrors;
  isAddSubmitting: boolean;
  handleAddSubmit: (e: React.FormEvent) => Promise<void>;
  handleUpdateSubmit: (e: React.FormEvent) => Promise<void>;
  handleSearchSubmit: (e: React.FormEvent) => void;
  handleDeleteConfirm: () => Promise<void>;
  handleRestoreConfirm: () => Promise<void>;
}

// ─── UI props ────────────────────────────────────────────────────────────────

export interface CustomersUIProps {
  canManageCustomers: boolean;
  canInviteCustomer: boolean;
  viewerScope: CustomersViewerScope;
  customers: CustomerDto[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  search: string;
  setSearch: (v: string) => void;
  setPage: (v: number) => void;
  setPageSize: (v: number) => void;
  listScope: CustomerListScope;
  setListScope: (scope: CustomerListScope) => void;
  isLoading: boolean;
  error: string | null;
  onRefetch: () => Promise<void>;
  editingCustomer: CustomerDto | null;
  onEdit: (c: CustomerDto | null) => void;
  onUpdateRole: (id: string, role: CustomerPlatformRole) => Promise<void>;
  deleteTarget: CustomerDto | null;
  setDeleteTarget: (c: CustomerDto | null) => void;
  isDeleteSubmitting: boolean;
  restoreTarget: CustomerDto | null;
  setRestoreTarget: (c: CustomerDto | null) => void;
  isRestoreSubmitting: boolean;
  editForm: CustomerUpdateBody;
  setEditForm: React.Dispatch<React.SetStateAction<CustomerUpdateBody>>;
  isSubmitting: boolean;
  isAddModalOpen: boolean;
  openAddCustomer: () => void;
  closeAddCustomer: () => void;
  addForm: RegisterCustomerBody;
  setAddForm: React.Dispatch<React.SetStateAction<RegisterCustomerBody>>;
  addFormErrors: AddFormErrors;
  isAddSubmitting: boolean;
  handleAddSubmit: (e: React.FormEvent) => Promise<void>;
  handleUpdateSubmit: (e: React.FormEvent) => Promise<void>;
  handleSearchSubmit: (e: React.FormEvent) => void;
  handleDeleteConfirm: () => Promise<void>;
  handleRestoreConfirm: () => Promise<void>;
  onOpenInviteSettings: () => void;
}

export type AddFormErrors = Partial<Record<AddCustomerFieldName, string>>;
export type EditFormErrors = Partial<Record<EditCustomerFieldName, string>>;
