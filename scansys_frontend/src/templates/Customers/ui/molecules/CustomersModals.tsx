'use client';

import React from 'react';
import { FiUserPlus, FiEdit2, FiTrash2, FiRotateCcw } from 'react-icons/fi';
import type { AddFormErrors, CustomersUIProps } from '../../functional/types';
import { ADD_CUSTOMER_FIELDS, EDIT_CUSTOMER_FIELDS } from '../../functional/constants';
import { Modal } from '../atoms/Modal';
import { Button } from '@/components/atoms/Button';
import { CustomersDynamicFormField, getFormValue } from './CustomersDynamicFormField';

type ModalsProps = Pick<
  CustomersUIProps,
  | 'editingCustomer'
  | 'onEdit'
  | 'deleteTarget'
  | 'setDeleteTarget'
  | 'isDeleteSubmitting'
  | 'restoreTarget'
  | 'setRestoreTarget'
  | 'isRestoreSubmitting'
  | 'editForm'
  | 'setEditForm'
  | 'isSubmitting'
  | 'isAddModalOpen'
  | 'closeAddCustomer'
  | 'addForm'
  | 'setAddForm'
  | 'addFormErrors'
  | 'isAddSubmitting'
  | 'handleAddSubmit'
  | 'handleUpdateSubmit'
  | 'handleDeleteConfirm'
  | 'handleRestoreConfirm'
>;

export function CustomersModals(props: ModalsProps) {
  const {
    editingCustomer,
    onEdit,
    deleteTarget,
    setDeleteTarget,
    isDeleteSubmitting,
    restoreTarget,
    setRestoreTarget,
    isRestoreSubmitting,
    editForm,
    setEditForm,
    isSubmitting,
    isAddModalOpen,
    closeAddCustomer,
    addForm,
    setAddForm,
    addFormErrors,
    isAddSubmitting,
    handleAddSubmit,
    handleUpdateSubmit,
    handleDeleteConfirm,
    handleRestoreConfirm,
  } = props;

  return (
    <>
      <Modal
        isOpen={isAddModalOpen}
        onClose={closeAddCustomer}
        title="Add customer"
        subtitle="Create a new customer account with email, company, and password."
        icon={<FiUserPlus className="text-teal-600" size={20} />}
      >
        <form onSubmit={handleAddSubmit} className="p-6 space-y-5">
          {ADD_CUSTOMER_FIELDS.map((field) => (
            <CustomersDynamicFormField
              key={field.name}
              field={field}
              value={getFormValue(addForm, field.name)}
              onChange={(value) => setAddForm((prev) => ({ ...prev, [field.name]: value }))}
              error={addFormErrors[field.name as keyof AddFormErrors]}
            />
          ))}
          <div className="flex gap-3 pt-2">
            <Button type="submit" variant="primary" fullWidth disabled={isAddSubmitting}>
              {isAddSubmitting ? 'Adding…' : 'Add customer'}
            </Button>
            <Button type="button" variant="outline" onClick={closeAddCustomer} disabled={isAddSubmitting}>
              Cancel
            </Button>
          </div>
        </form>
      </Modal>

      <Modal
        isOpen={!!editingCustomer}
        onClose={() => onEdit(null)}
        title="Edit customer"
        subtitle="Update email, company name, or set a new password."
        icon={<FiEdit2 className="text-teal-600" size={20} />}
      >
        <form onSubmit={handleUpdateSubmit} className="p-6 space-y-5">
          {EDIT_CUSTOMER_FIELDS.map((field) => (
            <CustomersDynamicFormField
              key={field.name}
              field={field}
              value={getFormValue(editForm, field.name)}
              onChange={(value) =>
                setEditForm((prev) => ({ ...prev, [field.name]: value || undefined }))
              }
            />
          ))}
          <div className="flex gap-3 pt-2">
            <Button type="submit" variant="primary" fullWidth disabled={isSubmitting}>
              {isSubmitting ? 'Saving…' : 'Save changes'}
            </Button>
            <Button type="button" variant="outline" onClick={() => onEdit(null)}>
              Cancel
            </Button>
          </div>
        </form>
      </Modal>

      <Modal
        isOpen={!!deleteTarget}
        onClose={() => {
          if (!isDeleteSubmitting) setDeleteTarget(null);
        }}
        title="Deactivate Customer"
        subtitle={
          deleteTarget
            ? `This will soft-delete only ${deleteTarget.email}.`
            : 'This will soft-delete only this user.'
        }
        icon={<FiTrash2 className="text-red-500" size={20} />}
      >
        <div className="p-6 space-y-4">
          <p className="text-sm text-gray-600">
            This action only deactivates the selected user account. It does not delete the organization or other
            users.
          </p>
          <div className="flex gap-3 pt-2">
            <Button
              type="button"
              variant="danger"
              fullWidth
              disabled={isDeleteSubmitting}
              onClick={() => void handleDeleteConfirm()}
            >
              {isDeleteSubmitting ? 'Deactivating…' : 'Deactivate'}
            </Button>
            <Button
              type="button"
              variant="outline"
              onClick={() => !isDeleteSubmitting && setDeleteTarget(null)}
            >
              Cancel
            </Button>
          </div>
        </div>
      </Modal>

      <Modal
        isOpen={!!restoreTarget}
        onClose={() => {
          if (!isRestoreSubmitting) setRestoreTarget(null);
        }}
        title="Restore customer"
        subtitle={
          restoreTarget ? `Restore access for ${restoreTarget.email}?` : 'Restore this user?'
        }
        icon={<FiRotateCcw className="text-teal-600" size={20} />}
      >
        <div className="p-6 space-y-4">
          <p className="text-sm text-gray-600">This will restore the selected user account.</p>
          <div className="flex gap-3 pt-2">
            <Button
              type="button"
              variant="primary"
              fullWidth
              disabled={isRestoreSubmitting}
              onClick={() => void handleRestoreConfirm()}
            >
              {isRestoreSubmitting ? 'Restoring…' : 'Restore'}
            </Button>
            <Button
              type="button"
              variant="outline"
              onClick={() => !isRestoreSubmitting && setRestoreTarget(null)}
            >
              Cancel
            </Button>
          </div>
        </div>
      </Modal>
    </>
  );
}
