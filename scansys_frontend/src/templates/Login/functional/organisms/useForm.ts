import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { useSearchParams } from 'next/navigation';
import { showError, showSuccess } from '@/libs/utils/notifications';
import { FormData, FormErrors, UseFormReturn } from '../constants/types';
import { validateEmail, validatePassword } from '@/libs/utils/regex.validations';
import { useAppDispatch } from '@/store/hooks';
import { setUser } from '@/store/authSlice';
import { ROUTES } from '@/configs/urlConstants';
import { jsonHeaders } from '@/libs/utils/apiHeaders';
import { authErrorMessageFromBody, getAuthApiBaseUrlOrShowError } from '@/libs/utils/authFormApi';
import { verifyTwoFactor, fetchAuthMe, type AuthMeResponse } from '@/store/features/auth/authApi';
import { acceptOrganizationInvitationApi } from '@/store/features/organizationSettings/organizationSettingsApi';
import type { AppDispatch } from '@/store';

const PENDING_INVITATION_TOKEN_KEY = 'pendingInvitationToken';

const getBackendExpiryTime = (expiresInSeconds: unknown): number | undefined => {
  const seconds = Number(expiresInSeconds);
  if (!Number.isFinite(seconds) || seconds <= 0) return undefined;
  return Date.now() + seconds * 1000;
};

/** Merge `/api/Auth/me` profile into Redux after cookie-based login or 2FA. */
const dispatchUserFromAuthMe = (dispatch: AppDispatch, me: AuthMeResponse, expiryTime: number | undefined) => {
  dispatch(
    setUser({
      id: String(me.userId),
      userId: String(me.userId),
      email: me.email,
      name: me.name,
      homeOrganizationId: me.organizationId,
      organizationId: me.organizationId,
      activeAdministrationId: me.activeAdministrationId,
      scopedUserId: me.scopedUserId,
      scopedUserEmail: me.scopedUserEmail,
      organizationRole: me.organizationRole,
      role: me.role,
      expiryTime,
      isSuperAdmin: me.isSuperAdmin === true,
      twoFactorEnabled: me.twoFactorEnabled === true,
    })
  );
};

const refreshSessionProfileFromMe = (dispatch: AppDispatch, expiryTime: number | undefined) => {
  fetchAuthMe()
    .then((me) => {
      if (me) dispatchUserFromAuthMe(dispatch, me, expiryTime);
    })
    .catch(() => {});
};

const validate = (formData: FormData): FormErrors => {
  const next: FormErrors = {};
  const emailError = validateEmail(formData.email);
  if (emailError) next.email = emailError;
  const passwordError = validatePassword(formData.password);
  if (passwordError) next.password = passwordError;
  return next;
};

