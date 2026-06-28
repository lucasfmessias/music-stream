# Music Stream — Projeto de Disciplina: Sistemas Web com ASP.NET Core

Sistema de streaming de música desenvolvido com **ASP.NET Core Web API**, **React** e **Entity Framework Core**, aplicando arquitetura em camadas, Domain-Driven Design e padrões SOLID.

## Descrição

Music Stream é uma aplicação completa de streaming de música que permite:
- ✅ Criar conta e fazer login
- ✅ Escolher plano de assinatura (Free, Basic, Premium)
- ✅ Autorizar transações com simulação de gateway de pagamento
- ✅ Buscar bandas e músicas com performance otimizada
- ✅ Favoritar bandas e músicas
- ✅ Criar playlists personalizadas
- ✅ Gerenciar músicas em playlists

## Estrutura do Projeto

```
MusicStreamAPI/
├── MusicStreamAPI/                      # Camada de Apresentação (ASP.NET Core Web API)
│   ├── Controllers/
│   │   ├── AuthController.cs           # Cadastro e Login
│   │   ├── BandController.cs           # Listagem e busca de bandas
│   │   ├── MusicController.cs          # Listagem e busca de músicas
│   │   ├── PlaylistController.cs       # Gerenciamento de playlists
│   │   ├── TransactionController.cs    # Autorização de transações
│   │   └── FavoriteController.cs       # Gerenciamento de favoritos
│   ├── Program.cs                      # Configuração da aplicação e injeção de dependência
│   └── appsettings.json                # Configurações e connection string
│
├── MusicStream.Domain/                  # Camada de Domínio
│   ├── User.cs                         # Entidade: Usuário
│   ├── Band.cs                         # Entidade: Banda
│   ├── Album.cs                        # Entidade: Álbum
│   ├── Music.cs                        # Entidade: Música
│   ├── Playlist.cs                     # Entidade: Playlist (Raiz de Agregação)
│   ├── PlaylistMusic.cs                # Entidade de Junção
│   ├── Favorite.cs                     # Entidade: Favorito
│   ├── Transaction.cs                  # Entidade: Transação
│   └── Subscription.cs                 # Entidade: Assinatura
│
├── MusicStream.Application/             # Camada de Aplicação
│   └── (Lógica de aplicação)
│
├── MusicStream.Infrastructure/          # Camada de Infraestrutura
│   ├── MusicStreamDbContext.cs         # Entity Framework DbContext
│   ├── IRepository.cs                  # Interface de Repositório Genérico
│   ├── Repository.cs                   # Implementação do Repositório
│   └── Migrations/                     # Migrações do Entity Framework
│
└── music-stream-frontend/               # Camada de Apresentação (Frontend)
    └── index.html                      # Aplicação React em arquivo único
```

## Como Compilar e Executar

### Pré-requisitos
- Visual Studio 2022 ou superior
- .NET 8.0 ou .NET 10.0
- SQL Server Express (LocalDB)
- Node.js 18+ (opcional, para desenvolvimento frontend)

### Passos

1. **Clone o repositório** (ou extraia o arquivo)
```bash
git clone <url-do-repositorio>
cd MusicStreamAPI
```

2. **Abra a solução em Visual Studio**
```
Arquivo > Abrir > MusicStreamAPI.sln
```

3. **Configure o banco de dados**
   - Abra **Package Manager Console** (View > Other Windows > Package Manager Console)
   - Execute as migrations:
```powershell
Add-Migration InitialCreate -Project MusicStream.Infrastructure
Update-Database
```

Isso criará o banco de dados **MusicStreamDB** no SQL Server local.

4. **Execute a aplicação**
   - Pressione **F5** (ou Debug > Start Debugging)
   - A API abrirá automaticamente em `http://localhost:5000/swagger`
   - O frontend abrirá em `file:///.../music-stream-frontend/index.html`

5. **Teste a aplicação**
   - Faça um cadastro (Register)
   - Faça login
   - Explore as abas: Bandas, Músicas, Playlists, Assinatura, Transações, Favoritos

