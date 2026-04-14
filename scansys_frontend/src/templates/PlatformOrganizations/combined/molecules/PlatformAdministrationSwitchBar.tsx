'use client';

import { usePlatformAdministrationSwitchBar } from '../../functional/molecules/usePlatformAdministrationSwitchBar';
import { PlatformAdministrationSwitchBarView } from '../../ui/molecules/PlatformAdministrationSwitchBarView';

export function PlatformAdministrationSwitchBar() {
  const vm = usePlatformAdministrationSwitchBar();
  if (!vm) return null;
  return <PlatformAdministrationSwitchBarView vm={vm} />;
}
