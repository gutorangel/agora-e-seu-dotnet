import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '@env/environment';

export interface UserInfo {
  id: string;
  name: string;
  email: string;
  avatarUrl: string | null;
  reputation: number;
}

interface AuthResponse {
  user: UserInfo;
  accessToken: string;
  refreshToken: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = environment.apiUrl;
  currentUser = signal<UserInfo | null>(null);

  constructor(private http: HttpClient, private router: Router) {
    this.loadUser();
  }

  private loadUser() {
    const token = localStorage.getItem('accessToken');
    if (token) {
      this.http.get<{ user: UserInfo }>(`${this.apiUrl}/auth/me`).subscribe({
        next: (res) => this.currentUser.set(res.user),
        error: () => this.clearTokens(),
      });
    }
  }

  login(email: string, password: string) {
    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/login`, { email, password });
  }

  register(name: string, email: string, password: string) {
    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/register`, { name, email, password });
  }

  handleAuthResponse(res: AuthResponse) {
    localStorage.setItem('accessToken', res.accessToken);
    localStorage.setItem('refreshToken', res.refreshToken);
    this.currentUser.set(res.user);
    this.router.navigate(['/']);
  }

  logout() {
    this.clearTokens();
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('accessToken');
  }

  private clearTokens() {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
  }
}
