import type {
  OrganizationSettingsStepConfig,
  OrganizationStepOneFormData,
  OrganizationStepOneSectionConfig,
} from './types';
import { ROUTES } from '@/configs/urlConstants';

export const ORGANIZATION_SETTINGS_TOTAL_STEPS = 3;
export const ORGANIZATION_SETTINGS_STEP_INDEX = 1;
export const ORGANIZATION_USERS_STEP_INDEX = 2;
export const ORGANIZATION_EMAIL_SETTINGS_STEP_INDEX = 3;
export const ORGANIZATION_SETTINGS_STEPS: OrganizationSettingsStepConfig[] = [
  { index: 1, label: 'General', iconKey: 'general' },
  { index: 2, label: 'Users', iconKey: 'users' },
  { index: 3, label: 'Email Settings', iconKey: 'emailSettings' },
  // { index: 4, label: 'Email Import', iconKey: 'emailImport' },
  // { index: 5, label: 'Episode', iconKey: 'episode' },
  // { index: 6, label: 'API', iconKey: 'api' },
  // { index: 7, label: 'Creditors', iconKey: 'creditors' },
  // { index: 8, label: 'Accounts Receivable', iconKey: 'accountsReceivable' },
  // { index: 9, label: 'Document Types', iconKey: 'documentTypes' },
  // { index: 10, label: 'Audit Trail', iconKey: 'auditTrail' },
];

export const ORGANIZATION_SETTINGS_BREADCRUMBS: Array<{ label: string; href?: string }> = [
  { label: 'Dashboard', href: ROUTES.DASHBOARD },
  { label: 'Settings', href: ROUTES.SETTINGS },
  { label: 'Organization Settings' },
];

export const ORGANIZATION_USERS_STEP_TEXT = {
  inviteTitle: 'Invite organization users',
  inviteDescription:
    'Send a secure invitation by email. The invitee’s role is assigned when they accept. Invitations expire in 7 days.',
  refreshButton: 'Refresh',
  emailLabel: 'Invite user email',
  emailPlaceholder: 'name@company.com',
  sendButton: 'Send Invitation',
  sendingButton: 'Sending...',
  pendingTitle: 'Pending invitations',
  pendingDescription: 'Invitations remain pending until invitees sign in and are auto-accepted from the link.',
  pendingSuffix: 'pending',
  loadingInvitations: 'Loading invitations...',
  emptyInvitations: 'No pending invitations yet.',
  tableEmail: 'Email',
  tableRole: 'Role',
  tableExpires: 'Expires',
  missingValue: '—',
} as const;

export const ORGANIZATION_USERS_TABLE_HEADERS = [
  ORGANIZATION_USERS_STEP_TEXT.tableEmail,
  ORGANIZATION_USERS_STEP_TEXT.tableRole,
  ORGANIZATION_USERS_STEP_TEXT.tableExpires,
] as const;

export const ORGANIZATION_USERS_LIST_TEXT = {
  title: 'Organization users',
  description: 'Manage user roles for this organization.',
  refreshButton: 'Refresh users',
  loadingUsers: 'Loading users...',
  emptyUsers: 'No users found in this organization.',
  usersSuffix: 'users',
  createdByFallback: 'System',
  selfRoleHint: 'You cannot change your own role.',
  noPermissionHint: 'Only administrators can update user roles.',
  updatingRole: 'Updating...',
  roleReadonly: 'Read only',
  tableEmail: 'User Email',
  tableRole: 'Current Role',
  tableCreatedBy: 'Created By',
  tableAction: 'Action',
} as const;

export const ORGANIZATION_USERS_LIST_HEADERS = [
  ORGANIZATION_USERS_LIST_TEXT.tableEmail,
  ORGANIZATION_USERS_LIST_TEXT.tableRole,
  ORGANIZATION_USERS_LIST_TEXT.tableCreatedBy,
  ORGANIZATION_USERS_LIST_TEXT.tableAction,
] as const;

export const ORGANIZATION_USER_ROLE_OPTIONS = ['Administrator', 'User'] as const;

export const EMPTY_ORGANIZATION_STEP_ONE_FORM: OrganizationStepOneFormData = {
  companyName: '',
  administrationNumber: '',
  phoneNumber: '',
  emailAddress: '',
  website: '',
  contactPersonName: '',
  contactPersonEmail: '',
  contactPersonPhone: '',
  streetAndNumber: '',
  postalCode: '',
  city: '',
  country: '',
  chamberOfCommerceNumber: '',
  vatNumber: '',
  iban: '',
  gAccount: '',
  glnNumber: '',
  oinOrOino: '',
};

