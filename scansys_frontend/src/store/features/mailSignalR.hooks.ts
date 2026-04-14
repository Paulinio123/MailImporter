import { toast } from "react-hot-toast";
import { useEffect, useRef } from "react";
import {
  HubConnection,
  HubConnectionBuilder,
  LogLevel,
} from "@microsoft/signalr";
import { API_URL_NOT_CONFIGURED_MESSAGE, getOptionalApiBaseUrl } from "@/configs/appConfig";
import type { UseMailSignalRProps } from "@/store/features/mailFeature.types";
import {
  mailItemFromSignalRGmailPayload,
  mailItemFromSignalROutlookPayload,
  type SignalRIncomingEmailRaw,
} from "@/store/features/mailSignalR.utils";

export type MailSignalRHubVariant = "gmail" | "outlook";

const HUB_PATH: Record<MailSignalRHubVariant, string> = {
  gmail: "gmailEmailHub",
  outlook: "emailHub",
};

const RECEIVE_EVENT: Record<MailSignalRHubVariant, string> = {
  gmail: "ReceiveGmailEmail",
  outlook: "ReceiveEmail",
};

const mapIncoming = {
  gmail: mailItemFromSignalRGmailPayload,
  outlook: mailItemFromSignalROutlookPayload,
} as const;

/**
 * Shared SignalR mail hub lifecycle. Gmail and Outlook differ in reconnect policy,
 * retry limits, and hub logging — those branches stay explicit here.
 */
