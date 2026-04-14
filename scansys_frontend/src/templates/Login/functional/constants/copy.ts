/**
 * Copy and labels for the Login page and 2FA step.
 * Keeps UI presentational by moving text into the functional layer.
 */

export const LOGIN_COPY = {
  /** Credentials step */
  credentials: {
    title: "Welcome back",
    subtitle: "Sign in to continue to Mail Merger",
    submitLabel: "Sign in",
    submittingLabel: "Signing in...",
    successMessage: "Login successful! Redirecting to dashboard...",
  },
  /** 2FA verification step */
  twoFactor: {
    title: "Two-factor authentication",
    subtitle: "Enter the 6-digit code from your authenticator app.",
    verificationCodeLabel: "Verification code",
    verifyButtonLabel: "Verify and sign in",
    verifyingButtonLabel: "Verifying…",
    successMessage: "Login successful! Redirecting to dashboard...",
  },
} as const;
