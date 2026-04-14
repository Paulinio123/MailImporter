"use client";
import React from "react";
import { ProviderCard } from "./ProviderCard";
import {
  MAIL_PROVIDER_ACCENTS,
  MAIL_PROVIDER_CARD_FALLBACK,
  MAIL_PROVIDER_ORDER,
  MailProviderIcon,
} from "@/configs/mailProviderPresentation";
import type { MailProvider } from "@/libs/utils/providerConnection";
import { getProviderLabel } from "@/libs/utils/providerConnection";

interface ProviderCardsGridProps {
  gmailConnected: boolean;
  outlookConnected: boolean;
  imapConnected: boolean;
  activeConnectedProvider: MailProvider | null;
  forceShowAllProviders?: boolean;
  gmailEmail: string | null;
  outlookEmail: string | null;
  imapEmail: string | null;
  handleGmailConnect: () => void;
  handleOutlookConnect: () => void;
  handleImapConnect: () => void;
}

export const ProviderCardsGrid: React.FC<ProviderCardsGridProps> = ({
  gmailConnected,
  outlookConnected,
  imapConnected,
  activeConnectedProvider,
  forceShowAllProviders = false,
  gmailEmail,
  outlookEmail,
  imapEmail,
  handleGmailConnect,
  handleOutlookConnect,
  handleImapConnect,
}) => {
  const connectByProvider: Record<MailProvider, () => void> = {
    gmail: handleGmailConnect,
    outlook: handleOutlookConnect,
    imap: handleImapConnect,
  };

  const stateByProvider: Record<
    MailProvider,
    { connected: boolean; email: string | null }
  > = {
    gmail: { connected: gmailConnected, email: gmailEmail },
    outlook: { connected: outlookConnected, email: outlookEmail },
    imap: { connected: imapConnected, email: imapEmail },
  };

  const providerCards = MAIL_PROVIDER_ORDER.map((key) => {
    const { connected, email } = stateByProvider[key];
    const description =
      connected && email ? email : MAIL_PROVIDER_CARD_FALLBACK[key];

    return {
      key,
      label: getProviderLabel(key),
      description,
      icon: <MailProviderIcon provider={key} variant="card" />,
      connected,
      onConnect: connectByProvider[key],
      accentColor: MAIL_PROVIDER_ACCENTS[key],
    };
  });

  const visibleCards = forceShowAllProviders
    ? providerCards
    : activeConnectedProvider
      ? providerCards.filter((card) => card.key === activeConnectedProvider)
      : providerCards;

  return (
    <div className="space-y-4 sm:space-y-5">
      <div
        className={`grid grid-cols-1 gap-3 sm:gap-5 ${
          visibleCards.length > 1 ? "sm:grid-cols-3" : "sm:grid-cols-1"
        }`}
      >
        {visibleCards.map((card) => (
          <ProviderCard
            key={card.key}
            label={card.label}
            description={card.description}
            icon={card.icon}
            connected={card.connected}
            onConnect={card.onConnect}
            accentColor={card.accentColor}
          />
        ))}
      </div>
    </div>
  );
};
