// Register form business logic (NO JSX)
import { useEffect, useMemo, useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { showError, showSuccess } from '@/libs/utils/notifications';
import { ROUTES } from '@/configs/urlConstants';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody, getAuthApiBaseUrlOrShowError } from '@/libs/utils/authFormApi';
import type { RegisterErrors, RegisterFormData, UseRegisterFormReturn } from '../types';
import { validateEmail, validatePassword } from '@/libs/utils/regex.validations';
import { fetchInvitationPreviewApi } from '@/store/features/organizationSettings/organizationSettingsApi';

const validate = (formData: RegisterFormData): RegisterErrors => {
  const next: RegisterErrors = {};
  const emailError = validateEmail(formData.email);
  if (emailError) next.email = emailError;

  if (!formData.company.trim()) {
    next.company = 'Company name is required';
  }

  const passwordError = validatePassword(formData.password);
  if (passwordError) next.password = passwordError;

  if (!formData.confirmPassword.trim()) {
    next.confirmPassword = 'Confirm your password';
  } else if (formData.confirmPassword !== formData.password) {
    next.confirmPassword = 'Passwords must match';
  }

  return next;
};

export const useRegisterForm = (): UseRegisterFormReturn => {
  const router = useRouter();
  const searchParams = useSearchParams();
  const invitationToken = useMemo(() => searchParams.get('invitationToken')?.trim() ?? '', [searchParams]);
  const presetEmail = useMemo(() => searchParams.get('email')?.trim() ?? '', [searchParams]);
  const presetCompany = useMemo(() => searchParams.get('companyName')?.trim() ?? '', [searchParams]);

  const [formData, setFormData] = useState<RegisterFormData>({
    email: '',
    company: '',
    password: '',
    confirmPassword: '',
  });
  const [errors, setErrors] = useState<RegisterErrors>({});
  const [isLoading, setIsLoading] = useState(false);
  const [isSuccess, setIsSuccess] = useState(false);
  const [isInvitationContext, setIsInvitationContext] = useState(false);

  useEffect(() => {
    let cancelled = false;

    const setDefaults = (email: string, company: string, invitationMode: boolean) => {
      if (cancelled) return;
      setFormData(prev => ({
        ...prev,
        email: email || prev.email,
        company: company || prev.company,
      }));
      setIsInvitationContext(invitationMode);
    };

    if (!invitationToken) {
      setDefaults(presetEmail, presetCompany, false);
      return () => {
        cancelled = true;
      };
    }

    fetchInvitationPreviewApi(invitationToken)
      .then((preview) => {
        setDefaults(preview.inviteeEmail || presetEmail, preview.companyName || presetCompany, true);
      })
      .catch(() => {
        setDefaults(presetEmail, presetCompany, Boolean(presetCompany));
      });

    return () => {
      cancelled = true;
    };
  }, [invitationToken, presetEmail, presetCompany]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    if (isInvitationContext && name === 'company') {
      return;
    }
    setFormData(prev => ({ ...prev, [name]: value }));
    if (errors[name as keyof RegisterErrors]) {
      setErrors(prev => ({ ...prev, [name]: undefined }));
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsLoading(true);
    setIsSuccess(false);

    const next = validate(formData);
    if (Object.keys(next).length) {
      setErrors(next);
      showError('Please fix the form errors');
      setIsLoading(false);
      return;
    }
    
    try {
      const baseUrl = getAuthApiBaseUrlOrShowError();
      if (!baseUrl) {
        setIsLoading(false);
        return;
      }

      const response = await fetch(`${baseUrl}/api/Auth/register`, {
        method: 'POST',
        headers: jsonHeaders(),
        body: JSON.stringify({
          email: formData.email,
          companyName: formData.company,
          password: formData.password,
          confirmPassword: formData.confirmPassword,
          ...(invitationToken ? { invitationToken } : {}),
        }),
      });

      if (response.ok) {
        const data = (await response.json().catch(() => ({}))) as {
          message?: string;
          invitationAccepted?: boolean;
        };
        setIsSuccess(true);
        showSuccess(data.message || 'Registered successfully');

        if (typeof window !== 'undefined' && data.invitationAccepted) {
          sessionStorage.removeItem('pendingInvitationToken');
        }

        // After successful registration, send user to login. Invitation is already applied when invitationAccepted.
        setTimeout(() => {
          const next =
            invitationToken && !data.invitationAccepted
              ? `${ROUTES.LOGIN}?invitationToken=${encodeURIComponent(invitationToken)}`
              : ROUTES.LOGIN;
          router.push(next);
        }, 1500);
      } else {
        const errorData = await response.json().catch(() => ({}));
        showError(authErrorMessageFromBody(errorData, 'Registration failed'));
      }
    } catch (error) {
      console.error('Registration error:', error);
      showError('Registration failed. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  return {
    formData,
    errors,
    isLoading,
    isSuccess,
    handleChange,
    handleSubmit,
    isInvitationContext,
  };
};

