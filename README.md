# VestPro - Sistema de Gestão de Vestuário e Perfumaria

<div align="center">

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&style=for-the-badge)
![WPF](https://img.shields.io/badge/WPF-Desktop-0078D4?logo=windows&style=for-the-badge)
![EF Core](https://img.shields.io/badge/EF_Core-9-purple?style=for-the-badge)
![SQLite](https://img.shields.io/badge/SQLite-Database-003B57?logo=sqlite&style=for-the-badge)
![License](https://img.shields.io/badge/license-MIT-green?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Active-brightgreen?style=for-the-badge)

**Aplicação desktop para ponto de venda e gestão de inventário — offline-first, construída com WPF + .NET 8**

[🚀 Quick Start](#-quick-start) • [✨ Features](#-features) • [🏗️ Arquitetura](#-arquitetura) • [📖 Documentação](#-documentação)

</div>

---

## 📋 Visão Geral

O **VestPro** é uma solução completa de ponto de venda (POS) e gestão de inventário desenvolvida especificamente para lojas de vestuário e perfumaria.

**Características principais:**

- ✅ **Aplicação 100% offline** — funciona sem conexão à internet
- ✅ **Interface desktop moderna** — construída com WPF
- ✅ **Banco de dados embutido** — SQLite integrado
- ✅ **Gestão completa de estoque** — com alertas de mínimo
- ✅ **POS intuitivo** — rápido e eficiente
- ✅ **Relatórios em tempo real** — análise de vendas
- ✅ **Controle de acesso** — perfis de usuário (Gestor/Vendedor)

---

## ✨ Features

### 🔐 Autenticação & Acesso

- ✅ Login com usuário e senha
- ✅ Dois perfis: **Gestor** e **Vendedor**
- ✅ Permissões granulares por perfil
- ✅ Histórico de login e atividades

### 📊 Dashboard

- ✅ Métricas em tempo real
- ✅ Gráficos de vendas do dia
- ✅ Produtos mais vendidos
- ✅ Estoque crítico alertas
- ✅ Resumo de receita

### 📦 Gestão de Produtos

- ✅ Cadastro de produtos (vestuário e perfumaria)
- ✅ Variações por **cor, tamanho, volume, tipo**
- ✅ Filtro automático de marcas por tipo
- ✅ Fotos dos produtos
- ✅ Código de barras
- ✅ Preço de custo e venda

### 📂 Categorias & Marcas

- ✅ Gestão de categorias
- ✅ Gestão de marcas
- ✅ Vinculação automática

### 📊 Controle de Estoque

- ✅ Entrada e saída de produtos
- ✅ Alertas de estoque mínimo
- ✅ Ajustes de inventário
- ✅ Histórico de movimentação
- ✅ Relatório de estoque

### 🛒 Ponto de Venda (PDV)

- ✅ Busca rápida de produtos
- ✅ Adição de itens ao carrinho
- ✅ Cálculo automático de totais
- ✅ Múltiplas formas de pagamento
- ✅ Impressão de recibos
- ✅ Devolução de produtos

### 📈 Relatórios & Vendas

- ✅ Histórico de vendas completo
- ✅ Filtro por data e período
- ✅ Relatório de vendedor
- ✅ Análise de produtos
- ✅ Exportação para Excel/PDF
- ✅ Comissões de vendedor (opcional)

### 👥 Gestão de Usuários

- 🚧 Cadastro de usuários
- 🚧 Definição de perfis
- 🚧 Auditoria de ações

### 💾 Backup & Restauro

- 🚧 Backup automático
- 🚧 Restauro da base de dados
- 🚧 Exportação de dados

---

## 🛠️ Stack Tecnológico

| Componente                | Versão   | Descrição             |
| ------------------------- | -------- | --------------------- |
| **.NET Runtime**          | 8.0+     | Framework principal   |
| **WPF**                   | Nativa   | Interface gráfica     |
| **Entity Framework Core** | 9.0+     | ORM e migrations      |
| **SQLite**                | Embutido | Base de dados local   |
| **MVVM Toolkit**          | Latest   | Padrão de arquitetura |
| **Material Design**       | Latest   | Componentes UI        |

---

## 📦 Requisitos

- **Windows 10/11** (ou posterior)
- **.NET 8 SDK** ou Runtime
- **Visual Studio 2022** (para desenvolvimento)
- **Mínimo de espaço**: ~500 MB

---

## 🚀 Quick Start

### 1️⃣ Clonar o repositório

```bash
git clone https://github.com/seu-usuario/VestPro.git
cd VestPro
```

### 2️⃣ Abrir no Visual Studio

```bash
# Abrir a solução
start VestPro.sln
```

Ou via linha de comando:

```bash
dotnet open VestPro.sln
```

### 3️⃣ Restaurar dependências

```bash
dotnet restore
```

### 4️⃣ Executar migrations (primeira vez)

```bash
cd src/VestPro.Infrastructure
dotnet ef database update
cd ../..
```

### 5️⃣ Iniciar a aplicação

```bash
cd src/VestPro.WPF
dotnet run
```

Ou pressione **F5** no Visual Studio.

---

## 📁 Estrutura do Projeto

```
VestPro/
├── src/
│   ├── VestPro.Application/
│   │   ├── Services/               # Lógica de negócio
│   │   ├── Models/                 # DTOs
│   │   └── Interfaces/             # Contratos
│   │
│   ├── VestPro.Domain/
│   │   ├── Entities/               # Entidades de negócio
│   │   ├── ValueObjects/           # Value objects
│   │   └── Exceptions/             # Exceções de domínio
│   │
│   ├── VestPro.Infrastructure/
│   │   ├── Data/
│   │   │   ├── AppDbContext.cs    # DbContext EF Core
│   │   │   └── Migrations/        # Migrations do BD
│   │   ├── Repository/             # Implementação repositórios
│   │   └── ExternalServices/       # Integrações externas
│   │
│   └── VestPro.WPF/
│       ├── Views/                  # Janelas XAML
│       ├── ViewModels/             # ViewModels (MVVM)
│       ├── Converters/             # Value converters
│       ├── Resources/              # Recursos XAML
│       └── App.xaml                # App principal
│
├── tests/
│   └── VestPro.Tests/
│       ├── ApplicationTests/
│       ├── DomainTests/
│       └── IntegrationTests/
│
├── docs/                           # Documentação
├── VestPro.sln                    # Solução principal
└── README.md
```

---

## 🏗️ Arquitetura

### Padrão MVVM + Clean Architecture

```
┌─────────────────────────────────┐
│     UI Layer (WPF)              │
│  ├─ Views (XAML)               │
│  └─ ViewModels                 │
└────────────┬────────────────────┘
             │
┌────────────▼────────────────────┐
│  Application Layer              │
│  ├─ Services                    │
│  └─ DTOs / Models              │
└────────────┬────────────────────┘
             │
┌────────────▼────────────────────┐
│  Domain Layer                   │
│  ├─ Entities                    │
│  └─ Business Rules              │
└────────────┬────────────────────┘
             │
┌────────────▼────────────────────┐
│  Infrastructure Layer           │
│  ├─ EF Core DbContext          │
│  ├─ Repositories               │
│  └─ SQLite Database            │
└─────────────────────────────────┘
```

---

## 🔧 Configuração

### Variáveis de Ambiente

Crie um arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=vestpro.db;Cache=Shared"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  },
  "AppSettings": {
    "CompanyName": "Sua Loja",
    "CurrencySymbol": "MZN",
    "DecimalPlaces": 2
  }
}
```

### Customize a Base de Dados

Em `VestPro.Infrastructure/Data/AppDbContext.cs`:

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder options)
{
    var connectionString = _configuration.GetConnectionString("DefaultConnection");
    options.UseSqlite(connectionString);
}
```

---

## 🧪 Testes

```bash
# Executar todos os testes
dotnet test

# Testes específicos
dotnet test --filter "Category=Unit"

# Com cobertura
dotnet test /p:CollectCoverage=true
```

---

## 🔐 Segurança

- ✅ Senhas hasheadas com bcrypt
- ✅ Validação de entrada
- ✅ Autorização por perfil
- ✅ Auditoria de ações
- ✅ Backup automático seguro

---

## 📊 Relatórios

### Gerar Relatório de Vendas

```csharp
var relatorio = await _vendaService.GerarRelatório(dataInicio, dataFim);
ExportarParaPDF(relatorio);
```

### Exportar para Excel

```csharp
var vendas = await _vendaService.ListarVendas(filtros);
ExportarExcel(vendas, "vendas.xlsx");
```

---

## 🐛 Troubleshooting

### Erro: `Database already exists`

```bash
# Excluir banco de dados
rm vestpro.db

# Recriar
dotnet ef database update
```

### Erro: `SQLite not found`

```bash
# Instalar NuGet package
dotnet add package System.Data.SQLite
```

### Interface com espaçamento ruim

- Verifique DPI do monitor
- Feche completamente a aplicação e reabra

---

## 🚀 Deploy

### Publicar versão Release

```bash
dotnet publish -c Release -o ./publish
```

### Criar instalador (MSI)

Recomenda-se usar **WiX Toolset** ou **NSIS** para criar um instalador profissional.

---

## 📈 Performance

- Índices no SQLite para queries rápidas
- Paginação em listas grandes
- Cache de dados frequentes
- Virtual scrolling em DataGrids

---

## 📝 Roadmap

| Feature             | Versão | Status |
| ------------------- | ------ | ------ |
| Dashboard           | 1.0    | ✅     |
| PDV                 | 1.0    | ✅     |
| Gestão de Estoque   | 1.0    | ✅     |
| Relatórios Básicos  | 1.0    | ✅     |
| Backup Automático   | 1.1    | 🚧     |
| Sincronização Cloud | 1.2    | 📋     |
| App Mobile          | 2.0    | 📋     |
| Integração NFe      | 2.0    | 📋     |

---

## 🤝 Contribuindo

1. Fork o projeto
2. Crie uma branch (`git checkout -b feature/MinhaFeature`)
3. Commit (`git commit -m 'Add: MinhaFeature'`)
4. Push (`git push origin feature/MinhaFeature`)
5. Abra um Pull Request

---

## 📚 Documentação Adicional

- [Guia do Usuário](docs/USERS.md)
- [Guia do Desenvolvedor](docs/DEVELOPERS.md)
- [API de Integração](docs/API.md)
- [Segurança](docs/SECURITY.md)

---

## 📝 Licença

Este projeto está licenciado sob [MIT License](LICENSE).

---

## 📞 Suporte

- 📧 Issues: [GitHub Issues](https://github.com/seu-usuario/VestPro/issues)
- 💬 Discussões: [GitHub Discussions](https://github.com/seu-usuario/VestPro/discussions)
- 📞 Contato: arlindolazaro202@gmail.com

---

## 👨‍💻 Autor

**Arlindo Lázaro**

- GitHub: [@arlindolazaro](https://github.com/arlindolazaro)
- Email: arlindolazaro202@gmail.com

---

## 🙏 Agradecimentos

- [Microsoft .NET Team](https://dotnet.microsoft.com/)
- [Material Design in XAML](http://materialdesigninxaml.net/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [SQLite](https://www.sqlite.org/)

---

**⭐ Se este projeto foi útil, deixe uma estrela! ⭐**

---

## Histórico de Versões

### v1.0.0 — 2024

- ✅ Lançamento inicial
- ✅ Funcionalidades core (PDV, Estoque, Relatórios)
- ✅ Autenticação e controle de acesso

```
VestPro/
│
├── src/
│   ├── VestPro.Domain/          # Entidades, enums e interfaces
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Interfaces/
│   │
│   ├── VestPro.Application/     # Serviços e lógica de negócio
│   │   └── Services/
│   │
│   ├── VestPro.Infrastructure/  # EF Core, repositórios, segurança
│   │   ├── Data/
│   │   ├── Migrations/
│   │   └── Repositories/
│   │
│   └── VestPro.WPF/             # Interface gráfica (Views + ViewModels)
│       ├── Views/
│       ├── ViewModels/
│       ├── Converters/
│       └── Services/
│
├── tests/
├── .gitignore
├── README.md
└── VestPro.sln
```

---

## Pré-requisitos

- Windows 10 / 11 (x64)
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [EF Core CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) (apenas para desenvolvimento)

```bash
dotnet tool install --global dotnet-ef
```

---

## Instalação e execução

```bash
# 1. Clonar o repositório
git clone https://github.com/arlindolazaro/vestpro.git
cd vestpro

# 2. Restaurar dependências
dotnet restore

# 3. Executar a aplicação
dotnet run --project src/VestPro.WPF
```

A base de dados é criada automaticamente em `%LocalAppData%\VestPro\vestpro.db` na primeira execução.

### Credenciais padrão

| Campo         | Valor      |
| ------------- | ---------- |
| Utilizador    | `admin`    |
| Palavra-passe | `admin123` |

> ⚠️ Altere a palavra-passe após o primeiro acesso.

---

## Migrations (desenvolvimento)

```bash
# Criar nova migration
dotnet ef migrations add NomeDaMigration \
  --project src/VestPro.Infrastructure \
  --startup-project src/VestPro.WPF

# Aplicar migrations
dotnet ef database update \
  --project src/VestPro.Infrastructure \
  --startup-project src/VestPro.WPF
```

> No PowerShell, escreva cada argumento numa só linha (sem `\`).

---

## Modelos de dados principais

```
Produto
 ├── TipoProduto (Vestuario | Perfume)
 ├── Categoria
 ├── Marca  ←── filtrada por TipoProduto
 └── Variacoes[]
      ├── [Vestuario] Cor + Tamanho + Quantidade
      └── [Perfume]   VolumeMl + TipoPerfume + Quantidade

Venda
 └── ItensVenda[]
      └── ProdutoVariacao + Quantidade + PrecoUnitario
```

---

## Convenções de commits

Este projecto segue [Conventional Commits](https://www.conventionalcommits.org/):

```
feat:     nova funcionalidade
fix:      correcção de bug
refactor: refactoring sem mudança de comportamento
docs:     documentação
chore:    tarefas de manutenção (deps, config)
```

---

## Licença

Distribuído sob a licença MIT. Consulte o ficheiro [LICENSE](LICENSE) para mais detalhes.

---

## Autor

Desenvolvido por **[Arlindo Lazaro](https://github.com/arlindolazaro)**