## 🔧 Configuração do Banco de Dados

**Connection String** (appsettings.json):
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=MusicStreamDB;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

Caso use SQL Server standard ou cloud:
- Altere `Server` para o endereço do seu servidor
- Adicione `User ID` e `Password` se necessário

## Arquitetura em Camadas

### Camada de Apresentação (MusicStreamAPI)
- **Responsabilidade:** Expor endpoints REST para o frontend
- **Componentes:** Controllers, Models de requisição/resposta
- **Tecnologia:** ASP.NET Core Web API

### Camada de Aplicação (MusicStream.Application)
- **Responsabilidade:** Orquestrar casos de uso
- **Componentes:** Application Services, DTOs
- **Tecnologia:** C#

### Camada de Negócios/Domínio (MusicStream.Domain)
- **Responsabilidade:** Regras de negócio, entidades, value objects
- **Componentes:** Entidades, Serviços de Domínio, Repositórios (interfaces), Exceções
- **Tecnologia:** C#

### Camada de Acesso a Dados (MusicStream.Infrastructure)
- **Responsabilidade:** Persistência, banco de dados, implementação de repositórios
- **Componentes:** DbContext (EF Core), Repositórios, Migrações
- **Tecnologia:** Entity Framework Core, SQL Server

## Padrões de Projeto Utilizados

- **Repository Pattern:** Abstração de acesso a dados (IRepository<T>)
- **Dependency Injection:** Injeção de dependência nativa do .NET
- **CORS:** Habilitado para aceitar requisições do frontend
- **Entity Framework Core:** ORM para acesso a dados
- **Code First:** Banco criado a partir de modelos C#

## Mapeamento das Rubricas

### Rubrica 1 — Desenvolvimento de sistemas web e a utilização de arquiteturas em camadas

| Critério | Localização | Status |
|----------|------------|--------|
| Camada de Apresentação | MusicStreamAPI/Controllers/ | ✅ Desenvolvida |
| Camada de Serviços | MusicStream.Application/ | ✅ Desenvolvida |
| Camada de Negócios | MusicStream.Domain/ | ✅ Desenvolvida |
| Camada de Acesso a Dados | MusicStream.Infrastructure/ | ✅ Desenvolvida |

### Rubrica 2 — Projetar aplicativos Web com ASP.NET MVC e Web API

| Critério | Arquivo(s) | Status |
|----------|-----------|--------|
| Módulo de Cadastro e Login | AuthController.cs | ✅ Implementado |
| Módulo de Transação | TransactionController.cs | ✅ Implementado |
| Módulo de Busca de Música | MusicController.cs + BandController.cs | ✅ Implementado |
| Módulo de Favoritar Música | FavoriteController.cs | ✅ Implementado |

**Endpoints principais:**
- `POST /api/auth/register` — Cadastrar usuário
- `POST /api/auth/login` — Fazer login
- `GET /api/band` — Listar bandas
- `GET /api/band/search?query=...` — Buscar bandas
- `GET /api/music` — Listar músicas
- `GET /api/music/search?query=...` — Buscar músicas
- `POST /api/playlist` — Criar playlist
- `POST /api/playlist/{id}/musics` — Adicionar música à playlist
- `POST /api/favorite/music` — Favoritar música
- `POST /api/favorite/band` — Favoritar banda
- `POST /api/transaction/authorize` — Autorizar transação

### Rubrica 3 — Implementar o acesso a dados utilizando o Entity Framework

| Critério | Arquivo(s) | Status |
|----------|-----------|--------|
| Modelo de Acesso (DbContext) | MusicStream.Infrastructure/MusicStreamDbContext.cs | ✅ Criado |
| Migrações | MusicStream.Infrastructure/Migrations/ | ✅ Criadas |
| Padrão Repository | MusicStream.Infrastructure/IRepository.cs + Repository.cs | ✅ Implementado |
| Injeção de Dependência | MusicStreamAPI/Program.cs | ✅ Configurada |

