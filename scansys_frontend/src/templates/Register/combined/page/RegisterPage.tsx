// Register page composition
"use client";
import { AuthMarketingSplitLayout } from "@/templates/Auth/ui/organisms/AuthMarketingSplitLayout";
import { RegisterFormContainer } from "../organisms/RegisterFormContainer";
import { useRegisterPage } from "../../functional/page/useRegisterPage";

export const RegisterPage = () => {
  useRegisterPage();

  return (
    <AuthMarketingSplitLayout>
      <RegisterFormContainer />
    </AuthMarketingSplitLayout>
  );
};

