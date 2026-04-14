import type { OrganizationStepOneFormData, OrganizationUserRole } from '@/templates/OrganizationSettings/functional/types';
import type { EmailOnlyPayload } from '@/types/common.types';

export interface OrganizationSettingsApiModel extends OrganizationStepOneFormData {
  userId: string;
  organizationId?: string;
}

export interface UpsertOrganizationSettingsPayload extends OrganizationStepOneFormData {
  userId: string;
}

export type CreateAdministrationPayload = OrganizationStepOneFormData;

export interface OrganizationContextResponse {
  organizationId?: string;
  activeAdministrationId?: number | null;
  scopedUserId?: string | null;
  scopedUserEmail?: string;
  role?: string;
  organizationRole?: string;
  isPlatformAdministrator?: boolean;
}

export interface PlatformOrganizationSummary {
  id: string;
  name: string;
  role?: string;
  status?: string;
  userCount?: number;
  administrationCount?: number;
}

export interface PlatformOrganizationListQuery {
  search?: string;
  role?: string;
  status?: string;
  page?: number;
  pageSize?: number;
}

export interface PlatformOrganizationListResponse {
  items: PlatformOrganizationSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface SwitchAdministrationPayload {
  administrationId: number;
}

export interface SwitchAdministrationResponse {
  message: string;
  activeAdministrationId: number;
}

export type CreateOrganizationInvitationPayload = EmailOnlyPayload;

export interface AssignOrganizationUserRolePayload {
  role: OrganizationUserRole;
}

export interface AcceptOrganizationInvitationPayload {
  token: string;
}

export interface InvitationPreviewResponse {
  inviteeEmail: string;
  role: 'Administrator' | 'User' | string;
  expiresAt: string;
  organizationId: string;
  organizationName: string;
  companyName: string;
}
