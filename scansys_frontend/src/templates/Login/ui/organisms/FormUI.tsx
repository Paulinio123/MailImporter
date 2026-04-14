"use client";

import Link from "next/link";
import { VerificationCodeInput } from "@/components/atoms/VerificationCodeInput";
import { FormData, FormErrors, LoginStep } from "../../functional/constants/types";
import { LOGIN_COPY } from "../../functional/constants/copy";
import { LOGIN_FIELD_CONFIGS } from "@/templates/Auth/configs/authFieldConfigs";
import { ROUTES } from "@/configs/urlConstants";
import { AuthBrandHeader } from "@/templates/Auth/ui/molecules/AuthBrandHeader";
import { AuthCard } from "@/templates/Auth/ui/atoms/AuthCard";
import { AuthConfiguredFields } from "@/templates/Auth/ui/molecules/AuthConfiguredFields";
import { AuthEmailPill } from "@/templates/Auth/ui/atoms/AuthEmailPill";
import { AuthFormFooter } from "@/templates/Auth/ui/molecules/AuthFormFooter";
import { AuthFormLayout } from "@/templates/Auth/ui/organisms/AuthFormLayout";
import { AuthPrimarySubmitButton } from "@/templates/Auth/ui/atoms/AuthPrimarySubmitButton";
import { AuthSuccessBanner } from "@/templates/Auth/ui/atoms/AuthSuccessBanner";

export interface FormUIProps {
  formData: FormData;
  errors: FormErrors;
  isLoading: boolean;
  isSuccess: boolean;
  onInputChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  step: LoginStep;
  twoFactorEmail: string;
  twoFactorCode: string;
  onTwoFactorCodeChange: (code: string) => void;
  onVerify2FA: (e: React.FormEvent) => Promise<void>;
  twoFactorError: string | null;
  isVerifying: boolean;
}

export const FormUI = ({
  formData,
  errors,
  isLoading,
  isSuccess,
  onInputChange,
  onSubmit,
  step,
  twoFactorEmail,
  twoFactorCode,
  onTwoFactorCodeChange,
  onVerify2FA,
  twoFactorError,
  isVerifying,
}: FormUIProps) => {
  const is2FA = step === "2fa";
  const copy = is2FA ? LOGIN_COPY.twoFactor : LOGIN_COPY.credentials;

  return (
    <AuthFormLayout>
      <AuthBrandHeader title={copy.title} subtitle={copy.subtitle} />

      {is2FA ? (
        <AuthCard>
          <form onSubmit={onVerify2FA} className="space-y-6">
            {isSuccess ? (
              <AuthSuccessBanner message={LOGIN_COPY.twoFactor.successMessage} />
            ) : null}
            {twoFactorEmail ? <AuthEmailPill email={twoFactorEmail} /> : null}
            <VerificationCodeInput
              code={twoFactorCode}
              onCodeChange={onTwoFactorCodeChange}
              hasError={!!twoFactorError}
              disabled={isVerifying}
              label={LOGIN_COPY.twoFactor.verificationCodeLabel}
              errorMessage={twoFactorError}
            />
            <AuthPrimarySubmitButton
              label={
                isVerifying
                  ? LOGIN_COPY.twoFactor.verifyingButtonLabel
                  : LOGIN_COPY.twoFactor.verifyButtonLabel
              }
              disabled={isVerifying || twoFactorCode.length !== 6}
              size="lg"
            />
          </form>
        </AuthCard>
      ) : (
        <form onSubmit={onSubmit} className="space-y-5">
          {isSuccess ? (
            <AuthSuccessBanner message={LOGIN_COPY.credentials.successMessage} />
          ) : null}
          <AuthConfiguredFields
            configs={LOGIN_FIELD_CONFIGS}
            values={formData}
            errors={errors}
            onChange={onInputChange}
          />
          <div className="flex items-center justify-end">
            <Link
              href={ROUTES.FORGET_PASS}
              className="text-sm font-medium text-[var(--brand)] hover:text-[var(--brand-dark)] hover:underline"
            >
              Forgot password?
            </Link>
          </div>
          <AuthPrimarySubmitButton
            label={
              isLoading ? LOGIN_COPY.credentials.submittingLabel : LOGIN_COPY.credentials.submitLabel
            }
            disabled={isLoading}
          />
          <AuthFormFooter>
            Don&apos;t have an account?{" "}
            <Link
              href={ROUTES.REGISTER}
              className="font-semibold text-[var(--brand)] hover:text-[var(--brand-dark)] hover:underline"
            >
              Create one
            </Link>
          </AuthFormFooter>
        </form>
      )}
    </AuthFormLayout>
  );
};
