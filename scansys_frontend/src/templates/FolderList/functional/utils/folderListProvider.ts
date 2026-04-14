import type { Provider } from '../types';

/** Map `?provider=` query value to a mail provider; defaults to Gmail. */
export function mailProviderFromQueryParam(param: string | null | undefined): Provider {
  if (param === 'outlook') return 'outlook';
  if (param === 'imap') return 'imap';
  return 'gmail';
}

/** Read `provider` from the current browser URL (client only). */
export function readProviderQueryFromBrowser(): string | null {
  if (typeof window === 'undefined') return null;
  return new URLSearchParams(window.location.search).get('provider');
}