export const useForm = (): UseFormReturn => {
  const router = useRouter();
  const searchParams = useSearchParams();
  const dispatch = useAppDispatch();

  const [formData, setFormData] = useState<FormData>({ email: '', password: '' });
  const [errors, setErrors] = useState<FormErrors>({});
  const [isLoading, setIsLoading] = useState(false);
  const [isSuccess, setIsSuccess] = useState(false);
  const [step, setStep] = useState<'credentials' | '2fa'>('credentials');
  const [tempToken, setTempToken] = useState<string | null>(null);
  const [twoFactorEmail, setTwoFactorEmail] = useState('');
  const [twoFactorCode, setTwoFactorCode] = useState('');
  const [twoFactorError, setTwoFactorError] = useState<string | null>(null);
  const [isVerifying, setIsVerifying] = useState(false);

  const invitationTokenFromQuery =
    searchParams.get('invitationToken')?.trim() || searchParams.get('token')?.trim() || '';

  useEffect(() => {
    if (!invitationTokenFromQuery || typeof window === 'undefined') return;
    sessionStorage.setItem(PENDING_INVITATION_TOKEN_KEY, invitationTokenFromQuery);
  }, [invitationTokenFromQuery]);

  const acceptPendingInvitationIfAny = async () => {
    if (typeof window === 'undefined') return;

    const token = sessionStorage.getItem(PENDING_INVITATION_TOKEN_KEY)?.trim();
    if (!token) return;

    try {
      const result = await acceptOrganizationInvitationApi({ token });
      sessionStorage.removeItem(PENDING_INVITATION_TOKEN_KEY);
      showSuccess(result.message || 'Invitation accepted successfully.');
    } catch (error) {
      const message =
        error instanceof Error ? error.message : 'Could not accept invitation automatically.';
      // Keep token so the user can retry after fixing login/email mismatch.
      showError(message);
    }
  };

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));

    if (errors[name as keyof FormErrors]) {
      setErrors(prev => ({ ...prev, [name]: undefined }));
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
      const summary = [next.email, next.password].filter(Boolean).join(' • ');
      showError(summary || 'Please fix the form errors');
      setIsLoading(false);
      return;
    }

    try {
      const apiUrl = getAuthApiBaseUrlOrShowError();
      if (!apiUrl) {
        setIsLoading(false);
        return;
      }

      const response = await fetch(`${apiUrl}/api/Auth/login`, {
        method: 'POST',
        headers: jsonHeaders(),
        credentials: 'include', // allow backend to set HttpOnly auth cookie
        body: JSON.stringify(formData),
      });

      const data = await response.json();

      if (response.ok) {
        if (data.requiresTwoFactor === true && data.tempToken) {
          setTempToken(data.tempToken);
          setTwoFactorEmail(formData.email);
          setTwoFactorCode('');
          setTwoFactorError(null);
          setStep('2fa');
          setIsLoading(false);
          return;
        }
        // Backend sends { message, userId, expiresIn?, isSuperAdmin? } and sets JWT in HttpOnly cookie.
        const expiryTime = getBackendExpiryTime(data.expiresIn);

        dispatch(
          setUser({
            id: String(data.userId),
            userId: String(data.userId),
            email: formData.email,
            expiryTime,
            isSuperAdmin: data.isSuperAdmin === true,
          })
        );

        refreshSessionProfileFromMe(dispatch, expiryTime);

        await acceptPendingInvitationIfAny();

        setIsSuccess(true);
        setFormData({ email: '', password: '' });
        showSuccess(data.message || 'Logged in successfully');

        setTimeout(() => {
          router.push(ROUTES.DASHBOARD);
        }, 1500);
      } else {
        showError(authErrorMessageFromBody(data, 'Login failed'));
      }
    } catch (error) {
      console.error('Login error:', error);
      showError('Login failed. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleVerify2FA = async (e: React.FormEvent) => {
    e.preventDefault();
    setTwoFactorError(null);
    const code = twoFactorCode.replace(/\D/g, '').slice(0, 6);
    if (!tempToken || code.length !== 6) {
      setTwoFactorError('Please enter the 6-digit code from your authenticator app.');
      return;
    }
    setIsVerifying(true);
    try {
      const res = await verifyTwoFactor({ tempToken, code });
      const expiryTime = getBackendExpiryTime(res.expiresIn);
      dispatch(
        setUser({
          id: String(res.userId),
          userId: String(res.userId),
          email: twoFactorEmail,
          expiryTime,
          isSuperAdmin: res.isSuperAdmin === true,
        })
      );
      refreshSessionProfileFromMe(dispatch, expiryTime);

      await acceptPendingInvitationIfAny();

      setIsSuccess(true);
      showSuccess(res.message || 'Login successful');
      setTimeout(() => router.push(ROUTES.DASHBOARD), 1500);
    } catch (err) {
      setTwoFactorError(err instanceof Error ? err.message : 'Verification failed. Please try again.');
    } finally {
      setIsVerifying(false);
    }
  };

  return {
    formData,
    errors,
    isLoading,
    isSuccess,
    handleInputChange,
    handleSubmit,
    step,
    twoFactorEmail,
    twoFactorCode,
    setTwoFactorCode,
    handleVerify2FA,
    twoFactorError,
    isVerifying,
  };
};