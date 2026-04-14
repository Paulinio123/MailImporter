"use client";

import { useEffect, useMemo, useRef, useState } from "react";
import { useRouter } from "next/navigation";
import { toast } from "react-hot-toast";
import { FiBriefcase, FiCheck, FiChevronDown } from "react-icons/fi";
import { useAppDispatch, useAppSelector } from "@/store/hooks";
import store from "@/store";
import { setUser } from "@/store/authSlice";
import {
  fetchDashboardStatsThunk,
  fetchEmailVolumeThunk,
  fetchProviderSplitThunk,
} from "@/store/features/dashboard/dashboardSlice";
import { fetchAccountThunk } from "@/store/features/settings/settingsSlice";
import { fetchIntegrationStatusThunk } from "@/store/integrationStatusSlice";
import { setAllEmails, setEmails, setFolders, setRealTimeEmails } from "@/store/mailSlice";
import {
  fetchOrganizationContextThunk,
  fetchOrganizationAdministrationsThunk,
  switchOrganizationAdministrationThunk,
} from "@/store/features/organizationSettings/organizationSettingsSlice";
import {
  selectActiveAdministrationId,
  selectOrganizationAdministrations,
  selectIsSwitchingAdministration,
  selectOrganizationAdministrationsIsLoading,
} from "@/store/features/organizationSettings/organizationSettingsSelectors";

interface AdministrationOption {
  id: number;
  label: string;
}

const getAdministrationLabel = (item: {
  name?: string;
  companyName?: string;
  administrationNumber?: string;
  id: number;
}) => item.name?.trim() || item.companyName?.trim() || item.administrationNumber?.trim() || `Administration ${item.id}`;

