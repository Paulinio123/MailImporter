'use client';

import { AppModal } from '@/components/atoms/AppModal';
import { Button, type ButtonProps } from '@/components/atoms/Button';

export type OrganizationConfirmModalProps = {
  isOpen: boolean;
  busy: boolean;
  title: string;
  description: string;
  onDismiss: () => void;
  onConfirm: () => Promise<void>;
  confirmVariant: Extract<NonNullable<ButtonProps['variant']>, 'danger' | 'primary'>;
  confirmLabel: string;
};

export function OrganizationConfirmModal({
  isOpen,
  busy,
  title,
  description,
  onDismiss,
  onConfirm,
  confirmVariant,
  confirmLabel,
}: OrganizationConfirmModalProps) {
  return (
    <AppModal isOpen={isOpen} onClose={() => !busy && onDismiss()}>
      <div className="border-b border-slate-100 px-6 py-4">
        <h2 className="text-lg font-semibold text-slate-900">{title}</h2>
        <p className="mt-1 text-sm text-slate-600">{description}</p>
      </div>
      <div className="flex justify-end gap-2 px-6 py-4">
        <Button type="button" variant="outline" onClick={onDismiss} disabled={busy}>
          Cancel
        </Button>
        <Button
          type="button"
          variant={confirmVariant}
          onClick={() => void onConfirm()}
          disabled={busy}
        >
          {busy ? 'Working…' : confirmLabel}
        </Button>
      </div>
    </AppModal>
  );
}
