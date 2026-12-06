
import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AuthState,
  AuthUser,
  LoginRequest,
  LoginResponse
} from './auth.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly loginUrl = `${environment.apiUrl}/auth/login`;

  private readonly state = signal<AuthState>(this.restoreSession());

  readonly user = computed(() => this.state().user);
  readonly isAuthenticated = computed(
    () => this.state().isAuthenticated
  );

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(
      this.loginUrl,
      request
    ).pipe(
      tap(response => this.setSession(response))
    );
  }

  private setSession(response: LoginResponse): void {
    const user: AuthUser = {
      id: response.userId,
      email: response.email,
      tenantId: response.tenantId,
      role: response.tenantRole
    };

    localStorage.setItem('access_token', response.accessToken);
    localStorage.setItem('auth_user', JSON.stringify(user));
    localStorage.setItem('token_expires_at', response.expiresAtUtc);

    this.state.set({
      isAuthenticated: true,
      user
    });
  }

  logout(): void {
    localStorage.removeItem('access_token');
    localStorage.removeItem('auth_user');
    localStorage.removeItem('token_expires_at');

    this.state.set({
      isAuthenticated: false,
      user: null
    });
  }

  getAccessToken(): string | null {
    return localStorage.getItem('access_token');
  }

  getCurrentUser(): AuthUser | null {
    return this.state().user;
  }

  private restoreSession(): AuthState {
    const token = localStorage.getItem('access_token');
    const storedUser = localStorage.getItem('auth_user');
    const expiresAt = localStorage.getItem('token_expires_at');

    if (!token || !storedUser || !expiresAt) {
      return { isAuthenticated: false, user: null };
    }

    if (new Date(expiresAt).getTime() <= Date.now()) {
      this.clearStoredSession();
      return { isAuthenticated: false, user: null };
    }

    try {
      const user = JSON.parse(storedUser) as AuthUser;

      return {
        isAuthenticated: true,
        user
      };
    } catch {
      this.clearStoredSession();
      return { isAuthenticated: false, user: null };
    }
  }

  private clearStoredSession(): void {
    localStorage.removeItem('access_token');
    localStorage.removeItem('auth_user');
    localStorage.removeItem('token_expires_at');
  }
}
