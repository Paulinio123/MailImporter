"use client";

import type {
  OrganizationStepOneFieldKey,
  OrganizationStepOneFormData,
  OrganizationStepOneFormErrors,
  OrganizationStepOneSectionConfig,
} from "../../functional/types";
import { OrganizationSectionCard } from "../atoms/OrganizationSectionCard";

interface OrganizationSettingsFormProps {
  sections: OrganizationStepOneSectionConfig[];
  form: OrganizationStepOneFormData;
  errors: OrganizationStepOneFormErrors;
  onFieldChange: (field: OrganizationStepOneFieldKey, value: string) => void;
  compact?: boolean;
}

export const OrganizationSettingsForm: React.FC<OrganizationSettingsFormProps> = ({
  sections,
  form,
  errors,
  onFieldChange,
  compact = false,
}) => {
  return (
    <div className={compact ? "space-y-4" : "space-y-5"}>
      {sections.map((section) => (
        <OrganizationSectionCard
          key={section.id}
          section={section}
          form={form}
          errors={errors}
          onFieldChange={onFieldChange}
          compact={compact}
        />
      ))}
    </div>
  );
};
