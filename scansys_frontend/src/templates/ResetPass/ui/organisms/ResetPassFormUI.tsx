// ResetPass form UI component (pure presentation, receives all data via props)
"use client";
import Link from "next/link";
import type { UseResetPassFormReturn } from "../../functional/types";
import { RESET_PASS_FIELD_CONFIGS } from "@/templates/Auth/configs/authFieldConfigs";
import { ROUTES } from "@/configs/urlConstants";
import { AuthBrandHeader } from "@/templates/Auth/ui/molecules/AuthBrandHeader";
import { AuthConfiguredFields } from "@/templates/Auth/ui/molecules/AuthConfiguredFields";
import { AuthFormFooter } from "@/templates/Auth/ui/molecules/AuthFormFooter";
import { AuthFormLayout } from "@/templates/Auth/ui/organisms/AuthFormLayout";
import { AuthPrimarySubmitButton } from "@/templates/Auth/ui/atoms/AuthPrimarySubmitButton";
import { AuthSuccessBanner } from "@/templates/Auth/ui/atoms/AuthSuccessBanner";

export type ResetPassFormUIProps = Pick<
  UseResetPassFormReturn,
  "formData" | "errors" | "isLoading" | "isSuccess" | "handleChange" | "handleSubmit"
>;

export const ResetPassFormUI = ({
  formData,
  errors,
  isLoading,
  isSuccess,
  handleChange,
  handleSubmit,
}: ResetPassFormUIProps) => {
  return (
    <AuthFormLayout>
      <AuthBrandHeader title="Reset password" subtitle="Enter your new password below." />

      <form onSubmit={handleSubmit} className="space-y-5">
        {isSuccess ? (
          <AuthSuccessBanner message="Password reset successfully. You can now log in." />
        ) : null}

        <AuthConfiguredFields
          configs={RESET_PASS_FIELD_CONFIGS}
          values={formData}
          errors={errors}
          onChange={handleChange}
          isFieldDisabled={() => isSuccess}
        />

        <AuthPrimarySubmitButton
          label={isLoading ? "Resetting..." : "Reset password"}
          disabled={isLoading || isSuccess}
        />

        <AuthFormFooter>
          <Link
            href={ROUTES.LOGIN}
            className="font-semibold text-[var(--brand)] hover:text-[var(--brand-dark)] hover:underline"
          >
            Back to login
          </Link>
        </AuthFormFooter>
      </form>
    </AuthFormLayout>
  );
};
