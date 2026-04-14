import type { UseMailSignalRProps } from "@/store/features/mailFeature.types";
import { useMailSignalRHub } from "@/store/features/mailSignalR.hooks";

export type UseGmailSignalRProps = UseMailSignalRProps;

export const useGmailSignalR = (props: UseGmailSignalRProps) =>
  useMailSignalRHub("gmail", props);