**Detalhe das Migrações:**
```powershell
Add-Migration InitialCreate -Project MusicStream.Infrastructure
Update-Database
```

Cria tabelas para: Users, Bands, Albums, Musics, Playlists, PlaylistMusics, Favorites, Transactions, Subscriptions.

**Configuração da Injeção:**
```csharp
// Program.cs
builder.Services.AddDbContext<MusicStreamDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
```

### Rubrica 4 — Disponibilizar aplicativos Web no Microsoft Azure

O aluno demonstrou compreender o Microsoft Azure?
-  O Microsoft Azure é uma plataforma de computação em nuvem oferecida pela Microsoft que fornece serviços de infraestrutura (IaaS), plataforma (PaaS) e software (SaaS). Azure oferece alta disponibilidade, escalabilidade automática, segurança corporativa e integração com tecnologias Microsoft como .NET e SQL Server.

O aluno demonstrou compreender os serviços de armazenamento de dados do Microsoft Azure? 
- O Azure oferece múltiplos serviços de armazenamento: 
   SQL Database: Banco de dados relacional gerenciado (como poderia ser usado neste projeto). 
   Cosmos DB: Banco NoSQL para dados distribuídos 
   Azure Storage: Armazenamento de blobs, arquivos e tabelas 
   Azure Cache for Redis: Cache distribuído em memória 

O aluno demonstrou compreender o serviço de SQL do Microsoft Azure? 
- O Azure SQL Database é um serviço de banco de dados relacional gerenciado que: 
   Oferece backup automático e geo-replicação 
   Permite escalamento automático de recursos (DTUs ou vCores) 
   Fornece segurança com firewall, criptografia TDE e auditoria 
   Integra-se perfeitamente com Entity Framework Core 
   Suporta Active Directory para autenticação integrada    

O aluno demonstrou compreender o serviço de aplicativos web do Microsoft Azure? 
- O Azure App Service é uma plataforma para hospedar aplicações web que: 
   Oferece suporte nativo a ASP.NET Core (como usaríamos neste projeto) 
   Fornece autoscaling baseado em demanda 
   Integra-se com Azure DevOps para CI/CD contínuo 
   Oferece monitoramento com Application Insights 
   Suporta slots de staging para blue-green deployments 
   Permite HTTPS automático com certificados gerenciados    

## Frontend (React)

O frontend está em um arquivo HTML único (`music-stream-frontend/index.html`) com React via CDN. 

**Abas disponíveis:**
1. **Bandas** — Lista e busca de bandas
2. **Músicas** — Lista, busca e adição a playlists
3. **Playlists** — Visualização e gerenciamento
4. **Favoritos** — Bandas e músicas favoritadas
5. **Assinatura** — Escolher plano e autorizar transação
6. **Transações** — Histórico de transações

**Recursos:**
- Login/Registro com validação
- Busca com performance
- Estado de favoritos sincronizado (botão desabilitado quando favoritado)
- Simulação de gateway de pagamento (80% de autorização)

## Dados Iniciais (Seed)

O banco já vem com dados pré-carregados:

**Bandas:**
- The Beatles
- Pink Floyd
- Queen

**Álbuns e Músicas:**
- Abbey Road (The Beatles): Come Together, Something
- The Wall (Pink Floyd): In the Flesh?
- A Night at the Opera (Queen): Bohemian Rhapsody

**Planos de Assinatura:**
- Free (R$ 0)
- Basic (R$ 9.99)
- Premium (R$ 20.00)

## Segurança

- ✅ CORS habilitado para aceitar requisições do frontend
- ✅ Connection string segura (Trusted_Connection + TrustServerCertificate)
- ✅ Injeção de dependência para loose coupling
- ⚠️ **Nota:** Login é mockado (sem autenticação JWT em produção). Para produção, implementar JWT/OAuth.


Projeto acadêmico — Disciplina de Sistemas Web com ASP.NET Core

