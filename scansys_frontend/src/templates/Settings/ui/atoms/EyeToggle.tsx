"use client";
import { FiEye, FiEyeOff } from 'react-icons/fi';

interface EyeToggleProps {
  visible: boolean;
  onToggle: () => void;
}

export const EyeToggle: React.FC<EyeToggleProps> = ({ visible, onToggle }) => (
  <button
    type="button"
    onClick={onToggle}
    className="text-gray-400 hover:text-gray-600 transition-colors"
    tabIndex={-1}
    aria-label={visible ? 'Hide password' : 'Show password'}
  >
    {visible ? <FiEyeOff size={16} /> : <FiEye size={16} />}
  </button>
);
