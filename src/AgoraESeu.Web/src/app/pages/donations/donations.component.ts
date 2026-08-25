import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '@app/core/services/api.service';
import { AuthService } from '@app/core/services/auth.service';

@Component({
  selector: 'app-donations',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="mx-auto max-w-3xl">
      <div class="mb-6 flex items-center justify-between">
        <h1 class="text-2xl font-bold text-gray-900">📚 Doações de Livros</h1>
        <button (click)="showForm = !showForm"
          class="rounded-lg bg-green-600 px-4 py-2 text-sm font-medium text-white hover:bg-green-700">
          {{ showForm ? 'Cancelar' : '+ Oferecer Doação' }}
        </button>
      </div>

      @if (feedback) {
        <div class="mb-4 rounded-lg bg-blue-50 p-3 text-sm text-blue-700">{{ feedback }}</div>
      }

      <!-- Formulário -->
      @if (showForm) {
        <form (ngSubmit)="createDonation()" class="mb-6 space-y-3 rounded-lg border bg-white p-5 shadow-sm">
          <input type="text" [(ngModel)]="form.title" name="title" placeholder="Título do livro *" required
            class="w-full rounded-lg border px-4 py-2 text-sm focus:border-primary-500 focus:outline-none" />
          <input type="text" [(ngModel)]="form.author" name="author" placeholder="Autor"
            class="w-full rounded-lg border px-4 py-2 text-sm focus:border-primary-500 focus:outline-none" />
          <textarea [(ngModel)]="form.description" name="description" placeholder="Descrição" rows="3"
            class="w-full rounded-lg border px-4 py-2 text-sm focus:border-primary-500 focus:outline-none"></textarea>
          <div class="grid grid-cols-2 gap-2">
            <input type="text" [(ngModel)]="form.city" name="city" placeholder="Cidade"
              class="rounded-lg border px-3 py-2 text-sm" />
            <input type="text" [(ngModel)]="form.state" name="state" placeholder="UF" maxlength="2"
              class="rounded-lg border px-3 py-2 text-sm" />
          </div>
          <button type="submit" class="w-full rounded-lg bg-green-600 py-2 text-sm font-medium text-white hover:bg-green-700">
            Cadastrar Doação
          </button>
        </form>
      }

      <!-- Lista -->
      @if (loading) {
        <p class="text-center text-gray-500">Carregando...</p>
      } @else if (donations.length === 0) {
        <div class="rounded-lg border bg-white p-8 text-center">
          <p class="text-gray-500">Nenhuma doação disponível no momento.</p>
        </div>
      } @else {
        <div class="space-y-3">
          @for (d of donations; track d.id) {
            <div class="rounded-lg border bg-white p-4 shadow-sm">
              <div class="flex items-start justify-between">
                <div class="flex gap-3 flex-1">
                  @if (d.photoUrl) {
                    <img [src]="d.photoUrl" [alt]="d.title" class="h-16 w-16 rounded-lg object-cover" />
                  } @else {
                    <div class="flex h-16 w-16 items-center justify-center rounded-lg bg-gray-100">
                      <span class="text-2xl">📖</span>
                    </div>
                  }
                  <div>
                    <h3 class="font-medium text-gray-900">{{ d.title }}</h3>
                    @if (d.author) { <p class="text-sm text-gray-600">por {{ d.author }}</p> }
                    <div class="mt-1 flex gap-2 text-xs text-gray-400">
                      @if (d.condition) { <span>Estado: {{ d.condition }}</span> }
                      @if (d.city) { <span>📍 {{ d.city }}{{ d.state ? ', ' + d.state : '' }}</span> }
                    </div>
                    <p class="mt-1 text-xs text-gray-400">Doador: {{ d.donor.name }}</p>
                  </div>
                </div>
                <button (click)="requestDonation(d.id)" [disabled]="requestedIds.has(d.id)"
                  [class]="'rounded-lg px-3 py-1.5 text-xs font-medium text-white whitespace-nowrap ' +
                    (requestedIds.has(d.id) ? 'bg-gray-400 cursor-not-allowed' : 'bg-primary-600 hover:bg-primary-700')">
                  {{ requestedIds.has(d.id) ? '✓ Solicitado' : 'Solicitar' }}
                </button>
              </div>
            </div>
          }
        </div>
      }
    </div>
  `,
})
export class DonationsComponent implements OnInit {
  donations: any[] = [];
  loading = true;
  showForm = false;
  feedback = '';
  requestedIds = new Set<string>();
  form = { title: '', author: '', description: '', city: '', state: '' };

  constructor(private api: ApiService, public auth: AuthService) {}

  ngOnInit() {
    this.api.getDonations().subscribe({
      next: (res) => { this.donations = res.data || []; this.loading = false; },
      error: () => { this.loading = false; },
    });

    if (this.auth.isLoggedIn()) {
      this.api.getMyDonationRequests().subscribe({
        next: (data: any[]) => { this.requestedIds = new Set(data.map(r => r.donationId)); },
      });
    }
  }

  createDonation() {
    if (!this.auth.isLoggedIn()) { this.feedback = 'Faça login para oferecer doação'; return; }
    this.api.createDonation(this.form).subscribe({
      next: (res) => {
        this.donations.unshift(res);
        this.showForm = false;
        this.form = { title: '', author: '', description: '', city: '', state: '' };
        this.feedback = 'Doação cadastrada com sucesso!';
      },
      error: (err) => { this.feedback = err.error?.error || 'Erro ao cadastrar'; },
    });
  }

  requestDonation(id: string) {
    if (!this.auth.isLoggedIn()) { this.feedback = 'Faça login para solicitar doação'; return; }
    if (this.requestedIds.has(id)) return;
    this.api.requestDonation(id, 'Tenho interesse nesta doação!').subscribe({
      next: () => { this.requestedIds.add(id); this.feedback = 'Solicitação enviada!'; },
      error: (err) => { this.feedback = err.error?.error || 'Erro ao solicitar'; },
    });
  }
}
