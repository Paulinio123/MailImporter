// ResetPass form container (connects functional hook to UI component)
"use client";
import { useSearchParams } from "next/navigation";
import { useResetPassForm } from "../../functional/organisms/useForm";
import { ResetPassFormUI } from "../../ui/organisms/ResetPassFormUI";

export const ResetPassFormContainer = () => {
  const searchParams = useSearchParams();
  const token = searchParams.get("token");
  const formProps = useResetPassForm(token);

  return (
    <ResetPassFormUI
      formData={formProps.formData}
      errors={formProps.errors}
      isLoading={formProps.isLoading}
      isSuccess={formProps.isSuccess}
      handleChange={formProps.handleChange}
      handleSubmit={formProps.handleSubmit}
    />
  );
};
