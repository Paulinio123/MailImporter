// Utility to safely save data to localStorage with size limits
// 
// Strategy: Store only essential data needed for email list display
// - Email metadata: id, subject, from, receivedAt
// - Attachment metadata: name, size, type (NO base64 content)
// - NO message body (will be fetched on-demand when email is clicked)
// - Limit to 50 most recent emails

import type { MailItem, MailAttachment } from '@/templates/FolderList/functional/types';

const MAX_STORAGE_SIZE = 4.5 * 1024 * 1024; // 4.5MB limit (localStorage is usually 5-10MB)
const MAX_EMAILS_TO_STORE = 50; // Limit number of emails stored

/**
 * Safely save data to localStorage with size checking
 */
export const safeLocalStorageSetItem = (key: string, value: string): boolean => {
  try {
    // Check if the value is too large
    const sizeInBytes = new Blob([value]).size;
    
    if (sizeInBytes > MAX_STORAGE_SIZE) {
      console.warn(`⚠️ Data for key "${key}" is too large (${(sizeInBytes / 1024 / 1024).toFixed(2)}MB). Skipping localStorage save.`);
      return false;
    }
    
    localStorage.setItem(key, value);
    return true;
  } catch (error) {
    if (error instanceof DOMException && error.name === 'QuotaExceededError') {
      console.error('❌ localStorage quota exceeded. Clearing old data...');
      
      // Clear email data to free up space
      clearEmailData();
      
      // Try again after clearing
      try {
        localStorage.setItem(key, value);
        return true;
      } catch (retryError) {
        console.error('❌ Still failed after clearing data:', retryError);
        return false;
      }
    }
    
    console.error('❌ Error saving to localStorage:', error);
    return false;
  }
};

/**
 * Save emails to localStorage with size limits - only essential data
 */
export const saveEmailsToLocalStorage = (key: string, emails: MailItem[]): boolean => {
  try {
    // Limit number of emails to store
    const limitedEmails = emails.slice(0, MAX_EMAILS_TO_STORE);
    
    // Store only essential fields needed for list display
    const essentialData = limitedEmails.map(email => ({
      id: email.id,
      subject: email.subject,
      from: email.from,
      receivedAt: email.receivedAt,
      // Keep only attachment metadata (name, size, count)
      attachments: email.attachments?.map((att: MailAttachment) => ({
        name: att.name || att.filename,
        contentType: att.contentType,
        size: att.size,
      })) || [],
      // Don't store:
      // - message body (can be large)
      // - base64Content (very large)
      // - full attachment data
    }));
    
    const jsonString = JSON.stringify(essentialData);
    const sizeInKB = (new Blob([jsonString]).size / 1024).toFixed(2);
    console.log(`💾 Saving ${essentialData.length} emails to ${key} (${sizeInKB}KB)`);
    
    return safeLocalStorageSetItem(key, jsonString);
  } catch (error) {
    console.error(`❌ Error saving emails to localStorage (key: ${key}):`, error);
    return false;
  }
};

/**
 * Clear email data from localStorage
 */
export const clearEmailData = (): void => {
  const keysToRemove = [
    'gmailEmails',
    'outlookEmails',
    'outlookAllEmails',
    'outlookRealTimeEmails',
    'gmailNextPageToken',
    'imapEmails',
    'imapSelectedFolder',
  ];
  
  keysToRemove.forEach(key => {
    try {
      localStorage.removeItem(key);
      console.log(`🗑️ Cleared ${key} from localStorage`);
    } catch (error) {
      console.warn(`⚠️ Failed to remove ${key}:`, error);
    }
  });
};

/**
 * Get localStorage usage info
 */
export const getLocalStorageUsage = (): { used: number; usedMB: string; percentUsed: string } => {
  let totalSize = 0;
  
  for (const key in localStorage) {
    if (localStorage.hasOwnProperty(key)) {
      totalSize += localStorage[key].length + key.length;
    }
  }
  
  const usedMB = (totalSize / 1024 / 1024).toFixed(2);
  const percentUsed = ((totalSize / MAX_STORAGE_SIZE) * 100).toFixed(1);
  
  return {
    used: totalSize,
    usedMB,
    percentUsed
  };
};

