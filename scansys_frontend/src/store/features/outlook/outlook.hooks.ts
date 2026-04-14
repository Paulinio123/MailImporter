import type { UseMailSignalRProps } from "@/store/features/mailFeature.types";
import { useMailSignalRHub } from "@/store/features/mailSignalR.hooks";

export type UseOutlookSignalRProps = UseMailSignalRProps;

export const useOutlookSignalR = (props: UseOutlookSignalRProps) =>
  useMailSignalRHub("outlook", props);
