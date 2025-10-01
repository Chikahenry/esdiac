export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  createdAt: string;
  lastLogin?: string;
  role: string;
  phoneNumber?: string;
  dateOfBirth?: string;
  address?: string;
}

export interface CreateUser {
  email: string;
  firstName: string;
  lastName: string;
  password: string;
  phoneNumber?: string;
  dateOfBirth?: string;
  address?: string;
}

export interface Login {
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  user: User;
  expiresAt: string;
}

export interface UpdateUser {
  firstName?: string;
  lastName?: string;
  phoneNumber?: string;
  dateOfBirth?: string;
  address?: string;
}

// Add this interface for password change
export interface ChangePassword {
  currentPassword: string;
  newPassword: string;
}
