"use client";

import Link from 'next/link';
import { FiHome } from 'react-icons/fi';
import { FiChevronRight } from 'react-icons/fi';
import { ROUTES, type RoutePath } from '@/configs/urlConstants';

export interface BreadcrumbItem {
  label: string;
  href?: RoutePath | string;
}

interface BreadcrumbsProps {
  items: BreadcrumbItem[];
  className?: string;
}

const toTitleCase = (value: string) =>
  value
    .replace(/[-_]/g, ' ')
    .replace(/\b\w/g, (char) => char.toUpperCase());

export const getBreadcrumbsFromPath = (path: string | null): BreadcrumbItem[] => {
  const homeItem: BreadcrumbItem = { label: 'Home', href: ROUTES.DASHBOARD };
  if (!path) return [homeItem];

  const cleanPath = path.split('?')[0];
  if (cleanPath === ROUTES.DASHBOARD) return [homeItem, { label: 'Dashboard' }];

  const segments = cleanPath.split('/').filter(Boolean);
  if (segments.length === 0) return [homeItem];

  const normalizedSegments = segments[0] === 'dashboard' ? segments.slice(1) : segments;
  if (normalizedSegments.length === 0) return [homeItem, { label: 'Dashboard' }];

  const items: BreadcrumbItem[] = [homeItem];

  let cumulativePath = segments[0] === 'dashboard' ? '/dashboard' : '';
  normalizedSegments.forEach((segment, index) => {
    cumulativePath += `/${segment}`;
    const isLast = index === normalizedSegments.length - 1;

    items.push({
      label: toTitleCase(segment),
      href: isLast ? undefined : cumulativePath,
    });
  });

  return items;
};

export const Breadcrumbs: React.FC<BreadcrumbsProps> = ({ items, className = '' }) => {
  return (
    <nav className={`flex flex-wrap items-center gap-2 text-sm text-gray-500 ${className}`}>
      {items.map((item, index) => {
        const isLast = index === items.length - 1;
        const isHome = index === 0 && item.label.toLowerCase() === 'home';
        const key = `${item.label}-${index}`;

        return (
          <span key={key} className="inline-flex items-center gap-2">
            {item.href && !isLast ? (
              <Link href={item.href} className="hover:text-gray-800 transition-colors">
                <span className="flex items-center gap-1">
                  {isHome && <FiHome size={13} className="text-gray-400" />}
                  {item.label}
                </span>
              </Link>
            ) : (
              <span className={`inline-flex items-center gap-1 ${isLast ? 'font-medium text-gray-800' : ''}`}>
                {isHome && <FiHome size={13} className="text-gray-400" />}
                {item.label}
              </span>
            )}

            {!isLast && <FiChevronRight size={14} className="text-gray-400" />}
          </span>
        );
      })}
    </nav>
  );
};