export const ORGANIZATION_STEP_ONE_SECTIONS: OrganizationStepOneSectionConfig[] = [
  {
    id: 'company-details',
    title: 'Company Details',
    subtitle: 'Basic information about your organization',
    fields: [
      {
        id: 'organization-company-name',
        key: 'companyName',
        label: 'Company Name *',
        type: 'text',
        placeholder: 'Enter your company name',
        required: true,
        maxLength: 255,
      },
      {
        id: 'organization-administration-number',
        key: 'administrationNumber',
        label: 'Administration Number',
        type: 'text',
        placeholder: 'Enter administration number',
        maxLength: 100,
      },
    ],
  },
  {
    id: 'contact-details',
    title: 'Contact Details',
    fields: [
      {
        id: 'organization-phone-number',
        key: 'phoneNumber',
        label: 'Phone Number',
        type: 'tel',
        placeholder: 'e.g. +31 6 1234 5678',
        maxLength: 50,
      },
      {
        id: 'organization-email-address',
        key: 'emailAddress',
        label: 'Email Address',
        type: 'email',
        placeholder: 'contact@company.com',
        maxLength: 255,
      },
      {
        id: 'organization-website',
        key: 'website',
        label: 'Website',
        type: 'url',
        placeholder: 'https://www.company.com',
        maxLength: 255,
      },
    ],
  },
  {
    id: 'contact-person',
    title: 'Contact Person',
    fields: [
      {
        id: 'organization-contact-person-name',
        key: 'contactPersonName',
        label: 'Name',
        type: 'text',
        placeholder: 'Contact person name',
        maxLength: 255,
      },
      {
        id: 'organization-contact-person-email',
        key: 'contactPersonEmail',
        label: 'Email',
        type: 'email',
        placeholder: 'person@company.com',
        maxLength: 255,
      },
      {
        id: 'organization-contact-person-phone',
        key: 'contactPersonPhone',
        label: 'Phone',
        type: 'tel',
        placeholder: 'Contact person phone number',
        maxLength: 50,
      },
    ],
  },
  {
    id: 'address',
    title: 'Address',
    fields: [
      {
        id: 'organization-street-and-number',
        key: 'streetAndNumber',
        label: 'Street and Number *',
        type: 'text',
        placeholder: 'Street name and number',
        required: true,
        maxLength: 255,
      },
      {
        id: 'organization-postal-code',
        key: 'postalCode',
        label: 'Postal Code *',
        type: 'text',
        placeholder: 'Enter postal code',
        required: true,
        maxLength: 20,
      },
      {
        id: 'organization-city',
        key: 'city',
        label: 'City *',
        type: 'text',
        placeholder: 'Enter city',
        required: true,
        maxLength: 150,
      },
      {
        id: 'organization-country',
        key: 'country',
        label: 'Country *',
        type: 'text',
        placeholder: 'Enter country',
        required: true,
        maxLength: 150,
      },
    ],
  },
  {
    id: 'registration-details',
    title: 'Registration Details',
    fields: [
      {
        id: 'organization-coc-number',
        key: 'chamberOfCommerceNumber',
        label: 'Chamber of Commerce Number *',
        type: 'text',
        placeholder: 'Enter CoC number',
        required: true,
        maxLength: 100,
      },
      {
        id: 'organization-vat-number',
        key: 'vatNumber',
        label: 'VAT Number *',
        type: 'text',
        placeholder: 'Enter VAT number',
        required: true,
        maxLength: 100,
      },
      {
        id: 'organization-iban',
        key: 'iban',
        label: 'IBAN',
        type: 'text',
        placeholder: 'Enter IBAN',
        maxLength: 100,
      },
      {
        id: 'organization-g-account',
        key: 'gAccount',
        label: 'G-Account',
        type: 'text',
        placeholder: 'Enter G-Account',
        maxLength: 100,
      },
      {
        id: 'organization-gln-number',
        key: 'glnNumber',
        label: 'GLN Number',
        type: 'text',
        placeholder: 'Enter GLN number',
        maxLength: 100,
      },
      {
        id: 'organization-oin-oino',
        key: 'oinOrOino',
        label: 'OIN/OINO',
        type: 'text',
        placeholder: 'Enter OIN/OINO',
        maxLength: 100,
      },
    ],
  },
];
