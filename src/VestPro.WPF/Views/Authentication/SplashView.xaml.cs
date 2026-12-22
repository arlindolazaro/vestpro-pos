using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;

namespace VestPro.WPF.Views
{
    public partial class SplashView : Window
    {
        public event Action? Concluido;

        private readonly string[] _mensagens =
        {
            "A inicializar...",
            "A carregar base de dados...",
            "A verificar configurações...",
            "A preparar interface...",
            "Pronto!"
        };

        public SplashView()
        {
            InitializeComponent();
            Loaded += async (s, e) => await AnimarAsync();
        }

        private async Task AnimarAsync()
        {
            var duracao = 1800;  // 1.8 segundos
            var intervalo = duracao / _mensagens.Length;

            var animacao = new DoubleAnimation
            {
                From = 0,
                To = 280,
                Duration = TimeSpan.FromMilliseconds(duracao),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            BarraProgresso.BeginAnimation(WidthProperty, animacao);

            for (int i = 0; i < _mensagens.Length; i++)
            {
                TxtStatus.Text = _mensagens[i];
                await Task.Delay(intervalo);
            }

            var fadeOut = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(400)
            };

            fadeOut.Completed += (s, e) =>
            {
                Dispatcher.Invoke(() => Concluido?.Invoke());
            };

            BeginAnimation(OpacityProperty, fadeOut);
        }
    }
}