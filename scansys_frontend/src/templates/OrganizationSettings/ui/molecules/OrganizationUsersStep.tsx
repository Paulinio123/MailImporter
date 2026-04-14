"use client";

import { FiMail, FiRefreshCw, FiSend, FiUser } from "react-icons/fi";
import { Button } from "@/components/atoms/Button";
import { Input } from "@/components/atoms/Input";
import { AppFieldError } from "@/components/feedback";
import { FilterDropdown } from "@/components/molecules/filters/FilterDropdown";
import {
  ORGANIZATION_USERS_LIST_HEADERS,
  ORGANIZATION_USERS_LIST_TEXT,
  ORGANIZATION_USERS_TABLE_HEADERS,
  ORGANIZATION_USERS_STEP_TEXT,
  ORGANIZATION_USER_ROLE_OPTIONS,
} from "../../functional/constants";
import type {
  OrganizationInvitation,
  OrganizationUser,
  OrganizationUserRole,
} from "../../functional/types";

interface OrganizationUsersStepProps {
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
  onInvitationEmailChange: (value: string) => void;
  onSendInvitation: () => Promise<void>;
  onRefreshInvitations: () => Promise<void>;
  onRefreshUsers: () => Promise<void>;
  onUserRoleChange: (
    userId: string,
    role: OrganizationUserRole,
  ) => Promise<void>;
}

const formatDateTime = (value?: string) => {
  if (!value) return ORGANIZATION_USERS_STEP_TEXT.missingValue;
  const date = new Date(value);
  if (Number.isNaN(date.getTime()))
    return ORGANIZATION_USERS_STEP_TEXT.missingValue;
  return date.toLocaleString();
};

