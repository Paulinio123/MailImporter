'use client';

import { useState, useCallback } from 'react';

const COPY_RESET_MS = 2000;

export function useSecretCopyFeedback(secretBase32: string) {
  const [copied, setCopied] = useState(false);

  const handleCopyKey = useCallback(async () => {
    try {
      await navigator.clipboard.writeText(secretBase32);
      setCopied(true);
      setTimeout(() => setCopied(false), COPY_RESET_MS);
    } catch {
      setCopied(false);
    }
  }, [secretBase32]);

  return { copied, handleCopyKey };
}
