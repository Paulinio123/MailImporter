import { Suspense } from "react";
import { AppPageLoading } from "@/components/feedback";
import { RegisterPage } from "@/templates/Register/combined/page/RegisterPage";

export default function Register() {
  return (
    <Suspense fallback={<AppPageLoading message="Loading register…" />}>
      <RegisterPage />
    </Suspense>
  );
}
