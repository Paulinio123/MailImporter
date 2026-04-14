import type { MailItem } from "@/templates/FolderList/functional/types";

import { getArrayFromPayload } from "@/store/features/mailApi.utils";

/**
 * True when the API row looks like a mail message (camelCase and/or PascalCase fields).
 * Used to drop empty/placeholder rows from provider list responses.
 */
export function isNonEmptyMailProviderEmail(raw: unknown): boolean {
  if (!raw || typeof raw !== "object") return false;
  const e = raw as Record<string, unknown>;
  return Boolean(
    e.subject ||
      e.Subject ||
      e.from ||
      e.From ||
      e.sender ||
      e.message ||
      e.Message ||
      e.body ||
      e.Body
  );
}

/**
 * Pull email rows from a JSON payload (array root or nested under `arrayKeys`), filter junk rows, map to `MailItem`.
 */
export function extractAndNormalizeMailProviderEmails<T extends object>(
  data: unknown,
  arrayKeys: string[],
  normalize: (row: T) => MailItem
): MailItem[] {
  const raw = getArrayFromPayload<T>(data, arrayKeys);
  return raw
    .filter((row) => isNonEmptyMailProviderEmail(row))
    .map((row) => normalize(row));
}
