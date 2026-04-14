"use client";

import { SiGmail } from "react-icons/si";
import { AppModal } from "@/components/atoms/AppModal";
import { BrandIconCircle } from "@/components/molecules/BrandIconCircle";
import { FormActions } from "@/templates/Integrations/ui/atoms/FormActions";

interface GmailReconnectModalProps {
  isOpen: boolean;
  isLoading?: boolean;
  onConnect: () => void;
  onCancel: () => void;
}

export const GmailReconnectModal: React.FC<GmailReconnectModalProps> = ({
  isOpen,
  isLoading = false,
  onConnect,
  onCancel,
}) => {
  if (!isOpen) return null;

  return (
    <AppModal
      isOpen={isOpen}
      onClose={onCancel}
      closeOnOverlay={false}
      panelClassName="max-w-md p-6 rounded-xl shadow-lg"
    >
        <div className="text-center">
          <BrandIconCircle tone="gmail" size="lg" className="mb-4">
            <SiGmail className="h-8 w-8 text-red-600" aria-hidden />
          </BrandIconCircle>

          <h2 className="text-2xl font-semibold text-gray-900 mb-2">
            Connect Your Gmail Account
          </h2>
          <p className="text-gray-600 mb-6">
            Your Gmail token has expired or is invalid. Please reconnect your
            Gmail account to continue.
            <br />
            <span className="text-sm text-gray-500 mt-2 block">
              No credentials needed - we handle everything for you!
            </span>
          </p>

          <form
            onSubmit={(e) => {
              e.preventDefault();
              onConnect();
            }}
          >
            <FormActions
              variant="stacked"
              onCancel={onCancel}
              submitLabel="Connect Gmail"
              loadingLabel="Connecting…"
              isLoading={isLoading}
              accentClass="bg-red-500 hover:bg-red-600"
              submitIcon={<SiGmail className="h-5 w-5" aria-hidden />}
            />
          </form>
        </div>
    </AppModal>
  );
};

