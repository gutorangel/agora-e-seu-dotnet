# Agora é Seu — Versão .NET/Angular

Versão do projeto "Agora é Seu" (Bazar Escolar Online) reescrita com:
- **Backend:** ASP.NET Core 8 Web API + Entity Framework Core + PostgreSQL
- **Frontend:** Angular 17 (standalone components) + Tailwind CSS

---

## Estrutura do Projeto

```
agora-e-seu-dotnet/
├── AgoraESeu.sln                    # Solution .NET
├── src/
│   ├── AgoraESeu.Api/              # Web API (Controllers, DTOs, Services)
│   │   ├── Controllers/            # Auth, Listings, Products, Messages, etc.
│   │   ├── DTOs/                   # Request/Response objects
│   │   ├── Services/               # TokenService, PriceCollector
│   │   └── Program.cs             # Entry point + DI configuration
│   ├── AgoraESeu.Domain/          # Entidades do domínio
│   │   └── Entities/              # User, Listing, Product, etc.
│   ├── AgoraESeu.Infrastructure/  # EF Core, DbContext, Migrations
│   │   └── Data/
│   │       └── AppDbContext.cs    # Configuração do banco
│   └── AgoraESeu.Web/            # Frontend Angular
│       ├── src/app/
│       │   ├── core/             # Services, Interceptors
│       │   └── pages/            # Components (Home, Compare, Search, etc.)
│       ├── angular.json
│       └── package.json
└── README.md
```

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [PostgreSQL](https://www.postgresql.org/)

---

## Como Rodar

### Backend (API)

```bash
cd src/AgoraESeu.Api

# Restaurar pacotes
dotnet restore

# Configurar connection string no appsettings.json ou variável de ambiente
# ConnectionStrings__DefaultConnection="Host=localhost;Database=agora_e_seu;..."

# Criar migration e atualizar banco
dotnet ef migrations add Init --project ../AgoraESeu.Infrastructure
dotnet ef database update --project ../AgoraESeu.Infrastructure

# Rodar
dotnet run
# API disponível em http://localhost:5000
# Swagger em http://localhost:5000/swagger
```

### Frontend (Angular)

```bash
cd src/AgoraESeu.Web

# Instalar dependências
npm install

# Rodar dev server
npm start
# App disponível em http://localhost:4200
```

---

## Funcionalidades (Equivalentes ao MVP Node.js)

| Feature | Endpoint | Status |
|---------|----------|--------|
| Autenticação (JWT) | /api/auth/* | ✅ |
| Marketplace (CRUD anúncios) | /api/listings/* | ✅ |
| Comparador de Preços | /api/scraper/search | ✅ |
| Produtos canônicos | /api/products/* | ✅ |
| Mensagens | /api/messages/* | ✅ |
| Perguntas e Respostas | /api/listings/:id/questions | ✅ |
| Avaliações | /api/reviews/* | ✅ |
| Doações de Livros | /api/donations/* | ✅ |
| Health Check | /api/health | ✅ |

---

## Arquitetura

### Backend
- **Clean Architecture** com 3 camadas: Domain → Infrastructure → Api
- **Entity Framework Core** com PostgreSQL (mesmas tabelas do projeto original)
- **JWT Bearer** para autenticação
- **Adapter Pattern** para coletores de preço (IPriceProvider)
- **Swagger/OpenAPI** para documentação interativa

### Frontend
- **Angular 17** com Standalone Components (sem NgModules)
- **Lazy Loading** via loadComponent nas rotas
- **Tailwind CSS** para estilização (mesma identidade visual)
- **HttpClient** com Interceptor para JWT automático
- **Signals** para estado reativo (AuthService)

---

## Variáveis de Ambiente

Editar `src/AgoraESeu.Api/appsettings.json`:

| Variável | Descrição |
|----------|-----------|
| ConnectionStrings:DefaultConnection | PostgreSQL connection string |
| Jwt:Secret | Chave para assinar access tokens (min 32 chars) |
| Jwt:RefreshSecret | Chave para refresh tokens |
| Frontend:Url | URL do frontend para CORS |
| Cloudinary:* | Credenciais Cloudinary (opcional) |
