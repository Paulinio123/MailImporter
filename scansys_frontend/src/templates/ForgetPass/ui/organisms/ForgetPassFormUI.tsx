// ForgetPass form UI component (pure presentation, receives all data via props)
"use client";
import Link from "next/link";
import type { UseForgetPassFormReturn } from "../../functional/types";
import { FORGET_PASS_FIELD_CONFIGS } from "@/templates/Auth/configs/authFieldConfigs";
import { ROUTES } from "@/configs/urlConstants";
import { AuthBrandHeader } from "@/templates/Auth/ui/molecules/AuthBrandHeader";
import { AuthConfiguredFields } from "@/templates/Auth/ui/molecules/AuthConfiguredFields";
import { AuthFormFooter } from "@/templates/Auth/ui/molecules/AuthFormFooter";
import { AuthFormLayout } from "@/templates/Auth/ui/organisms/AuthFormLayout";
import { AuthPrimarySubmitButton } from "@/templates/Auth/ui/atoms/AuthPrimarySubmitButton";
import { AuthSuccessBanner } from "@/templates/Auth/ui/atoms/AuthSuccessBanner";

export type ForgetPassFormUIProps = Pick<
  UseForgetPassFormReturn,
  "formData" | "errors" | "isLoading" | "isSuccess" | "handleChange" | "handleSubmit"
>;

export const ForgetPassFormUI = ({
  formData,
  errors,
  isLoading,
  isSuccess,
  handleChange,
  handleSubmit,
}: ForgetPassFormUIProps) => {
  return (
    <AuthFormLayout>
      <AuthBrandHeader
        title="Forgot password"
        subtitle="Enter your email and we'll send you a link to reset your password."
      />

      <form onSubmit={handleSubmit} className="space-y-5">
        {isSuccess ? (
          <AuthSuccessBanner message="Check your email for reset instructions." />
        ) : null}

        <AuthConfiguredFields
          configs={FORGET_PASS_FIELD_CONFIGS}
          values={formData}
          errors={errors}
          onChange={handleChange}
          isFieldDisabled={() => isSuccess}
        />

        <AuthPrimarySubmitButton
          label={isLoading ? "Sending..." : "Send reset link"}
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
