"use client";

import { usePathname } from "next/navigation";
import { Breadcrumbs, getBreadcrumbsFromPath } from "@/components/atoms/Breadcrumbs";

export default function GlobalBreadcrumbBar() {
  const path = usePathname();
  const breadcrumbs = getBreadcrumbsFromPath(path);

  return (
    <div className="border-b border-gray-100 bg-white px-3 sm:px-4 md:px-8 py-2">
      <Breadcrumbs items={breadcrumbs} className="text-xs sm:text-sm" />
    </div>
  );
}
