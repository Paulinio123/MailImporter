"use client";
import React from "react";
import { AppModal } from "@/components/atoms/AppModal";

export type ModalProps = {
  isOpen: boolean;
  onClose: () => void;
  title: string;
  subtitle?: string;
  icon?: React.ReactNode;
  headerBgClassName?: string;
  children: React.ReactNode;
};

export const Modal: React.FC<ModalProps> = ({
  isOpen,
  onClose,
  title,
  subtitle,
  icon,
  headerBgClassName,
  children,
}) => {
  return (
    <AppModal isOpen={isOpen} onClose={onClose}>
      <div
        className={
          headerBgClassName ??
          "px-6 py-5 border-b border-gray-100 bg-gray-50/50"
        }
      >
        <h2 className="text-lg font-semibold text-gray-900 flex items-center gap-2">
          {icon}
          {title}
        </h2>
        {subtitle && <p className="text-sm text-gray-500 mt-0.5">{subtitle}</p>}
      </div>
      {children}
    </AppModal>
  );
};

