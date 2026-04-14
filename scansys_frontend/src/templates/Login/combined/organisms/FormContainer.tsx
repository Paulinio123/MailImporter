// Login form container (connects functional hook to UI component)
"use client";
import { useForm } from '../../functional/organisms/useForm';
import { FormUI } from '../../ui/organisms/FormUI';

export const FormContainer = () => {
  const formProps = useForm();

  return (
    <FormUI
      formData={formProps.formData}
      errors={formProps.errors}
      isLoading={formProps.isLoading}
      isSuccess={formProps.isSuccess}
      onInputChange={formProps.handleInputChange}
      onSubmit={formProps.handleSubmit}
      step={formProps.step}
      twoFactorEmail={formProps.twoFactorEmail}
      twoFactorCode={formProps.twoFactorCode}
      onTwoFactorCodeChange={formProps.setTwoFactorCode}
      onVerify2FA={formProps.handleVerify2FA}
      twoFactorError={formProps.twoFactorError}
      isVerifying={formProps.isVerifying}
    />
  );
};

