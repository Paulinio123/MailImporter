export interface AdministrationListItemLike {
  name?: string;
  companyName?: string;
  administrationNumber?: string;
  id: number;
}

export function administrationLabel(item: AdministrationListItemLike): string {
  return (
    item.name?.trim() ||
    item.companyName?.trim() ||
    item.administrationNumber?.trim() ||
    `Administration ${item.id}`
  );
}

export function buildAdministrationDropdownOptions(
  sorted: AdministrationListItemLike[]
): { value: string; label: string }[] {
  const countByBase = new Map<string, number>();
  for (const a of sorted) {
    const base = administrationLabel(a);
    countByBase.set(base, (countByBase.get(base) ?? 0) + 1);
  }
  return sorted.map((a) => {
    const base = administrationLabel(a);
    const needsDisambiguation = (countByBase.get(base) ?? 0) > 1;
    return {
      value: String(a.id),
      label: needsDisambiguation ? `${base} (#${a.id})` : base,
    };
  });
}
