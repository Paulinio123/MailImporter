"use client";

import React from "react";
import type { MailCredentialFieldConfig } from "@/configs/mailIntegrationFields";
import { FormInputField } from "@/components/atoms/FormInputField";
import { FormActions } from "@/templates/Integrations/ui/atoms/FormActions";
import { MailIntegrationModalShell } from "./MailIntegrationModalShell";

export interface MailCredentialIntegrationModalProps {
  fields: readonly MailCredentialFieldConfig[];
  /** Credential object (e.g. Outlook / IMAP) with string values for each `field.key`. */
  credentialValues: object;
  onFieldChange: (
    key: string,
    value: string,
    field: MailCredentialFieldConfig
  ) => void;
  headerIcon: React.ReactNode;
  title: string;
  subtitle: string;
  headerClass: string;
  isLoading: boolean;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  onCancel: () => void;
  submitLabel: string;
  loadingLabel: string;
  accentClass: string;
}

export function MailCredentialIntegrationModal({
  fields,
  credentialValues,
  onFieldChange,
  headerIcon,
  title,
  subtitle,
  headerClass,
  isLoading,
  onSubmit,
  onCancel,
  submitLabel,
  loadingLabel,
  accentClass,
}: MailCredentialIntegrationModalProps) {
  const values = credentialValues as Record<string, unknown>;

  return (
    <MailIntegrationModalShell
      onClose={onCancel}
      headerIcon={headerIcon}
      title={title}
      subtitle={subtitle}
      headerClass={headerClass}
    >
      <form onSubmit={onSubmit}>
        <div className="space-y-4 mb-5">
          {fields.map((field) => (
            <FormInputField
              key={field.id}
              id={field.id}
              label={field.label}
              type={field.type}
              value={
                values[field.key] == null ? "" : String(values[field.key])
              }
              placeholder={field.placeholder}
              required
              onChange={(val) => onFieldChange(field.key, val, field)}
            />
          ))}
        </div>
        <FormActions
          onCancel={onCancel}
          submitLabel={submitLabel}
          loadingLabel={loadingLabel}
          isLoading={isLoading}
          accentClass={accentClass}
        />
      </form>
    </MailIntegrationModalShell>
  );
}
