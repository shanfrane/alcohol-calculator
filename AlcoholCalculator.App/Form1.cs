using AlcoholCalculator.Core;

namespace AlcoholCalculator.App;

public partial class Form1 : Form
{
    private readonly ComboBox cbDrink = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cbVessel = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox tbPercent = new();
    private readonly TextBox tbSize = new();
    private readonly NumericUpDown nudCount = new() { Minimum = 1, Maximum = 1000, Value = 1 };
    private readonly Label lblDrinkVolume = new() { AutoSize = true };
    private readonly Label lblPureAlcohol = new() { AutoSize = true };

    public Form1()
    {
        InitializeComponent();
        Text = "Kalkulator procentowy";
        ClientSize = new Size(380, 330);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        cbDrink.Items.AddRange(Presets.Drinks);
        cbDrink.DisplayMember = "Name";
        cbVessel.Items.AddRange(Presets.Vessels);
        cbVessel.DisplayMember = "Name";
        cbDrink.SelectedIndexChanged += (s, e) =>
        {
            if (cbDrink.SelectedItem is Drink d) tbPercent.Text = d.Percent.ToString();
        };
        cbVessel.SelectedIndexChanged += (s, e) =>
        {
            if (cbVessel.SelectedItem is Vessel v) tbSize.Text = v.SizeMl.ToString();
        };

        var btn = new Button { Text = "Oblicz", Width = 120 };
        btn.Click += OnCalculate;

        int y = 15;
        AddRow("Napój (opcjonalnie):", cbDrink, ref y);
        AddRow("Zawartość alkoholu (%):", tbPercent, ref y);
        AddRow("Naczynie (opcjonalnie):", cbVessel, ref y);
        AddRow("Wielkość naczynia (ml):", tbSize, ref y);
        AddRow("Liczba sztuk:", nudCount, ref y);

        btn.Location = new Point(190, y);
        Controls.Add(btn);
        y += 45;

        AddRow("Objętość napoju (ml):", lblDrinkVolume, ref y);
        AddRow("Czysty spirytus (ml):", lblPureAlcohol, ref y);
    }

    private void AddRow(string label, Control control, ref int y)
    {
        Controls.Add(new Label { Text = label, Location = new Point(15, y + 3), AutoSize = true });
        control.Location = new Point(190, y);
        if (control is not Label) control.Width = 170;
        Controls.Add(control);
        y += 40;
    }

    private void OnCalculate(object? sender, EventArgs e)
    {
        try
        {
            double size = double.Parse(tbSize.Text.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
            double percent = double.Parse(tbPercent.Text.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
            var result = Calculator.Calculate(size, percent, (int)nudCount.Value);
            lblDrinkVolume.Text = $"{result.DrinkVolumeMl:0.##}";
            lblPureAlcohol.Text = $"{result.PureAlcoholMl:0.##}";
        }
        catch (FormatException)
        {
            MessageBox.Show("Wpisz poprawne liczby.", "Błąd");
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Błąd");
        }
    }
}