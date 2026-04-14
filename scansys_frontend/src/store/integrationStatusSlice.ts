import { createSlice, PayloadAction } from "@reduxjs/toolkit";
import { createAsyncThunk } from "@reduxjs/toolkit";
import { API_URL_NOT_CONFIGURED_MESSAGE, getOptionalApiBaseUrl } from "@/configs/appConfig";
import { authErrorMessageFromBody } from "@/libs/utils/authFormApi";
import { jsonHeaders } from "@/libs/utils/apiHeaders";
import { apiFetch } from "@/libs/utils/apiFetch";

export interface IntegrationStatusEmails {
  gmail: string | null;
  outlook: string | null;
  imap: string | null;
}

export interface IntegrationStatusState {
  gmailConnected: boolean;
  outlookConnected: boolean;
  imapConnected: boolean;
  emails: IntegrationStatusEmails;
}

export const fetchIntegrationStatusThunk = createAsyncThunk<
  IntegrationStatusState,
  void,
  { rejectValue: string }
>("integrationStatus/fetch", async (_, { rejectWithValue }) => {
  try {
    const baseUrl = getOptionalApiBaseUrl();
    if (!baseUrl) {
      return rejectWithValue(API_URL_NOT_CONFIGURED_MESSAGE);
    }

    const res = await apiFetch(`${baseUrl}/api/integrations/status`, {
      method: "GET",
      headers: jsonHeaders(),
    });
    const data = (await res.json().catch(() => ({}))) as {
      gmailConnected?: boolean;
      outlookConnected?: boolean;
      imapConnected?: boolean;
      emails?: {
        gmail?: string | null;
        outlook?: string | null;
        imap?: string | null;
      };
      message?: string;
    };

    if (!res.ok) {
      return rejectWithValue(
        authErrorMessageFromBody(data, `Failed to load integrations status (${res.status})`)
      );
    }

    const emails = data.emails ?? {};
    return {
      gmailConnected: !!data.gmailConnected,
      outlookConnected: !!data.outlookConnected,
      imapConnected: !!data.imapConnected,
      emails: {
        gmail: emails.gmail ?? null,
        outlook: emails.outlook ?? null,
        imap: emails.imap ?? null,
      },
    };
  } catch (error) {
    return rejectWithValue(error instanceof Error ? error.message : "Failed to load integrations status");
  }
});

const initialState: IntegrationStatusState = {
  gmailConnected: false,
  outlookConnected: false,
  imapConnected: false,
  emails: {
    gmail: null,
    outlook: null,
    imap: null,
  },
};

const integrationStatusSlice = createSlice({
  name: "integrationStatus",
  initialState,
  reducers: {
    setIntegrationStatus: (
      state,
      action: PayloadAction<Partial<IntegrationStatusState>>
    ) => {
      if (typeof action.payload.gmailConnected === "boolean") {
        state.gmailConnected = action.payload.gmailConnected;
      }
      if (typeof action.payload.outlookConnected === "boolean") {
        state.outlookConnected = action.payload.outlookConnected;
      }
      if (typeof action.payload.imapConnected === "boolean") {
        state.imapConnected = action.payload.imapConnected;
      }
      if (action.payload.emails) {
        state.emails = {
          gmail:
            action.payload.emails.gmail !== undefined
              ? action.payload.emails.gmail
              : state.emails.gmail,
          outlook:
            action.payload.emails.outlook !== undefined
              ? action.payload.emails.outlook
              : state.emails.outlook,
          imap:
            action.payload.emails.imap !== undefined
              ? action.payload.emails.imap
              : state.emails.imap,
        };
      }
    },
    resetIntegrationStatus: () => initialState,
  },
  extraReducers: (builder) => {
    builder.addCase(fetchIntegrationStatusThunk.fulfilled, (state, action) => {
      state.gmailConnected = action.payload.gmailConnected;
      state.outlookConnected = action.payload.outlookConnected;
      state.imapConnected = action.payload.imapConnected;
      state.emails = action.payload.emails;
    });
  },
});

export const { setIntegrationStatus, resetIntegrationStatus } =
  integrationStatusSlice.actions;

export default integrationStatusSlice.reducer;

