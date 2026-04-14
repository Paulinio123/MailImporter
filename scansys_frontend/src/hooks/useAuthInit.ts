// Hook to initialize auth state from localStorage on app load
import { useEffect } from 'react';
import { useAppDispatch } from '@/store/hooks';
import { setUser, setInitialized } from '@/store/authSlice';
import type { User } from '@/store/authSlice';
import { getOptionalApiBaseUrl } from '@/configs/appConfig';
import { fetchAuthMe } from '@/store/features/auth/authApi';

type StoredUser = {
  id: string;
  userId?: string;
  email: string;
  name?: string;
  homeOrganizationId?: string;
  organizationId?: string;
  activeAdministrationId?: number | null;
  scopedUserId?: string | null;
  scopedUserEmail?: string;
  organizationRole?: string;
  role?: string;
  token?: string;
  expiryTime?: number;
  readableExpiry?: string;
  isSuperAdmin?: boolean;
  twoFactorEnabled?: boolean;
};

const AUTH_STORAGE_KEY = 'authUser';

const loadStoredUser = (): StoredUser | null => {
  if (typeof window === 'undefined') return null;

  try {
    const raw = localStorage.getItem(AUTH_STORAGE_KEY);
    if (!raw) return null;

    const parsed = JSON.parse(raw) as StoredUser;
    // Optional client-side expiry based on backend-provided expiresIn.
    // If backend does not provide expiresIn, keep relying on server 401/403.
    if (parsed.expiryTime && Date.now() > parsed.expiryTime) {
      localStorage.removeItem(AUTH_STORAGE_KEY);
      return null;
    }

    return parsed;
  } catch (error) {
    console.error('Failed to parse stored auth user', error);
    localStorage.removeItem(AUTH_STORAGE_KEY);
    return null;
  }
};

export const useAuthInit = () => {
  const dispatch = useAppDispatch();

  useEffect(() => {
    if (typeof window === 'undefined') return;

    const bootstrapAuth = async () => {
      const storedUser = loadStoredUser();

      if (storedUser) {
        // Restore user from localStorage first (fast, works offline).
        dispatch(setUser(storedUser));
      }

      const baseUrl = getOptionalApiBaseUrl();
      if (!baseUrl) {
        if (!storedUser) dispatch(setInitialized());
        return;
      }

      try {
        const me = await fetchAuthMe();
        if (me) {
          const updated: User = {
            id: String(me.userId),
            userId: String(me.userId),
            email: me.email,
            name: me.name,
            homeOrganizationId: storedUser?.homeOrganizationId ?? me.organizationId,
            organizationId: me.organizationId,
            activeAdministrationId: me.activeAdministrationId,
            scopedUserId: me.scopedUserId,
            scopedUserEmail: me.scopedUserEmail,
            organizationRole: me.organizationRole,
            role: me.role,
            expiryTime: storedUser?.expiryTime,
            isSuperAdmin: me.isSuperAdmin === true,
            // Prefer backend value; if not sent, keep stored so Enable/Disable state persists.
            twoFactorEnabled:
              me.twoFactorEnabled !== undefined
                ? me.twoFactorEnabled === true
                : storedUser?.twoFactorEnabled,
          };
          dispatch(setUser(updated));
          return;
        }
      } catch {
        // If /me fails (e.g. temporary network issue), keep stored session fallback.
      }

      if (!storedUser) {
        dispatch(setInitialized());
      }
    };

    void bootstrapAuth();
  }, [dispatch]);
};

