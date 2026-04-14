'use client';

import Link from 'next/link';
import { FiTrash2, FiRotateCcw } from 'react-icons/fi';
import { ROUTES } from '@/configs/urlConstants';
import { AppInlineError } from '@/components/feedback';
import { Button } from '@/components/atoms/Button';
import type { PlatformOrganizationDetailPageState } from '../../functional/page/usePlatformOrganizationDetailPage';
import { PlatformAdministrationSwitchBar } from '../../combined/molecules/PlatformAdministrationSwitchBar';
import { PlatformOrganizationStackedSettings } from '../../combined/organisms/PlatformOrganizationStackedSettings';
import { OrganizationConfirmModal } from '../molecules/OrganizationConfirmModal';

export function PlatformOrganizationDetailView({ p }: { p: PlatformOrganizationDetailPageState }) {
  return (
    <section className="min-h-screen bg-slate-50 px-4 py-10">
      <div className="mx-auto max-w-5xl">
        <div className="mb-6">
          <Link
            href={ROUTES.PLATFORM_ORGANIZATIONS}
            className="text-sm font-medium text-teal-700 hover:text-teal-900"
          >
            ← All Organizations
          </Link>
        </div>

        {/* Context switch loading; super-admin gate is handled in PlatformOrganizationDetailPage. */}
        {!p.ready && !p.error && (  
          <p className="text-sm text-slate-600">Applying organization context…</p>
        )}
        <AppInlineError message={p.error} />

        {p.ready && (
          <>
            <header className="mb-8 border-b border-slate-200 pb-6">
              <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
                <div>
                  <h1 className="text-2xl font-semibold text-slate-900">
                    {p.summary?.name || 'Organization'}
                  </h1>
                  <p className="mt-1 font-mono text-xs text-slate-500">{p.organizationId}</p>
                  {p.summary?.status && (
                    <span className="mt-3 inline-block rounded-full bg-slate-200 px-2.5 py-0.5 text-xs capitalize text-slate-800">
                      {p.summary.status}
                    </span>
                  )}
                </div>
                <div className="flex flex-wrap items-center gap-2">
                  {p.isOrgDeleted ? (
                    <Button
                      type="button"
                      variant="primary"
                      onClick={p.openRestoreModal}
                      disabled={p.orgActionBusy}
                    >
                      <FiRotateCcw size={16} />
                      Restore Organization
                    </Button>
                  ) : (
                    <Button
                      type="button"
                      variant="outlineDanger"
                      onClick={p.openDeleteModal}
                      disabled={p.orgActionBusy}
                    >
                      <FiTrash2 size={16} />
                      Deactivate Organization
                    </Button>
                  )}
                </div>
              </div>
            </header>

            <PlatformAdministrationSwitchBar />
            <PlatformOrganizationStackedSettings />
          </>
        )}

        <OrganizationConfirmModal
          isOpen={p.deleteOpen}
          busy={p.orgActionBusy}
          title="Deactivate Organization"
          description="Soft-deletes this tenant. It can be restored from the platform list when deleted organizations are visible (e.g. status filter)."
          onDismiss={p.closeDeleteModal}
          onConfirm={p.confirmDeleteOrganization}
          confirmVariant="danger"
          confirmLabel="Deactivate"
        />

        <OrganizationConfirmModal
          isOpen={p.restoreOpen}
          busy={p.orgActionBusy}
          title="Restore Organization"
          description="Restores this soft-deleted organization so it appears in the active list again."
          onDismiss={p.closeRestoreModal}
          onConfirm={p.confirmRestoreOrganization}
          confirmVariant="primary"
          confirmLabel="Restore"
        />
      </div>
    </section>
  );
}
