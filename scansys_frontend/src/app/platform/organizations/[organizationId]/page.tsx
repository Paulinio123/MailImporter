"use client";

import { useParams } from "next/navigation";
import { AppPageNotFound } from "@/components/feedback";
import { ROUTES } from "@/configs/urlConstants";
import { PlatformOrganizationDetailPage } from "@/templates/PlatformOrganizations/combined/page/PlatformOrganizationDetailPage";

export default function PlatformOrganizationDetailRoutePage() {
  const params = useParams();
  const organizationId = typeof params?.organizationId === "string" ? params.organizationId : "";

  if (!organizationId) {
    return (
      <div className="min-h-screen bg-slate-50">
        <AppPageNotFound
          title="Invalid organization"
          description="This organization link is missing or invalid."
          homeHref={ROUTES.PLATFORM_ORGANIZATIONS}
          homeLabel="All Organizations"
        />
      </div>
    );
  }

  return <PlatformOrganizationDetailPage organizationId={organizationId} />;
}
