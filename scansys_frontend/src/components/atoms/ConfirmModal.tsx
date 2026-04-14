"use client";

import React from "react";
import { Button } from "@/components/atoms/Button";
import { AppModal } from "@/components/atoms/AppModal";

export type ConfirmModalVariant = "danger" | "primary" | "default";

export interface ConfirmModalProps {
  /** Whether the modal is visible. */
  isOpen: boolean;
  /** Called when the overlay or Cancel is clicked. */
  onClose: () => void;
  /** Modal title. */
  title: string;
  /** Optional short subtitle or description below the title. */
  description?: React.ReactNode;
  /** Label for the confirm (action) button. */
  confirmLabel: string;
  /** Label for the cancel button. Default: "Cancel". */
  cancelLabel?: string;
  /** Called when the user clicks the confirm button. Can be async; button shows loading while pending. */
  onConfirm: () => void | Promise<void>;
  /** "danger" for destructive actions (e.g. delete, disable 2FA), "primary" or "default" for neutral. */
  variant?: ConfirmModalVariant;
  /** Optional icon shown next to the title (e.g. trash for delete, shield for 2FA). */
  icon?: React.ReactNode;
}

export const ConfirmModal: React.FC<ConfirmModalProps> = ({
  isOpen,
  onClose,
  title,
  description,
  confirmLabel,
  cancelLabel = "Cancel",
  onConfirm,
  variant = "default",
  icon,
}) => {
  const [isConfirming, setIsConfirming] = React.useState(false);

  const handleConfirm = async () => {
    setIsConfirming(true);
    try {
      await Promise.resolve(onConfirm());
      onClose();
    } finally {
      setIsConfirming(false);
    }
  };

  const confirmVariant = variant === "danger" ? "danger" : "primary";
  const iconColor = variant === "danger" ? "text-red-500" : "text-gray-600";

  return (
    <AppModal
      isOpen={isOpen}
      onClose={onClose}
      closeOnOverlay={!isConfirming}
    >
        <div className="px-6 py-5 border-b border-gray-100 bg-gray-50/50">
          <h2
            id="confirm-modal-title"
            className="text-lg font-semibold text-gray-900 flex items-center gap-2"
          >
            {icon ? <span className={iconColor}>{icon}</span> : null}
            {title}
          </h2>
          {description && (
            <div className="text-sm text-gray-600 mt-1.5">{description}</div>
          )}
        </div>
        <div className="p-6 flex flex-wrap gap-3 justify-end">
          <Button
            type="button"
            variant="outline"
            onClick={onClose}
            disabled={isConfirming}
            label={cancelLabel}
          />
          <Button
            type="button"
            variant={confirmVariant}
            onClick={() => void handleConfirm()}
            disabled={isConfirming}
            label={isConfirming ? "…" : confirmLabel}
          />
        </div>
    </AppModal>
  );
};
