import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import type { Folder, MailItem } from "@/templates/FolderList/functional/types";
import {
  fetchImapFoldersApi,
  fetchImapEmailsApi,
} from "./ImapApi";
import type { MailFeatureLoadingState } from "@/store/features/mailFeature.types";

type ImapState = MailFeatureLoadingState;

const initialState: ImapState = {
  isLoadingFolders: false,
  isLoadingEmails: false,
  error: undefined,
};

export const fetchImapFoldersThunk = createAsyncThunk<
  Folder[],
  string,
  { rejectValue: string }
>("imap/fetchFolders", async (userEmail, { rejectWithValue }) => {
  try {
    return await fetchImapFoldersApi(userEmail);
  } catch (e: unknown) {
    const message =
      e instanceof Error ? e.message : "Failed to fetch IMAP folders";
    return rejectWithValue(message);
  }
});

export const fetchImapEmailsThunk = createAsyncThunk<
  MailItem[],
  { userEmail: string; folderId: string; top?: number },
  { rejectValue: string }
>("imap/fetchEmails", async (params, { rejectWithValue }) => {
  try {
    const { userEmail, folderId, top } = params;
    return await fetchImapEmailsApi(userEmail, folderId, top ?? 20);
  } catch (e: unknown) {
    const message =
      e instanceof Error ? e.message : "Failed to fetch IMAP emails";
    return rejectWithValue(message);
  }
});

const imapSlice = createSlice({
  name: "imap",
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(fetchImapFoldersThunk.pending, (state) => {
        state.isLoadingFolders = true;
        state.error = undefined;
      })
      .addCase(fetchImapFoldersThunk.fulfilled, (state) => {
        state.isLoadingFolders = false;
      })
      .addCase(fetchImapFoldersThunk.rejected, (state, action) => {
        state.isLoadingFolders = false;
        state.error = action.payload;
      })
      .addCase(fetchImapEmailsThunk.pending, (state) => {
        state.isLoadingEmails = true;
        state.error = undefined;
      })
      .addCase(fetchImapEmailsThunk.fulfilled, (state) => {
        state.isLoadingEmails = false;
      })
      .addCase(fetchImapEmailsThunk.rejected, (state, action) => {
        state.isLoadingEmails = false;
        state.error = action.payload;
      });
  },
});

export default imapSlice.reducer;

