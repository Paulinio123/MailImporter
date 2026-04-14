"use client";
import React from 'react';
import { FiX } from 'react-icons/fi';

// ─── Overlay backdrop ─────────────────────────────────────────────────────────

export const ModalOverlay = ({ children }: { children: React.ReactNode }) => (
  <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/40 backdrop-blur-sm">
    {children}
  </div>
);

// ─── White panel ──────────────────────────────────────────────────────────────

export const ModalPanel = ({ children }: { children: React.ReactNode }) => (
  <div className="relative bg-white rounded-2xl shadow-2xl w-full max-w-md overflow-hidden">
    {children}
  </div>
);

// ─── Coloured header strip ────────────────────────────────────────────────────

interface ModalHeaderProps {
  icon: React.ReactNode;
  title: string;
  subtitle: string;
  onClose: () => void;
  headerClass: string;
}

export const ModalHeader: React.FC<ModalHeaderProps> = ({
  icon, title, subtitle, onClose, headerClass,
}) => (
  <div className={`px-6 py-5 flex items-center gap-4 ${headerClass}`}>
    <div className="w-11 h-11 rounded-xl bg-white/20 flex items-center justify-center flex-shrink-0">
      {icon}
    </div>
    <div className="flex-1 min-w-0">
      <h2 className="text-base font-semibold text-white leading-tight">{title}</h2>
      <p className="text-xs text-white/70 mt-0.5">{subtitle}</p>
    </div>
    <button
      onClick={onClose}
      className="w-8 h-8 rounded-lg bg-white/10 hover:bg-white/20 flex items-center justify-center text-white transition-colors flex-shrink-0"
    >
      <FiX size={15} />
    </button>
  </div>
);
