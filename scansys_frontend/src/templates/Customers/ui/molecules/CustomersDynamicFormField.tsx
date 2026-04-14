'use client';

import React from 'react';
import { Input } from '@/components/atoms/Input';
import { AppFieldError } from '@/components/feedback';
import type { CustomerFormFieldConfig } from '../../functional/types';

export function getFormValue(form: object, name: string): string {
  const v = (form as Record<string, unknown>)[name];
  return v === undefined || v === null ? '' : String(v);
}

export function CustomersDynamicFormField({
  field,
  value,
  onChange,
  error,
}: {
  field: CustomerFormFieldConfig;
  value: string;
  onChange: (value: string) => void;
  error?: string;
}) {
  return (
    <div>
      <Input
        label={field.label}
        type={field.type}
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder={field.placeholder}
        required={field.required}
        className="border-gray-200"
      />
      <AppFieldError message={error} />
    </div>
  );
}
