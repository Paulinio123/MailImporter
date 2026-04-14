import type { MailProvider } from '@/libs/utils/providerConnection';

// ─── Provider colour map ──────────────────────────────────────────────────────
// Single source of truth for provider brand colours used across dashboard charts.

export const PROVIDER_COLORS: Record<string, string> = {
  gmail: '#EA4335',
  outlook: '#0078D4',
  exchange: '#10B981',
  imap: '#10B981',
};

/** API dataset keys that correspond to the active mailbox provider (IMAP is often `exchange` in API payloads). */
export function dashboardDatasetKeysForProvider(active: MailProvider | null): string[] {
  if (!active) return [];
  if (active === 'imap') return ['imap', 'exchange'];
  return [active];
}

export const FALLBACK_CHART_COLOR = '#6366f1';
