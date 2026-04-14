"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { AppPageLoading } from "@/components/feedback";
import { useAppSelector } from "@/store/hooks";
import { ROUTES } from "@/configs/urlConstants";

export default function Home() {
  const router = useRouter();
  const user = useAppSelector((state) => state.auth.user);
  const isInitialized = useAppSelector((state) => state.auth.isInitialized);

  useEffect(() => {
    if (!isInitialized) return;

    const timer = setTimeout(() => {
      if (user?.email) {
        router.replace(ROUTES.DASHBOARD);
      } else {
        router.replace(ROUTES.LOGIN);
      }
    }, 300);
  
    return () => clearTimeout(timer);
  }, [router, user, isInitialized]);
  

  return <AppPageLoading message="Redirecting…" />;
}
