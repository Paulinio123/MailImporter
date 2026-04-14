import type { RootState } from "@/store";

export const selectImapIsLoadingFolders = (state: RootState) =>
  state.imap?.isLoadingFolders;

export const selectImapIsLoadingEmails = (state: RootState) =>
  state.imap?.isLoadingEmails;

export const selectImapError = (state: RootState) => state.imap?.error;

