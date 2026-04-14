// Login page composition
"use client";
import { AuthMarketingSplitLayout } from "@/templates/Auth/ui/organisms/AuthMarketingSplitLayout";
import { FormContainer } from "../organisms/FormContainer";

export const LoginPage = () => {
  return (
    <AuthMarketingSplitLayout>
      <FormContainer />
    </AuthMarketingSplitLayout>
  );
};

