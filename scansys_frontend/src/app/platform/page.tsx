import { redirect } from 'next/navigation';
import { ROUTES } from '@/configs/urlConstants';

/** Breadcrumbs and manual visits use `/platform`; the app’s platform area starts at organizations. */
export default function PlatformIndexPage() {
  redirect(ROUTES.PLATFORM_ORGANIZATIONS);
}
