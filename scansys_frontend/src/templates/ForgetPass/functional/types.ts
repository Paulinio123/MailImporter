// ForgetPass template types
import type { EmailOnlyPayload } from '@/types/common.types';

export type ForgetPassFormData = EmailOnlyPayload;

export type ForgetPassErrors = Partial<Record<keyof ForgetPassFormData, string>>;

export interface UseForgetPassFormReturn {
  formData: ForgetPassFormData;
  errors: ForgetPassErrors;
  isLoading: boolean;
  isSuccess: boolean;
  handleChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
  handleSubmit: (e: React.FormEvent) => Promise<void>;
}
