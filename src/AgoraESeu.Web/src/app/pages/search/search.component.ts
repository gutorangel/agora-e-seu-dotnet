import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '@app/core/services/api.service';

@Component({
  selector: 'app-search',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div>
      <h1 class="mb-6 text-2xl font-bold text-gray-900">🔍 Marketplace</h1>

      <!-- Busca -->
      <form (ngSubmit)="searchListings()" class="mb-4 flex gap-2">
        <input type="text" [(ngModel)]="query" name="query"
          placeholder="Buscar material escolar..."
          class="flex-1 rounded-lg border border-gray-300 px-4 py-3 focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-200"
          aria-label="Buscar material escolar" />
        <button type="submit"
          class="rounded-lg bg-primary-600 px-6 py-3 text-sm font-medium text-white hover:bg-primary-700">
          Buscar
        </button>
      </form>

      <!-- Filtros -->
      <div class="mb-6 flex flex-wrap items-center gap-3 rounded-lg border bg-white p-3">
        <span class="text-xs font-medium text-gray-500">Filtros:</span>
        <select [(ngModel)]="condition" (change)="searchListings()" name="condition"
          class="rounded border px-2 py-1 text-xs text-gray-700">
          <option value="">Todos</option>
          <option value="new">Novo</option>
          <option value="used">Usado</option>
        </select>
        <input type="number" [(ngModel)]="minPrice" name="minPrice" placeholder="Preço mín"
          class="w-24 rounded border px-2 py-1 text-xs" />
        <input type="number" [(ngModel)]="maxPrice" name="maxPrice" placeholder="Preço máx"
          class="w-24 rounded border px-2 py-1 text-xs" />
        <button (click)="searchListings()" class="rounded bg-gray-100 px-2 py-1 text-xs text-gray-700 hover:bg-gray-200">
          Aplicar
        </button>
      </div>

      <!-- Resultados -->
      <p class="mb-4 text-sm text-gray-600">{{ total }} resultado(s) encontrados</p>

      @if (loading) {
        <p class="text-center text-gray-500">Buscando...</p>
      } @else if (listings.length === 0) {
        <div class="rounded-lg border bg-white p-8 text-center">
          <p class="text-gray-500">Nenhum anúncio encontrado.</p>
          <p class="mt-2 text-sm text-gray-400">
            Seja o primeiro a
            <a routerLink="/listings/new" class="text-primary-600 hover:underline">publicar um anúncio</a>!
          </p>
        </div>
      } @else {
        <div class="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
          @for (listing of listings; track listing.id) {
            <a [routerLink]="['/listings', listing.id]"
              class="rounded-lg border bg-white p-4 shadow-sm transition hover:shadow-md">
              <div class="mb-3 h-40 rounded-lg bg-gray-100 flex items-center justify-center overflow-hidden">
                @if (listing.photos && listing.photos.length > 0) {
                  <img [src]="listing.photos[0].url" [alt]="listing.title"
                    class="h-full w-full rounded-lg object-cover" />
                } @else {
                  <span class="text-3xl">📦</span>
                }
              </div>
              <h3 class="font-medium text-gray-900 line-clamp-2">{{ listing.title }}</h3>
              <p class="mt-1 text-lg font-bold text-primary-600">
                R$ {{ listing.price | number:'1.2-2' }}
              </p>
              <div class="mt-2 flex items-center justify-between text-xs text-gray-500">
                <span class="rounded bg-gray-100 px-2 py-0.5">
                  {{ listing.condition === 'new' ? 'Novo' : 'Usado' }}
                </span>
                <span>{{ listing.category?.name }}</span>
              </div>
            </a>
          }
        </div>
      }
    </div>
  `,
})
export class SearchComponent implements OnInit {
  query = '';
  condition = '';
  minPrice = '';
  maxPrice = '';
  listings: any[] = [];
  total = 0;
  loading = false;

  constructor(private api: ApiService) {}

  ngOnInit() {
    this.searchListings();
  }

  searchListings() {
    this.loading = true;
    const params: Record<string, string> = {};
    if (this.query) params['q'] = this.query;
    if (this.condition) params['condition'] = this.condition;
    if (this.minPrice) params['minPrice'] = this.minPrice;
    if (this.maxPrice) params['maxPrice'] = this.maxPrice;

    this.api.getListings(params).subscribe({
      next: (res) => {
        this.listings = res.data || [];
        this.total = res.total || 0;
        this.loading = false;
      },
      error: () => { this.loading = false; },
    });
  }
}
