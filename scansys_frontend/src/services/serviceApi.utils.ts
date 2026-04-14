import { requireApiBaseUrlOrThrow } from '@/configs/appConfig';
import { authErrorMessageFromBody } from '@/libs/utils/authFormApi';

export function serviceApiBaseUrl(): string {
  return requireApiBaseUrlOrThrow();
}

export async function readServiceErrorMessage(
  response: Response,
  fallback: string
): Promise<string> {
  const data = await response.json().catch(() => ({}));
  return authErrorMessageFromBody(data, fallback);
}
