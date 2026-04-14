// Settings page composition – account info + change password
"use client";
import { useSettingsPage } from '../../functional/page/useSettingsPage';
import { SettingsUI } from '../../ui/page/SettingsUI';

export const SettingsPage = () => {
  const props = useSettingsPage();
  return <SettingsUI {...props} />;
};

