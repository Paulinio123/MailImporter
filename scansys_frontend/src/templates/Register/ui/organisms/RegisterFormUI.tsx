// Register form UI component (Pure presentation, receives all data via props)
"use client";
import Link from "next/link";
import type { UseRegisterFormReturn } from "../../functional/types";
import { REGISTER_FIELD_CONFIGS } from "@/templates/Auth/configs/authFieldConfigs";
import { ROUTES } from "@/configs/urlConstants";
import { AuthBrandHeader } from "@/templates/Auth/ui/molecules/AuthBrandHeader";
import { AuthConfiguredFields } from "@/templates/Auth/ui/molecules/AuthConfiguredFields";
import { AuthFormFooter } from "@/templates/Auth/ui/molecules/AuthFormFooter";
import { AuthFormLayout } from "@/templates/Auth/ui/organisms/AuthFormLayout";
import { AuthInfoBanner } from "@/templates/Auth/ui/atoms/AuthInfoBanner";
import { AuthPrimarySubmitButton } from "@/templates/Auth/ui/atoms/AuthPrimarySubmitButton";
import { AuthSuccessBanner } from "@/templates/Auth/ui/atoms/AuthSuccessBanner";

export type RegisterFormUIProps = Pick<
  UseRegisterFormReturn,
  "formData" | "errors" | "isLoading" | "isSuccess" | "isInvitationContext" | "handleChange" | "handleSubmit"
>;

export const RegisterFormUI = ({
  formData,
  errors,
  isLoading,
  isSuccess,
  isInvitationContext,
  handleChange,
  handleSubmit,
}: RegisterFormUIProps) => {
  return (
    <AuthFormLayout>
      <AuthBrandHeader
        className="mb-8"
        title="Create your account"
        subtitle="Start managing your emails with Mail Merger"
      />

      <form onSubmit={handleSubmit} className="space-y-5">
        {isSuccess ? (
          <AuthSuccessBanner message="Registration successful! Redirecting to login..." />
        ) : null}

        {isInvitationContext ? (
          <AuthInfoBanner message="Invitation detected. Email and company are filled from your organization invite." />
        ) : null}

        <AuthConfiguredFields
          configs={REGISTER_FIELD_CONFIGS}
          values={formData}
          errors={errors}
          onChange={handleChange}
          isFieldDisabled={(key) =>
            isInvitationContext && (key === "company" || key === "email")
          }
        />

        <AuthPrimarySubmitButton
          label={isLoading ? "Creating account..." : "Create account"}
          disabled={isLoading}
        />

        <AuthFormFooter>
          Already have an account?{" "}
          <Link
            href={ROUTES.LOGIN}
            className="font-semibold text-[var(--brand)] hover:text-[var(--brand-dark)] hover:underline"
          >
            Sign in
          </Link>
        </AuthFormFooter>
      </form>
    </AuthFormLayout>
  );
};
