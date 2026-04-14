export interface OrganizationStepOneFormData {
  companyName: string;
  administrationNumber: string;
  phoneNumber: string;
  emailAddress: string;
  website: string;
  contactPersonName: string;
  contactPersonEmail: string;
  contactPersonPhone: string;
  streetAndNumber: string;
  postalCode: string;
  city: string;
  country: string;
  chamberOfCommerceNumber: string;
  vatNumber: string;
  iban: string;
  gAccount: string;
  glnNumber: string;
  oinOrOino: string;
}

export type OrganizationStepOneFieldKey = keyof OrganizationStepOneFormData;

export interface OrganizationStepOneFieldConfig {
  id: string;
  key: OrganizationStepOneFieldKey;
  label: string;
  type: 'text' | 'email' | 'url' | 'tel';
  placeholder: string;
  required?: boolean;
  maxLength?: number;
}

export interface OrganizationStepOneSectionConfig {
  id: string;
  title: string;
  subtitle?: string;
  fields: OrganizationStepOneFieldConfig[];
}

export interface OrganizationSettingsStepConfig {
  index: number;
  label: string;
  iconKey:
    | 'general'
    | 'users'
    | 'emailSettings'
    | 'emailImport'
    | 'episode'
    | 'api'
    | 'creditors'
    | 'accountsReceivable'
    | 'documentTypes'
    | 'auditTrail';
}

export interface OrganizationStepOneFormErrors {
  companyName?: string;
  administrationNumber?: string;
  phoneNumber?: string;
  emailAddress?: string;
  website?: string;
  contactPersonName?: string;
  contactPersonEmail?: string;
  contactPersonPhone?: string;
  streetAndNumber?: string;
  postalCode?: string;
  city?: string;
  country?: string;
  chamberOfCommerceNumber?: string;
  vatNumber?: string;
  iban?: string;
  gAccount?: string;
  glnNumber?: string;
  oinOrOino?: string;
}

export interface OrganizationAdministration extends OrganizationStepOneFormData {
  id: number;
  name?: string;
  organizationId?: string;
  createdAt?: string;
}

export type OrganizationInvitationRole = 'Administrator' | 'User';
export type OrganizationUserRole = 'Administrator' | 'User';

export interface OrganizationInvitation {
  id?: string;
  administrationId?: number | null;
  email: string;
  /** Default `User` when API omits or sends an unknown value (email-only invite). */
  role: OrganizationInvitationRole;
  status?: string;
  token?: string;
  expiresAt?: string;
  invitedByUserId?: string;
  createdAt?: string;
}

export interface OrganizationUserCreatedBy {
  email?: string;
  companyName?: string;
  role?: string;
}

export interface OrganizationUser {
  id: string;
  email: string;
  companyName?: string;
  role: OrganizationUserRole;
  createdByUserId?: string;
  activeAdministrationId?: number | null;
  createdBy?: OrganizationUserCreatedBy;
}

export interface UseOrganizationSettingsPageReturn {
  stepIndex: number;
  activeStep: number;
  completedStepIndexes: number[];
  steps: OrganizationSettingsStepConfig[];
  totalSteps: number;
  isLoading: boolean;
  form: OrganizationStepOneFormData;
  errors: OrganizationStepOneFormErrors;
  sections: OrganizationStepOneSectionConfig[];
  isSaving: boolean;
  recordExists: boolean;
  lastSavedAt: string | null;
  isAddingAdministration: boolean;
  showAddAdministrationModal: boolean;
  administrationAlias: string;
  administrationForm: OrganizationStepOneFormData;
  administrationErrors: OrganizationStepOneFormErrors;
  invitations: OrganizationInvitation[];
  users: OrganizationUser[];
  canManageUserRoles: boolean;
  currentUserId: string;
  isLoadingInvitations: boolean;
  isLoadingUsers: boolean;
  isSendingInvitation: boolean;
  isUpdatingUserRole: boolean;
  invitationEmail: string;
  invitationEmailError?: string;
  handleStepChange: (step: number) => void;
  handleFieldChange: (field: OrganizationStepOneFieldKey, value: string) => void;
  handleOpenAddAdministrationModal: () => void;
  handleCloseAddAdministrationModal: () => void;
  handleAdministrationAliasChange: (value: string) => void;
  handleAdministrationFieldChange: (field: OrganizationStepOneFieldKey, value: string) => void;
  handleCreateAdministration: () => Promise<void>;
  handleInvitationEmailChange: (value: string) => void;
  handleSendInvitation: () => Promise<void>;
  handleRefreshInvitations: () => Promise<void>;
  handleRefreshUsers: () => Promise<void>;
  handleUserRoleChange: (userId: string, role: OrganizationUserRole) => Promise<void>;
  handleSaveDraft: () => Promise<void>;
  handleContinue: () => Promise<void>;
}
