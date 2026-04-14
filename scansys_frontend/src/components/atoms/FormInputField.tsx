"use client";

interface FormInputFieldProps {
  id: string;
  label: string;
  type?: string;
  value: string;
  onChange: (value: string) => void;
  placeholder?: string;
  required?: boolean;
  maxLength?: number;
  containerClassName?: string;
  labelClassName?: string;
  inputClassName?: string;
}

export const FormInputField: React.FC<FormInputFieldProps> = ({
  id,
  label,
  type = "text",
  value,
  onChange,
  placeholder,
  required = false,
  maxLength,
  containerClassName = "",
  labelClassName = "",
  inputClassName = "",
}) => {
  return (
    <div className={containerClassName}>
      <label
        htmlFor={id}
        className={`block text-sm font-medium text-gray-700 mb-2 ${labelClassName}`}
      >
        {label}
      </label>
      <input
        id={id}
        type={type}
        value={value ?? ""}
        onChange={(e) => onChange(e.target.value)}
        className={`w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent outline-none transition-all ${inputClassName}`}
        placeholder={placeholder}
        required={required}
        maxLength={maxLength}
      />
    </div>
  );
};

