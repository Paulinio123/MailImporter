import { Suspense } from 'react';
import { AppPageLoading } from '@/components/feedback';
import { FolderListDynamic } from './FolderListDynamic';

export default function FolderList() {
  return (
    <Suspense fallback={<AppPageLoading message="Loading mailbox…" />}>
      <FolderListDynamic />
    </Suspense>
  );
}
