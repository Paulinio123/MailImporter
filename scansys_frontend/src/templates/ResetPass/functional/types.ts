// ResetPass template types

export interface ResetPassFormData {
  newPassword: string;
  confirmPassword: string;
}

export type ResetPassErrors = Partial<Record<keyof ResetPassFormData, string>>;

export interface UseResetPassFormReturn {
  formData: ResetPassFormData;
  errors: ResetPassErrors;
  isLoading: boolean;
  isSuccess: boolean;
  handleChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
  handleSubmit: (e: React.FormEvent) => Promise<void>;
}
