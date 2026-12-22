using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;

namespace VestPro.WPF.Controls;

public partial class KpiCard : UserControl
{
    public KpiCard()
    {
        InitializeComponent();
    }

    public static readonly DependencyProperty IconKindProperty =
        DependencyProperty.Register(nameof(IconKind), typeof(PackIconKind), typeof(KpiCard));

    public PackIconKind IconKind
    {
        get => (PackIconKind)GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(KpiCard));

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(KpiCard));

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly DependencyProperty AccentColorProperty =
        DependencyProperty.Register(nameof(AccentColor), typeof(Brush), typeof(KpiCard),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(0x15, 0x65, 0xC0))));

    public Brush AccentColor
    {
        get => (Brush)GetValue(AccentColorProperty);
        set => SetValue(AccentColorProperty, value);
    }

    public static readonly DependencyProperty AccentBackgroundProperty =
        DependencyProperty.Register(nameof(AccentBackground), typeof(Brush), typeof(KpiCard),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(0xE3, 0xF2, 0xFD))));

    public Brush AccentBackground
    {
        get => (Brush)GetValue(AccentBackgroundProperty);
        set => SetValue(AccentBackgroundProperty, value);
    }
}