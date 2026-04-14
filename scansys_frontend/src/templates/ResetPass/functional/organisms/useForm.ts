// ResetPass form business logic (NO JSX)
import { useState } from 'react';
import { showError, showSuccess } from '@/libs/utils/notifications';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody, getAuthApiBaseUrlOrShowError } from '@/libs/utils/authFormApi';
import { validatePassword } from '@/libs/utils/regex.validations';
import type { ResetPassFormData, ResetPassErrors, UseResetPassFormReturn } from '../types';

const validate = (formData: ResetPassFormData): ResetPassErrors => {
  const next: ResetPassErrors = {};
  const pwdError = validatePassword(formData.newPassword);
  if (pwdError) next.newPassword = pwdError;
  if (!formData.confirmPassword.trim()) {
    next.confirmPassword = 'Confirm your password';
  } else if (formData.confirmPassword !== formData.newPassword) {
    next.confirmPassword = 'Passwords must match';
  }
  return next;
};

export const useResetPassForm = (token: string | null): UseResetPassFormReturn => {
  const [formData, setFormData] = useState<ResetPassFormData>({
    newPassword: '',
    confirmPassword: '',
  });
  const [errors, setErrors] = useState<ResetPassErrors>({});
  const [isLoading, setIsLoading] = useState(false);
  const [isSuccess, setIsSuccess] = useState(false);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
    if (errors[name as keyof ResetPassErrors]) {
      setErrors((prev) => ({ ...prev, [name]: undefined }));
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrors({});
    if (!token?.trim()) {
      showError('Invalid or missing reset link. Please request a new one.');
      return;
    }

    const next = validate(formData);
    if (Object.keys(next).length > 0) {
      setErrors(next);
      showError('Please fix the form errors');
      return;
    }

    setIsLoading(true);
    setIsSuccess(false);

    try {
      const baseUrl = getAuthApiBaseUrlOrShowError();
      if (!baseUrl) {
        setIsLoading(false);
        return;
      }
      const response = await fetch(`${baseUrl}/api/Auth/reset-password`, {
        method: 'POST',
        headers: jsonHeaders(),
        body: JSON.stringify({
          token,
          newPassword: formData.newPassword.trim(),
          confirmPassword: formData.confirmPassword.trim(),
        }),
      });
      const data = await response.json().catch(() => ({}));
      if (response.ok) {
        setIsSuccess(true);
        showSuccess(data.message ?? 'Password reset successfully. You can now log in.');
      } else {
        showError(authErrorMessageFromBody(data, 'Reset failed. The link may have expired.'));
      }
    } catch {
      showError('Something went wrong. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  return { formData, errors, isLoading, isSuccess, handleChange, handleSubmit };
};
