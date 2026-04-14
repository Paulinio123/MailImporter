"use client";

import { QRCodeSVG } from 'qrcode.react';
import type { TwoFactorSetupData } from '../../functional/types';
import { Button } from '@/components/atoms/Button';
import { VerificationCodeInput } from '@/components/atoms/VerificationCodeInput';

export interface TwoFactorSetupBlockViewProps {
  setup: TwoFactorSetupData;
  code: string;
  error: string | null;
  onCodeChange: (code: string) => void;
  onEnable: () => Promise<void>;
  onCancel: () => void;
  isEnabling: boolean;
  copied: boolean;
  onCopyKey: () => void;
}

export function TwoFactorSetupBlockView({
  setup,
  code,
  error,
  onCodeChange,
  onEnable,
  onCancel,
  isEnabling,
  copied,
  onCopyKey,
}: TwoFactorSetupBlockViewProps) {
  return (
    <div className="space-y-4 rounded-xl border border-gray-200 bg-gray-50/50 p-4 sm:p-5">
      <p className="text-sm text-gray-600">
        In your authenticator app, either scan the QR code below or use the manual key. The app will then show a 6-digit code.
      </p>
      <div className="flex flex-col items-start gap-4 sm:flex-row sm:items-start">
        <div className="flex shrink-0 items-center justify-center rounded-xl border-2 border-gray-200 bg-white p-4">
          <QRCodeSVG value={setup.qrCodeUrl} size={220} level="H" includeMargin={true} />
        </div>
        <div className="min-w-0 flex-1 space-y-3">
          <div>
            <span className="text-sm font-semibold text-gray-700">Can&apos;t scan? Use manual key</span>
            <p className="mt-1 text-xs text-gray-500">
              In the app, choose &quot;Enter a setup key&quot; or &quot;Enter key manually&quot;, then paste or type this key.
            </p>
          </div>
          <div className="flex flex-wrap items-center gap-2">
            <code className="block flex-1 break-all rounded-lg border-2 border-gray-200 bg-white px-3 py-2.5 text-sm font-mono text-gray-800 select-all">
              {setup.secretBase32}
            </code>
            <Button
              variant="outline"
              size="sm"
              label={copied ? 'Copied!' : 'Copy key'}
              onClick={onCopyKey}
            />
          </div>
        </div>
      </div>
      <div className="space-y-2 pt-2">
        <VerificationCodeInput
          code={code}
          onCodeChange={onCodeChange}
          hasError={!!error}
          disabled={isEnabling}
          label="Enter the 6-digit code from your app"
          errorMessage={error}
          classNameBoxes="justify-start"
        />
        <p className="text-xs text-gray-500">
          If the code is rejected, ensure your phone&apos;s date &amp; time is set to automatic (TOTP codes depend on accurate time).
        </p>
      </div>
      <div className="flex flex-wrap gap-2">
        <Button
          variant="primary"
          size="sm"
          label={isEnabling ? 'Enabling…' : 'Enable 2FA'}
          onClick={() => void onEnable()}
          disabled={isEnabling || code.length !== 6}
        />
        <Button variant="outline" size="sm" label="Cancel" onClick={onCancel} disabled={isEnabling} />
      </div>
    </div>
  );
}
