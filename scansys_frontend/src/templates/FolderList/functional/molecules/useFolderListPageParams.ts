'use client';

import { useMemo } from 'react';
import type { ReadonlyURLSearchParams } from 'next/navigation';
import { getOptionalApiBaseUrl } from '@/configs/appConfig';
import {
  mailProviderFromQueryParam,
  readProviderQueryFromBrowser,
} from '../utils/folderListProvider';
import type { Provider } from '../types';

export interface UseFolderListPageParamsReturn {
  apiBaseUrl: string;
  scopedMailboxEmail: string;
  urlProvider: Provider;
}

/** API base URL, normalized scoped mailbox email, and URL-derived provider for folder-list. */
export function useFolderListPageParams(
  searchParams: ReadonlyURLSearchParams,
  scopedUserEmail: string | null | undefined
): UseFolderListPageParamsReturn {
  const apiBaseUrl = useMemo(() => getOptionalApiBaseUrl(), []);
  const scopedMailboxEmail = useMemo(
    () => scopedUserEmail?.trim().toLowerCase() ?? '',
    [scopedUserEmail]
  );
  const urlProvider = useMemo((): Provider => {
    const p = searchParams.get('provider') ?? readProviderQueryFromBrowser();
    return mailProviderFromQueryParam(p);
  }, [searchParams]);

  return { apiBaseUrl, scopedMailboxEmail, urlProvider };
}
