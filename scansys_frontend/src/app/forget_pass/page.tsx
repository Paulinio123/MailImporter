import { redirect } from 'next/navigation';

/** Legacy URL; canonical route is `/forget-password`. */
export default function ForgetPassLegacyPage() {
  redirect('/forget-password');
}
