'use client';

import { useOrganizationEmailSettingsStep } from '@/templates/OrganizationSettings/functional/molecules/useOrganizationEmailSettingsStep';
import { OrganizationEmailSettingsStepView } from '@/templates/OrganizationSettings/ui/molecules/OrganizationEmailSettingsStepView';

export function OrganizationEmailSettingsStep() {
  const props = useOrganizationEmailSettingsStep();
  return <OrganizationEmailSettingsStepView {...props} />;
}
