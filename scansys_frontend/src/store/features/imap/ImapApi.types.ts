export interface ImapRegisterMailboxBody {
  mailboxEmail: string;
  imapHost: string;
  imapPort: number;
  imapUsername: string;
  imapPassword: string;
}

export interface ImapRegisterMailboxResponse {
  message: string;
  mailboxId: number;
  email: string;
}

export interface ImapFolderDto {
  id: string;
  displayName: string;
  totalItemCount?: number;
  unreadItemCount?: number;
}

export interface ImapEmailAttachmentDto {
  id: string;
  name: string;
  contentType: string;
  size: number;
  isInline?: boolean;
}

export interface ImapEmailDto {
  id: string;
  subject: string;
  from: string;
  message: string;
  receivedAt?: string;
  receivedDateTime?: string;
  date?: string;
  attachments?: ImapEmailAttachmentDto[];
}
