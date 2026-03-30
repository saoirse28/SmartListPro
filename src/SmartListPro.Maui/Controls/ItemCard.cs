using SmartListPro.Application.DTOs;

namespace SmartListPro.Maui.Controls;

public class ItemCard : Frame
{
    private readonly CheckBox _checkBox;
    private readonly Label _nameLabel;
    private readonly Label _quantityLabel;
    private readonly Label _priceLabel;
    private readonly Label _expiryLabel;
    private readonly Label _remarksLabel;
    private readonly Label _categoryLabel;
    private readonly Grid _mainGrid;

    public static readonly BindableProperty ItemProperty =
        BindableProperty.Create(nameof(Item), typeof(GroceryItemDto), typeof(ItemCard), propertyChanged: OnItemChanged);

    public static readonly BindableProperty ToggleCommandProperty =
        BindableProperty.Create(nameof(ToggleCommand), typeof(System.Windows.Input.ICommand), typeof(ItemCard));

    public static readonly BindableProperty EditCommandProperty =
        BindableProperty.Create(nameof(EditCommand), typeof(System.Windows.Input.ICommand), typeof(ItemCard));

    public static readonly BindableProperty DeleteCommandProperty =
        BindableProperty.Create(nameof(DeleteCommand), typeof(System.Windows.Input.ICommand), typeof(ItemCard));

    public GroceryItemDto? Item
    {
        get => (GroceryItemDto?)GetValue(ItemProperty);
        set => SetValue(ItemProperty, value);
    }

    public System.Windows.Input.ICommand? ToggleCommand
    {
        get => (System.Windows.Input.ICommand?)GetValue(ToggleCommandProperty);
        set => SetValue(ToggleCommandProperty, value);
    }

    public System.Windows.Input.ICommand? EditCommand
    {
        get => (System.Windows.Input.ICommand?)GetValue(EditCommandProperty);
        set => SetValue(EditCommandProperty, value);
    }

    public System.Windows.Input.ICommand? DeleteCommand
    {
        get => (System.Windows.Input.ICommand?)GetValue(DeleteCommandProperty);
        set => SetValue(DeleteCommandProperty, value);
    }

    public ItemCard()
    {
        BackgroundColor = Colors.White;
        CornerRadius = 12;
        HasShadow = true;
        Padding = 16;
        Margin = new Thickness(8, 4);
        BorderColor = Colors.Transparent;

        _mainGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            RowDefinitions = new RowDefinitionCollection
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto)
            },
            ColumnSpacing = 12,
            RowSpacing = 4
        };

        _checkBox = new CheckBox
        {
            VerticalOptions = LayoutOptions.Center,
            Color = Color.FromArgb("#2E7D32")
        };
        _checkBox.CheckedChanged += OnCheckedChanged;

        _nameLabel = new Label
        {
            FontSize = 17,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#212121"),
            VerticalOptions = LayoutOptions.Center
        };

        _quantityLabel = new Label
        {
            FontSize = 13,
            TextColor = Color.FromArgb("#757575"),
            VerticalOptions = LayoutOptions.Center
        };

        _priceLabel = new Label
        {
            FontSize = 17,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#2E7D32"),
            VerticalOptions = LayoutOptions.Center,
            HorizontalTextAlignment = TextAlignment.End
        };

        _expiryLabel = new Label
        {
            FontSize = 12,
            VerticalOptions = LayoutOptions.Center
        };

        _remarksLabel = new Label
        {
            FontSize = 12,
            TextColor = Color.FromArgb("#757575"),
            FontAttributes = FontAttributes.Italic,
            LineBreakMode = LineBreakMode.TailTruncation
        };

        _categoryLabel = new Label
        {
            FontSize = 10,
            TextColor = Colors.White,
            BackgroundColor = Color.FromArgb("#FF8F00"),
            Padding = new Thickness(6, 2),
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Start
        };

        _mainGrid.Add(_checkBox, 0, 0);
        _mainGrid.Add(_nameLabel, 1, 0);
        _mainGrid.Add(_priceLabel, 2, 0);
        _mainGrid.Add(_quantityLabel, 1, 1);
        _mainGrid.Add(_expiryLabel, 2, 1);
        _mainGrid.Add(_remarksLabel, 1, 2);
        Grid.SetColumnSpan(_remarksLabel, 2);
        _mainGrid.Add(_categoryLabel, 0, 2);

        // Tap gesture for editing
        var tapGesture = new TapGestureRecognizer();
        tapGesture.Tapped += OnTapped;
        GestureRecognizers.Add(tapGesture);

        Content = _mainGrid;
    }

    private void OnCheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (Item != null && ToggleCommand?.CanExecute(Item) == true)
        {
            ToggleCommand.Execute(Item);
        }
    }

    private void OnTapped(object? sender, TappedEventArgs e)
    {
        if (Item != null && EditCommand?.CanExecute(Item) == true)
        {
            EditCommand.Execute(Item);
        }
    }

    private static void OnItemChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((ItemCard)bindable).UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (Item == null) return;

        _checkBox.IsChecked = Item.IsPurchased;
        _nameLabel.Text = Item.Name;
        _quantityLabel.Text = $"Qty: {Item.Quantity}";
        _priceLabel.Text = Item.FormattedLineTotal;

        if (Item.ExpiryDate.HasValue)
        {
            _expiryLabel.Text = Item.ExpiryDateDisplay;
            _expiryLabel.TextColor = Item.IsExpired
                ? Color.FromArgb("#F44336")
                : Item.IsExpiringSoon
                    ? Color.FromArgb("#FF9800")
                    : Color.FromArgb("#9E9E9E");
        }
        else
        {
            _expiryLabel.Text = "";
        }

        _remarksLabel.Text = string.IsNullOrWhiteSpace(Item.Remarks) ? "" : Item.Remarks;
        _remarksLabel.IsVisible = !string.IsNullOrWhiteSpace(Item.Remarks);
        _categoryLabel.Text = Item.Category;
        _categoryLabel.IsVisible = Item.Category != "General";

        // Strikethrough for purchased items
        if (Item.IsPurchased)
        {
            _nameLabel.TextColor = Color.FromArgb("#9E9E9E");
            BackgroundColor = Color.FromArgb("#F5F5F5");
        }
        else
        {
            _nameLabel.TextColor = Color.FromArgb("#212121");
            BackgroundColor = Colors.White;
        }
    }
}
