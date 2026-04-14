/**
 * Mail browser / folder-list Redux state: active provider, folders, message lists, Gmail tokens,
 * pagination, and fetch flags. OAuth tokens also live here so folder-list can refresh Gmail.
 *
 * UI-only concerns (modals, “which administration mailbox”) stay in `useFolderListPage` and
 * related hooks; this slice is the single source of truth for what the user is viewing in mail.
 */
import { createSlice, PayloadAction } from "@reduxjs/toolkit";

type Provider = "gmail" | "outlook" | "imap";
type EmailSource = 'none' | 'manual' | 'realtime';

export interface MailAttachment {
	filename?: string;
	name?: string;
	contentType?: string;
	size?: number;
	url?: string;
	downloadUrl?: string;
	base64Content?: string;
}

export interface MailItem {
	id: string;
	subject?: string;
	from?: string;
	message?: string;
	receivedAt?: string | null;
	attachments?: MailAttachment[];
}

interface Folder {
	id: string;
	name?: string;
	displayName?: string;
	label?: string;
	messagesUnread?: number;
	unreadItemCount?: number;
}

export interface MailState {
	provider: Provider;
	folders: Folder[];
	selectedFolderId: string;
	emails: MailItem[];
	realTimeEmails: MailItem[];
	allEmails: MailItem[]; // for Outlook "All Mails"
	selectedEmail: MailItem | null;
	topCount: number;
	emailSource: EmailSource;
	isLoading: boolean;
	isFetchingEmails: boolean;
	isFetchingAll: boolean;
	error?: string;
	gmailAccessToken?: string;
	gmailRefreshToken?: string;
	gmailTokenExpiry?: number; // Timestamp when token expires
	isRealTimeMode: boolean;
	isConnected: boolean;
	// Pagination state (for Gmail)
	currentPage: number;
	pageSize: number;
	nextPageToken?: string | null;
	hasNextPage: boolean;
}

const initialState: MailState = {
	provider: "gmail",
	folders: [],
	selectedFolderId: "",
	emails: [],
	realTimeEmails: [],
	allEmails: [],
	selectedEmail: null,
	topCount: 10,
	emailSource: 'none',
	isLoading: false,
	isFetchingEmails: false,
	isFetchingAll: false,
	error: undefined,
	gmailAccessToken: undefined,
	gmailRefreshToken: undefined,
	gmailTokenExpiry: undefined,
	isRealTimeMode: false,
	isConnected: false,
	// Pagination state
	currentPage: 1,
	pageSize: 20,
	nextPageToken: null,
	hasNextPage: false,
};

const mailSlice = createSlice({
	name: "mail",
	initialState,
	reducers: {
		setProvider: (state, action: PayloadAction<Provider>) => {
			state.provider = action.payload;
		},
		setFolders: (state, action: PayloadAction<Folder[]>) => {
			state.folders = action.payload;
		},
		setSelectedFolderId: (state, action: PayloadAction<string>) => {
			state.selectedFolderId = action.payload;
		},
		setEmails: (state, action: PayloadAction<MailItem[]>) => {
			state.emails = action.payload;
		},
		setRealTimeEmails: (state, action: PayloadAction<MailItem[]>) => {
			state.realTimeEmails = action.payload;
		},
		setAllEmails: (state, action: PayloadAction<MailItem[]>) => {
			state.allEmails = action.payload;
		},
		setTopCount: (state, action: PayloadAction<number>) => {
			state.topCount = action.payload;
		},
		setIsLoading: (state, action: PayloadAction<boolean>) => {
			state.isLoading = action.payload;
		},
		setIsFetchingEmails: (state, action: PayloadAction<boolean>) => {
			state.isFetchingEmails = action.payload;
		},
		setIsFetchingAll: (state, action: PayloadAction<boolean>) => {
			state.isFetchingAll = action.payload;
		},
		setError: (state, action: PayloadAction<string | undefined>) => {
			state.error = action.payload;
		},
	setGmailAccessToken: (state, action: PayloadAction<string | undefined>) => {
		state.gmailAccessToken = action.payload;
	},
	setGmailRefreshToken: (state, action: PayloadAction<string | undefined>) => {
		state.gmailRefreshToken = action.payload;
	},
	setGmailTokenExpiry: (state, action: PayloadAction<number | undefined>) => {
		state.gmailTokenExpiry = action.payload;
	},
		setIsRealTimeMode: (state, action: PayloadAction<boolean>) => {
			state.isRealTimeMode = action.payload;
		},
		setIsConnected: (state, action: PayloadAction<boolean>) => {
			state.isConnected = action.payload;
		},
		setEmailSource: (state, action: PayloadAction<EmailSource>) => {
			state.emailSource = action.payload;
		},
		setSelectedEmail: (state, action: PayloadAction<MailItem | null>) => {
			state.selectedEmail = action.payload;
		},
		setCurrentPage: (state, action: PayloadAction<number>) => {
			state.currentPage = action.payload;
		},
		setPageSize: (state, action: PayloadAction<number>) => {
			state.pageSize = action.payload;
		},
		setNextPageToken: (state, action: PayloadAction<string | null | undefined>) => {
			state.nextPageToken = action.payload ?? null;
			state.hasNextPage = action.payload != null && action.payload !== '';
		},
		resetPagination: (state) => {
			state.currentPage = 1;
			state.nextPageToken = null;
			state.hasNextPage = false;
		},
	},
});

export const {
	setProvider,
	setFolders,
	setSelectedFolderId,
	setEmails,
	setRealTimeEmails,
	setAllEmails,
	setSelectedEmail,
	setTopCount,
	setEmailSource,
	setIsLoading,
	setIsFetchingEmails,
	setIsFetchingAll,
	setError,
	setGmailAccessToken,
	setGmailRefreshToken,
	setGmailTokenExpiry,
	setIsRealTimeMode,
	setIsConnected,
	setCurrentPage,
	setPageSize,
	setNextPageToken,
	resetPagination,
} = mailSlice.actions;

export default mailSlice.reducer;
