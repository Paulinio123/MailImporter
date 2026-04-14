'use client';

import { useEffect, type MutableRefObject } from 'react';
import type { Provider } from '../types';

export interface UseFolderListRefetchOnTopCountChangeParams {
  userToken: string | undefined;
  selectedFolderId: string;
  isRealTimeMode: boolean;
  provider: Provider;
  topCount: number;
  lastFetchedKeyRef: MutableRefObject<string | null>;
  handleFetchMails: (folderId?: string) => Promise<void>;
}

/** Refetches when folder or top count changes (guarded by lastFetchedKeyRef). */
export function useFolderListRefetchOnTopCountChange({
  userToken,
  selectedFolderId,
  isRealTimeMode,
  provider,
  topCount,
  lastFetchedKeyRef,
  handleFetchMails,
}: UseFolderListRefetchOnTopCountChangeParams): void {
  useEffect(() => {
    if (!userToken) return;
    if (!selectedFolderId) return;
    if (isRealTimeMode) return;

    const key = `${provider}-${selectedFolderId}-${topCount}`;
    if (lastFetchedKeyRef.current === key) return;

    void handleFetchMails(selectedFolderId);
  }, [
    userToken,
    provider,
    selectedFolderId,
    topCount,
    isRealTimeMode,
    handleFetchMails,
    lastFetchedKeyRef,
  ]);
}
