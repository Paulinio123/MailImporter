import type { RootState } from '@/store';

export const selectAccountInfo       = (state: RootState) => state.settings.accountInfo;
export const selectIsLoadingAccount  = (state: RootState) => state.settings.isLoadingAccount;
export const selectIsUpdatingAccount = (state: RootState) => state.settings.isUpdatingAccount;
export const selectIsChangingPassword = (state: RootState) => state.settings.isChangingPassword;
export const selectSettingsError     = (state: RootState) => state.settings.error;
