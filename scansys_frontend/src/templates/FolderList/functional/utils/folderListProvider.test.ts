import { describe, expect, it, vi, afterEach } from 'vitest';
import { mailProviderFromQueryParam, readProviderQueryFromBrowser } from './folderListProvider';

describe('mailProviderFromQueryParam', () => {
  it('maps outlook and imap', () => {
    expect(mailProviderFromQueryParam('outlook')).toBe('outlook');
    expect(mailProviderFromQueryParam('imap')).toBe('imap');
  });

  it('defaults to gmail for null, empty, or unknown', () => {
    expect(mailProviderFromQueryParam(null)).toBe('gmail');
    expect(mailProviderFromQueryParam(undefined)).toBe('gmail');
    expect(mailProviderFromQueryParam('')).toBe('gmail');
    expect(mailProviderFromQueryParam('yahoo')).toBe('gmail');
  });
});

describe('readProviderQueryFromBrowser', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('reads provider from location.search', () => {
    vi.stubGlobal(
      'window',
      {
        location: { search: '?provider=outlook&x=1' },
      } as Window & typeof globalThis
    );
    expect(readProviderQueryFromBrowser()).toBe('outlook');
  });
});
