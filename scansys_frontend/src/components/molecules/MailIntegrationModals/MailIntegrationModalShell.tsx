"use client";

import React from "react";
import { AppModal } from "@/components/atoms/AppModal";
import { ModalHeader } from "@/templates/Integrations/ui/atoms/ModalOverlay";

export interface MailIntegrationModalShellProps {
  onClose: () => void;
  headerIcon: React.ReactNode;
  title: string;
  subtitle: string;
  headerClass: string;
  children: React.ReactNode;
}

export function MailIntegrationModalShell({
  onClose,
  headerIcon,
  title,
  subtitle,
  headerClass,
  children,
}: MailIntegrationModalShellProps) {
  return (
    <AppModal isOpen onClose={onClose} closeOnOverlay={false}>
      <ModalHeader
        icon={headerIcon}
        title={title}
        subtitle={subtitle}
        onClose={onClose}
        headerClass={headerClass}
      />
      <div className="px-6 py-6">{children}</div>
    </AppModal>
  );
}
