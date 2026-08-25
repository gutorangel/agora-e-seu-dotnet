import { Component } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from './core/services/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink],
  template: `
    <div class="min-h-screen flex flex-col">
      <!-- Header -->
      <header class="bg-white border-b shadow-sm">
        <div class="mx-auto max-w-6xl px-4 py-3 flex items-center justify-between">
          <a routerLink="/" class="text-xl font-bold text-primary-600">
            📚 Agora é Seu
          </a>

          <nav class="hidden md:flex items-center gap-6 text-sm">
            <a routerLink="/compare" class="text-gray-600 hover:text-primary-600">Comparar</a>
            <a routerLink="/search" class="text-gray-600 hover:text-primary-600">Marketplace</a>
            <a routerLink="/donations" class="text-gray-600 hover:text-primary-600">Doações</a>
            <a routerLink="/messages" class="text-gray-600 hover:text-primary-600">Mensagens</a>
          </nav>

          <div class="flex items-center gap-3">
            @if (auth.currentUser()) {
              <span class="text-sm text-gray-700">{{ auth.currentUser()?.name }}</span>
              <button (click)="auth.logout()" class="text-xs text-red-500 hover:underline">Sair</button>
            } @else {
              <a routerLink="/login" class="text-sm text-primary-600 hover:underline">Entrar</a>
              <a routerLink="/register" class="rounded-lg bg-primary-600 px-4 py-2 text-sm text-white hover:bg-primary-700">Cadastrar</a>
            }
          </div>
        </div>
      </header>

      <!-- Main Content -->
      <main class="flex-1 mx-auto w-full max-w-6xl px-4 py-6">
        <router-outlet />
      </main>

      <!-- Footer -->
      <footer class="border-t bg-white py-4 text-center text-xs text-gray-500">
        © 2026 Agora é Seu — Bazar Escolar Online
      </footer>
    </div>
  `,
})
export class AppComponent {
  constructor(public auth: AuthService) {}
}
