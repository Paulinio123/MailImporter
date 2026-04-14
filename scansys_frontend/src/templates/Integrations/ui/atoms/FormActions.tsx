"use client";
import React from 'react';
import { FiCheck } from 'react-icons/fi';
import {
  MAIL_INTEGRATION_MODAL_CANCEL_ROW_CLASS,
  MAIL_INTEGRATION_MODAL_CANCEL_STACKED_CLASS,
  mailIntegrationModalPrimaryRowClass,
  mailIntegrationModalPrimaryStackedClass,
} from '@/components/molecules/MailIntegrationModals/mailModalActionClasses';

export interface FormActionsProps {
  onCancel: () => void;
  submitLabel: string;
  loadingLabel: string;
  isLoading: boolean;
  accentClass: string;
  /** When set, shown before the label instead of the default check icon. */
  submitIcon?: React.ReactNode;
  /** Narrow screens: full-width stack; `sm+`: row (e.g. reconnect OAuth modal). */
  variant?: 'row' | 'stacked';
}

export const FormActions: React.FC<FormActionsProps> = ({
  onCancel,
  submitLabel,
  loadingLabel,
  isLoading,
  accentClass,
  submitIcon,
  variant = 'row',
}) => {
  const stacked = variant === 'stacked';
  return (
    <div
      className={
        stacked
          ? 'flex flex-col justify-center gap-3 sm:flex-row'
          : 'flex gap-3 pt-2'
      }
    >
      <button
        type="button"
        onClick={onCancel}
        className={
          stacked
            ? MAIL_INTEGRATION_MODAL_CANCEL_STACKED_CLASS
            : MAIL_INTEGRATION_MODAL_CANCEL_ROW_CLASS
        }
      >
        Cancel
      </button>
      <button
        type="submit"
        disabled={isLoading}
        className={
          stacked
            ? mailIntegrationModalPrimaryStackedClass(accentClass)
            : mailIntegrationModalPrimaryRowClass(`${accentClass} text-white`)
        }
      >
        {isLoading ? (
          loadingLabel
        ) : (
          <>
            {submitIcon ?? <FiCheck size={14} />}
            {submitLabel}
          </>
        )}
      </button>
    </div>
  );
};
