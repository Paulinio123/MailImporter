"use client";

import { usePlatformOrganizationsListPage } from "../../functional/page/usePlatformOrganizationsListPage";
import { PlatformOrganizationsListView } from "../../ui/page/PlatformOrganizationsListView";

export function PlatformOrganizationsListPage() {
  const props = usePlatformOrganizationsListPage();
  return <PlatformOrganizationsListView {...props} />;
}

