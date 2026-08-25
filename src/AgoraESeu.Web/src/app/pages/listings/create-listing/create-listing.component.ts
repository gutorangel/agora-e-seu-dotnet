import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '@app/core/services/api.service';

@Component({
  selector: 'app-create-listing',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="mx-auto max-w-xl py-6">
      <h1 class="mb-6 text-2xl font-bold text-gray-900">Criar Anúncio</h1>

      @if (error) {
        <div class="mb-4 rounded-lg bg-red-50 p-3 text-sm text-red-700">{{ error }}</div>
      }

      <form (ngSubmit)="onSubmit()" class="space-y-4 rounded-lg border bg-white p-6 shadow-sm">
        <div>
          <label class="mb-1 block text-sm font-medium text-gray-700">Título *</label>
          <input type="text" [(ngModel)]="form.title" name="title" required minlength="5"
            class="w-full rounded-lg border px-4 py-2 focus:border-primary-500 focus:outline-none" />
        </div>
        <div>
          <label class="mb-1 block text-sm font-medium text-gray-700">Descrição</label>
          <textarea [(ngModel)]="form.description" name="description" rows="4"
            class="w-full rounded-lg border px-4 py-2 focus:border-primary-500 focus:outline-none"></textarea>
        </div>
        <div class="grid grid-cols-2 gap-4">
          <div>
            <label class="mb-1 block text-sm font-medium text-gray-700">Preço (R$) *</label>
            <input type="number" [(ngModel)]="form.price" name="price" required min="0.01" step="0.01"
              class="w-full rounded-lg border px-4 py-2 focus:border-primary-500 focus:outline-none" />
          </div>
          <div>
            <label class="mb-1 block text-sm font-medium text-gray-700">Condição *</label>
            <select [(ngModel)]="form.condition" name="condition" required
              class="w-full rounded-lg border px-4 py-2 focus:border-primary-500 focus:outline-none">
              <option value="new">Novo</option>
              <option value="used">Usado</option>
            </select>
          </div>
        </div>
        <div>
          <label class="mb-1 block text-sm font-medium text-gray-700">Categoria *</label>
          <select [(ngModel)]="form.categoryId" name="categoryId" required
            class="w-full rounded-lg border px-4 py-2 focus:border-primary-500 focus:outline-none">
            @for (cat of categories; track cat.id) {
              <option [value]="cat.id">{{ cat.name }}</option>
            }
          </select>
        </div>
        <div class="grid grid-cols-2 gap-4">
          <div>
            <label class="mb-1 block text-sm font-medium text-gray-700">Cidade</label>
            <input type="text" [(ngModel)]="form.city" name="city"
              class="w-full rounded-lg border px-4 py-2 focus:border-primary-500 focus:outline-none" />
          </div>
          <div>
            <label class="mb-1 block text-sm font-medium text-gray-700">UF</label>
            <input type="text" [(ngModel)]="form.state" name="state" maxlength="2"
              class="w-full rounded-lg border px-4 py-2 focus:border-primary-500 focus:outline-none" />
          </div>
        </div>
        <button type="submit" [disabled]="loading"
          class="w-full rounded-lg bg-primary-600 py-3 text-sm font-medium text-white hover:bg-primary-700 disabled:opacity-50">
          {{ loading ? 'Publicando...' : 'Publicar Anúncio' }}
        </button>
      </form>
    </div>
  `,
})
export class CreateListingComponent implements OnInit {
  form = { title: '', description: '', price: 0, condition: 'new', categoryId: 1, city: '', state: '' };
  categories: any[] = [];
  error = '';
  loading = false;

  constructor(private api: ApiService, private router: Router) {}

  ngOnInit() {
    this.api.getCategories().subscribe({
      next: (cats) => { this.categories = cats; },
    });
  }

  onSubmit() {
    this.loading = true;
    this.error = '';
    this.api.createListing(this.form).subscribe({
      next: (res) => { this.router.navigate(['/listings', res.id]); },
      error: (err) => { this.error = err.error?.error || 'Erro ao criar anúncio'; this.loading = false; },
    });
  }
}
