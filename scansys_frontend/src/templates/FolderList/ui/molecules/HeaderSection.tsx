"use client";
import Select from "react-select";
import type { SingleValue, StylesConfig } from "react-select";
import { FiFolder, FiChevronRight } from "react-icons/fi";
import type {
  ActionSelectOption,
  FolderSelectOption,
  Provider,
} from "../../functional/types";

interface HeaderSectionProps {
  providerLabel: string;
  isConnected: boolean;
  selectedFolderLabel?: string;
  folderOptions: FolderSelectOption[];
  selectedFolderOption: FolderSelectOption | null;
  actionOptions: ActionSelectOption[];
  onFolderChange: (folderId: string) => void;
  foldersCount: number;
  provider: Provider;
  headerActionSelection: ActionSelectOption | null;
  onHeaderActionSelection: (option: SingleValue<ActionSelectOption>) => void;
}

function FolderOptionLabel({ label }: { label: string }) {
  const parts = label.split(" > ").map((p) => p.trim()).filter(Boolean);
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

export const HeaderSection = ({
  providerLabel,
  isConnected,
  selectedFolderLabel,
  folderOptions,
  selectedFolderOption,
  actionOptions,
  onFolderChange,
  foldersCount,
  provider,
  headerActionSelection,
  onHeaderActionSelection,
}: HeaderSectionProps) => {

  const handleSelectChange = (option: SingleValue<FolderSelectOption>) => {
    if (option) {
      onFolderChange(option.value);
    }
  };

  const folderSelectStyles: StylesConfig<FolderSelectOption, false> = {
    control: (base, state) => ({
      ...base,
      minHeight: "48px",
      borderColor: state.isFocused ? "#6366f1" : "#e5e7eb",
      boxShadow: state.isFocused ? "0 0 0 2px rgba(99, 102, 241, 0.2)" : "none",
      borderRadius: "0.75rem",
      "&:hover": { borderColor: state.isFocused ? "#6366f1" : "#d1d5db" },
    }),
    menu: (base) => ({
      ...base,
      zIndex: 40,
      borderRadius: "0.75rem",
      overflow: "hidden",
      boxShadow: "0 10px 40px -10px rgba(0,0,0,0.15), 0 0 0 1px rgba(0,0,0,0.05)",
      marginTop: "6px",
      padding: "4px",
    }),
    menuList: (base) => ({
      ...base,
      maxHeight: 320,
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
    placeholder: (base) => ({
      ...base,
      color: "#9ca3af",
    }),
  };

  const actionSelectStyles: StylesConfig<ActionSelectOption, false> = {
    control: (base) => ({
      ...base,
      borderColor: "#d1d5db",
      boxShadow: "none",
      minHeight: "48px",
      borderRadius: "0.75rem",
      "&:hover": { borderColor: "#9ca3af" },
    }),
    menu: (base) => ({
      ...base,
      zIndex: 40,
    }),
  };

  return (
    <>
      <p className="text-xs uppercase tracking-[0.2em] text-gray-400 mb-2">
        {providerLabel} workspace
      </p>
      <div className="flex md:flex-row flex-col w-full justify-between items-center gap-4">
        <div className="flex flex-col lg:flex-row items-start lg:items-center justify-between gap-4 w-full">
          <div className="space-y-2">
            <h1 className="text-3xl font-semibold text-gray-900">
              Folders & emails
            </h1>
            <div className="flex flex-wrap items-center gap-2 text-sm">
              <span className="font-medium text-gray-900">{providerLabel}</span>
              <span className="text-blue-900">
                ({isConnected ? "Live connection enabled" : "Manual mode"})
              </span>
              {selectedFolderLabel && (
                <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-gray-100 text-gray-800 text-xs">
                  <span className="font-semibold text-gray-600 uppercase tracking-wide">
                    Folder:
                  </span>
                  <span className="text-gray-900">{selectedFolderLabel}</span>
                </span>
              )}
            </div>
          </div>
        </div>
        <div className="flex flex-col gap-4 lg:flex-row w-full lg:w-auto items-stretch lg:items-center">
          <div className="flex-1 min-w-xs">
            <label className="text-sm font-medium text-gray-700 mb-2 block">
              Select folder
            </label>
            <Select<FolderSelectOption, false>
              classNamePrefix="folder-select"
              options={folderOptions}
              value={selectedFolderOption}
              onChange={handleSelectChange}
              formatOptionLabel={(option) => (
                <FolderOptionLabel label={option.label} />
              )}
              placeholder={
                provider === "outlook"
                  ? "Choose an Outlook folder"
                  : provider === "imap"
                  ? "Choose a Microsoft Exchange Server folder"
                  : "Choose a Gmail label"
              }
              styles={folderSelectStyles}
              isDisabled={foldersCount === 0}
              noOptionsMessage={() =>
                foldersCount === 0 ? "No folders loaded yet" : "No matches"
              }
            />
          </div>
          <div className="flex-1 min-w-xs">
              <label className="text-sm font-medium text-gray-700 mb-2 block">
                Quick actions
              </label>
              <Select<ActionSelectOption, false>
                classNamePrefix="action-select"
                options={actionOptions}
                value={headerActionSelection}
                onChange={onHeaderActionSelection}
                placeholder="Choose an action"
                isOptionDisabled={(option) => Boolean(option.disabled)}
                styles={actionSelectStyles}
              />
          </div>
        </div>
      </div>
    </>
  );
};

