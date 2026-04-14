/**
 * Customer template constants.
 */
import type { CustomerFormFieldConfig, RegisterCustomerBody } from './types';

// ─── Pagination & search ────────────────────────────────────────────────────

export const DEFAULT_PAGE_SIZE = 10;
export const SEARCH_DEBOUNCE_MS = 400;
export const PAGE_SIZE_OPTIONS = [10, 20, 50] as const;

// ─── Add customer form fields (dynamic) ──────────────────────────────────────

export const ADD_CUSTOMER_FIELDS: CustomerFormFieldConfig[] = [
  {
    name: 'email',
    label: 'Email',
    type: 'email',
    required: true,
    placeholder: 'customer@example.com',
    iconKey: 'mail',
  },
  {
    name: 'companyName',
    label: 'Company name',
    type: 'text',
    required: true,
    placeholder: 'Acme Ltd',
    iconKey: 'briefcase',
  },
  {
    name: 'password',
    label: 'Password',
    type: 'password',
    required: true,
    placeholder: 'Min 6 characters',
    iconKey: 'lock',
  },
  {
    name: 'confirmPassword',
    label: 'Confirm password',
    type: 'password',
    required: true,
    placeholder: 'Repeat password',
    iconKey: 'none',
  },
];

// ─── Edit customer form fields (dynamic) ─────────────────────────────────────

export const EDIT_CUSTOMER_FIELDS: CustomerFormFieldConfig[] = [
  {
    name: 'email',
    label: 'Email',
    type: 'email',
    required: true,
    placeholder: '',
    iconKey: 'mail',
  },
  {
    name: 'companyName',
    label: 'Company name',
    type: 'text',
    required: false,
    placeholder: '',
    iconKey: 'briefcase',
  },
  {
    name: 'newPassword',
    label: 'New password (optional)',
    type: 'password',
    required: false,
    placeholder: 'Leave blank to keep current',
    iconKey: 'lock',
  },
];

// ─── Copy & placeholders ─────────────────────────────────────────────────────

export const SEARCH_PLACEHOLDER = 'Search by email or company name...';
export const EMPTY_STATE_TITLE = 'No customers found';
export const EMPTY_STATE_SUBTITLE = 'Try a different search or add a new customer.';
export const EMPTY_STATE_TITLE_DELETED = 'No deactivated customers';
export const EMPTY_STATE_SUBTITLE_DELETED =
  'Soft-deleted users appear here.';

export const CUSTOMER_LIST_SCOPE_LABEL = {
  active: 'Active',
  deleted: 'Deactivated',
} as const;

export const CUSTOMER_LIST_SCOPE_OPTIONS = [
  CUSTOMER_LIST_SCOPE_LABEL.active,
  CUSTOMER_LIST_SCOPE_LABEL.deleted,
] as const;

// ─── Initial form values ─────────────────────────────────────────────────────

export const INITIAL_ADD_CUSTOMER_FORM: RegisterCustomerBody = {
  email: '',
  companyName: '',
  password: '',
  confirmPassword: '',
};

// ─── Table headers ───────────────────────────────────────────────────────────

export const CUSTOMER_TABLE_HEADS = [
  { key: 'index', label: 'S.No', align: 'left' as const, className: '' },
  { key: 'email', label: 'Email', align: 'left' as const, className: '' },
  { key: 'company', label: 'Company', align: 'left' as const, className: '' },
  { key: 'organization', label: 'Organization', align: 'left' as const, className: '' },
  { key: 'createdBy', label: 'Created By', align: 'left' as const, className: '' },
  { key: 'role', label: 'Role', align: 'left' as const, className: '' },
  { key: 'actions', label: 'Actions', align: 'right' as const, className: 'w-44' },
] as const;

export const CUSTOMER_ROLE_OPTIONS = ['Administrator', 'User'] as const;
