'use client';

import { FilterDropdown } from '@/components/molecules/filters/FilterDropdown';
import type { UsePlatformAdministrationSwitchBarReturn } from '../../functional/molecules/usePlatformAdministrationSwitchBar';

export function PlatformAdministrationSwitchBarView({
  vm,
}: {
  vm: UsePlatformAdministrationSwitchBarReturn;
}) {
  return (
    <div className="mb-8 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
      <label className="block text-sm font-semibold text-slate-900" htmlFor="platform-admin-select">
        Active Administration
      </label>
      <p className="mt-1 text-xs text-slate-600">
        Company details, invitations, and email providers apply to the administration selected here.
        Use this before editing mail credentials.
      </p>
      <div id="platform-admin-select" className="mt-3 w-full max-w-md">
        <FilterDropdown
          value={vm.value}
          options={vm.options}
          disabled={vm.disabled}
          onChange={(nextValue) => void vm.onSelect(nextValue)}
        />
      </div>
    </div>
  );
}
