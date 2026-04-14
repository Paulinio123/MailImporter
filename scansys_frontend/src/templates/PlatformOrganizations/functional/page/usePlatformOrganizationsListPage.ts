import { useEffect, useMemo, useState } from "react";
import { useRouter } from "next/navigation";
import { useAuthContext } from "@/contexts/AuthContext";
import { ROUTES } from "@/configs/urlConstants";
import {
  fetchPlatformOrganizationsPagedApi,
  type PlatformOrganizationSummary,
} from "@/store/features/organizationSettings/organizationSettingsApi";
import {
  PLATFORM_ORG_FILTERS,
  PLATFORM_ORG_ROLE_FILTER_OPTIONS,
  PLATFORM_ORG_STATUS_FILTER_OPTIONS,
  PLATFORM_ORG_PAGE_SIZE_OPTIONS,
  type PlatformOrgColumnKey,
} from "../constants";
import type {
  PlatformOrganizationsCellValue,
  UsePlatformOrganizationsListPageReturn,
} from "../types";

const SEARCH_DEBOUNCE_MS = 350;

const renderCount = (value?: number) =>
  typeof value === "number" && Number.isFinite(value) && value >= 0 ? value : "—";

const normalizeStatus = (status?: string) => {
  const raw = status?.trim();
  return raw && raw.length > 0 ? raw : "Unknown";
};

const normalizeRole = (role?: string) => {
  const raw = role?.trim();
  return raw && raw.length > 0 ? raw : "Unknown";
};

const getStatusBadgeClass = (status?: string) => {
  const normalized = normalizeStatus(status).toLowerCase();
  if (normalized === "active") return "bg-emerald-50 text-emerald-700";
  if (normalized === "inactive" || normalized === "suspended") {
    return "bg-amber-50 text-amber-700";
  }
  return "bg-slate-100 text-slate-600";
};

export function usePlatformOrganizationsListPage(): UsePlatformOrganizationsListPageReturn {
  const router = useRouter();
  const { user, isInitialized } = useAuthContext();
  const [rows, setRows] = useState<PlatformOrganizationSummary[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(true);
  const [err, setErr] = useState<string | null>(null);
  const [search, setSearch] = useState("");
  const [debouncedSearch, setDebouncedSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState<string>(PLATFORM_ORG_FILTERS.allStatuses);
  const [roleFilter, setRoleFilter] = useState<string>(PLATFORM_ORG_FILTERS.allRoles);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState<number>(PLATFORM_ORG_PAGE_SIZE_OPTIONS[0]);

  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedSearch(search.trim());
    }, SEARCH_DEBOUNCE_MS);
    return () => clearTimeout(timer);
  }, [search]);

  useEffect(() => {
    if (!isInitialized) return;
    if (!user?.isSuperAdmin) {
      router.replace(ROUTES.DASHBOARD);
      return;
    }
    let cancelled = false;
    setLoading(true);
    setErr(null);
    const query = {
      search: debouncedSearch || undefined,
      role: roleFilter === PLATFORM_ORG_FILTERS.allRoles ? undefined : roleFilter,
      status:
        statusFilter === PLATFORM_ORG_FILTERS.allStatuses ? undefined : statusFilter,
      page,
      pageSize,
    };
    void fetchPlatformOrganizationsPagedApi(query)
      .then((data) => {
        if (cancelled) return;
        setRows(data.items);
        setTotalCount(data.totalCount);
        if (page !== data.page) setPage(data.page);
      })
      .catch((e) => {
        if (!cancelled) {
          setErr(e instanceof Error ? e.message : "Failed to load organizations.");
        }
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });
    return () => {
      cancelled = true;
    };
  }, [isInitialized, user?.isSuperAdmin, router, page, pageSize, roleFilter, debouncedSearch, statusFilter]);

  const statusOptions = useMemo(
    () => [...PLATFORM_ORG_STATUS_FILTER_OPTIONS],
    []
  );

  const roleOptions = useMemo(
    () => [...PLATFORM_ORG_ROLE_FILTER_OPTIONS],
    []
  );

  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));

  useEffect(() => {
    setPage(1);
  }, [debouncedSearch, roleFilter, statusFilter, pageSize]);

  const paginatedRows = useMemo(() => rows, [rows]);

  const getCellValue = (
    org: PlatformOrganizationSummary,
    key: PlatformOrgColumnKey
  ): PlatformOrganizationsCellValue => {
    switch (key) {
      case "name":
        return {
          type: "text",
          value: org.name || "Unnamed organization",
          strong: true,
        };
      case "userCount":
        return {
          type: "text",
          value: String(renderCount(org.userCount)),
          strong: true,
        };
      case "administrationCount":
        return {
          type: "text",
          value: String(renderCount(org.administrationCount)),
          strong: true,
        };
      case "role":
        return {
          type: "text",
          value: normalizeRole(org.role),
        };
      case "status":
        return {
          type: "status",
          value: normalizeStatus(org.status),
          className: getStatusBadgeClass(org.status),
        };
      case "action":
        return {
          type: "action",
          organizationId: org.id,
          label: "View",
        };
      default:
        return {
          type: "text",
          value: "",
        };
    }
  };

  return {
    loading,
    err,
    rows,
    paginatedRows,
    totalCount,
    statusOptions,
    roleOptions,
    search,
    statusFilter,
    roleFilter,
    page,
    totalPages,
    pageSize,
    setSearch,
    setStatusFilter,
    setRoleFilter,
    setPage,
    setPageSize,
    getCellValue,
  };
}

