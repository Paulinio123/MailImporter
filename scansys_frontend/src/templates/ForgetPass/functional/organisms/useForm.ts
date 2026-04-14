// ForgetPass form business logic (NO JSX)
import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { showError, showSuccess } from '@/libs/utils/notifications';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody, getAuthApiBaseUrlOrShowError } from '@/libs/utils/authFormApi';
import { validateEmail } from '@/libs/utils/regex.validations';
import { ROUTES } from '@/configs/urlConstants';
import type { ForgetPassFormData, ForgetPassErrors, UseForgetPassFormReturn } from '../types';

const validate = (formData: ForgetPassFormData): ForgetPassErrors => {
  const next: ForgetPassErrors = {};
  const emailError = validateEmail(formData.email);
  if (emailError) next.email = emailError;
  return next;
};

export const useForgetPassForm = (): UseForgetPassFormReturn => {
  const router = useRouter();
  const [formData, setFormData] = useState<ForgetPassFormData>({ email: '' });
  const [errors, setErrors] = useState<ForgetPassErrors>({});
  const [isLoading, setIsLoading] = useState(false);
  const [isSuccess, setIsSuccess] = useState(false);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
    if (errors[name as keyof ForgetPassErrors]) {
      setErrors((prev) => ({ ...prev, [name]: undefined }));
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrors({});
    setIsLoading(true);
    setIsSuccess(false);

    const next = validate(formData);
    if (Object.keys(next).length > 0) {
      setErrors(next);
      showError(next.email ?? 'Please fix the form errors');
      setIsLoading(false);
      return;
    }

    try {
      const baseUrl = getAuthApiBaseUrlOrShowError();
      if (!baseUrl) {
        setIsLoading(false);
        return;
      }
      const response = await fetch(`${baseUrl}/api/Auth/forgot-password`, {
        method: 'POST',
        headers: jsonHeaders(),
        body: JSON.stringify({ email: formData.email.trim() }),
      });
      const data = await response.json().catch(() => ({}));
      if (response.ok) {
        setIsSuccess(true);
        showSuccess(data.message ?? 'If an account exists for this email, you will receive reset instructions.');
        // After successful request, send user back to login
        setTimeout(() => {
          router.push(ROUTES.LOGIN);
        }, 2000);
      } else {
        showError(authErrorMessageFromBody(data, 'Request failed. Please try again.'));
      }
    } catch {
      showError('Something went wrong. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  return { formData, errors, isLoading, isSuccess, handleChange, handleSubmit };
};
