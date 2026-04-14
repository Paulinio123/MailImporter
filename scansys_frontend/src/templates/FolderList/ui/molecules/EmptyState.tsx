"use client";
import type { Provider } from '../../functional/types';

interface EmptyStateProps {
  provider: Provider;
}

export const EmptyState = ({ provider }: EmptyStateProps) => {
  return (
    <div className="mt-12 text-center">
      <div className=" p-10 text-gray-600">
        <div className="text-gray-300 mb-4">
          <svg className="w-16 h-16 mx-auto" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1} d="M3 8l7.89 4.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
          </svg>
        </div>
        <h3 className="text-2xl font-semibold mb-2 text-gray-900">No emails yet</h3>
        <p className="text-gray-500 mb-4 leading-relaxed">
          {provider === "outlook"
            ? "Click 'Fetch mails' to get your Outlook emails from the selected folder"
            : provider === "imap"
              ? "Click 'Fetch mails' to get your Microsoft Exchange Server emails from the selected folder."
              : "Click 'Fetch mails' to get your Gmail emails from the selected folder."}
        </p>
      </div>
    </div>
  );
};

