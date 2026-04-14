'use client';

import { useCallback } from 'react';
import {
  setGmailAccessToken,
  setGmailRefreshToken,
  setGmailTokenExpiry,
} from '@/store/mailSlice';
import type { AppDispatch } from '@/store';
import { getGmailConnectedEmailKey } from '@/utils/localStorageHelper';

/**
 * Gmail access-token refresh + "ensure valid" logic for the folder list page.
 * Keeps Redux mail slice in sync; no UI.
 */
export function useFolderListGmailTokens(
  dispatch: AppDispatch,
  apiBaseUrl: string | null | undefined,
  userId: string | undefined,
  gmailAccessToken: string | undefined,
  gmailTokenExpiry: number | undefined
) {
  const refreshGmailToken = useCallback(async (): Promise<string | null> => {
    if (!userId) return null;

    const emailKey = getGmailConnectedEmailKey(userId);
    const savedConnectedEmail = localStorage.getItem(emailKey);
    const savedCreds = localStorage.getItem('gmailCredentials'); // Legacy, keep for now

    let normalizedEmail = savedConnectedEmail || '';
    if (!normalizedEmail && savedCreds) {
      try {
        const parsed = JSON.parse(savedCreds);
        normalizedEmail = parsed?.email || '';
      } catch (error) {
        console.error('Failed to parse Gmail credentials while determining refresh email:', error);
      }
    }

    normalizedEmail = normalizedEmail.toLowerCase();

    if (!normalizedEmail) {
      console.warn('No Gmail email available for token refresh');
      return null;
    }

    try {
      const response = await fetch(`${apiBaseUrl}/api/GmailAuth/refresh`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'ngrok-skip-browser-warning': 'true',
        },
        body: JSON.stringify({ email: normalizedEmail }),
      });

      if (!response.ok) {
        let errorMessage = 'Failed to refresh token. Please reconnect Gmail.';
        try {
          const errorData = await response.json();
          errorMessage = errorData.message || errorData.error || errorMessage;
        } catch {
          const errorText = await response.text();
          if (errorText) {
            try {
              const parsed = JSON.parse(errorText);
              errorMessage = parsed.message || parsed.error || errorMessage;
            } catch {
              if (errorText.length < 200) {
                errorMessage = errorText;
              }
            }
          }
        }

        if (
          errorMessage.includes('reconnect') ||
          errorMessage.includes('invalid') ||
          errorMessage.includes('expired')
        ) {
          console.warn('Gmail token refresh failed (expected):', errorMessage);
        } else {
          console.error('Failed to refresh Gmail token (unexpected):', errorMessage);
        }

        dispatch(setGmailAccessToken(undefined));
        dispatch(setGmailTokenExpiry(undefined));
        dispatch(setGmailRefreshToken(undefined));
        try {
          const tokenKey = `gmailAccessToken_${userId}`;
          const expiryKey = `gmailTokenExpiry_${userId}`;
          const refreshTokenKey = `gmailRefreshToken_${userId}`;
          localStorage.removeItem(tokenKey);
          localStorage.removeItem(expiryKey);
          localStorage.removeItem(refreshTokenKey);
        } catch {
          // ignore cleanup errors
        }

        return null;
      }

      const data = await response.json();
      if (data?.access_token) {
        const expiresIn = data.expires_in || 3600;
        const expiryTime = Date.now() + expiresIn * 1000;

        dispatch(setGmailAccessToken(data.access_token));
        dispatch(setGmailTokenExpiry(expiryTime));

        return data.access_token;
      }
    } catch (error) {
      console.error('Network error while refreshing Gmail token:', error);
      dispatch(setGmailAccessToken(undefined));
      dispatch(setGmailTokenExpiry(undefined));
      dispatch(setGmailRefreshToken(undefined));
      try {
        const tokenKey = `gmailAccessToken_${userId}`;
        const expiryKey = `gmailTokenExpiry_${userId}`;
        const refreshTokenKey = `gmailRefreshToken_${userId}`;
        localStorage.removeItem(tokenKey);
        localStorage.removeItem(expiryKey);
        localStorage.removeItem(refreshTokenKey);
      } catch {
        // ignore
      }
    }

    return null;
  }, [apiBaseUrl, dispatch, userId]);

  const ensureValidGmailToken = useCallback(async (): Promise<string | null> => {
    if (!userId) return null;

    const accessToken = gmailAccessToken;
    const expiryTime = gmailTokenExpiry ?? 0;

    if (!accessToken) {
      return await refreshGmailToken();
    }

    const timeUntilExpiry = expiryTime - Date.now();
    if (timeUntilExpiry < 300000 || expiryTime === 0) {
      const newToken = await refreshGmailToken();
      if (newToken) {
        return newToken;
      }
      if (timeUntilExpiry > -300000) {
        return accessToken;
      }
      return null;
    }

    return accessToken;
  }, [gmailAccessToken, gmailTokenExpiry, refreshGmailToken, userId]);

  return { refreshGmailToken, ensureValidGmailToken };
}