export default function AdministratorSwitcher() {
  const router = useRouter();
  const dispatch = useAppDispatch();
  const wrapperRef = useRef<HTMLDivElement | null>(null);
  const [isOpen, setIsOpen] = useState(false);
  const user = useAppSelector((state) => state.auth.user);
  const administrations = useAppSelector(selectOrganizationAdministrations);
  const isLoadingAdministrations = useAppSelector(selectOrganizationAdministrationsIsLoading);
  const activeAdministrationId = useAppSelector(selectActiveAdministrationId);
  const isSwitchingAdministration = useAppSelector(selectIsSwitchingAdministration);

  // Refetch administration list when the signed-in tenant (organization) changes — not on every user field update.
  useEffect(() => {
    if (!user?.id || !user.organizationId?.trim()) return;
    void dispatch(fetchOrganizationAdministrationsThunk());
  }, [dispatch, user?.id, user?.organizationId]);

  useEffect(() => {
    if (!user?.id) return;
    void dispatch(fetchOrganizationContextThunk())
      .unwrap()
      .then((ctx) => {
        const currentUser = store.getState().auth.user;
        if (!currentUser) return;
        const nextOrganizationId = ctx.organizationId ?? currentUser.organizationId;
        const nextActiveAdministrationId =
          typeof ctx.activeAdministrationId === "number"
            ? ctx.activeAdministrationId
            : currentUser.activeAdministrationId ?? null;
        const nextScopedUserId =
          typeof ctx.scopedUserId === "string" ? ctx.scopedUserId : currentUser.scopedUserId ?? null;
        const nextScopedUserEmail = ctx.scopedUserEmail ?? currentUser.scopedUserEmail;
        const nextRole = ctx.role ?? currentUser.role;
        const nextOrganizationRole = ctx.organizationRole ?? currentUser.organizationRole;
        const nextIsSuperAdmin =
          ctx.isPlatformAdministrator === true ? true : currentUser.isSuperAdmin;

        if (
          nextOrganizationId !== currentUser.organizationId ||
          nextActiveAdministrationId !== (currentUser.activeAdministrationId ?? null) ||
          nextScopedUserId !== (currentUser.scopedUserId ?? null) ||
          nextScopedUserEmail !== currentUser.scopedUserEmail ||
          nextRole !== currentUser.role ||
          nextOrganizationRole !== currentUser.organizationRole ||
          nextIsSuperAdmin !== currentUser.isSuperAdmin
        ) {
          dispatch(
            setUser({
              ...currentUser,
              organizationId: nextOrganizationId,
              activeAdministrationId: nextActiveAdministrationId,
              scopedUserId: nextScopedUserId,
              scopedUserEmail: nextScopedUserEmail,
              role: nextRole,
              organizationRole: nextOrganizationRole,
              isSuperAdmin: nextIsSuperAdmin,
            })
          );
        }
      })
      .catch(() => {});
  }, [dispatch, user?.id, user?.organizationId, user?.activeAdministrationId]);

  const options = useMemo<AdministrationOption[]>(() => {
    const mapped = administrations
      .map((item) => ({
        id: Number(item.id),
        label: getAdministrationLabel(item),
      }))
      .filter((item) => Number.isFinite(item.id) && item.id > 0);

    const unique = new Map<number, AdministrationOption>();
    mapped.forEach((item) => {
      if (!unique.has(item.id)) {
        unique.set(item.id, item);
      }
    });

    return Array.from(unique.values());
  }, [administrations]);

  const selectedAdministrationId =
    typeof activeAdministrationId === "number" ? String(activeAdministrationId) : "";
  const canSwitch = !!user && options.length > 1 && !isSwitchingAdministration;
  const selectedOption = options.find((option) => String(option.id) === selectedAdministrationId);
  const fallbackLabel = isLoadingAdministrations
    ? "Loading administrations..."
    : isSwitchingAdministration
      ? "Switching..."
      : options.length === 1
        ? "Only one administration"
        : "No administrations";

  useEffect(() => {
    if (!isOpen) return;
    const handlePointerDown = (event: MouseEvent) => {
      const target = event.target as Node;
      if (!wrapperRef.current?.contains(target)) {
        setIsOpen(false);
      }
    };
    const handleEscape = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setIsOpen(false);
      }
    };

    document.addEventListener("mousedown", handlePointerDown);
    document.addEventListener("keydown", handleEscape);
    return () => {
      document.removeEventListener("mousedown", handlePointerDown);
      document.removeEventListener("keydown", handleEscape);
    };
  }, [isOpen]);

  const handleChange = async (value: string) => {
    if (!user || !value) return;
    const administrationId = Number(value);
    if (!Number.isFinite(administrationId) || administrationId <= 0) return;
    if (administrationId === activeAdministrationId) return;

    try {
      await dispatch(switchOrganizationAdministrationThunk(administrationId)).unwrap();
      const context = await dispatch(fetchOrganizationContextThunk()).unwrap();
      dispatch(
        setUser({
          ...user,
          organizationId: context.organizationId ?? user.organizationId,
          activeAdministrationId:
            typeof context.activeAdministrationId === "number"
              ? context.activeAdministrationId
              : user.activeAdministrationId ?? null,
          scopedUserId:
            typeof context.scopedUserId === "string"
              ? context.scopedUserId
              : user.scopedUserId ?? null,
          scopedUserEmail: context.scopedUserEmail ?? user.scopedUserEmail,
          role: context.role ?? user.role,
          organizationRole: context.organizationRole ?? user.organizationRole,
        })
      );
      dispatch(setFolders([]));
      dispatch(setEmails([]));
      dispatch(setRealTimeEmails([]));
      dispatch(setAllEmails([]));
      await Promise.all([
        dispatch(fetchDashboardStatsThunk()).unwrap().catch(() => null),
        dispatch(fetchEmailVolumeThunk({ days: 7 })).unwrap().catch(() => null),
        dispatch(fetchProviderSplitThunk()).unwrap().catch(() => null),
        dispatch(fetchAccountThunk()).unwrap().catch(() => null),
        dispatch(fetchIntegrationStatusThunk()).unwrap().catch(() => null),
      ]);
      toast.success("Active administration updated.");
      if (typeof window !== "undefined") {
        window.location.reload();
      } else {
        router.refresh();
      }
    } catch (error) {
      toast.error(error instanceof Error ? error.message : "Unable to switch administration.");
    }
  };

  return (
    <div ref={wrapperRef}>
      <div className="relative hidden lg:block">
        <button
          type="button"
          onClick={() => canSwitch && setIsOpen((prev) => !prev)}
          disabled={!canSwitch || isLoadingAdministrations || isSwitchingAdministration}
          className="flex h-10 w-[280px] capitalize items-center gap-2 rounded-full border border-gray-200 bg-white px-3 text-left text-sm font-medium text-gray-700 shadow-sm transition-colors hover:border-gray-300 hover:bg-gray-50 focus:border-[var(--app-primary)] focus:outline-none focus:ring-2 focus:ring-[color:rgb(var(--brand-rgb)/0.2)] disabled:cursor-not-allowed disabled:bg-gray-100 disabled:text-gray-400"
        >
          <FiBriefcase size={15} className="text-gray-500" />
          <span className="min-w-0 flex-1 truncate">
            {selectedOption?.label ?? fallbackLabel}
          </span>
          <FiChevronDown
            size={15}
            className={`text-gray-500 transition-transform ${isOpen ? "rotate-180" : ""}`}
          />
        </button>
        {isOpen && canSwitch && (
          <div className="absolute right-0 z-40 mt-2 w-[min(92vw,320px)] overflow-hidden rounded-2xl border border-gray-100 bg-white shadow-2xl">
            <div className="px-4 py-3 text-xs font-medium text-gray-500 border-b border-gray-100 bg-gray-50/60">
              Total administrations:{" "}
              <span className="font-semibold text-gray-700">{options.length}</span>
            </div>
            <div className="max-h-72 overflow-y-auto p-1.5">
              {options.map((option) => {
                const isActive = String(option.id) === selectedAdministrationId;
                return (
                  <button
                    key={option.id}
                    type="button"
                    onClick={() => {
                      setIsOpen(false);
                      void handleChange(String(option.id));
                    }}
                    className={`flex capitalize w-full items-center justify-between rounded-lg px-3 py-2.5 text-sm transition-colors ${
                      isActive
                        ? "bg-[color:rgb(var(--brand-rgb)/0.1)] text-[var(--app-primary)]"
                        : "text-gray-700 hover:bg-gray-50"
                    }`}
                  >
                    <span className="truncate pr-3">{option.label}</span>
                    {isActive && <FiCheck size={15} className="shrink-0" />}
                  </button>
                );
              })}
            </div>
          </div>
        )}
      </div>

      <div
        className="lg:hidden fixed left-1/2 z-40 w-[calc(100%-1rem)] max-w-sm -translate-x-1/2"
        style={{ bottom: "max(0.75rem, env(safe-area-inset-bottom))" }}
      >
        <div className="relative">
          <button
            type="button"
            onClick={() => canSwitch && setIsOpen((prev) => !prev)}
            disabled={!canSwitch || isLoadingAdministrations || isSwitchingAdministration}
            className="flex h-11 w-full items-center gap-2 rounded-2xl border border-gray-200 bg-white px-3 text-left text-sm font-medium text-gray-700 shadow-xl transition-colors hover:border-gray-300 hover:bg-gray-50 focus:border-[var(--app-primary)] focus:outline-none focus:ring-2 focus:ring-[color:rgb(var(--brand-rgb)/0.2)] disabled:cursor-not-allowed disabled:bg-gray-100 disabled:text-gray-400"
          >
            <FiBriefcase size={15} className="text-gray-500" />
            <span className="min-w-0 flex-1 truncate">
              {selectedOption?.label ?? fallbackLabel}
            </span>
            <FiChevronDown
              size={15}
              className={`text-gray-500 transition-transform ${isOpen ? "rotate-180" : ""}`}
            />
          </button>

          {isOpen && canSwitch && (
            <div className="absolute bottom-full left-0 z-40 mb-2 w-full overflow-hidden rounded-2xl border border-gray-100 bg-white shadow-2xl">
              <div className="px-4 py-3 text-xs font-medium text-gray-500 border-b border-gray-100 bg-gray-50/60">
                Total administrations:{" "}
                <span className="font-semibold text-gray-700">{options.length}</span>
              </div>
              <div className="max-h-72 overflow-y-auto p-1.5">
                {options.map((option) => {
                  const isActive = String(option.id) === selectedAdministrationId;
                  return (
                    <button
                      key={option.id}
                      type="button"
                      onClick={() => {
                        setIsOpen(false);
                        void handleChange(String(option.id));
                      }}
                      className={`flex w-full items-center justify-between rounded-lg px-3 py-2.5 text-sm transition-colors ${
                        isActive
                          ? "bg-[color:rgb(var(--brand-rgb)/0.1)] text-[var(--app-primary)]"
                          : "text-gray-700 hover:bg-gray-50"
                      }`}
                    >
                      <span className="truncate pr-3">{option.label}</span>
                      {isActive && <FiCheck size={15} className="shrink-0" />}
                    </button>
                  );
                })}
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
