import type { FormData } from "@/templates/Login/functional/constants/types";
import type { RegisterFormData } from "@/templates/Register/functional/types";
import type { ForgetPassFormData } from "@/templates/ForgetPass/functional/types";
import type { ResetPassFormData } from "@/templates/ResetPass/functional/types";

export type LoginFieldKey = keyof FormData;

export interface LoginFieldConfig {
  key: LoginFieldKey;
  id: string;
  label: string;
  type: string;
  placeholder: string;
}

export const LOGIN_FIELD_CONFIGS: LoginFieldConfig[] = [
  {
    key: "email",
    id: "login-email",
    label: "Enter your e-mail",
    type: "email",
    placeholder: "example@gmail.com",
  },
  {
    key: "password",
    id: "login-password",
    label: "Enter your password",
    type: "password",
    placeholder: "eg : **********",
  },
];

export type RegisterFieldKey = keyof RegisterFormData;

export interface RegisterFieldConfig {
  key: RegisterFieldKey;
  id: string;
  label: string;
  type: string;
  placeholder: string;
}

export const REGISTER_FIELD_CONFIGS: RegisterFieldConfig[] = [
  {
    key: "email",
    id: "register-email",
    label: "Enter your e-mail *",
    type: "email",
    placeholder: "example@gmail.com",
  },
  {
    key: "company",
    id: "register-company",
    label: "Enter your company name *",
    type: "text",
    placeholder: "e.g ABC Company",
  },
  {
    key: "password",
    id: "register-password",
    label: "Enter your password *",
    type: "password",
    placeholder: "e.g **********",
  },
  {
    key: "confirmPassword",
    id: "register-confirm-password",
    label: "Confirm your password *",
    type: "password",
    placeholder: "e.g ********",
  },
];

export type ForgetPassFieldKey = keyof ForgetPassFormData;

export interface ForgetPassFieldConfig {
  key: ForgetPassFieldKey;
  id: string;
  label: string;
  type: string;
  placeholder: string;
}

export const FORGET_PASS_FIELD_CONFIGS: ForgetPassFieldConfig[] = [
  {
    key: "email",
    id: "forget-pass-email",
    label: "Email",
    type: "email",
    placeholder: "you@example.com",
  },
];

export type ResetPassFieldKey = keyof ResetPassFormData;

export interface ResetPassFieldConfig {
  key: ResetPassFieldKey;
  id: string;
  label: string;
  type: string;
  placeholder: string;
}

export const RESET_PASS_FIELD_CONFIGS: ResetPassFieldConfig[] = [
  {
    key: "newPassword",
    id: "reset-pass-new-password",
    label: "New password",
    type: "password",
    placeholder: "••••••••",
  },
  {
    key: "confirmPassword",
    id: "reset-pass-confirm-password",
    label: "Confirm password",
    type: "password",
    placeholder: "••••••••",
  },
];

