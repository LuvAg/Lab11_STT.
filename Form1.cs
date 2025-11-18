using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    // Custom EventArgs for color change using selected color name
    public sealed class ColorEventArgs : EventArgs
    {
        public ColorEventArgs(string colorName) => ColorName = colorName;
        public string ColorName { get; }
    }

    // Custom EventArgs for text change
    public sealed class TextChangedEventArgs : EventArgs
    {
        public TextChangedEventArgs(string newText) => NewText = newText;
        public string NewText { get; }
    }

    // Custom delegates
    public delegate void ColorChangedEventHandler(object sender, ColorEventArgs e);
    public delegate void LabelTextChangedEventHandler(object sender, TextChangedEventArgs e);

    public partial class Form1 : Form
    {
        // Custom events
        public event ColorChangedEventHandler? ColorChangedEvent;
        public event LabelTextChangedEventHandler? TextChangedEvent;

        public Form1()
        {
            InitializeComponent();
            InitializeData();
            WireCustomEventHandlers();
        }

        private void InitializeData()
        {
            // Populate ComboBox with color names
            cmbColors.Items.AddRange(new[] { "Red", "Green", "Blue" });
            if (cmbColors.Items.Count > 0)
                cmbColors.SelectedIndex = 0;
        }

        private void WireCustomEventHandlers()
        {
            // Subscribe multiple handlers to demonstrate multicast behaviour
            ColorChangedEvent += UpdateLabelColor;
            ColorChangedEvent += ShowNotification;

            // Text change event updates label text
            TextChangedEvent += (_, args) => lblDisplay.Text = args.NewText;
        }

        // Button click raises color change custom event
        private void btnChangeColor_Click(object? sender, EventArgs e)
        {
            var selected = cmbColors.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(selected))
                return;

            OnColorChanged(new ColorEventArgs(selected));
        }

        // Button click raises text change custom event
        private void btnChangeText_Click(object? sender, EventArgs e)
        {
            string dynamicText = $"Updated at {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
            OnTextChanged(new TextChangedEventArgs(dynamicText));
        }

        // Multiple subscribers for ColorChangedEvent
        private void UpdateLabelColor(object? sender, ColorEventArgs e)
        {
            // Map color name to Color
            var newColor = e.ColorName switch
            {
                "Red" => Color.Red,
                "Green" => Color.Green,
                "Blue" => Color.Blue,
                _ => lblDisplay.ForeColor
            };
            lblDisplay.ForeColor = newColor;
        }

        private void ShowNotification(object? sender, ColorEventArgs e)
        {
            MessageBox.Show(this, $"Selected colour: {e.ColorName}", "Colour Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Protected invokers
        protected virtual void OnColorChanged(ColorEventArgs e) =>
            ColorChangedEvent?.Invoke(this, e);

        protected virtual void OnTextChanged(TextChangedEventArgs e) =>
            TextChangedEvent?.Invoke(this, e);
    }
}

