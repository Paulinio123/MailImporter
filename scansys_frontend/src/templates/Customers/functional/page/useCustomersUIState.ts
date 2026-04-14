"use client";

import { useEffect, useState } from "react";
import { INITIAL_ADD_CUSTOMER_FORM } from "../constants";
import { validateAddCustomerForm } from "../validators";
import type {
  AddFormErrors,
  CustomerDto,
  CustomerUpdateBody,
  RegisterCustomerBody,
} from "../types";

type UseCustomersUIStateParams = {
  editingCustomer: CustomerDto | null;
  onEdit: (c: CustomerDto | null) => void;
  onUpdate: (id: string, body: CustomerUpdateBody) => Promise<void>;
  onRegister: (body: RegisterCustomerBody) => Promise<void>;
  onDelete: (id: string) => Promise<void>;
  onRestore: (id: string) => Promise<void>;
  applySearch: (value: string) => void;
  search: string;
};

export function useCustomersUIState({
  editingCustomer,
  onEdit,
  onUpdate,
  onRegister,
  onDelete,
  onRestore,
  applySearch,
  search,
}: UseCustomersUIStateParams) {
  const [deleteTarget, setDeleteTarget] = useState<CustomerDto | null>(null);
  const [isDeleteSubmitting, setIsDeleteSubmitting] = useState(false);
  const [restoreTarget, setRestoreTarget] = useState<CustomerDto | null>(null);
  const [isRestoreSubmitting, setIsRestoreSubmitting] = useState(false);
  const [editForm, setEditForm] = useState<CustomerUpdateBody>({});
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isAddModalOpen, setIsAddModalOpen] = useState(false);
  const [addForm, setAddForm] = useState<RegisterCustomerBody>(INITIAL_ADD_CUSTOMER_FORM);
  const [addFormErrors, setAddFormErrors] = useState<AddFormErrors>({});
  const [isAddSubmitting, setIsAddSubmitting] = useState(false);

  useEffect(() => {
    if (editingCustomer) {
      setEditForm({
        email: editingCustomer.email,
        companyName: editingCustomer.companyName ?? "",
      });
      return;
    }
    setEditForm({});
  }, [editingCustomer]);

  useEffect(() => {
    if (!isAddModalOpen) {
      setAddForm(INITIAL_ADD_CUSTOMER_FORM);
      setAddFormErrors({});
    }
  }, [isAddModalOpen]);

  const handleUpdateSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!editingCustomer) return;
    setIsSubmitting(true);
    try {
      await onUpdate(editingCustomer.id, editForm);
      onEdit(null);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleSearchSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    applySearch(search);
  };

  const openAddCustomer = () => setIsAddModalOpen(true);
  const closeAddCustomer = () => {
    if (!isAddSubmitting) setIsAddModalOpen(false);
  };

  const handleAddSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    const errs = validateAddCustomerForm(addForm);
    setAddFormErrors(errs);
    if (Object.keys(errs).length > 0) return;
    setIsAddSubmitting(true);
    try {
      await onRegister({
        email: addForm.email.trim(),
        companyName: addForm.companyName.trim(),
        password: addForm.password,
        confirmPassword: addForm.confirmPassword,
      });
      setIsAddModalOpen(false);
    } finally {
      setIsAddSubmitting(false);
    }
  };

  const handleDeleteConfirm = async () => {
    if (!deleteTarget) return;
    setIsDeleteSubmitting(true);
    try {
      await onDelete(deleteTarget.id);
      setDeleteTarget(null);
    } finally {
      setIsDeleteSubmitting(false);
    }
  };

  const handleRestoreConfirm = async () => {
    if (!restoreTarget) return;
    setIsRestoreSubmitting(true);
    try {
      await onRestore(restoreTarget.id);
      setRestoreTarget(null);
    } finally {
      setIsRestoreSubmitting(false);
    }
  };

  return {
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
    openAddCustomer,
    closeAddCustomer,
    addForm,
    setAddForm,
    addFormErrors,
    isAddSubmitting,
    handleAddSubmit,
    handleUpdateSubmit,
    handleSearchSubmit,
    handleDeleteConfirm,
    handleRestoreConfirm,
  };
}

