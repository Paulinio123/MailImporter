import { useCallback, useEffect, useMemo, useState } from 'react';
import { useSearchParams } from 'next/navigation';
import { toast } from 'react-hot-toast';
import { useAuthContext } from '@/contexts/AuthContext';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import {
  assignOrganizationUserRoleThunk,
  createOrganizationInvitationThunk,
  createOrganizationAdministrationThunk,
  fetchOrganizationInvitationsThunk,
  fetchOrganizationUsersThunk,
  fetchOrganizationStepOneThunk,
  setOrganizationStepOneField,
  upsertOrganizationStepOneThunk,
} from '@/store/features/organizationSettings/organizationSettingsSlice';
import {
  selectActiveAdministrationId,
  selectOrganizationAdministrationIsAdding,
  selectOrganizationInvitationIsSending,
  selectOrganizationInvitations,
  selectOrganizationInvitationsIsLoading,
  selectOrganizationUserRoleIsUpdating,
  selectOrganizationUsers,
  selectOrganizationUsersIsLoading,
  selectOrganizationStepOneForm,
  selectOrganizationStepOneIsLoading,
  selectOrganizationStepOneIsSaving,
  selectOrganizationStepOneLastSavedAt,
  selectOrganizationStepOneRecordExists,
} from '@/store/features/organizationSettings/organizationSettingsSelectors';
import { validateEmail } from '@/libs/utils/regex.validations';
import {
  EMPTY_ORGANIZATION_STEP_ONE_FORM,
  ORGANIZATION_USERS_STEP_INDEX,
  ORGANIZATION_SETTINGS_STEP_INDEX,
  ORGANIZATION_SETTINGS_STEPS,
  ORGANIZATION_SETTINGS_TOTAL_STEPS,
  ORGANIZATION_STEP_ONE_SECTIONS,
} from '../constants';
import type {
  OrganizationStepOneFieldKey,
  OrganizationStepOneFormErrors,
  UseOrganizationSettingsPageReturn,
} from '../types';
import {
  hasOrganizationStepOneErrors,
  validateOrganizationStepOneForm,
} from '../validators';

export interface UseOrganizationSettingsPageOptions {
  /** When true, load users + invitations alongside general settings and refetch when active administration changes (platform org detail page). */
  stackedLayout?: boolean;
}

