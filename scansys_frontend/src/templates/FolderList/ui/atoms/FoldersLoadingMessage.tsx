"use client";

import type { Provider } from '../../functional/types';

interface FoldersLoadingMessageProps {
  isLoading: boolean;
  provider: Provider;
}

export const FoldersLoadingMessage: React.FC<FoldersLoadingMessageProps> = ({
  isLoading,
  provider,
}) => {
  if (!isLoading) return null;

  const message =
    provider === 'outlook'
      ? 'Fetching Outlook folders...'
      : provider === 'imap'
        ? 'Fetching Microsoft Exchange Server folders...'
        : 'Fetching Gmail folders...';

  return (
    <div className="bg-white rounded-2xl p-6 text-center border border-gray-100 text-gray-500">
      {message}
    </div>
  );
};

