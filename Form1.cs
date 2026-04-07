using System.Globalization;

namespace CalculatorApp;

public partial class Form1 : Form
{
    private string currentDisplay = "0";
    private double? firstOperand;
    private string? pendingOperator;
    private bool waitingForNewInput = true;

    public Form1()
    {
        InitializeComponent();
        display.Text = "0";
    }

    private void digitButton_Click(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        string digit = button.Text;

        if (waitingForNewInput)
        {
            currentDisplay = digit;
            waitingForNewInput = false;
        }
        else
        {
            currentDisplay += digit;
        }

        display.Text = currentDisplay;
    }

    private void dotButton_Click(object sender, EventArgs e)
    {
        if (waitingForNewInput)
        {
            currentDisplay = "0.";
            waitingForNewInput = false;
        }
        else if (!currentDisplay.Contains("."))
        {
            currentDisplay += ".";
        }

        display.Text = currentDisplay;
    }

    private void operatorButton_Click(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        string newOperator = button.Text;

        double currentValue = double.Parse(currentDisplay, CultureInfo.InvariantCulture);

        if (pendingOperator != null)
        {
            double result = Compute(firstOperand!.Value, currentValue, pendingOperator);
            currentDisplay = result.ToString("G15", CultureInfo.InvariantCulture);
            firstOperand = result;
        }
        else
        {
            firstOperand = currentValue;
        }

        pendingOperator = newOperator;
        waitingForNewInput = true;
        display.Text = currentDisplay;
    }

    private void buttonEquals_Click(object sender, EventArgs e)
    {
        if (pendingOperator != null && firstOperand.HasValue)
        {
            double currentValue = double.Parse(currentDisplay, CultureInfo.InvariantCulture);
            double result = Compute(firstOperand.Value, currentValue, pendingOperator);
            currentDisplay = result.ToString("G15", CultureInfo.InvariantCulture);
            display.Text = currentDisplay;
            firstOperand = null;
            pendingOperator = null;
            waitingForNewInput = true;
        }
    }

    private void buttonC_Click(object sender, EventArgs e)
    {
        currentDisplay = "0";
        firstOperand = null;
        pendingOperator = null;
        waitingForNewInput = true;
        display.Text = "0";
    }

    private void buttonPlusMinus_Click(object sender, EventArgs e)
    {
        if (double.TryParse(currentDisplay, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
        {
            currentDisplay = (-value).ToString("G15", CultureInfo.InvariantCulture);
            display.Text = currentDisplay;
        }
    }

    private static double Compute(double left, double right, string op)
    {
        return op switch
        {
            "+" => left + right,
            "-" => left - right,
            "*" => left * right,
            "/" => right == 0 ? double.NaN : left / right,
            "%" => left % right,
            _ => right
        };
    }
}

