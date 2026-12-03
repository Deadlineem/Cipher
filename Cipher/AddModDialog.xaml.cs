using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace Cipher
{
    public partial class AddModDialog : Window
    {
        public string ModName => NameTextBox.Text.Trim();
        public string GameTask => GameTextBox.Text.Trim();
        public string DownloadUrl => UrlTextBox.Text.Trim();
        public string LocalFilePath => LocalPathTextBox.Text.Trim();
        public bool IsLocal => LocalRadioButton.IsChecked == true;

        public AddModDialog()
        {
            InitializeComponent();
            this.Loaded += (s, e) => NameTextBox.Focus();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void SourceType_Changed(object sender, RoutedEventArgs e)
        {
            if (RemotePanel == null || LocalPanel == null) return;
            bool local = LocalRadioButton.IsChecked == true;
            RemotePanel.Visibility = local ? Visibility.Collapsed : Visibility.Visible;
            LocalPanel.Visibility = local ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Title = "Select a mod DLL",
                Filter = "DLL Files (*.dll)|*.dll|All Files (*.*)|*.*",
                CheckFileExists = true
            };

            if (ofd.ShowDialog() == true)
                LocalPathTextBox.Text = ofd.FileName;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(ModName))
            {
                MessageBox.Show("Please enter a mod name!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return;
            }

            if (string.IsNullOrEmpty(GameTask))
            {
                MessageBox.Show("Please enter a game task (e.g., RDR2.exe)!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                GameTextBox.Focus();
                return;
            }

            if (IsLocal)
            {
                if (string.IsNullOrEmpty(LocalFilePath) || !File.Exists(LocalFilePath))
                {
                    MessageBox.Show("Please select a valid local DLL file!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!LocalFilePath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("The selected file must be a .dll!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(DownloadUrl))
                {
                    MessageBox.Show("Please enter a download URL!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    UrlTextBox.Focus();
                    return;
                }
                if (!Uri.IsWellFormedUriString(DownloadUrl, UriKind.Absolute))
                {
                    MessageBox.Show("Please enter a valid URL!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    UrlTextBox.Focus();
                    return;
                }
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void HandleKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                AddButton_Click(sender, e);
        }
    }
}