export interface SidebarProps {
  isOpen: boolean;
  isExpanded: boolean;
  toggleExpanded: () => void;
  onMenuItemClick: () => void;
}
