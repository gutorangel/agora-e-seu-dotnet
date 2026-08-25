import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '@app/core/services/api.service';

@Component({
  selector: 'app-listing-detail',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    @if (loading) {
      <p class="text-center text-gray-500 py-12">Carregando...</p>
    } @else if (!listing) {
      <div class="text-center py-12">
        <p class="text-gray-600">Anúncio não encontrado.</p>
        <a routerLink="/search" class="mt-2 inline-block text-primary-600 hover:underline">Voltar ao marketplace</a>
      </div>
    } @else {
      <div class="mx-auto max-w-3xl">
        <a routerLink="/search" class="mb-4 inline-block text-sm text-primary-600 hover:underline">← Voltar</a>

        <div class="rounded-lg border bg-white p-6 shadow-sm">
          <!-- Fotos -->
          @if (listing.photos && listing.photos.length > 0) {
            <img [src]="listing.photos[0].url" [alt]="listing.title"
              class="mb-4 w-full max-h-80 rounded-lg object-cover" />
          }

          <h1 class="text-2xl font-bold text-gray-900">{{ listing.title }}</h1>
          <p class="mt-2 text-3xl font-bold text-primary-600">R$ {{ listing.price | number:'1.2-2' }}</p>

          <div class="mt-4 flex gap-3 text-sm text-gray-600">
            <span class="rounded bg-gray-100 px-2 py-1">
              {{ listing.condition === 'new' ? 'Novo' : 'Usado' }}
            </span>
            <span>{{ listing.category?.name }}</span>
            @if (listing.city) {
              <span>📍 {{ listing.city }}{{ listing.state ? ', ' + listing.state : '' }}</span>
            }
          </div>

          @if (listing.description) {
            <p class="mt-4 text-gray-700">{{ listing.description }}</p>
          }

          <!-- Vendedor -->
          <div class="mt-6 rounded-lg bg-gray-50 p-4">
            <p class="text-sm text-gray-600">
              Vendedor: <strong>{{ listing.seller?.name }}</strong>
            </p>
            <p class="text-xs text-gray-500">Reputação: {{ listing.seller?.reputation }}</p>
          </div>
        </div>
      </div>
    }
  `,
})
export class ListingDetailComponent implements OnInit {
  listing: any = null;
  loading = true;

  constructor(private api: ApiService, private route: ActivatedRoute) {}

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.api.getListing(id).subscribe({
      next: (data) => { this.listing = data; this.loading = false; },
      error: () => { this.loading = false; },
    });
  }
}
