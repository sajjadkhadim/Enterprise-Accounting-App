
export interface LoginRequest {
    email: string;
    password: string;
    tenantId: string;
  }
  
  export interface LoginResponse {
    accessToken: string;
    expiresAtUtc: string;
    userId: string;
    tenantId: string;
    email: string;
    tenantRole: string;
  }
  
  export interface AuthUser {
    id: string;
    email: string;
    tenantId: string;
    role: string;
  }
  
  export interface AuthState {
    isAuthenticated: boolean;
    user: AuthUser | null;
  }
  