import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import type { Folder } from "@/templates/FolderList/functional/types";
import {
  fetchGmailFoldersApi,
  fetchGmailEmailsApi,
  type FetchGmailEmailsParams,
  type FetchGmailEmailsResult,
} from "./GmailApi";
import type { MailFeatureLoadingState } from "@/store/features/mailFeature.types";

type GmailState = MailFeatureLoadingState;

const initialState: GmailState = {
  isLoadingFolders: false,
  isLoadingEmails: false,
  error: undefined,
};

export const fetchGmailFoldersThunk = createAsyncThunk<
  Folder[],
  { email: string; accessToken: string },
  { rejectValue: string }
>("gmail/fetchFolders", async (args, { rejectWithValue }) => {
  try {
    return await fetchGmailFoldersApi(args.email, args.accessToken);
  } catch (e: unknown) {
    const message =
      e instanceof Error ? e.message : "Failed to fetch Gmail folders";
    return rejectWithValue(message);
  }
});

export const fetchGmailEmailsThunk = createAsyncThunk<
  FetchGmailEmailsResult,
  FetchGmailEmailsParams,
  { rejectValue: string }
>("gmail/fetchEmails", async (params, { rejectWithValue }) => {
  try {
    return await fetchGmailEmailsApi(params);
  } catch (e: unknown) {
    const message =
      e instanceof Error ? e.message : "Failed to fetch Gmail emails";
    return rejectWithValue(message);
  }
});

const gmailSlice = createSlice({
  name: "gmail",
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(fetchGmailFoldersThunk.pending, (state) => {
        state.isLoadingFolders = true;
        state.error = undefined;
      })
      .addCase(fetchGmailFoldersThunk.fulfilled, (state) => {
        state.isLoadingFolders = false;
      })
      .addCase(fetchGmailFoldersThunk.rejected, (state, action) => {
        state.isLoadingFolders = false;
        state.error = action.payload;
      })
      .addCase(fetchGmailEmailsThunk.pending, (state) => {
        state.isLoadingEmails = true;
        state.error = undefined;
      })
      .addCase(fetchGmailEmailsThunk.fulfilled, (state) => {
        state.isLoadingEmails = false;
      })
      .addCase(fetchGmailEmailsThunk.rejected, (state, action) => {
        state.isLoadingEmails = false;
        state.error = action.payload;
      });
  },
});

export default gmailSlice.reducer;

