// ResetPass page composition
"use client";
import { Suspense } from "react";
import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { AppPageLoading } from "@/components/feedback";
import { AuthBrandHeader } from "@/templates/Auth/ui/molecules/AuthBrandHeader";
import { AuthFormLayout } from "@/templates/Auth/ui/organisms/AuthFormLayout";
import { AuthMarketingSplitLayout } from "@/templates/Auth/ui/organisms/AuthMarketingSplitLayout";
import { ResetPassFormContainer } from "../organisms/ResetPassFormContainer";
import { ROUTES } from "@/configs/urlConstants";

function ResetPassContent() {
  const searchParams = useSearchParams();
  const token = searchParams.get("token");

  if (!token?.trim()) {
    return (
      <AuthMarketingSplitLayout>
        <AuthFormLayout>
          <AuthBrandHeader
            title="Invalid reset link"
            subtitle="This link is missing or invalid. Please request a new password reset from the login page."
          />
          <div className="text-center">
            <Link
              href={ROUTES.LOGIN}
              className="inline-block font-semibold text-[var(--brand)] hover:text-[var(--brand-dark)] hover:underline"
            >
              Back to login
            </Link>
          </div>
        </AuthFormLayout>
      </AuthMarketingSplitLayout>
    );
  }

  return (
    <AuthMarketingSplitLayout>
      <ResetPassFormContainer />
    </AuthMarketingSplitLayout>
  );
}

export const ResetPassPage = () => {
  return (
    <Suspense fallback={<AppPageLoading message="Loading…" />}>
      <ResetPassContent />
    </Suspense>
  );
};
