// ForgetPass form container (connects functional hook to UI component)
"use client";
import { useForgetPassForm } from "../../functional/organisms/useForm";
import { ForgetPassFormUI } from "../../ui/organisms/ForgetPassFormUI";

export const ForgetPassFormContainer = () => {
  const formProps = useForgetPassForm();

  return (
    <ForgetPassFormUI
      formData={formProps.formData}
      errors={formProps.errors}
      isLoading={formProps.isLoading}
      isSuccess={formProps.isSuccess}
      handleChange={formProps.handleChange}
      handleSubmit={formProps.handleSubmit}
    />
  );
};
