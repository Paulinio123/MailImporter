'use client';

import dynamic from 'next/dynamic';
import { AppPageLoading } from '@/components/feedback';

const FolderListPage = dynamic(
  () =>
    import('@/templates/FolderList/combined/page/FolderListPage').then((m) => m.FolderListPage),
  {
    ssr: false,
    loading: () => <AppPageLoading message="Loading mailbox…" />,
  }
);

export function FolderListDynamic() {
  return <FolderListPage />;
}
