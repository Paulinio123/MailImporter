export interface AccountInfo {
  id: number;
  email: string;
  companyName: string;
}

export interface UpdateAccountPayload {
  email?: string;
  companyName?: string;
}

export interface ChangePasswordPayload {
  currentPassword: string;
  newPassword: string;
  confirmNewPassword: string;
}
