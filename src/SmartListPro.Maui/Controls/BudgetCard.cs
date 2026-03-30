namespace SmartListPro.Maui.Controls;

public class BudgetCard : Frame
{
    private readonly Label _titleLabel;
    private readonly Label _spentLabel;
    private readonly Label _budgetLabel;
    private readonly Label _remainingLabel;
    private readonly ProgressBar _progressBar;
    private readonly Frame _progressTrack;

    public static readonly BindableProperty BudgetAmountProperty =
        BindableProperty.Create(nameof(BudgetAmount), typeof(decimal), typeof(BudgetCard), 0m, propertyChanged: OnPropertyChanged);

    public static readonly BindableProperty SpentAmountProperty =
        BindableProperty.Create(nameof(SpentAmount), typeof(decimal), typeof(BudgetCard), 0m, propertyChanged: OnPropertyChanged);

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(BudgetCard), "Budget", propertyChanged: OnPropertyChanged);

    public decimal BudgetAmount
    {
        get => (decimal)GetValue(BudgetAmountProperty);
        set => SetValue(BudgetAmountProperty, value);
    }

    public decimal SpentAmount
    {
        get => (decimal)GetValue(SpentAmountProperty);
        set => SetValue(SpentAmountProperty, value);
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public BudgetCard()
    {
        BackgroundColor = Colors.White;
        CornerRadius = 16;
        HasShadow = true;
        Padding = 20;
        Margin = new Thickness(12, 6);

        var stackLayout = new VerticalStackLayout { Spacing = 8 };

        _titleLabel = new Label
        {
            FontSize = 14,
            TextColor = Color.FromArgb("#757575"),
            FontAttributes = FontAttributes.Bold
        };

        _spentLabel = new Label
        {
            FontSize = 32,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#2E7D32")
        };

        _budgetLabel = new Label
        {
            FontSize = 14,
            TextColor = Color.FromArgb("#757575")
        };

        _progressTrack = new Frame
        {
            BackgroundColor = Color.FromArgb("#E0E0E0"),
            CornerRadius = 8,
            HeightRequest = 12,
            Padding = 0,
            HasShadow = false,
            BorderColor = Colors.Transparent
        };

        _progressBar = new ProgressBar
        {
            HeightRequest = 12,
            ProgressColor = Color.FromArgb("#4CAF50")
        };

        _progressTrack.Content = _progressBar;

        _remainingLabel = new Label
        {
            FontSize = 14,
            TextColor = Color.FromArgb("#757575"),
            HorizontalTextAlignment = TextAlignment.End
        };

        stackLayout.Add(_titleLabel);
        stackLayout.Add(_spentLabel);
        stackLayout.Add(_progressTrack);
        stackLayout.Add(_budgetLabel);
        stackLayout.Add(_remainingLabel);

        Content = stackLayout;
    }

    private static void OnPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((BudgetCard)bindable).UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        _titleLabel.Text = Title;
        _spentLabel.Text = $"${SpentAmount:F2}";

        if (BudgetAmount > 0)
        {
            var progress = Math.Min((double)(SpentAmount / BudgetAmount), 1.0);
            _progressBar.Progress = progress;
            _budgetLabel.Text = $"Budget: ${BudgetAmount:F2}";
            _remainingLabel.Text = $"Remaining: ${(BudgetAmount - SpentAmount):F2}";

            var isOverBudget = SpentAmount > BudgetAmount;
            _spentLabel.TextColor = isOverBudget
                ? Color.FromArgb("#F44336")
                : Color.FromArgb("#2E7D32");

            _progressBar.ProgressColor = progress switch
            {
                >= 0.9 => Color.FromArgb("#F44336"),
                >= 0.7 => Color.FromArgb("#FF9800"),
                _ => Color.FromArgb("#4CAF50")
            };

            _remainingLabel.TextColor = isOverBudget
                ? Color.FromArgb("#F44336")
                : Color.FromArgb("#757575");
        }
        else
        {
            _progressBar.Progress = 0;
            _budgetLabel.Text = "No budget set";
            _remainingLabel.Text = "";
        }
    }
}
