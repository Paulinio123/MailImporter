import { Suspense } from "react";
import { AppPageLoading } from "@/components/feedback";
import { LoginPage } from "@/templates/Login/combined/page/LoginPage";

export default function Login() {
  return (
    <Suspense fallback={<AppPageLoading message="Loading login…" />}>
      <LoginPage />
    </Suspense>
  );
}