export const OrganizationUsersStep: React.FC<OrganizationUsersStepProps> = ({
  invitations,
  users,
  canManageUserRoles,
  currentUserId,
  isLoadingInvitations,
  isLoadingUsers,
  isSendingInvitation,
  isUpdatingUserRole,
  invitationEmail,
  invitationEmailError,
  onInvitationEmailChange,
  onSendInvitation,
  onRefreshInvitations,
  onRefreshUsers,
  onUserRoleChange,
}) => {
  const getCreatedByLabel = (user: OrganizationUser) =>
    user.createdBy?.email?.trim() ||
    user.createdBy?.companyName?.trim() ||
    ORGANIZATION_USERS_LIST_TEXT.createdByFallback;

  return (
    <div className="space-y-5">
      <div className="rounded-2xl border border-gray-200 bg-white p-5 sm:p-6 shadow-sm">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
          <div>
            <h2 className="text-lg font-semibold text-gray-900">
              {ORGANIZATION_USERS_STEP_TEXT.inviteTitle}
            </h2>
            <p className="mt-1 text-sm text-gray-600">
              {ORGANIZATION_USERS_STEP_TEXT.inviteDescription}
            </p>
          </div>
          <Button
            variant="secondary"
            onClick={() => void onRefreshInvitations()}
            disabled={isLoadingInvitations}
          >
            <FiRefreshCw size={16} />
            {ORGANIZATION_USERS_STEP_TEXT.refreshButton}
          </Button>
        </div>

        <div className="mt-5 flex flex-col gap-4 sm:flex-row sm:items-end">
          <div className="min-w-0 flex-1">
            <Input
              label={ORGANIZATION_USERS_STEP_TEXT.emailLabel}
              type="email"
              placeholder={ORGANIZATION_USERS_STEP_TEXT.emailPlaceholder}
              value={invitationEmail}
              onChange={(e) => onInvitationEmailChange(e.target.value)}
            />
            <AppFieldError
              message={invitationEmailError}
              className="font-medium"
            />
          </div>
          <div className="flex shrink-0 justify-end sm:pb-0.5">
            <Button
              onClick={() => void onSendInvitation()}
              disabled={isSendingInvitation}
            >
              <FiSend size={16} />
              {isSendingInvitation
                ? ORGANIZATION_USERS_STEP_TEXT.sendingButton
                : ORGANIZATION_USERS_STEP_TEXT.sendButton}
            </Button>
          </div>
        </div>
      </div>

      <div className="rounded-2xl border border-gray-200 bg-white p-5 sm:p-6 shadow-sm">
        <div className="flex items-center justify-between gap-3">
          <div>
            <h3 className="text-base font-semibold text-gray-900">
              {ORGANIZATION_USERS_STEP_TEXT.pendingTitle}
            </h3>
            <p className="mt-1 text-sm text-gray-600">
              {ORGANIZATION_USERS_STEP_TEXT.pendingDescription}
            </p>
          </div>
          <span className="rounded-full border border-gray-200 bg-gray-50 px-3 py-1 text-xs font-semibold text-gray-700">
            {invitations.length} {ORGANIZATION_USERS_STEP_TEXT.pendingSuffix}
          </span>
        </div>

        {isLoadingInvitations ? (
          <div className="mt-4 rounded-xl border border-dashed border-gray-300 bg-gray-50 px-4 py-7 text-sm text-gray-600">
            {ORGANIZATION_USERS_STEP_TEXT.loadingInvitations}
          </div>
        ) : invitations.length === 0 ? (
          <div className="mt-4 rounded-xl border border-dashed border-gray-300 bg-gray-50 px-4 py-7 text-sm text-gray-600">
            {ORGANIZATION_USERS_STEP_TEXT.emptyInvitations}
          </div>
        ) : (
          <div className="mt-4 overflow-hidden rounded-xl border border-gray-200">
            <div className="hidden grid-cols-[2fr_1fr_1fr] bg-gray-50 px-4 py-2 text-xs font-semibold uppercase tracking-wide text-gray-500 sm:grid">
              {ORGANIZATION_USERS_TABLE_HEADERS.map((header) => (
                <span key={header}>{header}</span>
              ))}
            </div>
            <div className="divide-y divide-gray-100">
              {invitations.map((invite, index) => {
                const inviteEmail =
                  invite.email?.trim() ||
                  ORGANIZATION_USERS_STEP_TEXT.missingValue;
                const roleDisplay = invite.role ?? "User";
                return (
                  <div
                    key={`${invite.id ?? invite.createdAt ?? index}-${inviteEmail}`}
                    className="grid gap-1 px-4 py-3 sm:grid-cols-[2fr_1fr_1fr] sm:items-center sm:gap-3"
                  >
                    <div className="flex items-center gap-2 text-sm text-gray-900">
                      <FiMail className="text-[var(--app-primary)]" size={14} />
                      <span className="truncate">{inviteEmail}</span>
                    </div>
                    <div className="text-xs sm:text-sm text-gray-700">
                      {roleDisplay}
                    </div>
                    <div className="text-xs sm:text-sm text-gray-500">
                      {formatDateTime(invite.expiresAt)}
                    </div>
                  </div>
                );
              })}
            </div>
          </div>
        )}
      </div>

      <div className="rounded-2xl border border-gray-200 bg-white p-5 sm:p-6 shadow-sm">
        <div className="flex items-center justify-between gap-3">
          <div>
            <h3 className="text-base font-semibold text-gray-900">
              {ORGANIZATION_USERS_LIST_TEXT.title}
            </h3>
            <p className="mt-1 text-sm text-gray-600">
              {ORGANIZATION_USERS_LIST_TEXT.description}
            </p>
          </div>
          <div className="flex items-center gap-2">
            <Button
              variant="secondary"
              onClick={() => void onRefreshUsers()}
              disabled={isLoadingUsers}
            >
              <FiRefreshCw size={16} />
              {ORGANIZATION_USERS_LIST_TEXT.refreshButton}
            </Button>
            <span className="rounded-full border border-gray-200 bg-gray-50 px-3 py-1 text-xs font-semibold text-gray-700">
              {users.length} {ORGANIZATION_USERS_LIST_TEXT.usersSuffix}
            </span>
          </div>
        </div>

        {!canManageUserRoles ? (
          <p className="mt-3 text-xs font-medium text-amber-700">
            {ORGANIZATION_USERS_LIST_TEXT.noPermissionHint}
          </p>
        ) : null}

        {isLoadingUsers ? (
          <div className="mt-4 rounded-xl border border-dashed border-gray-300 bg-gray-50 px-4 py-7 text-sm text-gray-600">
            {ORGANIZATION_USERS_LIST_TEXT.loadingUsers}
          </div>
        ) : users.length === 0 ? (
          <div className="mt-4 rounded-xl border border-dashed border-gray-300 bg-gray-50 px-4 py-7 text-sm text-gray-600">
            {ORGANIZATION_USERS_LIST_TEXT.emptyUsers}
          </div>
        ) : (
          <div className="mt-4 overflow-hidden rounded-xl border border-gray-200">
            <div className="hidden grid-cols-[2fr_1fr_1.5fr_1fr] bg-gray-50 px-4 py-2 text-xs font-semibold uppercase tracking-wide text-gray-500 sm:grid">
              {ORGANIZATION_USERS_LIST_HEADERS.map((header) => (
                <span key={header}>{header}</span>
              ))}
            </div>
            <div className="divide-y divide-gray-100">
              {users.map((user) => {
                const isSelf = user.id === currentUserId;
                const canEditThisUser = canManageUserRoles && !isSelf;
                return (
                  <div
                    key={user.id}
                    className="grid gap-2 px-4 py-3 sm:grid-cols-[2fr_1fr_1.5fr_1fr] sm:items-center sm:gap-3"
                  >
                    <div className="flex items-center gap-2 text-sm text-gray-900">
                      <FiUser className="text-[var(--app-primary)]" size={14} />
                      <span className="truncate">{user.email}</span>
                    </div>
                    <div className="text-xs sm:text-sm text-gray-700">
                      {user.role}
                    </div>
                    <div className="text-xs sm:text-sm text-gray-600">
                      {getCreatedByLabel(user)}
                    </div>
                    <div>
                      {canEditThisUser ? (
                        <FilterDropdown
                          value={user.role}
                          options={[...ORGANIZATION_USER_ROLE_OPTIONS]}
                          disabled={isUpdatingUserRole}
                          onChange={(nextRole) =>
                            void onUserRoleChange(
                              user.id,
                              nextRole as OrganizationUserRole,
                            )
                          }
                          className="max-w-[180px]"
                        />
                      ) : (
                        <div className="space-y-1">
                          <span className="inline-flex rounded-md border border-gray-200 bg-gray-50 px-2.5 py-1 text-xs font-medium text-gray-600">
                            {ORGANIZATION_USERS_LIST_TEXT.roleReadonly}
                          </span>
                          {isSelf ? (
                            <p className="text-[11px] text-gray-500">
                              {ORGANIZATION_USERS_LIST_TEXT.selfRoleHint}
                            </p>
                          ) : null}
                        </div>
                      )}
                    </div>
                  </div>
                );
              })}
            </div>
          </div>
        )}
      </div>
    </div>
  );
};
