export interface LoginDto {
  email: string;
  password: string;
}

export interface RegisterDto {
  name: string;
  email: string;
  password: string;
}

export interface UserDto {
  email: string;
  name: string;
  role: string;
}

export interface AuthResponse {
  token: string;
  user: UserDto;
}