/**
 * User-specific localStorage key helpers for Gmail and Outlook connections
 * These ensure connection data is scoped to the current user
 */
export const getUserScopedKey = (baseKey: string, userId: string | number | undefined | null): string => {
  if (!userId) {
    // Fallback to base key if no userId (shouldn't happen in production)
    console.warn(`⚠️ No userId provided for key "${baseKey}", using base key`);
    return baseKey;
  }
  return `${baseKey}_${userId}`;
};

/**
 * Gmail connection storage helpers
 */
export const GMAIL_CONNECTED_EMAIL_PENDING_KEY = 'gmailConnectedEmailPending';

export const getGmailConnectedEmailKey = (userId: string | number | undefined | null): string => 
  getUserScopedKey('gmailConnectedEmail', userId);

export const getGmailAccessTokenKey = (userId: string | number | undefined | null): string => 
  getUserScopedKey('gmailAccessToken', userId);

export const getGmailTokenExpiryKey = (userId: string | number | undefined | null): string => 
  getUserScopedKey('gmailTokenExpiry', userId);

export const getGmailRefreshTokenKey = (userId: string | number | undefined | null): string => 
  getUserScopedKey('gmailRefreshToken', userId);

/**
 * Outlook connection storage helpers
 */
export const getOutlookCredentialsKey = (userId: string | number | undefined | null): string => 
  getUserScopedKey('outlookCredentials', userId);

/**
 * IMAP mailbox (connected email) storage helper
 */
export const getImapMailboxKey = (userId: string | number | undefined | null): string => 
  getUserScopedKey('imapMailbox', userId);

/**
 * Get current authenticated user id from localStorage auth payload.
 */
export const getStoredAuthUserId = (): string | number | null => {
  if (typeof window === "undefined") {
    return null;
  }

  try {
    const authUserRaw = localStorage.getItem("authUser");
    if (!authUserRaw) return null;
    const authUser = JSON.parse(authUserRaw) as { id?: string | number };
    const id = authUser?.id;
    if (id === undefined || id === null || id === "") return null;
    return id;
  } catch {
    return null;
  }
};

/**
 * Clear all connection data for a specific user
 */
export const clearUserConnectionData = (userId: string | number | undefined | null): void => {
  if (!userId) return;
  
  const keysToRemove = [
    getGmailConnectedEmailKey(userId),
    getGmailAccessTokenKey(userId),
    getGmailTokenExpiryKey(userId),
    getGmailRefreshTokenKey(userId),
    getOutlookCredentialsKey(userId),
    getImapMailboxKey(userId),
    // Also clear legacy keys (for migration)
    'gmailConnectedEmail',
    'gmailAccessToken',
    'gmailTokenExpiry',
    'gmailRefreshToken',
    'outlookCredentials',
    'imapMailbox',
  ];
  
  keysToRemove.forEach(key => {
    try {
      localStorage.removeItem(key);
      console.log(`🗑️ Cleared ${key} from localStorage`);
    } catch (error) {
      console.warn(`⚠️ Failed to remove ${key}:`, error);
    }
  });
};

/**
 * Clear all connection data (for logout)
 */
export const clearAllConnectionData = (): void => {
  // Clear all user-specific keys by pattern
  const keysToRemove: string[] = [];
  
  for (let i = 0; i < localStorage.length; i++) {
    const key = localStorage.key(i);
    if (key && (
      key.startsWith('gmailConnectedEmail_') ||
      key.startsWith('gmailAccessToken_') ||
      key.startsWith('gmailTokenExpiry_') ||
      key.startsWith('gmailRefreshToken_') ||
      key.startsWith('outlookCredentials_') ||
      key.startsWith('imapMailbox_') ||
      key === 'gmailConnectedEmail' ||
      key === 'gmailAccessToken' ||
      key === 'gmailTokenExpiry' ||
      key === 'gmailRefreshToken' ||
      key === 'outlookCredentials' ||
      key === 'imapMailbox'
    )) {
      keysToRemove.push(key);
    }
  }
  
  keysToRemove.forEach(key => {
    try {
      localStorage.removeItem(key);
      console.log(`🗑️ Cleared ${key} from localStorage`);
    } catch (error) {
      console.warn(`⚠️ Failed to remove ${key}:`, error);
    }
  });
};
