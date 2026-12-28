
export type UserRole = 'Guest' | 'User' | 'Player' | 'Owner' | 'Admin';

export type DashboardTab = 'playgrounds' | 'bookings' | 'analytics';

export interface UserForLoginDto {
  email: string;
  password: string;
}

export interface UserForRegistrationDto {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phone : string
  role: UserRole;
}

export interface LoginResponse {
  message: string;
  token: string;
  user: User;
}

export interface User {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  role: UserRole;
}


