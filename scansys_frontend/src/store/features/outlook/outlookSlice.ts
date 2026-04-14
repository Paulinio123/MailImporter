import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import type { Folder, MailItem } from "@/templates/FolderList/functional/types";
import {
  fetchOutlookFoldersApi,
  fetchOutlookEmailsApi,
  fetchAllOutlookEmailsApi,
} from "./OutlookApi";

interface OutlookState {
  isLoadingFolders: boolean;
  isLoadingEmails: boolean;
  isLoadingAll: boolean;
  error?: string;
}

const initialState: OutlookState = {
  isLoadingFolders: false,
  isLoadingEmails: false,
  isLoadingAll: false,
  error: undefined,
};

export const fetchOutlookFoldersThunk = createAsyncThunk<
  Folder[],
  string,
  { rejectValue: string }
>("outlook/fetchFolders", async (userEmail, { rejectWithValue }) => {
  try {
    return await fetchOutlookFoldersApi(userEmail);
  } catch (e: unknown) {
    const message =
      e instanceof Error ? e.message : "Failed to fetch Outlook folders";
    return rejectWithValue(message);
  }
});

export const fetchOutlookEmailsThunk = createAsyncThunk<
  MailItem[],
  { userEmail: string; folderId: string; top: number },
  { rejectValue: string }
>("outlook/fetchEmails", async (args, { rejectWithValue }) => {
  try {
    const { userEmail, folderId, top } = args;
    return await fetchOutlookEmailsApi(userEmail, folderId, top);
  } catch (e: unknown) {
    const message =
      e instanceof Error ? e.message : "Failed to fetch Outlook emails";
    return rejectWithValue(message);
  }
});

export const fetchAllOutlookEmailsThunk = createAsyncThunk<
  MailItem[],
  string,
  { rejectValue: string }
>("outlook/fetchAllEmails", async (userEmail, { rejectWithValue }) => {
  try {
    return await fetchAllOutlookEmailsApi(userEmail);
  } catch (e: unknown) {
    const message =
      e instanceof Error ? e.message : "Failed to fetch Outlook emails";
    return rejectWithValue(message);
  }
});

const outlookSlice = createSlice({
  name: "outlook",
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(fetchOutlookFoldersThunk.pending, (state) => {
        state.isLoadingFolders = true;
        state.error = undefined;
      })
      .addCase(fetchOutlookFoldersThunk.fulfilled, (state) => {
        state.isLoadingFolders = false;
      })
      .addCase(fetchOutlookFoldersThunk.rejected, (state, action) => {
        state.isLoadingFolders = false;
        state.error = action.payload;
      })
      .addCase(fetchOutlookEmailsThunk.pending, (state) => {
        state.isLoadingEmails = true;
        state.error = undefined;
      })
      .addCase(fetchOutlookEmailsThunk.fulfilled, (state) => {
        state.isLoadingEmails = false;
      })
      .addCase(fetchOutlookEmailsThunk.rejected, (state, action) => {
        state.isLoadingEmails = false;
        state.error = action.payload;
      })
      .addCase(fetchAllOutlookEmailsThunk.pending, (state) => {
        state.isLoadingAll = true;
        state.error = undefined;
      })
      .addCase(fetchAllOutlookEmailsThunk.fulfilled, (state) => {
        state.isLoadingAll = false;
      })
      .addCase(fetchAllOutlookEmailsThunk.rejected, (state, action) => {
        state.isLoadingAll = false;
        state.error = action.payload;
      });
  },
});

export default outlookSlice.reducer;

