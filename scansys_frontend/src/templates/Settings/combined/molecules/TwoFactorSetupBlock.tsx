'use client';

import { useSecretCopyFeedback } from '../../functional/molecules/useSecretCopyFeedback';
import { TwoFactorSetupBlockView } from '../../ui/atoms/TwoFactorSetupBlockView';
import type { TwoFactorSetupData } from '../../functional/types';

export interface TwoFactorSetupBlockProps {
  setup: TwoFactorSetupData;
  code: string;
  error: string | null;
  onCodeChange: (code: string) => void;
  onEnable: () => Promise<void>;
  onCancel: () => void;
  isEnabling: boolean;
}

export function TwoFactorSetupBlock(props: TwoFactorSetupBlockProps) {
  const { copied, handleCopyKey } = useSecretCopyFeedback(props.setup.secretBase32);
  return <TwoFactorSetupBlockView {...props} copied={copied} onCopyKey={handleCopyKey} />;
}
