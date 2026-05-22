using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace NotificationApp;

public partial class MainWindow : Window
{
    private const double IconWidth = 48;
    private const double TextGap = 24;
    private const double TextMaxWidth = 280;
    private const double ExpandedPadding = 12;

    private static readonly TimeSpan DisplayDuration = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan SlideDuration = TimeSpan.FromMilliseconds(900);
    private static readonly TimeSpan TextFadeDuration = TimeSpan.FromMilliseconds(300);

    private readonly DispatcherTimer _dismissTimer;
    private bool _isExpanded;
    private bool _isAnimating;
    private bool _isExiting;
    private int _dummyIndex;
    private double _contentWidth;
    private double _expandedHeight;

    private static readonly (string Title, string Body)[] DummyNotifications =
    [
        ("New message", "You have 3 unread items waiting for you."),
        ("Order shipped", "Your package arrives tomorrow between 9 AM and 5 PM."),
        ("Meeting reminder", "Team standup starts in 15 minutes."),
        ("Weather update", "Rain expected this afternoon. Bring an umbrella."),
        ("System update", "A new version is ready to install tonight."),
    ];

    public MainWindow()
    {
        InitializeComponent();

        _dismissTimer = new DispatcherTimer { Interval = DisplayDuration };
        _dismissTimer.Tick += async (_, _) =>
        {
            _dismissTimer.Stop();
            await CollapseAsync();
        };
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            TitleText.Text = string.Empty;
            BodyText.Text = string.Empty;
            HideTextImmediate();
            ApplyIdleLayout();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Notification App", MessageBoxButton.OK, MessageBoxImage.Error);
            Application.Current.Shutdown(1);
        }
    }

    private void Window_ContentRendered(object? sender, EventArgs e)
    {
        ApplyIdleLayout();
        Topmost = true;
        NativeMethods.EnsureTopmost(this);
        Activate();
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            ExitApplication();
        }
    }

    private void IconBorder_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        e.Handled = true;
    }

    private void ExitMenuItem_Click(object sender, RoutedEventArgs e) => ExitApplication();

    private void ExitApplication()
    {
        if (_isExiting)
            return;

        _isExiting = true;
        _dismissTimer.Stop();
        Application.Current.Shutdown();
    }

    private (string Title, string Body) GetNextDummy()
    {
        var item = DummyNotifications[_dummyIndex % DummyNotifications.Length];
        _dummyIndex++;
        return item;
    }

    private static Rect GetTargetWorkArea()
    {
        var area = SystemParameters.WorkArea;
        if (area.Width > 0 && area.Height > 0)
            return area;

        return new Rect(
            0,
            0,
            SystemParameters.PrimaryScreenWidth,
            SystemParameters.PrimaryScreenHeight);
    }

    private double ScreenRight => Math.Round(GetTargetWorkArea().Right);

    private void ApplyIdleLayout()
    {
        var area = GetTargetWorkArea();

        Width = IconWidth;
        Height = IconWidth;
        Left = ScreenRight - IconWidth;
        Top = Math.Round(area.Top + (area.Height - IconWidth) / 2);

        ClearWindowSlideAnimation();
    }

    private void MeasureContentSize()
    {
        TextPanel.Opacity = 1;
        TitleText.Opacity = 1;
        BodyText.Opacity = 1;

        UpdateLayout();

        TitleText.Measure(new Size(TextMaxWidth, double.PositiveInfinity));
        BodyText.Measure(new Size(TextMaxWidth, double.PositiveInfinity));

        var textWidth = Math.Max(TitleText.DesiredSize.Width, BodyText.DesiredSize.Width);
        if (textWidth < 1)
            textWidth = 120;

        var textHeight = TitleText.DesiredSize.Height + BodyText.DesiredSize.Height + 6;

        TextPanel.Width = textWidth;
        // leading padding + icon + gap + text + trailing padding
        _contentWidth = ExpandedPadding + IconWidth + TextGap + textWidth + ExpandedPadding;
        _expandedHeight = Math.Max(IconWidth, textHeight + ExpandedPadding);

        HideTextImmediate();
    }

    private async void IconBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_isAnimating || _isExiting)
            return;

        _dismissTimer.Stop();

        if (_isExpanded)
        {
            await CollapseAsync();
            return;
        }

        await ShowNotificationAsync(GetNextDummy());
    }

    private async Task ShowNotificationAsync((string Title, string Body) notification)
    {
        if (_isAnimating || _isExiting)
            return;

        _isAnimating = true;
        _dismissTimer.Stop();

        TitleText.Text = notification.Title;
        BodyText.Text = notification.Body;
        HideTextImmediate();

        MeasureContentSize();

        var area = WorkArea;
        Height = _expandedHeight;
        Top = Math.Round(area.Top + (area.Height - _expandedHeight) / 2);

        // Panel grows left; screen right edge fixed — bell slides left, text opens to its right.
        await AnimatePanelSlideAsync(
            fromWidth: IconWidth,
            toWidth: _contentWidth,
            expanding: true);

        _isExpanded = true;
        await FadeTextAsync(1);
        TextPanel.Opacity = 1;

        _isAnimating = false;
        _dismissTimer.Start();
    }

    private async Task CollapseAsync()
    {
        if (_isAnimating || !_isExpanded || _isExiting)
            return;

        _isAnimating = true;
        _dismissTimer.Stop();

        await FadeTextAsync(0);

        await AnimatePanelSlideAsync(
            fromWidth: _contentWidth,
            toWidth: IconWidth,
            expanding: false);

        TitleText.Text = string.Empty;
        BodyText.Text = string.Empty;
        HideTextImmediate();
        ApplyIdleLayout();

        _isExpanded = false;
        _isAnimating = false;
    }

    private Rect WorkArea => GetTargetWorkArea();

    private void HideTextImmediate()
    {
        TextPanel.BeginAnimation(UIElement.OpacityProperty, null);
        TextPanel.Opacity = 0;
    }

    private Task FadeTextAsync(double targetOpacity)
    {
        var tcs = new TaskCompletionSource();

        TextPanel.BeginAnimation(UIElement.OpacityProperty, null);

        var anim = new DoubleAnimation
        {
            From = TextPanel.Opacity,
            To = targetOpacity,
            Duration = TextFadeDuration,
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut },
        };

        anim.Completed += (_, _) =>
        {
            TextPanel.BeginAnimation(UIElement.OpacityProperty, null);
            TextPanel.Opacity = targetOpacity;
            tcs.TrySetResult();
        };

        TextPanel.BeginAnimation(UIElement.OpacityProperty, anim);

        return tcs.Task;
    }

    /// <summary>
    /// Keeps the window's right edge on screen right. Width grows left → bell (left of panel) slides left; text is to its right.
    /// </summary>
    private Task AnimatePanelSlideAsync(double fromWidth, double toWidth, bool expanding)
    {
        var tcs = new TaskCompletionSource();
        var easing = new CubicEase { EasingMode = EasingMode.EaseInOut };
        var screenRight = ScreenRight;

        var fromLeft = screenRight - fromWidth;
        var toLeft = screenRight - toWidth;

        var leftAnim = new DoubleAnimation
        {
            From = fromLeft,
            To = toLeft,
            Duration = SlideDuration,
            EasingFunction = easing,
            FillBehavior = FillBehavior.Stop,
        };

        var widthAnim = new DoubleAnimation
        {
            From = fromWidth,
            To = toWidth,
            Duration = SlideDuration,
            EasingFunction = easing,
            FillBehavior = FillBehavior.Stop,
        };

        var completed = false;
        void OnComplete(object? s, EventArgs e)
        {
            if (completed)
                return;

            completed = true;
            Left = toLeft;
            Width = toWidth;
            ClearWindowSlideAnimation();
            tcs.TrySetResult();
        }

        leftAnim.Completed += OnComplete;
        widthAnim.Completed += OnComplete;

        Left = fromLeft;
        Width = fromWidth;

        BeginAnimation(LeftProperty, leftAnim);
        BeginAnimation(WidthProperty, widthAnim);

        return tcs.Task;
    }

    private void ClearWindowSlideAnimation()
    {
        BeginAnimation(LeftProperty, null);
        BeginAnimation(WidthProperty, null);
    }
}
