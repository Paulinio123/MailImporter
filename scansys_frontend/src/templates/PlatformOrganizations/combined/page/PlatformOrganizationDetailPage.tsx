'use client';

import { AppPageLoading } from '@/components/feedback';
import { usePlatformOrganizationDetailPage } from '../../functional/page/usePlatformOrganizationDetailPage';
import { PlatformOrganizationDetailView } from '../../ui/page/PlatformOrganizationDetailView';

export function PlatformOrganizationDetailPage({ organizationId }: { organizationId: string }) {
  const p = usePlatformOrganizationDetailPage(organizationId);

  // Gate the detail UI until we know the user is a super-admin (see `showAccessLoading` on hook state).
  if (p.showAccessLoading) {
    return <AppPageLoading message="Checking access…" />;
  }

  return <PlatformOrganizationDetailView p={p} />;
}
