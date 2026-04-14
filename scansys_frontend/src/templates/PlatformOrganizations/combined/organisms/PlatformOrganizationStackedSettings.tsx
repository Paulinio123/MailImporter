'use client';

import { useOrganizationSettingsPage } from '@/templates/OrganizationSettings/functional/page/useOrganizationSettingsPage';
import { OrganizationSettingsUI } from '@/templates/OrganizationSettings/ui/page/OrganizationSettingsUI';

/** Inline organization management for platform admins (general, users, email on one page). */
export function PlatformOrganizationStackedSettings() {
  const props = useOrganizationSettingsPage({ stackedLayout: true });
  return <OrganizationSettingsUI {...props} layoutMode="stacked" />;
}
