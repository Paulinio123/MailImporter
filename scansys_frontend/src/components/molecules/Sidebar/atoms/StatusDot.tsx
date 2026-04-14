"use client";

export const StatusDot = ({ connected }: { connected: boolean }) => (
  <span
    className={`flex-shrink-0 w-2 h-2 rounded-full ${connected ? 'bg-emerald-400' : 'bg-gray-500'}`}
    title={connected ? 'Connected' : 'Not connected'}
  />
);
