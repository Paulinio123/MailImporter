"use client";

import { Suspense } from "react";
import { AppPageLoading } from "@/components/feedback";
import { OrganizationSettingsPage as OrganizationSettingsPageComponent } from "@/templates/OrganizationSettings/combined/page/OrganizationSettingsPage";

export default function OrganizationSettingsRoutePage() {
  return (
    <Suspense
      fallback={<AppPageLoading message="Loading organization settings…" />}
    >
      <OrganizationSettingsPageComponent />
    </Suspense>
  );
}
