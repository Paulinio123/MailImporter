import { AppSpinner } from "@/components/feedback/AppSpinner";

/** Centered loading block for panels and lists (folder list, email list, etc.). */
export default function LoadingSpinner({ text }: { text: string }) {
  return (
    <div className="flex h-[70vh] flex-col items-center justify-center gap-4 text-center">
      <AppSpinner className="h-12 w-12" />
      <p className="mt-1 text-sm text-gray-500">{text}</p>
    </div>
  );
}
