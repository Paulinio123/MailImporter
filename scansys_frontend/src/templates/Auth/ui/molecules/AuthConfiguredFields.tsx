"use client";

import type { ChangeEvent } from "react";
import { Input } from "@/components/atoms/Input";
import { AppFieldError } from "@/components/feedback";
import { authInputSurfaceClass } from "../atoms/authFieldClassNames";

export interface AuthFieldConfigLike<K extends string = string> {
  key: K;
  id: string;
  label: string;
  type: string;
  placeholder: string;
}

type ErrorsFor<K extends string> = Partial<Record<K, string | undefined>>;

export function AuthConfiguredFields<K extends string>({
  configs,
  values,
  errors,
  onChange,
  isFieldDisabled,
}: {
  configs: readonly AuthFieldConfigLike<K>[];
  values: Record<K, string>;
  errors: ErrorsFor<K>;
  onChange: (e: ChangeEvent<HTMLInputElement>) => void;
  isFieldDisabled?: (key: K) => boolean;
}) {
  return (
    <>
      {configs.map((field) => (
        <div key={field.id} className="space-y-1">
          <Input
            label={field.label}
            type={field.type}
            name={field.key}
            value={values[field.key]}
            onChange={onChange}
            placeholder={field.placeholder}
            disabled={isFieldDisabled?.(field.key) ?? false}
            className={authInputSurfaceClass(!!errors[field.key])}
          />
          <AppFieldError message={errors[field.key]} className="!mt-0" />
        </div>
      ))}
    </>
  );
}
