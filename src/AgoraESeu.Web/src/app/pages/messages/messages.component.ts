import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ApiService } from '@app/core/services/api.service';
import { AuthService } from '@app/core/services/auth.service';

@Component({
  selector: 'app-messages',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="mx-auto max-w-2xl">
      <h1 class="mb-6 text-2xl font-bold text-gray-900">💬 Mensagens</h1>

      @if (!auth.isLoggedIn()) {
        <div class="text-center py-12">
          <p class="text-gray-600">
            Faça <a routerLink="/login" class="text-primary-600 underline">login</a> para ver suas mensagens.
          </p>
        </div>
      } @else if (loading) {
        <p class="text-center text-gray-500 py-12">Carregando...</p>
      } @else if (conversations.length === 0) {
        <div class="rounded-lg border bg-white p-8 text-center">
          <p class="text-gray-500">Nenhuma conversa ainda.</p>
          <p class="mt-2 text-sm text-gray-400">
            Quando você enviar uma mensagem a um vendedor, ela aparecerá aqui.
          </p>
        </div>
      } @else {
        <div class="space-y-2">
          @for (conv of conversations; track conv.id) {
            <div [class]="'block rounded-lg border bg-white p-4 hover:shadow-md transition ' +
              (conv.unread ? 'border-primary-300 bg-primary-50' : '')">
              <div class="flex items-center justify-between">
                <div>
                  <p class="font-medium text-gray-900">{{ conv.otherUser.name }}</p>
                  <p class="text-xs text-gray-500">Re: {{ conv.listing.title }}</p>
                </div>
                <div class="flex items-center gap-2">
                  @if (conv.unread) {
                    <span class="rounded-full bg-primary-600 px-2 py-0.5 text-xs text-white">Nova</span>
                  }
                </div>
              </div>
              <p class="mt-2 text-sm text-gray-600 line-clamp-1">
                {{ conv.lastMessage.isFromMe ? 'Você: ' : '' }}{{ conv.lastMessage.content }}
              </p>
            </div>
          }
        </div>
      }
    </div>
  `,
})
export class MessagesComponent implements OnInit {
  conversations: any[] = [];
  loading = true;

  constructor(private api: ApiService, public auth: AuthService) {}

  ngOnInit() {
    if (!this.auth.isLoggedIn()) { this.loading = false; return; }
    this.api.getConversations().subscribe({
      next: (data) => { this.conversations = data || []; this.loading = false; },
      error: () => { this.loading = false; },
    });
  }
}
