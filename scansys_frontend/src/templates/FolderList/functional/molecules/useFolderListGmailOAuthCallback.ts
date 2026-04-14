'use client';

import { useEffect, type MutableRefObject } from 'react';
import { toast } from 'react-hot-toast';
import {
  setGmailAccessToken,
  setGmailTokenExpiry,
  setProvider,
} from '@/store/mailSlice';
import type { AppDispatch } from '@/store';
import { fetchIntegrationStatusThunk } from '@/store/integrationStatusSlice';
import {
  getGmailConnectedEmailKey,
  GMAIL_CONNECTED_EMAIL_PENDING_KEY,
} from '@/utils/localStorageHelper';

export interface UseFolderListGmailOAuthCallbackParams {
  apiBaseUrl: string | null | undefined;
  dispatch: AppDispatch;
  userId: string | undefined;
  processedOAuthCodeRef: MutableRefObject<string | null>;
  setMailboxUserEmail: (email: string) => void;
  setShowMailboxFolderSettingsModal: (open: boolean) => void;
  handleGetGmailFolders: () => Promise<void>;
  /** Preserves original effect dependency list (integration status emails). */
  imapIntegrationEmail: string | null;
  outlookIntegrationEmail: string | null;
}

/**
 * Handles Gmail OAuth redirect: exchange `code`, update Redux + localStorage, open folder settings.
 */
export function useFolderListGmailOAuthCallback({
  apiBaseUrl,
  dispatch,
  userId,
  processedOAuthCodeRef,
  setMailboxUserEmail,
  setShowMailboxFolderSettingsModal,
  handleGetGmailFolders,
  imapIntegrationEmail,
  outlookIntegrationEmail,
}: UseFolderListGmailOAuthCallbackParams): void {
  useEffect(() => {
    const urlParams = new URLSearchParams(window.location.search);
    const code = urlParams.get('code');
    const state = urlParams.get('state');
    const error = urlParams.get('error');

    if (!code && !error) {
      const currentProvider = urlParams.get('provider');
      if (currentProvider) {
        const cleanUrl = window.location.pathname + `?provider=${currentProvider}`;
        if (window.location.search !== `?provider=${currentProvider}`) {
          window.history.replaceState({}, document.title, cleanUrl);
        }
      }
      return;
    }

    if (error) {
      toast.error(`Gmail connection failed: ${error}`);
      const currentProvider = urlParams.get('provider') || 'gmail';
      window.history.replaceState(
        {},
        document.title,
        window.location.pathname + `?provider=${currentProvider}`
      );
      return;
    }

    if (!code) return;

    if (processedOAuthCodeRef.current === code) {
      window.history.replaceState({}, document.title, window.location.pathname + '?provider=gmail');
      return;
    }

    processedOAuthCodeRef.current = code;

    const runCallbackExchange = async () => {
      try {
        const callbackUrl = `${apiBaseUrl}/api/GmailAuth/callback?code=${encodeURIComponent(code)}&state=${encodeURIComponent(state || '')}`;
        const res = await fetch(callbackUrl, {
          method: 'GET',
          headers: {
            'Content-Type': 'application/json',
            'ngrok-skip-browser-warning': 'true',
          },
        });

        const contentType = res.headers.get('content-type');
        const isJson = contentType?.toLowerCase().includes('application/json');
        const rawBody = await res.text();

        if (!res.ok) {
          processedOAuthCodeRef.current = null;

          if (isJson) {
            try {
              const errBody = JSON.parse(rawBody);
              const errorMsg =
                errBody?.message ||
                errBody?.error_description ||
                `Failed to exchange Gmail auth code (status ${res.status}).`;

              if (
                errBody?.error === 'invalid_grant' &&
                errBody?.error_description?.includes('Bad Request')
              ) {
                console.warn(
                  'OAuth code already used or expired. This is normal if you refreshed the page.'
                );
                window.history.replaceState({}, document.title, window.location.pathname + '?provider=gmail');
                return;
              }

              throw new Error(errorMsg);
            } catch {
              throw new Error(`Failed to exchange Gmail auth code (status ${res.status}).`);
            }
          }

          const fallbackMessage =
            rawBody?.trim()?.length > 0
              ? rawBody.trim()
              : `Failed to exchange Gmail auth code (status ${res.status}).`;
          throw new Error(fallbackMessage);
        }

        if (!isJson) {
          console.warn('Gmail callback succeeded but returned non-JSON payload. Using raw body.');
        }

        const data = isJson ? JSON.parse(rawBody) : {};
        if (data?.access_token) {
          const expiresIn = data.expires_in || 3600;
          const expiryTime = Date.now() + expiresIn * 1000;

          dispatch(setGmailAccessToken(data.access_token));
          dispatch(setGmailTokenExpiry(expiryTime));

          const connectedEmail = (data.userEmail || '').toString().toLowerCase();
          if (connectedEmail) {
            if (userId) {
              const emailKey = getGmailConnectedEmailKey(userId);
              localStorage.setItem(emailKey, connectedEmail);
              console.log('✅ Gmail connected email saved:', connectedEmail);
            } else {
              localStorage.setItem(GMAIL_CONNECTED_EMAIL_PENDING_KEY, connectedEmail);
              console.log('✅ Gmail connected email saved (pending for user):', connectedEmail);
            }
            setMailboxUserEmail(connectedEmail);
            await dispatch(fetchIntegrationStatusThunk()).unwrap();
          } else {
            console.warn('⚠️ Backend did not return userEmail in OAuth callback response');
            toast.error('Connected but email not found. Please reconnect.');
          }

          dispatch(setProvider('gmail'));
          const newUrl = window.location.pathname + '?provider=gmail&showFolderSettings=1';
          window.history.replaceState({}, document.title, newUrl);
          setShowMailboxFolderSettingsModal(true);

          toast.success('Gmail connected successfully!', { duration: 2000 });

          setTimeout(() => {
            void handleGetGmailFolders();
          }, 100);
        } else {
          throw new Error('Gmail callback did not return an access token.');
        }
      } catch (err: unknown) {
        console.error('Error during Gmail callback exchange:', err);
        const errorMessage = (err as Error)?.message || 'Failed to connect Gmail account.';

        if (!errorMessage.includes('invalid_grant') && !errorMessage.includes('already used')) {
          toast.error(errorMessage);
        }

        window.history.replaceState({}, document.title, window.location.pathname + '?provider=gmail');
      }
    };

    void runCallbackExchange();
  }, [
    apiBaseUrl,
    dispatch,
    handleGetGmailFolders,
    userId,
    imapIntegrationEmail,
    outlookIntegrationEmail,
    processedOAuthCodeRef,
    setMailboxUserEmail,
    setShowMailboxFolderSettingsModal,
  ]);
}
