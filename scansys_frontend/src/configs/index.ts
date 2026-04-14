/**
 * Centralized config entry point.
 * Import from here or from specific files (e.g. @/configs/urlConstants).
 */
export const APP_NAME = 'Mail Merger';

export { ROUTES, folderListWithProvider, isRegisterSuccessPath, type RoutePath } from './urlConstants';
export {
  getApiBaseUrl,
  isApiConfigured,
  DEFAULT_TOAST_DURATION_MS,
  TOAST_DURATION_ERROR_MS,
} from './appConfig';
export { default as themeConfig } from './themeConfig';
