"use client";

import { Suspense, useEffect, useMemo, useState } from "react";
import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { API_URL_NOT_CONFIGURED_MESSAGE, getOptionalApiBaseUrl } from "@/configs/appConfig";
import { AppInlineError, AppPageLoading } from "@/components/feedback";
import { authErrorMessageFromBody } from "@/libs/utils/authFormApi";
import { jsonHeaders } from "@/libs/utils/apiHeaders";
import { ROUTES } from "@/configs/urlConstants";
import { fetchInvitationPreviewApi } from "@/store/features/organizationSettings/organizationSettingsApi";

const PENDING_INVITATION_TOKEN_KEY = "pendingInvitationToken";

const AcceptInvitationContent = () => {
  const router = useRouter();
  const searchParams = useSearchParams();
  const [error, setError] = useState<string | null>(null);
  const [status, setStatus] = useState<"idle" | "processing" | "done">("idle");

  const token = useMemo(() => searchParams.get("token")?.trim() ?? "", [searchParams]);

  useEffect(() => {
    const run = async () => {
      if (!token) {
        setError("Invitation token is missing.");
        return;
      }

      // Preserve token for post-login auto-accept if user is not authenticated.
      sessionStorage.setItem(PENDING_INVITATION_TOKEN_KEY, token);
      setStatus("processing");

      const apiBaseUrl = getOptionalApiBaseUrl();
      if (!apiBaseUrl) {
        setError(API_URL_NOT_CONFIGURED_MESSAGE);
        setStatus("done");
        return;
      }

      const redirectToAuthFlow = async () => {
        setStatus("done");
        let target = `${ROUTES.LOGIN}?invitationToken=${encodeURIComponent(token)}`;
        try {
          const preview = await fetchInvitationPreviewApi(token);
          const query = new URLSearchParams({
            invitationToken: token,
            email: preview.inviteeEmail ?? "",
            companyName: preview.companyName ?? "",
          });
          target = `${ROUTES.REGISTER}?${query.toString()}`;
        } catch {
          // If preview fails we still keep login fallback.
        }
        router.replace(target);
      };

      // Try immediate accept for already authenticated users.
      const response = await fetch(`${apiBaseUrl}/api/organization/invitations/accept`, {
        method: "POST",
        headers: jsonHeaders(),
        credentials: "include",
        body: JSON.stringify({ token }),
      });

      if (response.ok) {
        sessionStorage.removeItem(PENDING_INVITATION_TOKEN_KEY);
        setStatus("done");
        router.replace(ROUTES.DASHBOARD);
        return;
      }

      // If not authenticated, continue to login with token in query.
      if (response.status === 401 || response.status === 403) {
        await redirectToAuthFlow();
        return;
      }

      const payload = (await response.json().catch(() => ({}))) as Record<string, unknown>;
      const message = (typeof payload.message === "string" ? payload.message : "").toLowerCase();
      const code = (typeof payload.error === "string" ? payload.error : "").toLowerCase();
      const isInviteEmailMismatch =
        response.status === 400 &&
        (message.includes("email does not match") ||
          message.includes("signed-in user") ||
          code.includes("acceptinvitationfailed"));

      if (isInviteEmailMismatch) {
        await redirectToAuthFlow();
        return;
      }

      setError(authErrorMessageFromBody(payload, "Could not accept invitation."));
      setStatus("done");
    };

    void run();
  }, [router, token]);

  return (
    <main className="mx-auto flex min-h-screen w-full max-w-xl flex-col items-center justify-center px-6 text-center">
      <h1 className="text-2xl font-semibold text-gray-900">Accept Invitation</h1>
      {status === "processing" && <p className="mt-3 text-gray-600">Processing your invitation...</p>}
      {error ? (
        <div className="mt-6 w-full max-w-md text-left">
          <AppInlineError message={error} />
          <Link
            className="mt-5 inline-block text-sm font-medium text-[var(--brand)] hover:underline"
            href={ROUTES.LOGIN}
          >
            Continue to login
          </Link>
        </div>
      ) : null}
    </main>
  );
};

export default function AcceptInvitationPage() {
  return (
    <Suspense
      fallback={
        <AppPageLoading
          variant="narrow"
          title="Accept Invitation"
          message="Loading invitation…"
        />
      }
    >
      <AcceptInvitationContent />
    </Suspense>
  );
}
