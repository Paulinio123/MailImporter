"use client";
import React from 'react';
import { IoMail } from 'react-icons/io5';

export const ProvidersHeader: React.FC = () => (
  <div className="flex items-start gap-4">
    <div className="flex-shrink-0 w-12 h-12 rounded-2xl bg-brand/10 flex items-center justify-center">
      <IoMail className="w-6 h-6 text-brand" />
    </div>
    <div>
      <h1 className="text-xl font-bold text-gray-900 leading-tight">Mail Providers</h1>
      <p className="text-sm text-gray-500 mt-1 max-w-md">
        Connect your email accounts to Mail Merger. Each provider enables automatic mail
        importing into your selected folders.
      </p>
    </div>
  </div>
);