export const useOrganizationSettingsPage = (
  options?: UseOrganizationSettingsPageOptions
): UseOrganizationSettingsPageReturn => {
  const searchParams = useSearchParams();
  const dispatch = useAppDispatch();
  const { user } = useAuthContext();
  const activeAdministrationId = useAppSelector(selectActiveAdministrationId);
  const form = useAppSelector(selectOrganizationStepOneForm);
  const isLoading = useAppSelector(selectOrganizationStepOneIsLoading);
  const isSaving = useAppSelector(selectOrganizationStepOneIsSaving);
  const lastSavedAt = useAppSelector(selectOrganizationStepOneLastSavedAt);
  const recordExists = useAppSelector(selectOrganizationStepOneRecordExists);
  const isAddingAdministration = useAppSelector(selectOrganizationAdministrationIsAdding);
  const invitations = useAppSelector(selectOrganizationInvitations);
  const users = useAppSelector(selectOrganizationUsers);
  const isLoadingInvitations = useAppSelector(selectOrganizationInvitationsIsLoading);
  const isLoadingUsers = useAppSelector(selectOrganizationUsersIsLoading);
  const isSendingInvitation = useAppSelector(selectOrganizationInvitationIsSending);
  const isUpdatingUserRole = useAppSelector(selectOrganizationUserRoleIsUpdating);
  const organizationId = user?.organizationId?.trim() ?? '';
  const userId = user?.userId?.trim() ?? user?.id?.trim() ?? '';
  const currentUserId = userId;
  const canManageUserRoles =
    user?.isSuperAdmin === true || user?.organizationRole === 'Administrator';

  const [errors, setErrors] = useState<OrganizationStepOneFormErrors>({});
  const [activeStep, setActiveStep] = useState(ORGANIZATION_SETTINGS_STEP_INDEX);
  const [completedStepIndexes, setCompletedStepIndexes] = useState<number[]>([]);
  const [showAddAdministrationModal, setShowAddAdministrationModal] = useState(false);
  const [administrationAlias, setAdministrationAlias] = useState('');
  const [administrationForm, setAdministrationForm] = useState(EMPTY_ORGANIZATION_STEP_ONE_FORM);
  const [administrationErrors, setAdministrationErrors] = useState<OrganizationStepOneFormErrors>({});
  const [invitationEmail, setInvitationEmail] = useState('');
  const [invitationEmailError, setInvitationEmailError] = useState<string | undefined>(undefined);

  const canAccessStep = useCallback(
    (step: number) => step === ORGANIZATION_SETTINGS_STEP_INDEX || recordExists,
    [recordExists]
  );

  useEffect(() => {
    if (isLoading) return;
    const stepParam = Number(searchParams.get('step'));
    if (!Number.isInteger(stepParam)) return;
    if (stepParam < 1 || stepParam > ORGANIZATION_SETTINGS_TOTAL_STEPS) return;
    if (!canAccessStep(stepParam)) {
      setActiveStep(ORGANIZATION_SETTINGS_STEP_INDEX);
      return;
    }
    setActiveStep(stepParam);
  }, [canAccessStep, isLoading, searchParams]);

  const handleStepChange = (step: number) => {
    if (step < 1 || step > ORGANIZATION_SETTINGS_TOTAL_STEPS) return;
    if (!canAccessStep(step)) {
      toast.error('First complete Step 1 (General) before moving to other steps.');
      setActiveStep(ORGANIZATION_SETTINGS_STEP_INDEX);
      return;
    }
    setActiveStep(step);
  };

  const handleFieldChange = (field: OrganizationStepOneFieldKey, value: string) => {
    dispatch(setOrganizationStepOneField({ field, value }));
    setErrors((prev) => ({ ...prev, [field]: undefined }));
  };

  useEffect(() => {
    if (!organizationId) return;
    void dispatch(fetchOrganizationStepOneThunk(organizationId))
      .unwrap()
      .then((result) => {
        if (result.recordExists) {
          setCompletedStepIndexes((prev) =>
            prev.includes(ORGANIZATION_SETTINGS_STEP_INDEX)
              ? prev
              : [...prev, ORGANIZATION_SETTINGS_STEP_INDEX]
          );
        }
      })
      .catch((message) => {
        toast.error(typeof message === 'string' ? message : 'Failed to load organization data.');
      });
  }, [dispatch, organizationId, activeAdministrationId]);

  useEffect(() => {
    const shouldFetchInvitations = options?.stackedLayout
      ? recordExists
      : activeStep === ORGANIZATION_USERS_STEP_INDEX;
    if (!shouldFetchInvitations) return;
    void dispatch(fetchOrganizationInvitationsThunk()).catch(() => undefined);
    void dispatch(fetchOrganizationUsersThunk()).catch(() => undefined);
  }, [
    activeStep,
    activeAdministrationId,
    dispatch,
    options?.stackedLayout,
    recordExists,
  ]);

  const handleOpenAddAdministrationModal = () => {
    setAdministrationAlias('');
    setAdministrationForm(EMPTY_ORGANIZATION_STEP_ONE_FORM);
    setAdministrationErrors({});
    setShowAddAdministrationModal(true);
  };

  const handleCloseAddAdministrationModal = () => {
    setShowAddAdministrationModal(false);
  };

  const handleAdministrationAliasChange = (value: string) => {
    setAdministrationAlias(value);
  };

  const handleAdministrationFieldChange = (field: OrganizationStepOneFieldKey, value: string) => {
    setAdministrationForm((prev) => ({ ...prev, [field]: value }));
    setAdministrationErrors((prev) => ({ ...prev, [field]: undefined }));
  };

  const handleCreateAdministration = async () => {
    const validationErrors = validateOrganizationStepOneForm(administrationForm);
    if (hasOrganizationStepOneErrors(validationErrors)) {
      setAdministrationErrors(validationErrors);
      toast.error('Please correct the administration form fields.');
      return;
    }

    try {
      await dispatch(
        createOrganizationAdministrationThunk({
          payload: administrationForm,
        })
      ).unwrap();
      toast.success('Administration added successfully.');
      setShowAddAdministrationModal(false);
    } catch (message) {
      toast.error(typeof message === 'string' ? message : 'Unable to add administration.');
    }
  };

  const handleInvitationEmailChange = (value: string) => {
    setInvitationEmail(value);
    if (invitationEmailError) {
      setInvitationEmailError(undefined);
    }
  };

  const handleRefreshInvitations = async () => {
    try {
      await dispatch(fetchOrganizationInvitationsThunk()).unwrap();
    } catch (message) {
      toast.error(typeof message === 'string' ? message : 'Unable to refresh invitations.');
    }
  };

  const handleRefreshUsers = async () => {
    try {
      await dispatch(fetchOrganizationUsersThunk()).unwrap();
    } catch (message) {
      toast.error(typeof message === 'string' ? message : 'Unable to refresh users.');
    }
  };

  const handleUserRoleChange = async (
    targetUserId: string,
    role: 'Administrator' | 'User'
  ) => {
    if (!canManageUserRoles) {
      toast.error('Only administrators can update user roles.');
      return;
    }
    if (!targetUserId || targetUserId === currentUserId) {
      toast.error('You cannot change your own role.');
      return;
    }
    try {
      const result = await dispatch(
        assignOrganizationUserRoleThunk({ userId: targetUserId, role })
      ).unwrap();
      toast.success(result.message || 'User role updated successfully.');
      await handleRefreshUsers();
    } catch (message) {
      toast.error(typeof message === 'string' ? message : 'Unable to update user role.');
    }
  };

  const handleSendInvitation = async () => {
    const nextError = validateEmail(invitationEmail.trim());
    if (nextError) {
      setInvitationEmailError(nextError);
      return;
    }

    try {
      await dispatch(
        createOrganizationInvitationThunk({
          email: invitationEmail.trim().toLowerCase(),
        })
      ).unwrap();

      setInvitationEmail('');
      setInvitationEmailError(undefined);
      toast.success('Invitation sent successfully.');
      await handleRefreshInvitations();
    } catch (message) {
      toast.error(typeof message === 'string' ? message : 'Unable to send invitation.');
    }
  };

  const persistStepOne = async () => {
    if (!organizationId) {
      toast.error('Organization is not available. Please re-login and try again.');
      return false;
    }

    if (!userId) {
      toast.error('User is not available. Please re-login and try again.');
      return false;
    }

    const validationErrors = validateOrganizationStepOneForm(form);
    if (hasOrganizationStepOneErrors(validationErrors)) {
      setErrors(validationErrors);
      toast.error('Please correct the highlighted fields.');
      return false;
    }

    try {
      await dispatch(
        upsertOrganizationStepOneThunk({
          organizationId,
          userId,
          payload: form,
          recordExists,
        })
      ).unwrap();
      setCompletedStepIndexes((prev) =>
        prev.includes(activeStep) ? prev : [...prev, activeStep]
      );
      toast.success(recordExists ? 'Step 1 updated successfully.' : 'Step 1 saved successfully.');
      return true;
    } catch (message) {
      toast.error(typeof message === 'string' ? message : 'Unable to save step 1 right now.');
      return false;
    }
  };

  const handleSaveDraft = async () => {
    await persistStepOne();
  };

  const handleContinue = async () => {
    const isValid = await persistStepOne();
    if (isValid) {
      const nextStep = Math.min(activeStep + 1, ORGANIZATION_SETTINGS_TOTAL_STEPS);
      setActiveStep(nextStep);
      toast(`Moved to Step ${nextStep}.`, { icon: '🚀' });
    }
  };

  const formattedLastSaved = useMemo(() => {
    if (!lastSavedAt) return null;
    return new Date(lastSavedAt).toLocaleString();
  }, [lastSavedAt]);

  return {
    stepIndex: ORGANIZATION_SETTINGS_STEP_INDEX,
    activeStep,
    completedStepIndexes,
    steps: ORGANIZATION_SETTINGS_STEPS,
    totalSteps: ORGANIZATION_SETTINGS_TOTAL_STEPS,
    isLoading,
    form,
    errors,
    sections: ORGANIZATION_STEP_ONE_SECTIONS,
    isSaving,
    recordExists,
    lastSavedAt: formattedLastSaved,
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
  };
};