export function useMailSignalRHub(
  variant: MailSignalRHubVariant,
  {
    isRealTimeMode,
    onEmailReceived,
    onConnectionChange,
  }: UseMailSignalRProps
) {
  const connectionRef = useRef<HubConnection | null>(null);
  const isConnectingRef = useRef(false);
  const onEmailReceivedRef = useRef(onEmailReceived);
  const onConnectionChangeRef = useRef(onConnectionChange);

  const hasShownSuccessToastRef = useRef(false);
  const retryCountRef = useRef(0);
  const hasShownErrorToastRef = useRef(false);
  const maxRetries = 3;

  useEffect(() => {
    onEmailReceivedRef.current = onEmailReceived;
    onConnectionChangeRef.current = onConnectionChange;
  }, [onEmailReceived, onConnectionChange]);

  useEffect(() => {
    const label = variant === "gmail" ? "Gmail SignalR" : "SignalR";

    if (isConnectingRef.current) {
      console.log(`⚠️ ${label} connection already in progress, skipping...`);
      return;
    }

    if (!isRealTimeMode) {
      isConnectingRef.current = false;
      hasShownSuccessToastRef.current = false;
      if (connectionRef.current) {
        console.log(`🛑 Stopping ${label} connection`);
        connectionRef.current.stop().catch(() => undefined);
        connectionRef.current = null;
        onConnectionChangeRef.current(false);
      }
      retryCountRef.current = 0;
      hasShownErrorToastRef.current = false;
      return;
    }

    if (connectionRef.current && connectionRef.current.state === "Connected") {
      console.log(`✅ ${label} already connected`);
      return;
    }

    const apiBaseUrl = getOptionalApiBaseUrl();
    if (!apiBaseUrl) {
      console.error(`❌ API_URL is not set. Cannot establish ${label} connection.`);
      if (variant === "outlook" && !hasShownErrorToastRef.current) {
        hasShownErrorToastRef.current = true;
        toast.error(API_URL_NOT_CONFIGURED_MESSAGE);
      }
      onConnectionChangeRef.current(false);
      return;
    }

    isConnectingRef.current = true;

    if (connectionRef.current) {
      connectionRef.current.stop().catch(() => undefined);
      connectionRef.current = null;
    }

    const hubUrl = `${apiBaseUrl}/${HUB_PATH[variant]}`;
    let builder = new HubConnectionBuilder().withUrl(hubUrl);
    if (variant === "gmail") {
      builder = builder.withAutomaticReconnect();
    } else {
      builder = builder.configureLogging(LogLevel.Error);
    }
    const connection = builder.build();
    connectionRef.current = connection;

    const startConnection = async () => {
      if (!isRealTimeMode) {
        if (variant === "outlook") {
          console.log("⚠️ Real-time mode disabled during connection attempt");
        }
        isConnectingRef.current = false;
        return;
      }

      try {
        if (variant === "outlook") {
          console.log(
            `🔌 Attempting to connect to SignalR hub: ${hubUrl} (attempt ${retryCountRef.current + 1}/${maxRetries})`
          );
        }
        await connection.start();

        if (variant === "gmail") {
          isConnectingRef.current = false;
          onConnectionChangeRef.current(true);
          if (!hasShownSuccessToastRef.current) {
            hasShownSuccessToastRef.current = true;
            toast.success("Connected to real-time email stream", { duration: 2000 });
          }
        } else {
          retryCountRef.current = 0;
          hasShownErrorToastRef.current = false;
          isConnectingRef.current = false;
          onConnectionChangeRef.current(true);
          console.log("✅ Connected to real-time email stream");
          toast.success("Connected to real-time email stream", { duration: 2000 });
        }
      } catch (err) {
        if (variant === "gmail") {
          console.error("Gmail SignalR connection failed:", err);
          isConnectingRef.current = false;
          onConnectionChangeRef.current(false);
          hasShownSuccessToastRef.current = false;
          if (isRealTimeMode) {
            setTimeout(startConnection, 5000);
          }
          return;
        }

        retryCountRef.current++;
        const error = err as Error;
        console.error(
          `❌ Connection failed (attempt ${retryCountRef.current}/${maxRetries}):`,
          error
        );
        onConnectionChangeRef.current(false);

        const errorMessage = error?.message || String(error) || "";
        const is404Error =
          errorMessage.includes("404") || errorMessage.includes("Not Found");
        const isHandshakeError =
          errorMessage.includes("Handshake") || errorMessage.includes("handshake");
        const isWebSocketError =
          errorMessage.includes("WebSocket") ||
          errorMessage.includes("Insufficient resources");

        if (retryCountRef.current >= maxRetries) {
          console.error("❌ Max retries reached. Stopping connection attempts.");
          isConnectingRef.current = false;
          if (!hasShownErrorToastRef.current) {
            hasShownErrorToastRef.current = true;
            let errorMsg = "Failed to connect to real-time service.";
            if (is404Error) {
              errorMsg =
                "Real-time service endpoint not found (404). Please check if backend SignalR hub is properly configured at /emailHub";
            } else if (isHandshakeError) {
              errorMsg =
                "SignalR handshake failed. Please check if backend is running and CORS is properly configured.";
            } else if (isWebSocketError) {
              errorMsg =
                "WebSocket connection failed. The backend may be down or websockets are being blocked.";
            } else {
              errorMsg =
                "Failed to connect to real-time service. Please check if backend is running.";
            }
            toast.error(errorMsg, { duration: 7000 });
          }
          return;
        }
        console.log("⏳ Retrying in 5 seconds...");
        setTimeout(startConnection, 5000);
      }
    };

    startConnection();

    const receiveEvent = RECEIVE_EVENT[variant];
    connection.on(receiveEvent, (payload: SignalRIncomingEmailRaw) => {
      if (variant === "outlook") {
        console.log("📧 New email received via SignalR");
      }
      onEmailReceivedRef.current(mapIncoming[variant](payload));
      toast.success("New email received!", { duration: 2000 });
    });

    if (variant === "gmail") {
      connection.onreconnected(() => {
        onConnectionChangeRef.current(true);
        if (!hasShownSuccessToastRef.current) {
          hasShownSuccessToastRef.current = true;
          toast.success("Reconnected to real-time stream", { duration: 2000 });
        }
      });

      connection.onclose(() => {
        isConnectingRef.current = false;
        hasShownSuccessToastRef.current = false;
        onConnectionChangeRef.current(false);
      });
    } else {
      connection.onclose((error) => {
        console.log("❌ SignalR connection closed:", error);
        isConnectingRef.current = false;
        onConnectionChangeRef.current(false);
        if (error && isRealTimeMode) {
          console.log(
            "⚠️ Connection lost. Stop and restart real-time mode to reconnect."
          );
        }
      });
    }

    return () => {
      console.log(`🧹 Cleaning up ${label} connection`);
      isConnectingRef.current = false;
      hasShownSuccessToastRef.current = false;
      retryCountRef.current = 0;
      hasShownErrorToastRef.current = false;

      if (connectionRef.current) {
        const currentConnection = connectionRef.current;
        connectionRef.current = null;
        currentConnection.stop().catch((e) => {
          console.warn(`Error stopping ${label} connection:`, e);
        });
        onConnectionChangeRef.current(false);
      }
    };
  }, [isRealTimeMode, variant]);

  return { connectionRef };
}
