using System.Globalization;

namespace ConsoleCalc.WinForms;

public sealed class Form1 : Form
{
    private readonly TextBox _txtA = new() { PlaceholderText = "a", Width = 110 };
    private readonly ComboBox _cmbOp = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 60 };
    private readonly TextBox _txtB = new() { PlaceholderText = "b", Width = 110 };
    private readonly Button _btnCalc = new() { Text = "=", Width = 55 };
    private readonly Button _btnClearHistory = new() { Text = "Clear", Width = 75 };
    private readonly Label _lblResult = new() { Text = "Result: —", AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
    private readonly ListBox _lstHistory = new() { Dock = DockStyle.Fill, Font = new Font("Consolas", 10F) };
    private readonly List<string> _history = [];

    public Form1()
    {
        Text = "NothingOrNo Labs // ConsoleCalc (WinForms)";
        Width = 520;
        Height = 360;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 20);
        ForeColor = Color.FromArgb(235, 235, 240);

        _cmbOp.Items.AddRange(["+", "-", "*", "/"]);
        _cmbOp.SelectedIndex = 0;

        StyleInput(_txtA);
        StyleInput(_txtB);
        StyleInput(_cmbOp);
        StyleButton(_btnCalc, Color.FromArgb(23, 89, 255));
        StyleButton(_btnClearHistory, Color.FromArgb(45, 47, 54));

        _lstHistory.BackColor = Color.FromArgb(26, 27, 30);
        _lstHistory.ForeColor = Color.FromArgb(220, 224, 230);
        _lstHistory.BorderStyle = BorderStyle.FixedSingle;

        var topBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(12, 10, 12, 6),
            WrapContents = false
        };
        topBar.Controls.AddRange([_txtA, _cmbOp, _txtB, _btnCalc, _btnClearHistory]);

        var statusBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 34,
            Padding = new Padding(14, 6, 14, 4)
        };
        statusBar.Controls.Add(_lblResult);

        var historyWrap = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 4, 12, 12)
        };
        historyWrap.Controls.Add(_lstHistory);

        Controls.Add(historyWrap);
        Controls.Add(statusBar);
        Controls.Add(topBar);

        _btnCalc.Click += (_, _) => Calculate();
        _btnClearHistory.Click += (_, _) =>
        {
            _history.Clear();
            _lstHistory.Items.Clear();
            _lblResult.Text = "Result: —";
        };

        AcceptButton = _btnCalc;
    }

    private void Calculate()
    {
        if (!TryParseInvariant(_txtA.Text, out double a) || !TryParseInvariant(_txtB.Text, out double b))
        {
            _lblResult.Text = "Error: enter valid numbers.";
            return;
        }

        string op = _cmbOp.SelectedItem?.ToString() ?? "+";
        double result;

        switch (op)
        {
            case "+":
                result = a + b;
                break;
            case "-":
                result = a - b;
                break;
            case "*":
                result = a * b;
                break;
            case "/":
                if (b == 0)
                {
                    _lblResult.Text = "Error: division by zero.";
                    return;
                }
                result = a / b;
                break;
            default:
                _lblResult.Text = $"Error: unknown operator '{op}'.";
                return;
        }

        string formatted =
            a.ToString(CultureInfo.InvariantCulture) + " " +
            op + " " +
            b.ToString(CultureInfo.InvariantCulture) + " = " +
            result.ToString(CultureInfo.InvariantCulture);

        _history.Add(formatted);
        _lstHistory.Items.Add(formatted);
        _lstHistory.TopIndex = Math.Max(0, _lstHistory.Items.Count - 1);
        _lblResult.Text = $"Result: {result.ToString(CultureInfo.InvariantCulture)}";
    }

    private static bool TryParseInvariant(string raw, out double value)
    {
        string normalized = raw.Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    private static void StyleInput(Control ctrl)
    {
        ctrl.BackColor = Color.FromArgb(30, 31, 36);
        ctrl.ForeColor = Color.White;
        ctrl.Font = new Font("Segoe UI", 10F);
    }

    private static void StyleButton(Button btn, Color back)
    {
        btn.BackColor = back;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btn.Height = 30;
    }
}
