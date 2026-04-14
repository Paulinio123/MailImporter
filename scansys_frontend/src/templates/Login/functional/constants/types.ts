export interface FormErrors {
  email?: string;
  password?: string;
  general?: string;
}

export interface  FormData {
  email: string;
  password: string;
}

export type LoginStep = 'credentials' | '2fa';

export interface UseFormReturn {
  formData: FormData;
  errors: FormErrors;
  isLoading: boolean;
  isSuccess: boolean;
  handleInputChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
  handleSubmit: (e: React.FormEvent) => Promise<void>;
  // Two-factor step (after login returns requiresTwoFactor + tempToken)
  step: LoginStep;
  twoFactorEmail: string;
  twoFactorCode: string;
  setTwoFactorCode: (code: string) => void;
  handleVerify2FA: (e: React.FormEvent) => Promise<void>;
  twoFactorError: string | null;
  isVerifying: boolean;
}
