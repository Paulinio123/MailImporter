"use client";
import { useState, useRef, useEffect } from "react";
import { FiGlobe, FiChevronDown, FiCheck } from "react-icons/fi";

const LANGUAGES = [
  { code: "EN-International", name: "EN – International" },
  { code: "NL-Nederland",     name: "NL – Nederland" },
  { code: "NL-België",        name: "NL – België" },
  { code: "FR-France",        name: "FR – France" },
  { code: "FR-Belgique",      name: "FR – Belgique" },
  { code: "DE-Deutschland",   name: "DE – Deutschland" },
  { code: "DE-Luxemburg",     name: "DE – Luxemburg" },
  { code: "FR-Luxembourg",    name: "FR – Luxembourg" },
];

export default function Language() {
  const [isOpen, setIsOpen]         = useState(false);
  const [selected, setSelected]     = useState("EN-International");
  const ref                         = useRef<HTMLDivElement>(null);

  const shortCode = selected.split("-")[0]; // "EN", "NL", etc.

  useEffect(() => {
    const handler = (e: MouseEvent) => {
      if (ref.current && !ref.current.contains(e.target as Node)) setIsOpen(false);
    };
    document.addEventListener("mousedown", handler);
    return () => document.removeEventListener("mousedown", handler);
  }, []);

  return (
    <div ref={ref} className="relative">
      <button
        onClick={() => setIsOpen((v) => !v)}
        className="flex items-center gap-1.5 px-3 py-1.5 rounded-full border border-gray-200 hover:border-gray-300 hover:bg-gray-50 text-sm font-medium text-gray-600 transition-all duration-200 shadow-sm"
      >
        <FiGlobe size={14} className="text-gray-400" />
        <span>{shortCode}</span>
        <FiChevronDown
          size={13}
          className={`text-gray-400 transition-transform duration-200 ${isOpen ? "rotate-180" : ""}`}
        />
      </button>

      {isOpen && (
        <div className="absolute right-0 mt-2 w-52 bg-white rounded-2xl border border-gray-100 shadow-2xl z-50 overflow-hidden py-1.5">
          {LANGUAGES.map((lang) => (
            <button
              key={lang.code}
              onClick={() => { setSelected(lang.code); setIsOpen(false); }}
              className={`w-full flex items-center justify-between px-4 py-2.5 text-sm transition-colors
                ${selected === lang.code
                  ? "bg-brand/5 text-brand font-medium"
                  : "text-gray-700 hover:bg-gray-50"
                }`}
            >
              <span>{lang.name}</span>
              {selected === lang.code && <FiCheck size={14} className="text-brand" />}
            </button>
          ))}
        </div>
      )}
    </div>
  );
}
