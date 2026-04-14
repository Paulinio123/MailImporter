"use client";

import type {
  OrganizationStepOneFieldKey,
  OrganizationStepOneFormData,
  OrganizationStepOneFormErrors,
  OrganizationStepOneSectionConfig,
} from '../../functional/types';
import { OrganizationFormField } from './OrganizationFormField';

interface OrganizationSectionCardProps {
  section: OrganizationStepOneSectionConfig;
  form: OrganizationStepOneFormData;
  errors: OrganizationStepOneFormErrors;
  onFieldChange: (field: OrganizationStepOneFieldKey, value: string) => void;
  compact?: boolean;
}

export const OrganizationSectionCard: React.FC<OrganizationSectionCardProps> = ({
  section,
  form,
  errors,
  onFieldChange,
  compact = false,
}) => (
  <section
    className={`rounded-2xl border border-gray-200 bg-white ${compact ? "p-4 sm:p-5 shadow-none" : "p-6 sm:p-7 shadow-sm"}`}
  >
    <div className={compact ? "mb-4" : "mb-5"}>
      <h2 className={`${compact ? "text-base" : "text-lg"} font-semibold text-gray-900`}>{section.title}</h2>
      {section.subtitle && <p className="mt-1 text-sm text-gray-500">{section.subtitle}</p>}
    </div>

    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
      {section.fields.map((field) => (
        <div
          key={field.id}
          className={field.key === 'website' || field.key === 'streetAndNumber' ? 'md:col-span-2' : ''}
        >
          <OrganizationFormField
            field={field}
            value={form[field.key] ?? ""}
            error={errors[field.key]}
            onChange={(value) => onFieldChange(field.key, value)}
          />
        </div>
      ))}
    </div>
  </section>
);
