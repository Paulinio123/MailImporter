import { createSlice, PayloadAction } from "@reduxjs/toolkit";

export interface GmailCredentials {
	clientId: string;
	clientSecret: string;
	email: string;
}

export interface OutlookCredentials {
	clientId: string;
	clientSecret: string;
	tenantId: string;
	userEmail: string;
}

interface IntegrationsState {
	gmail?: GmailCredentials;
	outlook?: OutlookCredentials;
}

const initialState: IntegrationsState = {
	gmail: undefined,
	outlook: undefined,
};

const integrationsSlice = createSlice({
	name: "integrations",
	initialState,
	reducers: {
		setGmailCredentials: (state, action: PayloadAction<GmailCredentials | undefined>) => {
			state.gmail = action.payload;
		},
		setOutlookCredentials: (state, action: PayloadAction<OutlookCredentials | undefined>) => {
			state.outlook = action.payload;
		},
	},
});

export const { setGmailCredentials, setOutlookCredentials } = integrationsSlice.actions;
export default integrationsSlice.reducer;
