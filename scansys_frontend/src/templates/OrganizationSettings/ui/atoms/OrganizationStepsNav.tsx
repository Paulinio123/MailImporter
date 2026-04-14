"use client";

import type { IconType } from 'react-icons';
import {
  FiBookOpen,
  FiCheck,
  FiCode,
  FiCreditCard,
  FiDatabase,
  FiFileText,
  FiKey,
  FiMail,
  FiPieChart,
  FiUser,
  FiUsers,
} from 'react-icons/fi';
import type { OrganizationSettingsStepConfig } from '../../functional/types';

interface OrganizationStepsNavProps {
  steps: OrganizationSettingsStepConfig[];
  activeStep: number;
  completedStepIndexes: number[];
  onStepChange: (step: number) => void;
}

const STEP_ICON_MAP: Record<OrganizationSettingsStepConfig['iconKey'], IconType> = {
  general: FiBookOpen,
  users: FiUsers,
  emailSettings: FiMail,
  emailImport: FiDatabase,
  episode: FiPieChart,
  api: FiCode,
  creditors: FiCreditCard,
  accountsReceivable: FiKey,
  documentTypes: FiFileText,
  auditTrail: FiUser,
};

export const OrganizationStepsNav: React.FC<OrganizationStepsNavProps> = ({
  steps,
  activeStep,
  completedStepIndexes,
  onStepChange,
}) => {
  return (
    <div className="mb-5 lg:mb-0">
      <div className="relative lg:hidden">
        <div className="overflow-x-auto">
          <div className="inline-flex min-w-full items-center gap-5 border-b border-gray-200 pb-2">
            {steps.map((step) => {
              const isActive = step.index === activeStep;
              const isCompleted = completedStepIndexes.includes(step.index);
              const Icon = STEP_ICON_MAP[step.iconKey];
              return (
                <button
                  key={step.index}
                  type="button"
                  onClick={() => onStepChange(step.index)}
                  className={`group whitespace-nowrap border-b-2 px-0 pb-2 text-sm font-medium transition-colors ${
                    isCompleted
                      ? isActive
                        ? 'border-green-600 text-green-700 font-semibold'
                        : 'border-transparent text-green-600 hover:text-green-700 font-semibold'
                      : isActive
                      ? 'border-gray-900 text-gray-900'
                      : 'border-transparent text-gray-500 hover:text-gray-800'
                  }`}
                >
                  <span className="inline-flex items-center gap-1.5">
                    <Icon
                      size={14}
                      className={
                        isCompleted
                          ? isActive
                            ? 'text-green-700'
                            : 'text-green-600'
                          : isActive
                          ? 'text-gray-900'
                          : 'text-gray-500'
                      }
                    />
                    {step.label}
                    {isCompleted && (
                      <FiCheck size={13} className={isActive ? 'text-green-700' : 'text-green-600'} />
                    )}
                  </span>
                </button>
              );
            })}
          </div>
        </div>
      </div>

      <div className="hidden lg:block">
        <div className="rounded-xl border border-gray-200 bg-white p-2">
          <div className="space-y-1">
            {steps.map((step) => {
              const isActive = step.index === activeStep;
              const isCompleted = completedStepIndexes.includes(step.index);
              const Icon = STEP_ICON_MAP[step.iconKey];
              return (
                <button
                  key={step.index}
                  type="button"
                  onClick={() => onStepChange(step.index)}
                  className={`w-full rounded-lg border px-3 py-2.5 text-left text-sm font-medium transition-colors ${
                    isCompleted
                      ? isActive
                        ? 'border-green-200 bg-green-50/40 text-green-700'
                        : 'border-transparent text-green-600 hover:border-green-100 hover:bg-green-50/40 hover:text-green-700'
                      : isActive
                      ? 'border-gray-300 bg-gray-100 text-gray-900'
                      : 'border-transparent text-gray-600 hover:border-gray-200 hover:bg-gray-50 hover:text-gray-900'
                  }`}
                >
                  <span className="inline-flex items-center gap-2">
                    <Icon
                      size={14}
                      className={
                        isCompleted
                          ? isActive
                            ? 'text-green-700'
                            : 'text-green-600'
                          : isActive
                          ? 'text-gray-900'
                          : 'text-gray-500'
                      }
                    />
                    {step.label}
                    {isCompleted && (
                      <FiCheck size={13} className={isActive ? 'text-green-700' : 'text-green-600'} />
                    )}
                  </span>
                </button>
              );
            })}
          </div>
        </div>
      </div>
    </div>
  );
};
