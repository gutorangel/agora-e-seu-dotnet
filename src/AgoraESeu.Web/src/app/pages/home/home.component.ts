import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  template: `
    <div class="flex flex-col items-center gap-12 py-8">
      <!-- Hero -->
      <section class="text-center max-w-3xl">
        <h1 class="text-4xl font-bold text-gray-900 sm:text-5xl leading-tight">
          Material escolar pelo
          <span class="text-primary-600">melhor preço</span>
        </h1>
        <p class="mt-4 text-lg text-gray-600">
          Compare preços entre Kalunga, Amazon, Magazine Luiza e Americanas.
          Compre de outros pais, doe livros e economize na volta às aulas.
        </p>

        <div class="mt-8 flex flex-col items-center gap-3 sm:flex-row sm:justify-center">
          <a routerLink="/compare"
            class="rounded-lg bg-primary-600 px-8 py-3 text-sm font-medium text-white shadow-md hover:bg-primary-700 transition">
            💰 Comparar Preços Agora
          </a>
          <a routerLink="/search"
            class="rounded-lg border border-gray-300 px-8 py-3 text-sm font-medium text-gray-700 hover:border-primary-400 hover:text-primary-600 transition">
            🔍 Ver Marketplace
          </a>
        </div>
      </section>

      <!-- Economia -->
      <section class="w-full max-w-2xl rounded-xl border-2 border-green-200 bg-gradient-to-r from-green-50 to-emerald-50 p-6 text-center">
        <p class="text-lg font-medium text-green-800">
          💡 Nossos usuários economizam em média
          <strong class="text-2xl">R$ 127,00</strong> na lista de material escolar
        </p>
        <p class="mt-1 text-sm text-green-600">
          Comparando preços entre 4 lojas antes de comprar
        </p>
      </section>

      <!-- Como funciona -->
      <section class="w-full max-w-4xl">
        <h2 class="mb-8 text-center text-2xl font-bold text-gray-900">Como funciona</h2>
        <div class="grid grid-cols-1 gap-6 sm:grid-cols-3">
          <div class="rounded-xl border bg-white p-6 text-center shadow-sm hover:shadow-md transition">
            <div class="text-4xl">💰</div>
            <h3 class="mt-4 text-lg font-semibold text-gray-900">Compare Preços</h3>
            <p class="mt-2 text-sm text-gray-600">
              Veja o mesmo produto em várias lojas e descubra onde está mais barato.
            </p>
            <a routerLink="/compare" class="mt-3 inline-block text-sm font-medium text-primary-600 hover:underline">
              Comparar →
            </a>
          </div>

          <div class="rounded-xl border bg-white p-6 text-center shadow-sm hover:shadow-md transition">
            <div class="text-4xl">🤝</div>
            <h3 class="mt-4 text-lg font-semibold text-gray-900">Compre e Venda</h3>
            <p class="mt-2 text-sm text-gray-600">
              Marketplace entre pais e estudantes. Material novo e usado com preço justo.
            </p>
            <a routerLink="/search" class="mt-3 inline-block text-sm font-medium text-primary-600 hover:underline">
              Ver anúncios →
            </a>
          </div>

          <div class="rounded-xl border bg-white p-6 text-center shadow-sm hover:shadow-md transition">
            <div class="text-4xl">📚</div>
            <h3 class="mt-4 text-lg font-semibold text-gray-900">Doe Livros</h3>
            <p class="mt-2 text-sm text-gray-600">
              Ofereça ou encontre livros para doação na sua região.
            </p>
            <a routerLink="/donations" class="mt-3 inline-block text-sm font-medium text-primary-600 hover:underline">
              Ver doações →
            </a>
          </div>
        </div>
      </section>

      <!-- Lojas -->
      <section class="w-full max-w-3xl text-center">
        <p class="text-sm text-gray-500">Comparamos preços nas principais lojas</p>
        <div class="mt-4 flex items-center justify-center gap-8 text-gray-400 flex-wrap">
          <span class="text-sm font-medium">🟡 Kalunga</span>
          <span class="text-sm font-medium">🟠 Amazon</span>
          <span class="text-sm font-medium">🔵 Magazine Luiza</span>
          <span class="text-sm font-medium">🔴 Americanas</span>
          <span class="text-sm font-medium">🟢 Mercado Livre</span>
        </div>
      </section>
    </div>
  `,
})
export class HomeComponent {}
