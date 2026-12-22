using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using VestPro.Domain.Entities;
using VestPro.Domain.Enums;
using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;
using VestPro.Infrastructure.Repositories;
using VestPro.Infrastructure.Security;
using VestPro.WPF.ViewModels;
using VestPro.WPF.ViewModels.Customers;
using VestPro.WPF.ViewModels.Reports;
using VestPro.WPF.Views;

namespace VestPro.WPF
{
    public partial class App : System.Windows.Application
    {
        private IHost? _host;
        public static IServiceProvider Services { get; private set; } = null!;
        public static string PastaImagens { get; private set; } = string.Empty;

        public App()
        {
            AppDomain.CurrentDomain.UnhandledException += (s, ex) =>
            {
                MessageBox.Show(ex.ExceptionObject?.ToString(), "ERRO FATAL (AppDomain)",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            };

            DispatcherUnhandledException += (s, ex) =>
            {
                MessageBox.Show(ex.Exception.ToString(), "ERRO FATAL (Dispatcher)",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                ex.Handled = true;
            };
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                var culture = CultureInfo.GetCultureInfo("pt-MZ");
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = culture;
                CultureInfo.DefaultThreadCurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentUICulture = culture;
                // Garantir símbolo de moeda como 'MZN'
                CultureInfo.CurrentCulture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
                CultureInfo.CurrentCulture.NumberFormat = (NumberFormatInfo)CultureInfo.CurrentCulture.NumberFormat.Clone();
                CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol = "MZN ";
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture;
                CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture;

                var appData = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "VestPro");

                PastaImagens = Path.Combine(appData, "Imagens");
                Directory.CreateDirectory(PastaImagens);

                _host = Host.CreateDefaultBuilder()
                    .ConfigureServices((context, services) =>
                    {
                        var dbPath = Path.Combine(appData, "vestpro.db");
                        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

                        services.AddDbContextFactory<VestProDbContext>(options =>
                            options.UseSqlite($"Data Source={dbPath}"));

                        services.AddScoped<IUnitOfWork, UnitOfWork>();
                        services.AddSingleton<IPasswordHasher, PasswordHasher>();
                        services.AddSingleton<VestPro.WPF.Services.ClienteChangeNotifier>();
                        services.AddSingleton<VestPro.WPF.Services.INavigationService,
                                              VestPro.WPF.Services.NavigationService>();

                        services.AddSingleton<VestPro.Domain.Interfaces.ICurrentUserService,
                                              VestPro.Infrastructure.Security.CurrentUserService>();
                        services.AddScoped<VestPro.Application.Services.IProdutoService,
                                           VestPro.Application.Services.ProdutoService>();

                        services.AddTransient<LoginViewModel>();
                        services.AddTransient<MainWindowViewModel>();
                        services.AddTransient<DashboardViewModel>();
                        services.AddTransient<CategoriasViewModel>();
                        services.AddTransient<ProdutosViewModel>();
                        services.AddTransient<ClientesViewModel>();
                        services.AddTransient<SobreViewModel>();
                        services.AddTransient<UtilizadoresViewModel>();
                        services.AddTransient<EstoqueViewModel>();
                        services.AddTransient<VendasViewModel>();
                        services.AddTransient<BackupViewModel>();
                        services.AddTransient<ConfiguracoesViewModel>();
                        services.AddTransient<RelatoriosViewModel>();

                        services.AddTransient<LoginView>();
                        services.AddTransient<MainWindow>();

                        services.AddScoped<VestPro.Application.Services.ICategoriaService,
                                           VestPro.Application.Services.CategoriaService>();

                        services.AddScoped<VestPro.Application.Services.IRelatorioService,
                                           VestPro.Application.Services.RelatorioService>();
                    })
                    .Build();

                Services = _host.Services;

                using (var scope = _host.Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<VestProDbContext>();
                    db.Database.Migrate();

                    // A primeira conta deve ser criada com uma palavra-passe definida
                    // pelo operador, nunca com uma credencial pública predefinida.
                    if (!db.Usuarios.Any())
                    {
                        var initialPassword = Environment.GetEnvironmentVariable("VESTPRO_INITIAL_ADMIN_PASSWORD");
                        if (string.IsNullOrWhiteSpace(initialPassword) || initialPassword.Length < 12)
                        {
                            throw new InvalidOperationException(
                                "Defina VESTPRO_INITIAL_ADMIN_PASSWORD com pelo menos 12 caracteres para criar a conta inicial de administrador.");
                        }

                        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
                        db.Usuarios.Add(new Usuario
                        {
                            Nome = "Administrador",
                            Username = "admin",
                            SenhaHash = hasher.Hash(initialPassword),
                            Perfil = Perfil.Gestor,
                            Ativo = true
                        });
                        db.SaveChanges();
                    }

                    // ============================================
                    // 2. CRIAR CORES
                    // ============================================
                    if (!db.Cores.Any())
                    {
                        var cores = new[]
                        {
                            new Cor { Nome = "Preto", CodigoHex = "#1A1A1A" },
                            new Cor { Nome = "Branco", CodigoHex = "#FFFFFF" },
                            new Cor { Nome = "Cinza", CodigoHex = "#808080" },
                            new Cor { Nome = "Azul", CodigoHex = "#4A90D9" },
                            new Cor { Nome = "Azul Escuro", CodigoHex = "#1B2A4A" },
                            new Cor { Nome = "Vermelho", CodigoHex = "#E53935" },
                            new Cor { Nome = "Verde", CodigoHex = "#2E7D32" },
                            new Cor { Nome = "Amarelo", CodigoHex = "#FDD835" },
                            new Cor { Nome = "Laranja", CodigoHex = "#F57C00" },
                            new Cor { Nome = "Rosa", CodigoHex = "#E91E63" },
                            new Cor { Nome = "Roxo", CodigoHex = "#7B1FA2" },
                            new Cor { Nome = "Castanho", CodigoHex = "#5D4037" },
                            new Cor { Nome = "Bege", CodigoHex = "#D7CCC8" },
                            new Cor { Nome = "Creme", CodigoHex = "#FFF8E1" },
                            new Cor { Nome = "Dourado", CodigoHex = "#F9A825" },
                            new Cor { Nome = "Prateado", CodigoHex = "#BDBDBD" },
                            new Cor { Nome = "Burgundy", CodigoHex = "#880E4F" }
                        };

                        db.Cores.AddRange(cores);
                        db.SaveChanges();
                    }

                    // ============================================
                    // 3. CRIAR TAMANHOS
                    // ============================================
                    if (!db.Tamanhos.Any())
                    {
                        var tamanhos = new[]
                        {
                            new Tamanho { Nome = "S", Ordem = 1 },
                            new Tamanho { Nome = "M", Ordem = 2 },
                            new Tamanho { Nome = "L", Ordem = 3 },
                            new Tamanho { Nome = "XL", Ordem = 4 },
                            new Tamanho { Nome = "XXL", Ordem = 5 },
                            new Tamanho { Nome = "28", Ordem = 10 },
                            new Tamanho { Nome = "29", Ordem = 11 },
                            new Tamanho { Nome = "30", Ordem = 12 },
                            new Tamanho { Nome = "31", Ordem = 13 },
                            new Tamanho { Nome = "32", Ordem = 14 },
                            new Tamanho { Nome = "33", Ordem = 15 },
                            new Tamanho { Nome = "34", Ordem = 16 },
                            new Tamanho { Nome = "35", Ordem = 17 },
                            new Tamanho { Nome = "36", Ordem = 18 },
                            new Tamanho { Nome = "38", Ordem = 19 },
                            new Tamanho { Nome = "40", Ordem = 20 },
                            new Tamanho { Nome = "42", Ordem = 21 },
                            new Tamanho { Nome = "44", Ordem = 22 },
                            new Tamanho { Nome = "38", Ordem = 30 },
                            new Tamanho { Nome = "39", Ordem = 31 },
                            new Tamanho { Nome = "40", Ordem = 32 },
                            new Tamanho { Nome = "41", Ordem = 33 },
                            new Tamanho { Nome = "42", Ordem = 34 },
                            new Tamanho { Nome = "43", Ordem = 35 },
                            new Tamanho { Nome = "44", Ordem = 36 },
                            new Tamanho { Nome = "45", Ordem = 37 },
                            new Tamanho { Nome = "46", Ordem = 38 },
                            new Tamanho { Nome = "Único", Ordem = 50 }
                        };

                        db.Tamanhos.AddRange(tamanhos);
                        db.SaveChanges();
                    }

                    // ============================================
                    // 4. CRIAR CATEGORIAS
                    // ============================================
                    if (!db.Categorias.Any())
                    {
                        var categorias = new[]
                        {
                            new Categoria { Nome = "Camisetas", Descricao = "T-shirts, regatas e camisetas" },
                            new Categoria { Nome = "Camisas", Descricao = "Camisas sociais e casuais" },
                            new Categoria { Nome = "Polos", Descricao = "Polos e camisas de gola" },
                            new Categoria { Nome = "Calças", Descricao = "Jeans, chinos, sociais e cargo" },
                            new Categoria { Nome = "Bermudas", Descricao = "Bermudas e shorts" },
                            new Categoria { Nome = "Calções", Descricao = "Calções desportivos" },
                            new Categoria { Nome = "Casacos", Descricao = "Casacos, blusões e jaquetas" },
                            new Categoria { Nome = "Suéteres", Descricao = "Suéteres, pulôveres e cardigans" },
                            new Categoria { Nome = "Sapatos", Descricao = "Sapatos sociais" },
                            new Categoria { Nome = "Ténis", Descricao = "Ténis desportivos e casuais" },
                            new Categoria { Nome = "Sapatilhas", Descricao = "Sapatilhas leves" },
                            new Categoria { Nome = "Botas", Descricao = "Botas de couro e inverno" },
                            new Categoria { Nome = "Chinelos", Descricao = "Chinelos de praia e casa" },
                            new Categoria { Nome = "Sandálias", Descricao = "Sandálias de verão" },
                            new Categoria { Nome = "Bonés", Descricao = "Bonés e chapéus" },
                            new Categoria { Nome = "Cintos", Descricao = "Cintos de couro e tecido" },
                            new Categoria { Nome = "Gravatas", Descricao = "Gravatas e laços" },
                            new Categoria { Nome = "Meias", Descricao = "Meias e peúgas" },
                            new Categoria { Nome = "Perfumes", Descricao = "Perfumes masculinos" },
                            new Categoria { Nome = "Colónias", Descricao = "Colónias e águas de colónia" },
                            new Categoria { Nome = "Malas", Descricao = "Malas, mochilas e pastas" },
                            new Categoria { Nome = "Carteiras", Descricao = "Carteiras e porta-moedas" },
                            new Categoria { Nome = "Relógios", Descricao = "Relógios de pulso" }
                        };

                        db.Categorias.AddRange(categorias);
                        db.SaveChanges();
                    }

                    // ============================================
                    // 5. SEED DE MARCAS (actualiza TipoProduto)
                    // ============================================
                    MarcaSeeder.SeedAsync(db).GetAwaiter().GetResult();
                }

                MostrarSplash();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "ERRO AO INICIAR",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        private void MostrarSplash()
        {
            var splash = new SplashView();

            splash.Concluido += () =>
            {
                splash.Close();
                MostrarLogin();
            };

            splash.Show();
        }

        private void MostrarLogin()
        {
            var scope = _host!.Services.CreateScope();

            var loginViewModel = scope.ServiceProvider.GetRequiredService<LoginViewModel>();
            var loginView = scope.ServiceProvider.GetRequiredService<LoginView>();

            loginView.DataContext = loginViewModel;

            loginViewModel.LoginSucesso += async (usuario) =>
            {
                var mainScope = _host.Services.CreateScope();

                // IMPORTANTE: resolver APENAS a MainWindow via DI.
                // O construtor dela (MainWindow(MainWindowViewModel viewModel)) já
                // injeta e define o DataContext automaticamente. Resolver
                // MainWindowViewModel manualmente aqui criava uma SEGUNDA instância
                // (o registo é AddTransient), deixando a primeira instância (a que
                // ficou no DataContext original) órfã e fora de sincronia com o
                // NavigationService.
                var mainWindow = mainScope.ServiceProvider.GetRequiredService<MainWindow>();
                var mainWindowViewModel = (MainWindowViewModel)mainWindow.DataContext;

                // Mostra a janela primeiro, fecha o login, e só depois carrega os
                // dados do Dashboard. Isso evita qualquer disputa entre "abrir
                // janela nova" e "trocar de janela" dentro do mesmo ciclo síncrono
                // do clique de login, e deixa a UI responsiva imediatamente
                // (o Dashboard tem a flag "Carregando" para mostrar um estado de
                // carregamento enquanto os dados chegam).
                mainWindow.Show();
                loginView.Close();

                await mainWindowViewModel.InicializarAsync(usuario);

                mainWindow.Closed += (s, e) =>
                {
                    mainScope.Dispose();
                    scope.Dispose();
                    Shutdown();
                };
            };

            loginView.Closed += (s, e) =>
            {
                if (Windows.Count == 0)
                {
                    scope.Dispose();
                    Shutdown();
                }
            };

            loginView.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _host?.Dispose();
            base.OnExit(e);
        }
    }
}