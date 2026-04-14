'use client';

import { useCallback } from 'react';
import type { AppDispatch } from '@/store';
import { setTopCount } from '@/store/mailSlice';

/** Dispatches `setTopCount` for the folder-list header control. */
export function useFolderListTopCountChange(dispatch: AppDispatch) {
  return useCallback((count: number) => {
    dispatch(setTopCount(count));
  }, [dispatch]);
}
