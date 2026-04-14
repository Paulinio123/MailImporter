import { createSlice, createAsyncThunk } from '@reduxjs/toolkit';
import {
  fetchDashboardStatsApi,
  fetchEmailVolumeApi,
  fetchProviderSplitApi,
  type DashboardStats,
  type EmailVolumeData,
  type ProviderSplitData,
} from './dashboardApi';

// ─── State ────────────────────────────────────────────────────────────────────

interface DashboardState {
  stats: DashboardStats | null;
  emailVolume: EmailVolumeData | null;
  providerSplit: ProviderSplitData | null;
  isLoadingStats: boolean;
  isLoadingVolume: boolean;
  isLoadingSplit: boolean;
  error: string | null;
}

const initialState: DashboardState = {
  stats: null,
  emailVolume: null,
  providerSplit: null,
  isLoadingStats: false,
  isLoadingVolume: false,
  isLoadingSplit: false,
  error: null,
};

// ─── Thunks ───────────────────────────────────────────────────────────────────

export const fetchDashboardStatsThunk = createAsyncThunk<
  DashboardStats,
  void,
  { rejectValue: string }
>('dashboard/fetchStats', async (_, { rejectWithValue }) => {
  try {
    return await fetchDashboardStatsApi();
  } catch (e: unknown) {
    return rejectWithValue(e instanceof Error ? e.message : 'Failed to load stats');
  }
});

export const fetchEmailVolumeThunk = createAsyncThunk<
  EmailVolumeData,
  { days?: number } | void,
  { rejectValue: string }
>('dashboard/fetchEmailVolume', async (args, { rejectWithValue }) => {
  try {
    return await fetchEmailVolumeApi(args?.days);
  } catch (e: unknown) {
    return rejectWithValue(e instanceof Error ? e.message : 'Failed to load email volume');
  }
});

export const fetchProviderSplitThunk = createAsyncThunk<
  ProviderSplitData,
  void,
  { rejectValue: string }
>('dashboard/fetchProviderSplit', async (_, { rejectWithValue }) => {
  try {
    return await fetchProviderSplitApi();
  } catch (e: unknown) {
    return rejectWithValue(e instanceof Error ? e.message : 'Failed to load provider split');
  }
});

// ─── Slice ────────────────────────────────────────────────────────────────────

const dashboardSlice = createSlice({
  name: 'dashboard',
  initialState,
  reducers: {
    clearDashboardError: (state) => { state.error = null; },
  },
  extraReducers: (builder) => {
    builder
      // fetchDashboardStats
      .addCase(fetchDashboardStatsThunk.pending, (state) => {
        state.isLoadingStats = true;
        state.error = null;
      })
      .addCase(fetchDashboardStatsThunk.fulfilled, (state, action) => {
        state.isLoadingStats = false;
        state.stats = action.payload;
      })
      .addCase(fetchDashboardStatsThunk.rejected, (state, action) => {
        state.isLoadingStats = false;
        state.error = action.payload ?? null;
      })
      // fetchEmailVolume
      .addCase(fetchEmailVolumeThunk.pending, (state) => {
        state.isLoadingVolume = true;
        state.error = null;
      })
      .addCase(fetchEmailVolumeThunk.fulfilled, (state, action) => {
        state.isLoadingVolume = false;
        state.emailVolume = action.payload;
      })
      .addCase(fetchEmailVolumeThunk.rejected, (state, action) => {
        state.isLoadingVolume = false;
        state.error = action.payload ?? null;
      })
      // fetchProviderSplit
      .addCase(fetchProviderSplitThunk.pending, (state) => {
        state.isLoadingSplit = true;
        state.error = null;
      })
      .addCase(fetchProviderSplitThunk.fulfilled, (state, action) => {
        state.isLoadingSplit = false;
        state.providerSplit = action.payload;
      })
      .addCase(fetchProviderSplitThunk.rejected, (state, action) => {
        state.isLoadingSplit = false;
        state.error = action.payload ?? null;
      });
  },
});

export const { clearDashboardError } = dashboardSlice.actions;
export default dashboardSlice.reducer;
