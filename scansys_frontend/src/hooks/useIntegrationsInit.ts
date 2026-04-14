// Hook to initialize integration credentials / connection state on app load
import { useEffect } from 'react';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { setGmailCredentials, setOutlookCredentials } from '@/store/integrationsSlice';
import type { GmailCredentials, OutlookCredentials } from '@/store/integrationsSlice';
import { fetchIntegrationStatusThunk } from '@/store/integrationStatusSlice';
import {
  getGmailConnectedEmailKey,
  getOutlookCredentialsKey,
  getImapMailboxKey,
} from '@/utils/localStorageHelper';

export const useIntegrationsInit = () => {
  const dispatch = useAppDispatch();
   const user = useAppSelector((state) => state.auth.user);
   const isAuthInitialized = useAppSelector((state) => state.auth.isInitialized);

  useEffect(() => {
    // Migrate Gmail credentials from localStorage to Redux (one-time)
    const gmailSaved = localStorage.getItem('gmailCredentials');
    if (gmailSaved) {
      try {
        const parsed = JSON.parse(gmailSaved) as GmailCredentials;
        if (parsed.clientId && parsed.clientSecret && parsed.email) {
          dispatch(setGmailCredentials(parsed));
        }
      } catch (error) {
        console.error('Error loading Gmail credentials:', error);
      }
    }

    // Migrate Outlook credentials from localStorage to Redux (one-time)
    const outlookSaved = localStorage.getItem('outlookCredentials');
    if (outlookSaved) {
      try {
        const parsed = JSON.parse(outlookSaved) as OutlookCredentials;
        if (parsed.clientId && parsed.clientSecret && parsed.tenantId && parsed.userEmail) {
          dispatch(setOutlookCredentials(parsed));
        }
      } catch (error) {
        console.error('Error loading Outlook credentials:', error);
      }
    }
  }, [dispatch]);

  useEffect(() => {
    // Only run after auth is initialized and we have a logged-in user
    if (!isAuthInitialized || !user?.id) return;
    if (typeof window === 'undefined') return;

    const run = async () => {
      try {
        const data = await dispatch(fetchIntegrationStatusThunk()).unwrap();
        const emails = data.emails ?? {};

        // Normalize and sync Gmail connected email to localStorage (per-user key)
        const gmailKey = getGmailConnectedEmailKey(user.id);
        if (data.gmailConnected && emails.gmail) {
          const email = String(emails.gmail).toLowerCase();
          localStorage.setItem(gmailKey, email);
        } else {
          localStorage.removeItem(gmailKey);
        }

        // Normalize and sync Outlook userEmail to localStorage (per-user key, non-sensitive)
        const outlookKey = getOutlookCredentialsKey(user.id);
        if (data.outlookConnected && emails.outlook) {
          const userEmail = String(emails.outlook).toLowerCase();
          localStorage.setItem(outlookKey, JSON.stringify({ userEmail }));
        } else {
          localStorage.removeItem(outlookKey);
        }

        // Normalize and sync IMAP mailbox email to localStorage (per-user key)
        const imapKey = getImapMailboxKey(user.id);
        if (data.imapConnected && emails.imap) {
          const mailboxEmail = String(emails.imap).toLowerCase();
          localStorage.setItem(imapKey, mailboxEmail);
        } else {
          localStorage.removeItem(imapKey);
        }

      } catch {
        // Best-effort only (missing API URL, network, or non-OK status)
      }
    };

    void run();
  }, [isAuthInitialized, user?.id, dispatch]);
};

