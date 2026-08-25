import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '@app/core/services/api.service';

@Component({
  selector: 'app-compare',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div>
      <h1 class="mb-2 text-2xl font-bold text-gray-900">Comparador de Preços</h1>
      <p class="mb-6 text-sm text-gray-600">
        Busque um material escolar e veja os preços em várias lojas com links diretos.
      </p>

      <!-- Busca -->
      <form (ngSubmit)="search()" class="mb-4 flex gap-2">
        <input type="text" [(ngModel)]="query" name="query"
          placeholder="Ex: caderno 96 folhas, caneta bic, mochila..."
          class="flex-1 rounded-lg border border-gray-300 px-4 py-3 focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-200"
          aria-label="Buscar produto para comparar" />
        <button type="submit" [disabled]="loading || !query.trim()"
          class="rounded-lg bg-primary-600 px-6 py-3 text-sm font-medium text-white hover:bg-primary-700 disabled:opacity-50">
          {{ loading ? 'Buscando...' : 'Comparar' }}
        </button>
      </form>

      <!-- Sugestões -->
      @if (!data && !loading) {
        <div class="mb-8">
          <p class="mb-2 text-xs text-gray-500">Sugestões:</p>
          <div class="flex flex-wrap gap-2">
            @for (s of suggestions; track s) {
              <button (click)="quickSearch(s)"
                class="rounded-full border bg-white px-3 py-1 text-xs text-gray-600 hover:border-primary-400 hover:text-primary-600">
                {{ s }}
              </button>
            }
          </div>
        </div>
      }

      <!-- Loading -->
      @if (loading) {
        <div class="py-12 text-center">
          <p class="text-gray-500">🔍 Buscando preços em várias lojas...</p>
        </div>
      }

      <!-- Resultados -->
      @if (data && !loading) {
        <div class="space-y-4">
          @if (data.totalResults === 0) {
            <div class="rounded-lg border bg-white p-8 text-center">
              <p class="text-gray-500">Nenhum resultado para "{{ data.query }}".</p>
            </div>
          } @else {
            <div class="rounded-lg border bg-white p-5 shadow-sm">
              <h3 class="mb-1 font-semibold text-gray-900">
                Resultados para "{{ data.query }}"
              </h3>
              <p class="mb-4 text-xs text-gray-500">
                {{ data.totalResults }} ofertas encontradas • Ordenado por menor preço
              </p>
              <p class="mb-3 text-xs text-amber-600">⚠️ Preços aproximados. Confirme o valor na loja antes de comprar.</p>

              <table class="w-full text-sm">
                <thead>
                  <tr class="border-b text-left text-xs text-gray-500">
                    <th class="pb-2">Loja</th>
                    <th class="pb-2 text-right">Preço</th>
                    <th class="pb-2 text-right">Comprar</th>
                  </tr>
                </thead>
                <tbody>
                  @for (result of data.results; track result.source + '-' + $index) {
                    <tr [class]="'border-b last:border-0 ' + ($index === 0 ? 'bg-green-50' : '')">
                      <td class="py-3">{{ sourceLabel(result.source) }}</td>
                      <td [class]="'py-3 text-right font-medium ' + ($index === 0 ? 'text-green-700 text-lg' : 'text-gray-900')">
                        R$ {{ result.price }}
                      </td>
                      <td class="py-3 text-right">
                        <a [href]="result.sourceUrl" target="_blank" rel="noopener noreferrer"
                          class="rounded bg-primary-600 px-3 py-1 text-xs font-medium text-white hover:bg-primary-700">
                          Ver na loja →
                        </a>
                      </td>
                    </tr>
                  }
                </tbody>
              </table>
            </div>
          }
        </div>
      }
    </div>
  `,
})
export class CompareComponent {
  query = '';
  data: any = null;
  loading = false;

  suggestions = [
    'caderno 96 folhas', 'caneta bic', 'mochila escolar',
    'lápis de cor', 'borracha', 'cola bastão',
    'tesoura escolar', 'apontador', 'régua'
  ];

  constructor(private api: ApiService) {}

  search() {
    if (!this.query.trim()) return;
    this.loading = true;
    this.data = null;

    this.api.searchPrices(this.query).subscribe({
      next: (res) => { this.data = res; this.loading = false; },
      error: () => { this.loading = false; },
    });
  }

  quickSearch(term: string) {
    this.query = term;
    this.search();
  }

  sourceLabel(source: string): string {
    const labels: Record<string, string> = {
      kalunga: '🟡 Kalunga',
      amazon: '🟠 Amazon',
      magalu: '🔵 Magazine Luiza',
      americanas: '🔴 Americanas',
      mercadolivre: '🟢 Mercado Livre',
    };
    return labels[source] || source;
  }
}
