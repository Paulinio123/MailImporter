'use client';

import { useState, useCallback } from 'react';
import type { SingleValue } from 'react-select';
import type { ActionSelectOption } from '../types';

export function useHeaderSectionActionSelect() {
  const [actionSelection, setActionSelection] = useState<ActionSelectOption | null>(null);

  const handleActionSelection = useCallback((option: SingleValue<ActionSelectOption>) => {
    if (!option) return;
    setActionSelection(option);
    if (!option.disabled) {
      option.action();
    }
    setTimeout(() => setActionSelection(null), 0);
  }, []);

  return { actionSelection, handleActionSelection };
}
