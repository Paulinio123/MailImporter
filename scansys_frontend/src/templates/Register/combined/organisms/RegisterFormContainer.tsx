// Register form container (connects functional hook to UI component)
"use client";
import { useRegisterForm } from '../../functional/organisms/useForm';
import { RegisterFormUI } from '../../ui/organisms/RegisterFormUI';

export const RegisterFormContainer = () => {
  const formProps = useRegisterForm();
  
  return (
    <RegisterFormUI
      formData={formProps.formData}
      errors={formProps.errors}
      isLoading={formProps.isLoading}
      isSuccess={formProps.isSuccess}
      isInvitationContext={formProps.isInvitationContext}
      handleChange={formProps.handleChange}
      handleSubmit={formProps.handleSubmit}
    />
  );
};

