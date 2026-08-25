import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '@app/core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="mx-auto max-w-md py-12">
      <h1 class="mb-6 text-2xl font-bold text-gray-900 text-center">Criar Conta</h1>

      @if (error) {
        <div class="mb-4 rounded-lg bg-red-50 p-3 text-sm text-red-700">{{ error }}</div>
      }

      <form (ngSubmit)="onSubmit()" class="space-y-4 rounded-lg border bg-white p-6 shadow-sm">
        <div>
          <label class="mb-1 block text-sm font-medium text-gray-700">Nome</label>
          <input type="text" [(ngModel)]="name" name="name" required
            class="w-full rounded-lg border px-4 py-2 focus:border-primary-500 focus:outline-none" />
        </div>
        <div>
          <label class="mb-1 block text-sm font-medium text-gray-700">E-mail</label>
          <input type="email" [(ngModel)]="email" name="email" required
            class="w-full rounded-lg border px-4 py-2 focus:border-primary-500 focus:outline-none" />
        </div>
        <div>
          <label class="mb-1 block text-sm font-medium text-gray-700">Senha</label>
          <input type="password" [(ngModel)]="password" name="password" required minlength="8"
            class="w-full rounded-lg border px-4 py-2 focus:border-primary-500 focus:outline-none" />
          <p class="mt-1 text-xs text-gray-500">Mínimo 8 caracteres, 1 maiúscula, 1 número</p>
        </div>
        <button type="submit" [disabled]="loading"
          class="w-full rounded-lg bg-primary-600 py-2 text-sm font-medium text-white hover:bg-primary-700 disabled:opacity-50">
          {{ loading ? 'Criando...' : 'Criar Conta' }}
        </button>
      </form>

      <p class="mt-4 text-center text-sm text-gray-600">
        Já tem conta?
        <a routerLink="/login" class="text-primary-600 hover:underline">Entrar</a>
      </p>
    </div>
  `,
})
export class RegisterComponent {
  name = '';
  email = '';
  password = '';
  error = '';
  loading = false;

  constructor(private auth: AuthService) {}

  onSubmit() {
    this.loading = true;
    this.error = '';
    this.auth.register(this.name, this.email, this.password).subscribe({
      next: (res) => { this.auth.handleAuthResponse(res); this.loading = false; },
      error: (err) => { this.error = err.error?.error || 'Erro ao cadastrar'; this.loading = false; },
    });
  }
}
