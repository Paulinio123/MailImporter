"use client";

import { useRef, useCallback } from "react";
import { Input } from "@/components/atoms/Input";
import { AppFieldError } from "@/components/feedback";

const DIGIT_COUNT = 6;

export interface VerificationCodeInputProps {
  /** Current code value (0–6 digits). */
  code: string;
  /** Called when the code changes. */
  onCodeChange: (code: string) => void;
  /** Whether to show error styling on the boxes. */
  hasError?: boolean;
  /** Disable all inputs. */
  disabled?: boolean;
  /** Optional label above the digit boxes. */
  label?: string;
  /** Optional error message shown below the boxes. */
  errorMessage?: string | null;
  /** Optional class name for the container. */
  className?: string;
  /** Optional class name for the digit boxes. */
  classNameBoxes?: string;
}

export function VerificationCodeInput({
  code,
  onCodeChange,
  hasError = false,
  disabled = false,
  label,
  errorMessage,
  className = "",
  classNameBoxes = "",
}: VerificationCodeInputProps) {
  const inputRefs = useRef<(HTMLInputElement | null)[]>([]);
  const digits = Array.from({ length: DIGIT_COUNT }, (_, i) => code[i] ?? "");

  const setCodeAt = useCallback(
    (index: number, char: string) => {
      const base = Array.from({ length: DIGIT_COUNT }, (_, i) => code[i] ?? "");
      base[index] = char;
      onCodeChange(base.join(""));
    },
    [code, onCodeChange]
  );

  const handleKeyDown = useCallback(
    (index: number, e: React.KeyboardEvent<HTMLInputElement>) => {
      if (e.key === "Backspace") {
        e.preventDefault();
        if (digits[index]) {
          setCodeAt(index, "");
          return;
        }
        if (index > 0) {
          inputRefs.current[index - 1]?.focus();
          setCodeAt(index - 1, "");
        }
        return;
      }
      if (e.key === "Delete") {
        e.preventDefault();
        setCodeAt(index, "");
        return;
      }
      if (e.key === "ArrowLeft" && index > 0) {
        e.preventDefault();
        inputRefs.current[index - 1]?.focus();
        return;
      }
      if (e.key === "ArrowRight" && index < DIGIT_COUNT - 1) {
        e.preventDefault();
        inputRefs.current[index + 1]?.focus();
        return;
      }
    },
    [digits, setCodeAt]
  );

  const handleChange = useCallback(
    (index: number, value: string) => {
      const onlyDigits = value.replace(/\D/g, "");
      if (!onlyDigits) {
        setCodeAt(index, "");
        return;
      }
      const digit = onlyDigits.slice(-1);
      setCodeAt(index, digit);
      if (index < DIGIT_COUNT - 1) inputRefs.current[index + 1]?.focus();
    },
    [setCodeAt]
  );

  const handlePaste = useCallback(
    (e: React.ClipboardEvent) => {
      e.preventDefault();
      const pasted = e.clipboardData
        .getData("text")
        .replace(/\D/g, "")
        .slice(0, DIGIT_COUNT);
      if (pasted) {
        onCodeChange(pasted);
        const nextIndex = Math.min(pasted.length, DIGIT_COUNT - 1);
        inputRefs.current[nextIndex]?.focus();
      }
    },
    [onCodeChange]
  );

  const boxClass = `!w-10 !h-10 sm:!w-12 sm:!h-12 p-0 rounded-lg border-2 text-center text-lg font-semibold [appearance:textfield] [&::-webkit-outer-spin-button]:appearance-none [&::-webkit-inner-spin-button]:appearance-none ${
    hasError
      ? "border-red-300 bg-red-50/50 focus:border-red-400 focus:ring-2 focus:ring-red-400/20"
      : "border-gray-200 bg-gray-50 focus:border-[var(--brand)] focus:bg-white focus:ring-2 focus:ring-[var(--brand)]/20"
  }`;

  return (
    <div className={className}>
      {label ? (
        <label className="block text-sm font-semibold text-gray-700 mb-2">
          {label}
        </label>
      ) : null}
      <div className={`flex justify-center gap-1.5 sm:gap-2 min-w-0 ${classNameBoxes}`}>
        {digits.map((digit, i) => (
          <div key={i} className="flex-shrink-0 w-10 sm:w-12">
            <Input
              ref={(el) => {
                inputRefs.current[i] = el;
              }}
              label=""
              type="text"
              inputMode="numeric"
              maxLength={1}
              autoComplete={i === 0 ? "one-time-code" : "off"}
              value={digit}
              onChange={(e) => handleChange(i, e.target.value)}
              onKeyDown={(e) => handleKeyDown(i, e)}
              onPaste={handlePaste}
              onFocus={(e) => e.currentTarget.select()}
              disabled={disabled}
              className={boxClass}
              aria-label={`Digit ${i + 1}`}
            />
          </div>
        ))}
      </div>
      <AppFieldError
        size="md"
        message={errorMessage}
        icon={
          <svg
            className="h-4 w-4"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
            aria-hidden
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
            />
          </svg>
        }
      />
    </div>
  );
}
