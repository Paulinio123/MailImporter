"use client";

import type React from "react";

interface AppModalProps {
  isOpen: boolean;
  onClose: () => void;
  children: React.ReactNode;
  closeOnOverlay?: boolean;
  overlayClassName?: string;
  panelClassName?: string;
}

export const AppModal: React.FC<AppModalProps> = ({
  isOpen,
  onClose,
  children,
  closeOnOverlay = true,
  overlayClassName = "",
  panelClassName = "",
}) => {
  if (!isOpen) return null;
  const resolvedPanelClassName = panelClassName || "max-w-md";

  const handleOverlayClick = () => {
    if (closeOnOverlay) onClose();
  };

  return (
    <div
      className={`fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 backdrop-blur-sm ${overlayClassName}`}
      onClick={handleOverlayClick}
      role="dialog"
      aria-modal="true"
    >
      <div
        className={`w-full rounded-2xl bg-white shadow-xl border border-gray-100 overflow-hidden ${resolvedPanelClassName}`}
        onClick={(e) => e.stopPropagation()}
      >
        {children}
      </div>
    </div>
  );
};
