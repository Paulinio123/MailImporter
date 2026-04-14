"use client";

import { useOrganizationSettingsPage } from '../../functional/page/useOrganizationSettingsPage';
import { OrganizationSettingsUI } from '../../ui/page/OrganizationSettingsUI';

export const OrganizationSettingsPage = () => {
  const props = useOrganizationSettingsPage();
  return <OrganizationSettingsUI {...props} />;
};
