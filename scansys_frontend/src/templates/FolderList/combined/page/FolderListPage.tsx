// FolderList page composition (connects functional hook to UI component)
"use client";
import { useFolderListPage } from '../../functional/page/useFolderListPage';
import { FolderListUI } from '../../ui/page/FolderListUI';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { setEmails, setRealTimeEmails, setEmailSource, setIsConnected } from '@/store/mailSlice';
import { useGmailSignalR } from '@/store/features/gmail/gmail.hooks';
import { useOutlookSignalR } from '@/store/features/outlook/outlook.hooks';
import type { MailItem } from '../../functional/types';
import { saveEmailsToLocalStorage } from '@/utils/localStorageHelper';
import { Suspense } from 'react';

export const FolderListPage = () => {
  const dispatch = useAppDispatch();
  const mailState = useAppSelector((state) => state.mail);
  const folderListHandlers = useFolderListPage();

  // Gmail SignalR connection
  useGmailSignalR({
    isRealTimeMode: mailState.isRealTimeMode && mailState.provider === 'gmail',
    onEmailReceived: (email: MailItem) => {
      const updated = [email, ...mailState.emails];
      dispatch(setEmails(updated));
      saveEmailsToLocalStorage('gmailEmails', updated);
      dispatch(setEmailSource('realtime'));
    },
    onConnectionChange: (connected: boolean) => {
      dispatch(setIsConnected(connected));
    },
  });

  // Outlook SignalR connection
  useOutlookSignalR({
    isRealTimeMode: mailState.isRealTimeMode && mailState.provider === 'outlook',
    onEmailReceived: (email: MailItem) => {
      const updated = [email, ...mailState.realTimeEmails];
      dispatch(setRealTimeEmails(updated));
      saveEmailsToLocalStorage('outlookRealTimeEmails', updated);
      dispatch(setEmailSource('realtime'));
    },
    onConnectionChange: (connected: boolean) => {
      dispatch(setIsConnected(connected));
    },
  });

  return (
    <Suspense fallback={<></>}>
      <Suspense>
        <FolderListUI {...folderListHandlers} />
      </Suspense>
    </Suspense>
  );
};
