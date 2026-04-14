// Register template types

export interface RegisterFormData {
  email: string;
  company: string;
  password: string;
  confirmPassword: string;
}

/** Error messages keyed by form field; only present when invalid */
export type RegisterErrors = Partial<Record<keyof RegisterFormData, string>>;

export interface UseRegisterFormReturn {
  formData: RegisterFormData;
  errors: RegisterErrors;
  isLoading: boolean;
  isSuccess: boolean;
  isInvitationContext: boolean;
  handleChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
  handleSubmit: (e: React.FormEvent) => Promise<void>;
}
