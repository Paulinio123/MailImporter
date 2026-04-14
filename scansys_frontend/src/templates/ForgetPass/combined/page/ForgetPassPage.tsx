// ForgetPass page composition
"use client";
import { AuthMarketingSplitLayout } from "@/templates/Auth/ui/organisms/AuthMarketingSplitLayout";
import { ForgetPassFormContainer } from "../organisms/ForgetPassFormContainer";

export const ForgetPassPage = () => {
  return (
    <AuthMarketingSplitLayout>
      <ForgetPassFormContainer />
    </AuthMarketingSplitLayout>
  );
};
