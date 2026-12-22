# VestPro

Aplicação desktop de ponto de venda e gestão local de stock para lojas de vestuário e perfumaria. A interface é construída com WPF e a base de dados SQLite é armazenada localmente.

## Funcionalidades implementadas

- Autenticação de utilizadores, com palavra-passe armazenada em hash e perfis Gestor/Vendedor.
- Gestão de produtos, categorias, marcas, cores, tamanhos e variações.
- Registo de clientes, vendas, pagamentos e operações de stock.
- Dashboard e relatórios de vendas com totais, períodos e classificações.
- Persistência local com SQLite e migrations do Entity Framework Core.

**Ainda não implementado:** registo de auditoria de ações e exportação de relatórios para Excel ou PDF. A existência de dados apresentados nos relatórios não representa uma funcionalidade de exportação.

## Tecnologias

- C# e .NET 8
- WPF
- Entity Framework Core 8 com SQLite
- CommunityToolkit.Mvvm
- Material Design in XAML
- BCrypt.Net-Next para hash de palavras-passe

## Requisitos

- Windows, necessário para executar a interface WPF.
- .NET 8 SDK para compilar, testar e executar a partir do código-fonte.
- Visual Studio 2022 (opcional; também é possível usar o .NET CLI).

## Instalação e execução

Clone o repositório e, a partir da pasta `vestpro-pos`, restaure, teste e execute:

```powershell
git clone https://github.com/arlindolazaro/vestpro-pos.git
Set-Location vestpro-pos
dotnet restore
dotnet test
```

Na primeira execução, a aplicação cria a base de dados em `%LocalAppData%\VestPro\vestpro.db`. Para criar a conta inicial, defina uma palavra-passe forte com pelo menos 12 caracteres na variável de ambiente `VESTPRO_INITIAL_ADMIN_PASSWORD` antes de iniciar. A aplicação cria o utilizador `admin` e usa essa variável apenas quando ainda não existe nenhum utilizador.

```powershell
$env:VESTPRO_INITIAL_ADMIN_PASSWORD = 'defina-uma-palavra-passe-forte'
dotnet run --project src/VestPro.WPF
Remove-Item Env:VESTPRO_INITIAL_ADMIN_PASSWORD
```

Não existe uma palavra-passe inicial fixa no código. Se a variável não estiver definida ou tiver menos de 12 caracteres, a aplicação informa que não pode criar a conta e encerra sem inicializar o utilizador.

## Testes

Execute a suite a partir da raiz do repositório:

```powershell
dotnet test
```

## Estrutura

```text
vestpro-pos/
├── src/
│   ├── VestPro.Application/       # Serviços e casos de uso
│   ├── VestPro.Domain/            # Entidades, enums e contratos de domínio
│   ├── VestPro.Infrastructure/    # Persistência, migrations e integrações
│   └── VestPro.WPF/               # Aplicação desktop, Views e ViewModels
├── tests/
│   └── VestPro.Tests/             # Testes automatizados
├── docs/                          # Requisitos, documento do cliente e roadmap
├── VestPro.sln
├── LICENSE
└── README.md
```

## Capturas de ecrã

- Dashboard: _a adicionar_
- Ponto de venda: _a adicionar_
- Gestão de stock: _a adicionar_

## Créditos

- Microsoft .NET e WPF
- Entity Framework Core
- SQLite
- Material Design in XAML
- CommunityToolkit.Mvvm e BCrypt.Net-Next

Os créditos e licenças dos componentes de terceiros permanecem com os respetivos autores e distribuidores. Consulte os metadados de cada dependência e o ficheiro [LICENSE](LICENSE) para os termos deste repositório.

## Licença

Este projeto é distribuído sob a licença MIT. Consulte [LICENSE](LICENSE).

## Autor

Arlindo Lázaro — [github.com/arlindolazaro](https://github.com/arlindolazaro)
