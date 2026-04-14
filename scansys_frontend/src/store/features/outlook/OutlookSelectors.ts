import type { RootState } from "@/store";

export const selectOutlookIsLoadingFolders = (state: RootState) =>
  state.outlook?.isLoadingFolders;

export const selectOutlookIsLoadingEmails = (state: RootState) =>
  state.outlook?.isLoadingEmails;

export const selectOutlookIsLoadingAll = (state: RootState) =>
  state.outlook?.isLoadingAll;

export const selectOutlookError = (state: RootState) => state.outlook?.error;

