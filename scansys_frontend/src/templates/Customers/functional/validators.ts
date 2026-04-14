/**
 * Customer form validation. Single place for rules to avoid duplication.
 */
import { validateEmail, validatePassword } from '@/libs/utils/regex.validations';
import type { RegisterCustomerBody, CustomerUpdateBody } from './types';
import type { AddFormErrors, EditFormErrors } from './types';

export function validateAddCustomerForm(form: RegisterCustomerBody): AddFormErrors {
  const err: AddFormErrors = {};
  const emailErr = validateEmail(form.email);
  if (emailErr) err.email = emailErr;
  if (!form.companyName?.trim()) err.companyName = 'Company name is required';
  const pwErr = validatePassword(form.password);
  if (pwErr) err.password = pwErr;
  if (!form.confirmPassword.trim()) err.confirmPassword = 'Confirm your password';
  else if (form.confirmPassword !== form.password) err.confirmPassword = 'Passwords must match';
  return err;
}

export function validateEditCustomerForm(form: CustomerUpdateBody): EditFormErrors {
  const err: EditFormErrors = {};
  if (form.email !== undefined) {
    const emailErr = validateEmail(form.email);
    if (emailErr) err.email = emailErr;
  }
  return err;
}
