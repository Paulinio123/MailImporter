'use client';

import { useMemo, useState, useCallback } from 'react';
import { toast } from 'react-hot-toast';
import { useAuthContext } from '@/contexts/AuthContext';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { setUser } from '@/store/authSlice';
import {
  fetchDashboardStatsThunk,
  fetchEmailVolumeThunk,
  fetchProviderSplitThunk,
} from '@/store/features/dashboard/dashboardSlice';
import {
  fetchOrganizationContextThunk,
  switchOrganizationAdministrationThunk,
} from '@/store/features/organizationSettings/organizationSettingsSlice';
import {
  selectActiveAdministrationId,
  selectIsSwitchingAdministration,
  selectOrganizationAdministrations,
} from '@/store/features/organizationSettings/organizationSettingsSelectors';
import { fetchAccountThunk } from '@/store/features/settings/settingsSlice';
import { fetchIntegrationStatusThunk } from '@/store/integrationStatusSlice';
import { setAllEmails, setEmails, setFolders, setRealTimeEmails } from '@/store/mailSlice';
import {
  administrationLabel,
  buildAdministrationDropdownOptions,
  type AdministrationListItemLike,
} from '../administrationLabel';

export interface UsePlatformAdministrationSwitchBarReturn {
  options: { value: string; label: string }[];
  value: string;
  disabled: boolean;
  onSelect: (raw: string) => Promise<void>;
}

export function usePlatformAdministrationSwitchBar(): UsePlatformAdministrationSwitchBarReturn | null {
  const dispatch = useAppDispatch();
  const { user } = useAuthContext();
  const administrations = useAppSelector(selectOrganizationAdministrations);
  const activeAdministrationId = useAppSelector(selectActiveAdministrationId);
  const isSwitching = useAppSelector(selectIsSwitchingAdministration);
  const [busy, setBusy] = useState(false);

  const sorted = useMemo(() => {
    const list = administrations as AdministrationListItemLike[];
    return [...list].sort((a, b) => administrationLabel(a).localeCompare(administrationLabel(b)));
  }, [administrations]);

  const options = useMemo(
    () => buildAdministrationDropdownOptions(sorted),
    [sorted]
  );

  const handleSelect = useCallback(
    async (raw: string) => {
      if (!user) return;
      const administrationId = Number(raw);
      if (!Number.isFinite(administrationId) || administrationId <= 0) return;
      if (administrationId === activeAdministrationId) return;

      setBusy(true);
      try {
        await dispatch(switchOrganizationAdministrationThunk(administrationId)).unwrap();
        const context = await dispatch(fetchOrganizationContextThunk()).unwrap();
        dispatch(
          setUser({
            ...user,
            organizationId: context.organizationId ?? user.organizationId,
            activeAdministrationId:
              typeof context.activeAdministrationId === 'number'
                ? context.activeAdministrationId
                : user.activeAdministrationId ?? null,
            scopedUserId:
              typeof context.scopedUserId === 'string'
                ? context.scopedUserId
                : user.scopedUserId ?? null,
            scopedUserEmail: context.scopedUserEmail ?? user.scopedUserEmail,
            role: context.role ?? user.role,
            organizationRole: context.organizationRole ?? user.organizationRole,
            isSuperAdmin:
              context.isPlatformAdministrator === true ? true : user.isSuperAdmin,
          })
        );
        dispatch(setFolders([]));
        dispatch(setEmails([]));
        dispatch(setRealTimeEmails([]));
        dispatch(setAllEmails([]));
        await Promise.all([
          dispatch(fetchDashboardStatsThunk()).unwrap().catch(() => null),
          dispatch(fetchEmailVolumeThunk({ days: 7 })).unwrap().catch(() => null),
          dispatch(fetchProviderSplitThunk()).unwrap().catch(() => null),
          dispatch(fetchAccountThunk()).unwrap().catch(() => null),
          dispatch(fetchIntegrationStatusThunk()).unwrap().catch(() => null),
        ]);
        toast.success('Active administration updated.');
      } catch (e) {
        toast.error(e instanceof Error ? e.message : 'Unable to switch administration.');
      } finally {
        setBusy(false);
      }
    },
    [dispatch, user, activeAdministrationId]
  );

  if (sorted.length === 0) {
    return null;
  }

  const value =
    typeof activeAdministrationId === 'number' && activeAdministrationId > 0
      ? String(activeAdministrationId)
      : options[0]?.value ?? '';

  return {
    options,
    value,
    disabled: busy || isSwitching,
    onSelect: handleSelect,
  };
}
