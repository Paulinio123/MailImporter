"use client";

/**
 * Live / SignalR connection indicator (folder list, real-time mail sections).
 */
export function ConnectionStatusPill({
  connected,
  className = "",
}: {
  connected: boolean;
  className?: string;
}) {
  return (
    <span
      className={`inline-flex items-center gap-2 rounded-full px-3 py-1 text-sm ${
        connected ? "bg-green-100 text-green-700" : "bg-red-100 text-red-600"
      } ${className}`}
    >
      <span className="relative flex h-2 w-2">
        <span
          className={`absolute inline-flex h-full w-full animate-ping rounded-full opacity-75 ${
            connected ? "bg-green-400" : "bg-red-400"
          }`}
        />
        <span
          className={`relative inline-flex h-2 w-2 rounded-full ${
            connected ? "bg-green-500" : "bg-red-500"
          }`}
        />
      </span>
      {connected ? "Connected" : "Disconnected"}
    </span>
  );
}
