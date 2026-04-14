"use client";

import { FormInputField } from '@/components/atoms/FormInputField';
import { AppFieldError } from '@/components/feedback';
import type { OrganizationStepOneFieldConfig } from '../../functional/types';

interface OrganizationFormFieldProps {
  field: OrganizationStepOneFieldConfig;
  value: string;
  error?: string;
  onChange: (value: string) => void;
}

export const OrganizationFormField: React.FC<OrganizationFormFieldProps> = ({
  field,
  value,
  error,
  onChange,
}) => (
  <div>
    <FormInputField
      id={field.id}
      type={field.type}
      label={field.label}
      value={value}
      onChange={onChange}
      placeholder={field.placeholder}
      required={field.required}
      maxLength={field.maxLength}
      inputClassName={error ? 'border-red-300 focus:ring-red-200' : ''}
    />
    <AppFieldError message={error} />
  </div>
);
