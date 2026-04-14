"use client";
import toast, { Toast } from "react-hot-toast";
import { FiXCircle, FiCheckCircle } from "react-icons/fi";
import React from "react";

const baseCard =
  "flex items-start gap-3 bg-white dark:bg-gray-800 border border-gray-200 dark:border-gray-700 rounded-xl px-4 py-3 min-w-[280px] max-w-[360px]";
const titleCls = "text-sm font-semibold text-gray-900 dark:text-white";
const msgCls = "text-sm text-gray-600 dark:text-gray-300";
const iconWrap = "mt-0.5 shrink-0";
const closeBtn =
  "ml-auto -mr-1 rounded-md p-1 text-gray-400 hover:text-gray-600 dark:hover:text-gray-200 transition";

const transitionStyle = (t: Toast): React.CSSProperties => ({
  transition: "opacity 500ms cubic-bezier(0.22, 1, 0.36, 1), transform 500ms cubic-bezier(0.22, 1, 0.36, 1)",
  opacity: t.visible ? 1 : 0,
  transform: t.visible ? "translateY(0)" : "translateY(-18px)",
});

function renderError(message: string, t: Toast) {
  return (
    <div className={baseCard} style={transitionStyle(t)}>
      <div className={`${iconWrap} text-red-500`}>
        <FiXCircle className="text-xl" />
      </div>
      <div className="flex-1">
        <p className={titleCls}>Error</p>
        <p className={msgCls}>{message}</p>
      </div>
      <button
        onClick={() => toast.dismiss(t.id)}
        className={closeBtn}
        aria-label="Dismiss"
      >
        ✕
      </button>
    </div>
  );
}

function renderSuccess(message: string, t: Toast) {
  return (
    <div className={baseCard} style={transitionStyle(t)}>
      <div className={`${iconWrap} text-green-600`}>
        <FiCheckCircle className="text-xl" />
      </div>
      <div className="flex-1">
        <p className={titleCls}>Success</p>
        <p className={msgCls}>{message}</p>
      </div>
      <button
        onClick={() => toast.dismiss(t.id)}
        className={closeBtn}
        aria-label="Dismiss"
      >
        ✕
      </button>
    </div>
  );
}

export function showError(message = "Please fix the form errors", id = "form-error") {
  toast.dismiss(id);
  toast.custom((t) => renderError(message, t), { id, duration: 2000, position: "top-center" });
}

export function showSuccess(message = "Action completed", id?: string) {
  const toastId = id || `success-${Date.now()}`;
  toast.custom((t) => renderSuccess(message, t), { id: toastId, duration: 2000, position: "top-center" });
}
