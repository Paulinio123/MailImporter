export const ensureJsonContentType = async (
  res: Response,
  options: {
    url: string;
    notFoundMessage?: string;
    invalidContentMessage?: (contentType: string | null) => string;
  }
): Promise<void> => {
  const contentType = res.headers.get("content-type");
  if (contentType && contentType.includes("application/json")) {
    return;
  }

  await res.text(); // consume body to avoid leaking response stream

  if (res.status === 404 && options.notFoundMessage) {
    throw new Error(options.notFoundMessage);
  }

  if (options.invalidContentMessage) {
    throw new Error(options.invalidContentMessage(contentType));
  }

  throw new Error(
    `Server returned ${res.status} ${res.statusText}. Expected JSON but got ${contentType || "unknown"}`
  );
};

export const getArrayFromPayload = <T>(
  data: unknown,
  keys: string[]
): T[] => {
  if (Array.isArray(data)) {
    return data as T[];
  }

  if (!data || typeof data !== "object") {
    return [];
  }

  const record = data as Record<string, unknown>;
  for (const key of keys) {
    const value = record[key];
    if (Array.isArray(value)) {
      return value as T[];
    }
  }

  return [];
};
