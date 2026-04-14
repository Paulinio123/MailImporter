import type { RootState } from "@/store";

export const selectGmailIsLoadingFolders = (state: RootState) =>
  state.gmail?.isLoadingFolders;

export const selectGmailIsLoadingEmails = (state: RootState) =>
  state.gmail?.isLoadingEmails;

export const selectGmailError = (state: RootState) => state.gmail?.error;

