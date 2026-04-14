import type {
  OrganizationInvitation,
  OrganizationInvitationRole,
  OrganizationUser,
  OrganizationUserRole,
} from '@/templates/OrganizationSettings/functional/types';
import { pickNumber, pickString } from './organizationSettingsApi.shared';

export function normalizeInvitation(raw: unknown): OrganizationInvitation | null {
  if (!raw || typeof raw !== 'object') return null;
  const item = raw as Record<string, unknown>;

  const email =
    pickString(
      item.email,
      item.invitedEmail,
      item.inviteeEmail,
      item.userEmail,
      item.Email,
      item.InvitedEmail,
      item.InviteeEmail,
      item.UserEmail
    ) ?? '';

  const roleValue = pickString(item.role, item.Role);
  const role: OrganizationInvitationRole =
    roleValue === 'Administrator' ? 'Administrator' : 'User';

  return {
    id: pickString(item.id, item.Id),
    administrationId:
      pickNumber(item.administrationId, item.AdministrationId, item.activeAdministrationId) ?? null,
    email,
    role,
    status: pickString(item.status, item.Status),
    token: pickString(item.token, item.Token),
    invitedByUserId: pickString(item.invitedByUserId, item.InvitedByUserId),
    expiresAt: pickString(item.expiresAt, item.ExpiresAt),
    createdAt: pickString(item.createdAt, item.CreatedAt),
  };
}

export function normalizeOrganizationUser(raw: unknown): OrganizationUser | null {
  if (!raw || typeof raw !== 'object') return null;
  const item = raw as Record<string, unknown>;

  const id = pickString(item.id, item.userId, item.Id, item.UserId);
  const email = pickString(item.email, item.userEmail, item.Email, item.UserEmail);
  if (!id || !email) return null;

  const roleValue = pickString(item.role, item.Role);
  const role: OrganizationUserRole = roleValue === 'Administrator' ? 'Administrator' : 'User';

  const createdByRaw =
    item.createdBy && typeof item.createdBy === 'object'
      ? (item.createdBy as Record<string, unknown>)
      : null;

  return {
    id,
    email,
    companyName: pickString(item.companyName, item.CompanyName),
    role,
    createdByUserId: pickString(item.createdByUserId, item.CreatedByUserId),
    activeAdministrationId:
      pickNumber(item.activeAdministrationId, item.ActiveAdministrationId) ?? null,
    createdBy: createdByRaw
      ? {
          email: pickString(createdByRaw.email, createdByRaw.Email),
          companyName: pickString(createdByRaw.companyName, createdByRaw.CompanyName),
          role: pickString(createdByRaw.role, createdByRaw.Role),
        }
      : undefined,
  };
}
