"use client";
import { FormInputField } from '@/components/atoms/FormInputField';
import { AppFieldError } from '@/components/feedback';

interface SettingsFieldProps {
  id: string;
  label: string;
  type?: string;
  value: string;
  placeholder?: string;
  error?: string;
  disabled?: boolean;
  onChange: (value: string) => void;
  rightSlot?: React.ReactNode;
}

export const SettingsField: React.FC<SettingsFieldProps> = ({
  id,
  label,
  type = 'text',
  value,
  placeholder,
  error,
  disabled,
  onChange,
  rightSlot,
}) => (
  <div>
    <div className="relative">
      <FormInputField
        id={id}
        label={label}
        type={type}
        value={value}
        placeholder={placeholder}
        onChange={onChange}
        inputClassName={[
          'pr-10 transition-colors focus:ring-brand/30 focus:border-brand',
          error ? 'border-red-400 bg-red-50/30' : 'hover:border-gray-400',
          disabled ? 'bg-gray-50 text-gray-500 cursor-not-allowed opacity-70' : '',
          rightSlot ? 'pr-10' : '',
        ].join(' ')}
        required={false}
      />
      {rightSlot && (
        <div className="absolute bottom-0 right-0 flex items-center pr-3 h-[42px]">
          {rightSlot}
        </div>
      )}
    </div>
    <AppFieldError message={error} />
  </div>
);
