/**
 * Shared footer actions for mail integration modals (Gmail connect, OAuth reconnect, FormActions).
 */

export const MAIL_INTEGRATION_MODAL_CANCEL_ROW_CLASS =
  "flex-1 rounded-xl border border-gray-200 py-2.5 text-sm font-medium text-gray-600 transition-colors hover:bg-gray-50";

/** Cancel in stacked / responsive footers (narrow = full width). */
export const MAIL_INTEGRATION_MODAL_CANCEL_STACKED_CLASS =
  "w-full rounded-xl border border-gray-200 px-6 py-2.5 text-sm font-medium text-gray-600 transition-colors hover:bg-gray-50 sm:flex-1";

export function mailIntegrationModalPrimaryRowClass(accentBg: string): string {
  return `flex-1 rounded-xl py-2.5 text-sm font-medium text-white transition-colors disabled:cursor-not-allowed disabled:opacity-50 flex items-center justify-center gap-2 ${accentBg}`;
}

export function mailIntegrationModalPrimaryStackedClass(accentBg: string): string {
  return `flex w-full items-center justify-center gap-2 rounded-xl px-6 py-2.5 text-sm font-medium text-white transition-colors disabled:opacity-50 sm:flex-1 ${accentBg}`;
}
