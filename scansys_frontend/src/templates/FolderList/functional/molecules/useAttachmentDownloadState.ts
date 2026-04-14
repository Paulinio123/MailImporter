'use client';

import { useState, useRef, useCallback } from 'react';

export function useAttachmentDownloadState() {
  const [isDownloading, setIsDownloading] = useState(false);
  const busyRef = useRef(false);

  const runDownload = useCallback(async (fn: () => void | Promise<void>) => {
    if (busyRef.current) return;
    busyRef.current = true;
    setIsDownloading(true);
    try {
      await Promise.resolve(fn());
    } finally {
      busyRef.current = false;
      setIsDownloading(false);
    }
  }, []);

  return { isDownloading, runDownload };
}
