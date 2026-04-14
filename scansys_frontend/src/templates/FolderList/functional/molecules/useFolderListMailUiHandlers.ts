'use client';

import { useCallback } from 'react';
import { toast } from 'react-hot-toast';
import type { AppDispatch } from '@/store';
import {
  setEmails,
  setIsRealTimeMode,
  setEmailSource,
  setRealTimeEmails,
  setSelectedEmail,
} from '@/store/mailSlice';
import { startGmailOAuth } from '@/services/gmailIntegration';
import type { MailItem, Provider } from '../types';

export interface UseFolderListMailUiHandlersReturn {
  handleRealTimeMode: () => void;
  handleStopRealTime: () => void;
  handleEmailClick: (email: MailItem | null) => void;
  handleGmailConnect: () => Promise<void>;
  handleGmailModalCancel: () => void;
}

export function useFolderListMailUiHandlers(
  dispatch: AppDispatch,
  mailProvider: Provider,
  setIsGmailConnecting: (v: boolean) => void,
  setShowGmailModal: (v: boolean) => void
): UseFolderListMailUiHandlersReturn {
  const handleRealTimeMode = useCallback(() => {
    dispatch(setIsRealTimeMode(true));
    dispatch(setEmailSource('realtime'));
    if (mailProvider === 'outlook') {
      dispatch(setRealTimeEmails([]));
    } else {
      dispatch(setEmails([]));
    }
    toast.success('Real-time mode activated. Waiting for emails...', { duration: 2000 });
  }, [dispatch, mailProvider]);

  const handleStopRealTime = useCallback(() => {
    dispatch(setIsRealTimeMode(false));
    dispatch(setEmailSource('none'));
    if (mailProvider === 'outlook') {
      dispatch(setRealTimeEmails([]));
    }
    toast.success('Real-time mode stopped', { duration: 2000 });
  }, [dispatch, mailProvider]);

  const handleEmailClick = (email: MailItem | null) => {
    if (email && email.id) {
      dispatch(setSelectedEmail(email));
    } else {
      dispatch(setSelectedEmail(null));
    }
  };

  const handleGmailConnect = useCallback(async () => {
    setIsGmailConnecting(true);
    try {
      await startGmailOAuth();
    } finally {
      setIsGmailConnecting(false);
    }
  }, [setIsGmailConnecting]);

  const handleGmailModalCancel = useCallback(() => {
    setIsGmailConnecting(false);
    setShowGmailModal(false);
  }, [setIsGmailConnecting, setShowGmailModal]);

  return {
    handleRealTimeMode,
    handleStopRealTime,
    handleEmailClick,
    handleGmailConnect,
    handleGmailModalCancel,
  };
}
