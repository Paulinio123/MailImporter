import { createSlice, createAsyncThunk } from '@reduxjs/toolkit';
import type { PayloadAction } from '@reduxjs/toolkit';
import {
  fetchAccountApi,
  updateAccountApi,
  changePasswordApi,
  type AccountInfo,
  type UpdateAccountPayload,
  type ChangePasswordPayload,
} from './settingsApi';

// ─── State ────────────────────────────────────────────────────────────────────

interface SettingsState {
  accountInfo: AccountInfo | null;
  isLoadingAccount: boolean;
  isUpdatingAccount: boolean;
  isChangingPassword: boolean;
  error: string | null;
}

const initialState: SettingsState = {
  accountInfo: null,
  isLoadingAccount: false,
  isUpdatingAccount: false,
  isChangingPassword: false,
  error: null,
};

// ─── Thunks ───────────────────────────────────────────────────────────────────

export const fetchAccountThunk = createAsyncThunk<
  AccountInfo,
  void,
  { rejectValue: string }
>('settings/fetchAccount', async (_, { rejectWithValue }) => {
  try {
    return await fetchAccountApi();
  } catch (e: unknown) {
    return rejectWithValue(e instanceof Error ? e.message : 'Failed to load account');
  }
});

export const updateAccountThunk = createAsyncThunk<
  AccountInfo,
  UpdateAccountPayload,
  { rejectValue: string }
>('settings/updateAccount', async (payload, { rejectWithValue }) => {
  try {
    return await updateAccountApi(payload);
  } catch (e: unknown) {
    return rejectWithValue(e instanceof Error ? e.message : 'Failed to update account');
  }
});

export const changePasswordThunk = createAsyncThunk<
  void,
  ChangePasswordPayload,
  { rejectValue: string }
>('settings/changePassword', async (payload, { rejectWithValue }) => {
  try {
    return await changePasswordApi(payload);
  } catch (e: unknown) {
    return rejectWithValue(e instanceof Error ? e.message : 'Failed to change password');
  }
});

// ─── Slice ────────────────────────────────────────────────────────────────────

const settingsSlice = createSlice({
  name: 'settings',
  initialState,
  reducers: {
    clearSettingsError: (state) => { state.error = null; },
    setAccountInfo: (state, action: PayloadAction<AccountInfo>) => {
      state.accountInfo = action.payload;
    },
  },
  extraReducers: (builder) => {
    builder
      // fetchAccount
      .addCase(fetchAccountThunk.pending, (state) => {
        state.isLoadingAccount = true;
        state.error = null;
      })
      .addCase(fetchAccountThunk.fulfilled, (state, action) => {
        state.isLoadingAccount = false;
        state.accountInfo = action.payload;
      })
      .addCase(fetchAccountThunk.rejected, (state, action) => {
        state.isLoadingAccount = false;
        state.error = action.payload ?? null;
      })
      // updateAccount
      .addCase(updateAccountThunk.pending, (state) => {
        state.isUpdatingAccount = true;
        state.error = null;
      })
      .addCase(updateAccountThunk.fulfilled, (state, action) => {
        state.isUpdatingAccount = false;
        state.accountInfo = action.payload;
      })
      .addCase(updateAccountThunk.rejected, (state, action) => {
        state.isUpdatingAccount = false;
        state.error = action.payload ?? null;
      })
      // changePassword
      .addCase(changePasswordThunk.pending, (state) => {
        state.isChangingPassword = true;
        state.error = null;
      })
      .addCase(changePasswordThunk.fulfilled, (state) => {
        state.isChangingPassword = false;
      })
      .addCase(changePasswordThunk.rejected, (state, action) => {
        state.isChangingPassword = false;
        state.error = action.payload ?? null;
      });
  },
});

export const { clearSettingsError, setAccountInfo } = settingsSlice.actions;
export default settingsSlice.reducer;
