'use client';

import { useEffect, useState } from 'react';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import store from '@/store';
import { setUser } from '@/store/authSlice';
import {
  clearOrganizationTenantCaches,
  fetchOrganizationAdministrationsThunk,
  fetchOrganizationContextThunk,
} from '@/store/features/organizationSettings/organizationSettingsSlice';
import { switchPlatformOrganizationApi } from '@/store/features/organizationSettings/organizationSettingsApi';
import { fetchIntegrationStatusThunk } from '@/store/integrationStatusSlice';

/**
 * Switches the signed-in platform admin's server context to the given organization
 * (POST /api/organization/platform/switch-organization) and refreshes Redux.
 */
export function useApplyPlatformOrganizationContext(organizationId: string | undefined) {
  const dispatch = useAppDispatch();
  const isSuperAdmin = useAppSelector((s) => s.auth.user?.isSuperAdmin === true);
  const [ready, setReady] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!organizationId || !isSuperAdmin) {
      setReady(false);
      setError(null);
      return;
    }

    let cancelled = false;
    setReady(false);
    setError(null);

    void (async () => {
      try {
        await switchPlatformOrganizationApi(organizationId);
        // Avoid showing the previous tenant's administrations/invitations while the new list loads.
        dispatch(clearOrganizationTenantCaches());
        const context = await dispatch(fetchOrganizationContextThunk()).unwrap();
        const currentUser = store.getState().auth.user;
        if (!currentUser) {
          throw new Error('Not signed in.');
        }
        dispatch(
          setUser({
            ...currentUser,
            organizationId: context.organizationId ?? organizationId,
            activeAdministrationId:
              typeof context.activeAdministrationId === 'number'
                ? context.activeAdministrationId
                : currentUser.activeAdministrationId ?? null,
            scopedUserId:
              typeof context.scopedUserId === 'string'
                ? context.scopedUserId
                : currentUser.scopedUserId ?? null,
            scopedUserEmail: context.scopedUserEmail ?? currentUser.scopedUserEmail,
            role: context.role ?? currentUser.role,
            organizationRole: context.organizationRole ?? currentUser.organizationRole,
            isSuperAdmin:
              context.isPlatformAdministrator === true ? true : currentUser.isSuperAdmin,
          })
        );
        await dispatch(fetchOrganizationAdministrationsThunk()).unwrap();
        await dispatch(fetchIntegrationStatusThunk()).unwrap();
        if (!cancelled) {
          setReady(true);
        }
      } catch (e) {
        if (!cancelled) {
          setError(e instanceof Error ? e.message : 'Failed to open organization.');
        }
      }
    })();

    return () => {
      cancelled = true;
    };
  }, [dispatch, organizationId, isSuperAdmin]);

  return { ready, error };
}
