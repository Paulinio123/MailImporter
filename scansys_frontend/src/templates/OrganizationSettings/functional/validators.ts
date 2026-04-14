import type {
  OrganizationStepOneFormData,
  OrganizationStepOneFormErrors,
} from './types';

/** API / Redux can omit keys; treat as empty string so validation never throws on `.trim()`. */
const t = (value: string | undefined | null) => (value ?? '').trim();
const len = (value: string | undefined | null) => (value ?? '').length;

export function validateOrganizationStepOneForm(
  form: OrganizationStepOneFormData
): OrganizationStepOneFormErrors {
  const errors: OrganizationStepOneFormErrors = {};

  if (!t(form.companyName)) errors.companyName = 'Company name is required.';
  if (!t(form.streetAndNumber)) errors.streetAndNumber = 'Street and number is required.';
  if (!t(form.postalCode)) errors.postalCode = 'Postal code is required.';
  if (!t(form.city)) errors.city = 'City is required.';
  if (!t(form.country)) errors.country = 'Country is required.';
  if (!t(form.chamberOfCommerceNumber)) {
    errors.chamberOfCommerceNumber = 'Chamber of Commerce Number is required.';
  }
  if (!t(form.vatNumber)) errors.vatNumber = 'VAT Number is required.';

  if (t(form.emailAddress) && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(t(form.emailAddress))) {
    errors.emailAddress = 'Enter a valid email address.';
  }

  if (t(form.contactPersonEmail) && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(t(form.contactPersonEmail))) {
    errors.contactPersonEmail = 'Enter a valid contact person email.';
  }

  if (t(form.website) && !/^https?:\/\/.+/i.test(t(form.website))) {
    errors.website = 'Website must start with http:// or https://';
  }

  if (len(form.companyName) > 255) errors.companyName = 'Maximum length is 255 characters.';
  if (len(form.administrationNumber) > 100) {
    errors.administrationNumber = 'Maximum length is 100 characters.';
  }
  if (len(form.phoneNumber) > 50) errors.phoneNumber = 'Maximum length is 50 characters.';
  if (len(form.emailAddress) > 255) errors.emailAddress = 'Maximum length is 255 characters.';
  if (len(form.website) > 255) errors.website = 'Maximum length is 255 characters.';
  if (len(form.contactPersonName) > 255) {
    errors.contactPersonName = 'Maximum length is 255 characters.';
  }
  if (len(form.contactPersonEmail) > 255) {
    errors.contactPersonEmail = 'Maximum length is 255 characters.';
  }
  if (len(form.contactPersonPhone) > 50) {
    errors.contactPersonPhone = 'Maximum length is 50 characters.';
  }
  if (len(form.streetAndNumber) > 255) {
    errors.streetAndNumber = 'Maximum length is 255 characters.';
  }
  if (len(form.postalCode) > 20) errors.postalCode = 'Maximum length is 20 characters.';
  if (len(form.city) > 150) errors.city = 'Maximum length is 150 characters.';
  if (len(form.country) > 150) errors.country = 'Maximum length is 150 characters.';
  if (len(form.chamberOfCommerceNumber) > 100) {
    errors.chamberOfCommerceNumber = 'Maximum length is 100 characters.';
  }
  if (len(form.vatNumber) > 100) errors.vatNumber = 'Maximum length is 100 characters.';
  if (len(form.iban) > 100) errors.iban = 'Maximum length is 100 characters.';
  if (len(form.gAccount) > 100) errors.gAccount = 'Maximum length is 100 characters.';
  if (len(form.glnNumber) > 100) errors.glnNumber = 'Maximum length is 100 characters.';
  if (len(form.oinOrOino) > 100) errors.oinOrOino = 'Maximum length is 100 characters.';

  return errors;
}

export const hasOrganizationStepOneErrors = (errors: OrganizationStepOneFormErrors) =>
  Object.values(errors).some(Boolean);
