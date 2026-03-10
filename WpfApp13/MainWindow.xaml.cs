using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace TextEditor
{
    public partial class MainWindow : Window
    {
        private string _currentFilePath = null;

        // Available fonts and sizes
        private readonly string[] _fonts =
        {
            "Arial", "Calibri", "Consolas", "Courier New",
            "Georgia", "Helvetica", "Segoe UI", "Times New Roman", "Verdana"
        };

        private readonly int[] _sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 32, 36, 48, 72 };

        public MainWindow()
        {
            InitializeComponent();
            PopulateComboBoxes();
        }

        // ── Populate ComboBoxes ──────────────────────────────────────────────

        private void PopulateComboBoxes()
        {
            // Fonts
            foreach (var font in _fonts)
                FontComboBox.Items.Add(font);

            FontComboBox.SelectedItem = "Helvetica";

            // Sizes  (display with "пт" suffix)
            foreach (var size in _sizes)
                SizeComboBox.Items.Add(size + " пт");

            SizeComboBox.SelectedItem = "16 пт";
        }

        // ── ComboBox Events ──────────────────────────────────────────────────

        private void FontComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontComboBox.SelectedItem == null) return;
            MainTextBox.FontFamily = new FontFamily(FontComboBox.SelectedItem.ToString());
        }

        private void SizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SizeComboBox.SelectedItem == null) return;

            // Strip " пт" suffix and parse
            string raw = SizeComboBox.SelectedItem.ToString().Replace(" пт", "").Trim();
            if (double.TryParse(raw, out double size))
                MainTextBox.FontSize = size;
        }

        // ── Button Events ────────────────────────────────────────────────────

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                // Show Save dialog the first time
                var dlg = new SaveFileDialog
                {
                    Title = "Сохранить файл",
                    Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                    DefaultExt = "txt",
                    FileName = "helloworld"
                };

                if (dlg.ShowDialog() != true) return;
                _currentFilePath = dlg.FileName;
            }

            try
            {
                File.WriteAllText(_currentFilePath, MainTextBox.Text);
                Title = "TextEdit - " + Path.GetFileName(_currentFilePath);
                MessageBox.Show("Файл сохранён успешно.", "Сохранение",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении:\n" + ex.Message, "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Открыть файл",
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*"
            };

            if (dlg.ShowDialog() != true) return;

            try
            {
                _currentFilePath = dlg.FileName;
                MainTextBox.Text = File.ReadAllText(_currentFilePath);
                Title = "TextEdit - " + Path.GetFileName(_currentFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при открытии:\n" + ex.Message, "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Очистить текст?", "Подтверждение",
                                         MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                MainTextBox.Clear();
                _currentFilePath = null;
                Title = "TextEdit - helloworld.txt";
            }
        }
    }
}
