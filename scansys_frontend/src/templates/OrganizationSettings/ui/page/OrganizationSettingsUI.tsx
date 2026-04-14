"use client";

import { FiPlus, FiSettings } from 'react-icons/fi';
import { AppModal } from '@/components/atoms/AppModal';
import { Button } from '@/components/atoms/Button';
import { InlineLoadingNotice } from '@/components/atoms/InlineLoadingNotice';
import { Input } from '@/components/atoms/Input';
import type { UseOrganizationSettingsPageReturn } from '../../functional/types';
import {
  ORGANIZATION_EMAIL_SETTINGS_STEP_INDEX,
  ORGANIZATION_USERS_STEP_INDEX,
} from '../../functional/constants';
import { OrganizationStepsNav } from '../atoms/OrganizationStepsNav';
import { OrganizationSettingsForm } from '../molecules/OrganizationSettingsForm';
import { OrganizationUsersStep } from '../molecules/OrganizationUsersStep';
import { OrganizationEmailSettingsStep } from '../../combined/molecules/OrganizationEmailSettingsStep';

export type OrganizationSettingsUIProps = UseOrganizationSettingsPageReturn & {
  layoutMode?: 'default' | 'stacked';
};

export const OrganizationSettingsUI: React.FC<OrganizationSettingsUIProps> = ({
  layoutMode = 'default',
  stepIndex,
  activeStep,
  completedStepIndexes,
  steps,
  totalSteps,
  isLoading,
  sections,
  form,
  errors,
  isSaving,
  recordExists,
  lastSavedAt,
  isAddingAdministration,
  showAddAdministrationModal,
  administrationAlias,
  administrationForm,
  administrationErrors,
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
  handleStepChange,
  handleFieldChange,
  handleOpenAddAdministrationModal,
  handleCloseAddAdministrationModal,
  handleAdministrationAliasChange,
  handleAdministrationFieldChange,
  handleCreateAdministration,
  handleInvitationEmailChange,
  handleSendInvitation,
  handleRefreshInvitations,
  handleRefreshUsers,
  handleUserRoleChange,
  handleSaveDraft,
  handleContinue,
}) => {
  const progress = (activeStep / totalSteps) * 100;
  const isStacked = layoutMode === 'stacked';

  const addAdministrationModal = (
    <AppModal
      isOpen={showAddAdministrationModal}
      onClose={handleCloseAddAdministrationModal}
      closeOnOverlay={!isAddingAdministration}
      panelClassName="max-w-[1100px] h-[90vh] flex flex-col"
    >
      <div className="px-6 py-5 border-b border-gray-100 bg-white">
        <h2 className="text-lg font-semibold text-gray-900">Add Administration</h2>
        <p className="text-sm text-gray-500 mt-1">
          First set up your administration to start processing invoices.
        </p>
      </div>

      <div className="flex-1 min-h-0 overflow-y-auto bg-gray-50/30">
        <div className="h-full lg:grid lg:grid-cols-[300px_minmax(0,1fr)] lg:overflow-hidden">
          <aside className="hidden lg:block border-r border-gray-200 bg-white p-5">
            <h3 className="text-sm font-semibold text-gray-900">Administration Details</h3>
            <p className="mt-1 text-xs text-gray-500">
              Use the same standardized organization form. This keeps data consistent across your company and administrations.
            </p>
            <div className="mt-4">
              <Input
                label="Administration Name (optional alias)"
                value={administrationAlias}
                onChange={(e) => handleAdministrationAliasChange(e.target.value)}
                placeholder="If empty, company name will be used"
              />
            </div>
          </aside>

          <div className="p-4 sm:p-5 lg:overflow-y-auto">
            <div className="mb-4 rounded-xl border border-gray-200 bg-white p-4 lg:hidden">
              <h3 className="text-sm font-semibold text-gray-900">Administration Details</h3>
              <div className="mt-3">
                <Input
                  label="Administration Name (optional alias)"
                  value={administrationAlias}
                  onChange={(e) => handleAdministrationAliasChange(e.target.value)}
                  placeholder="If empty, company name will be used"
                />
              </div>
            </div>
            <OrganizationSettingsForm
              sections={sections}
              form={administrationForm}
              errors={administrationErrors}
              onFieldChange={handleAdministrationFieldChange}
              compact
            />
          </div>
        </div>
      </div>

      <div className="px-6 py-4 border-t border-gray-100 bg-white flex items-center justify-end gap-2">
        <Button
          type="button"
          variant="secondary"
          onClick={handleCloseAddAdministrationModal}
          disabled={isAddingAdministration}
        >
          Cancel
        </Button>
        <Button
          type="button"
          onClick={() => void handleCreateAdministration()}
          disabled={isAddingAdministration}
        >
          {isAddingAdministration ? 'Adding...' : 'Add Administration'}
        </Button>
      </div>
    </AppModal>
  );

  if (isStacked) {
    return (
      <>
        <div className="w-full space-y-8">
          <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
            <div className="flex items-start gap-3">
              <div className="flex h-11 w-11 flex-shrink-0 items-center justify-center rounded-xl border border-slate-200 bg-white">
                <FiSettings className="text-slate-700" size={20} />
              </div>
              <div>
                <h2 className="text-lg font-semibold text-slate-900">Organization setup</h2>
                <p className="mt-0.5 text-sm text-slate-600">
                  General company profile, invitations, and email provider connections for this organization.
                </p>
              </div>
            </div>
            <Button type="button" variant="primary" onClick={handleOpenAddAdministrationModal}>
              <FiPlus size={18} />
              Add Administration
            </Button>
          </div>

          {isLoading && <InlineLoadingNotice message="Loading organization settings..." />}

          <section className="rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-sm">
            <h3 className="text-base font-semibold text-slate-900">General & Registration</h3>
            <p className="mt-1 text-sm text-slate-600">
              Company and contact details for the active administration.
            </p>
            <div className="mt-5">
              <OrganizationSettingsForm
                sections={sections}
                form={form}
                errors={errors}
                onFieldChange={handleFieldChange}
              />
            </div>
            <div className="mt-6 flex flex-col-reverse gap-3 border-t border-slate-100 pt-5 sm:flex-row sm:items-center sm:justify-between">
              <p className="text-xs text-slate-500">
                {lastSavedAt ? `Last saved: ${lastSavedAt}` : 'No draft saved yet.'}
              </p>
              <Button
                variant="secondary"
                onClick={() => void handleSaveDraft()}
                disabled={isSaving || isLoading}
              >
                {isSaving ? 'Saving...' : recordExists ? 'Update details' : 'Save'}
              </Button>
            </div>
          </section>

          <section>
            <h3 className="mb-2 text-base font-semibold text-slate-900">Users & Invitations</h3>
            {!recordExists ? (
              <div className="rounded-2xl border border-amber-200 bg-amber-50/80 px-4 py-4 text-sm text-amber-900">
                Save <strong>General & Registration</strong> first to invite users and manage pending invitations.
              </div>
            ) : (
              <OrganizationUsersStep
                invitations={invitations}
                users={users}
                canManageUserRoles={canManageUserRoles}
                currentUserId={currentUserId}
                isLoadingInvitations={isLoadingInvitations}
                isLoadingUsers={isLoadingUsers}
                isSendingInvitation={isSendingInvitation}
                isUpdatingUserRole={isUpdatingUserRole}
                invitationEmail={invitationEmail}
                invitationEmailError={invitationEmailError}
                onInvitationEmailChange={handleInvitationEmailChange}
                onSendInvitation={handleSendInvitation}
                onRefreshInvitations={handleRefreshInvitations}
                onRefreshUsers={handleRefreshUsers}
                onUserRoleChange={handleUserRoleChange}
              />
            )}
          </section>

          <section>
            <h3 className="mb-2 text-base font-semibold text-slate-900">Email Providers & Credentials</h3>
            {!recordExists ? (
              <div className="rounded-2xl border border-amber-200 bg-amber-50/80 px-4 py-4 text-sm text-amber-900">
                Save <strong>General & Registration</strong> first, then connect Gmail, Outlook, or IMAP for this administration.
              </div>
            ) : (
              <OrganizationEmailSettingsStep />
            )}
          </section>
        </div>
        {addAdministrationModal}
      </>
    );
  }

  return (
    <div className="min-h-full bg-white py-6 sm:py-8">
      <div className="max-w-5xl mx-auto px-4 sm:px-6">
        <div className="mb-6 flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
          <div className="space-y-2">
            <div className="flex items-center gap-3 pt-1">
              <div className="flex h-11 w-11 flex-shrink-0 items-center justify-center rounded-xl border border-gray-200 bg-white">
                <FiSettings className="text-gray-700" size={20} />
              </div>
              <div>
                <h1 className="text-2xl font-bold text-gray-900 tracking-tight">Organization Settings</h1>
                <p className="mt-0.5 text-sm text-gray-500">
                  Manage your company profile and administration details across all setup steps.
                </p>
              </div>
            </div>
          </div>

          <div className="flex items-center gap-2">
            <Button type="button" variant="primary" onClick={handleOpenAddAdministrationModal}>
              <FiPlus size={18} />
              Add Administration
            </Button>
          </div>
        </div>

        <div className="lg:grid lg:grid-cols-[260px_minmax(0,1fr)] lg:gap-6">
          <div className="lg:sticky lg:top-20 lg:self-start">
            <OrganizationStepsNav
              steps={steps}
              activeStep={activeStep}
              completedStepIndexes={completedStepIndexes}
              onStepChange={handleStepChange}
            />
          </div>

          <div>
            <div className="mb-6 rounded-2xl border border-gray-200 bg-white p-5 sm:p-6 shadow-sm">
              <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                <div>
                  <h1 className="text-lg uppercase sm:text-xl font-bold text-[var(--app-primary)] mt-1">
                    {steps.find((step) => step.index === activeStep)?.label ?? 'Setup'}
                  </h1>
                  <p className="text-sm text-gray-600 mt-1">
                    Set the organization identity and registration details for the next setup steps.
                  </p>
                </div>
                <div className="rounded-xl border border-gray-200 bg-gray-50 px-4 py-3 text-sm text-gray-700">
                  <span className="font-semibold text-gray-900">{activeStep}</span> of{' '}
                  <span className="font-semibold text-gray-900">{totalSteps}</span> completed
                </div>
              </div>

              <div className="mt-4 h-2 rounded-full border border-gray-200 bg-gray-100 overflow-hidden">
                <div
                  className="h-full bg-gray-700 transition-all duration-300"
                  style={{ width: `${progress}%` }}
                />
              </div>
            </div>

            {isLoading && <InlineLoadingNotice message="Loading organization settings..." />}

            {activeStep === stepIndex ? (
              <>
                <OrganizationSettingsForm
                  sections={sections}
                  form={form}
                  errors={errors}
                  onFieldChange={handleFieldChange}
                />

                <div className="mt-6 rounded-2xl border border-gray-200 bg-white px-5 py-4 shadow-sm">
                  <div className="flex flex-col-reverse gap-3 sm:flex-row sm:items-center sm:justify-between">
                    <p className="text-xs text-gray-500">
                      {lastSavedAt ? `Last saved: ${lastSavedAt}` : 'No draft saved yet.'}
                    </p>
                    <div className="flex items-center gap-2">
                      <Button
                        variant="secondary"
                        onClick={() => void handleSaveDraft()}
                        disabled={isSaving || isLoading}
                      >
                        {isSaving ? 'Saving...' : recordExists ? 'Update Details' : 'Save Draft'}
                      </Button>
                      <Button onClick={() => void handleContinue()} disabled={isSaving || isLoading}>
                        Continue to Step 2
                      </Button>
                    </div>
                  </div>
                </div>
              </>
            ) : activeStep === ORGANIZATION_USERS_STEP_INDEX ? (
              <OrganizationUsersStep
                invitations={invitations}
                users={users}
                canManageUserRoles={canManageUserRoles}
                currentUserId={currentUserId}
                isLoadingInvitations={isLoadingInvitations}
                isLoadingUsers={isLoadingUsers}
                isSendingInvitation={isSendingInvitation}
                isUpdatingUserRole={isUpdatingUserRole}
                invitationEmail={invitationEmail}
                invitationEmailError={invitationEmailError}
                onInvitationEmailChange={handleInvitationEmailChange}
                onSendInvitation={handleSendInvitation}
                onRefreshInvitations={handleRefreshInvitations}
                onRefreshUsers={handleRefreshUsers}
                onUserRoleChange={handleUserRoleChange}
              />
            ) : activeStep === ORGANIZATION_EMAIL_SETTINGS_STEP_INDEX ? (
              <OrganizationEmailSettingsStep />
            ) : (
              <div className="rounded-2xl border border-gray-200 bg-white p-7 shadow-sm">
                <h2 className="text-lg font-semibold text-gray-900">
                  Step {activeStep} is ready for implementation
                </h2>
                <p className="mt-2 text-sm text-gray-600">
                  This step is now selectable from the top navigation. We can build its fields and API
                  integration next.
                </p>
                <div className="mt-4">
                  <Button variant="secondary" onClick={() => handleStepChange(stepIndex)}>
                    Back to Step 1
                  </Button>
                </div>
              </div>
            )}
          </div>
        </div>
      </div>

      {addAdministrationModal}
    </div>
  );
};
