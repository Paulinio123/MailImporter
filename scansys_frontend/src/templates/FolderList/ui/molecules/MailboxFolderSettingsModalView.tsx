"use client";

import Select from "react-select";
import type { StylesConfig } from "react-select";
import { FiFolder, FiChevronRight } from "react-icons/fi";
import { Alert } from "@/components/atoms/Alert";
import { AppModal } from "@/components/atoms/AppModal";
import { AppInlineError } from "@/components/feedback";
import type {
  FolderOption,
  MailboxFolderSettingsModalViewProps,
} from "../../functional/molecules/useMailboxFolderSettingsModal";

function FolderOptionLabel({ label }: { label: string }) {
  const parts = label
    .split(" > ")
    .map((p) => p.trim())
    .filter(Boolean);
  if (parts.length <= 1) {
    return (
      <span className="flex items-center gap-2 font-medium text-gray-900 truncate">
        <FiFolder className="flex-shrink-0 w-4 h-4 text-blue-800" aria-hidden />
        {label}
      </span>
    );
  }
  const breadcrumb = parts.slice(0, -1).join(" › ");
  const name = parts[parts.length - 1];
  return (
    <div className="flex items-center gap-2 min-w-0">
      <FiFolder className="flex-shrink-0 w-4 h-4 text-blue-800" aria-hidden />
      <div className="flex flex-col min-w-0 gap-0.5">
        <span className="text-xs text-gray-500 truncate" title={breadcrumb}>
          {breadcrumb}
        </span>
        <span className="flex items-center gap-1 font-medium text-gray-900 truncate">
          <FiChevronRight className="flex-shrink-0 w-3.5 h-3.5 text-gray-400" aria-hidden />
          {name}
        </span>
      </div>
    </div>
  );
}

const folderSelectStyles: StylesConfig<FolderOption, false> = {
  control: (base, state) => ({
    ...base,
    minHeight: "44px",
    borderColor: state.isFocused ? "#6366f1" : "#e5e7eb",
    boxShadow: state.isFocused ? "0 0 0 2px rgba(99, 102, 241, 0.2)" : "none",
    borderRadius: "0.75rem",
    "&:hover": { borderColor: state.isFocused ? "#6366f1" : "#d1d5db" },
  }),
  menu: (base) => ({
    ...base,
    zIndex: 50,
    borderRadius: "0.75rem",
    overflow: "hidden",
    boxShadow:
      "0 10px 40px -10px rgba(0,0,0,0.15), 0 0 0 1px rgba(0,0,0,0.05)",
    marginTop: "6px",
    padding: "4px",
  }),
  menuList: (base) => ({
    ...base,
    maxHeight: 280,
    padding: "4px",
  }),
  option: (base, state) => ({
    ...base,
    borderRadius: "0.5rem",
    padding: "10px 12px",
    fontSize: "0.875rem",
    backgroundColor: state.isFocused ? "#f5f3ff" : "transparent",
    color: state.isFocused ? "#3730a3" : "#374151",
    "&:active": { backgroundColor: "#ede9fe" },
  }),
  singleValue: (base) => ({
    ...base,
    color: "#111827",
  }),
  menuPortal: (base) => ({
    ...base,
    zIndex: 80,
  }),
};

export function MailboxFolderSettingsModalView({
  isOpen,
  userEmail,
  connectSuccessBanner,
  onClose,
  loading,
  saving,
  error,
  folderOptions,
  importValue,
  processedValue,
  handleImportChange,
  handleProcessedChange,
  handleSave,
  providerLabel,
  canSave,
  menuPortalTarget,
}: MailboxFolderSettingsModalViewProps) {
  if (!isOpen) return null;

  return (
    <AppModal
      isOpen={isOpen}
      onClose={onClose}
      closeOnOverlay={false}
      overlayClassName="z-[60]"
      panelClassName="max-w-lg p-6 rounded-xl border-gray-100 shadow-2xl space-y-4"
    >
        <div className="flex items-start justify-between gap-3">
          <div>
            <h2 className="text-xl font-semibold text-gray-900">
              Mailbox Folder Settings
            </h2>
            <p className="text-sm text-gray-500 mt-1">
              Configure the default folders used for importing and exporting
              documents for{" "}
              <span className="font-medium text-gray-800">
                {providerLabel}
              </span>{" "}
              ({userEmail}).
            </p>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="p-1.5 rounded-full hover:bg-gray-100 text-gray-500"
            aria-label="Close"
          >
            <svg
              className="w-5 h-5"
              fill="none"
              viewBox="0 0 24 24"
              stroke="currentColor"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M6 18L18 6M6 6l12 12"
              />
            </svg>
          </button>
        </div>

        {connectSuccessBanner ? (
          <Alert
            variant="success"
            title="Connected successfully"
            description={connectSuccessBanner}
            className="!mb-0"
          />
        ) : null}

        <AppInlineError message={error} />

        <div className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Import folder
            </label>
            <p className="text-xs text-gray-500 mb-2">
              New invoices will be fetched from this folder only (unprocessed
              emails).
            </p>
            <Select<FolderOption, false>
              classNamePrefix="mailbox-import-folder"
              isDisabled={loading || folderOptions.length === 0}
              options={folderOptions}
              value={importValue}
              onChange={handleImportChange}
              menuPortalTarget={menuPortalTarget}
              menuPosition="fixed"
              formatOptionLabel={(option) => (
                <FolderOptionLabel label={option.label} />
              )}
              styles={folderSelectStyles}
              placeholder={
                loading
                  ? "Loading folders..."
                  : folderOptions.length === 0
                  ? "No folders available"
                  : "Select import folder"
              }
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Archive folder (processed)
            </label>
            <p className="text-xs text-gray-500 mb-2">
              Processed emails can be moved to this folder.
            </p>
            <Select<FolderOption, false>
              classNamePrefix="mailbox-processed-folder"
              isDisabled={loading || folderOptions.length === 0}
              options={folderOptions}
              value={processedValue}
              onChange={handleProcessedChange}
              menuPortalTarget={menuPortalTarget}
              menuPosition="fixed"
              formatOptionLabel={(option) => (
                <FolderOptionLabel label={option.label} />
              )}
              styles={folderSelectStyles}
              placeholder={
                loading
                  ? "Loading folders..."
                  : folderOptions.length === 0
                  ? "No folders available"
                  : "Select archive folder"
              }
            />
          </div>
        </div>

        <div className="flex justify-end gap-3 pt-2">
          <button
            type="button"
            onClick={onClose}
            className="px-4 py-2 text-sm font-medium text-gray-700 border border-gray-300 rounded-lg hover:bg-gray-50"
          >
            Cancel
          </button>
          <button
            type="button"
            onClick={() => void handleSave()}
            disabled={!canSave}
            className="px-4 py-2 text-sm font-medium rounded-lg text-white bg-emerald-600 hover:bg-emerald-700 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {saving ? "Saving..." : "Save"}
          </button>
        </div>
    </AppModal>
  );
}
