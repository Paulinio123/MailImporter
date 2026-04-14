import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { clearEmailData } from '@/utils/localStorageHelper';

export interface User {
  /** Legacy identifier kept for backward compatibility in existing code paths. */
  id: string;
  /** Canonical GUID user id from /api/Auth/me. */
  userId?: string;
  email: string;
  name?: string;
  /** Original organization of the signed-in account (kept stable for quick return after platform org switching). */
  homeOrganizationId?: string;
  organizationId?: string;
  activeAdministrationId?: number | null;
  scopedUserId?: string | null;
  scopedUserEmail?: string;
  organizationRole?: string;
  role?: string;
  // JWT is now stored in an HttpOnly cookie on the backend,
  // so we don't keep it in frontend state/localStorage.
  token?: string;
  expiryTime?: number;
  readableExpiry?: string;
  /** True when backend treats the account as platform admin (DB Role Administrator/SuperAdmin; from login or /api/Auth/me). */
  isSuperAdmin?: boolean;
  /** Whether TOTP two-factor authentication is enabled (from /api/Auth/me). */
  twoFactorEnabled?: boolean;
}

interface AuthState {
  user: User | null;
  isInitialized: boolean;
}

const AUTH_STORAGE_KEY = 'authUser';

const persistUser = (user: User) => {
  if (typeof window === 'undefined') return;
  try {
    localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(user));
  } catch (error) {
    console.error('Failed to persist auth user', error);
  }
};

const clearStoredUser = () => {
  if (typeof window === 'undefined') return;
  localStorage.removeItem(AUTH_STORAGE_KEY);
  // On logout, clear only cached email data (lists), but keep connection credentials
  // so Gmail / Outlook / IMAP stay connected across logins.
  try {
    clearEmailData();
  } catch (error) {
    console.warn('Failed to clear cached email data on logout', error);
  }
  // Reset the per-session auto-route flag so the next login triggers auto-routing again
  try {
    sessionStorage.removeItem('dashboard-auto-route-done');
    sessionStorage.removeItem('outlookAutoFetched');
  } catch {
    // sessionStorage not available (SSR)
  }
};

const initialState: AuthState = {
  user: null,
  isInitialized: false,
};

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    setUser: (state, action: PayloadAction<User>) => {
      state.user = action.payload;
      state.isInitialized = true;
      persistUser(action.payload);
    },
    logout: (state) => {
      state.user = null;
      state.isInitialized = true;
      clearStoredUser();
    },
    setInitialized: (state) => {
      state.isInitialized = true;
      if (!state.user) {
        clearStoredUser();
      }
    },
  },
});

export const { setUser, logout, setInitialized } = authSlice.actions;
export default authSlice.reducer;
