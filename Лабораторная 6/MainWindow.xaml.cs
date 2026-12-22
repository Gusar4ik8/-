using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Lab6
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            foreach (string noun in new[] { "вулкан", "ледник", "водопад", "остров", "ручей", "каньон" })
                cmbNoun.Items.Add(noun);
            cmbNoun.SelectedIndex = 0;
            BuildPhrase();
        }

        private void BuildPhrase()
        {
            string adjective = "";
            foreach (UIElement element in pnlAdj.Children)
            {
                RadioButton radio = element as RadioButton;
                if (radio != null && radio.IsChecked == true)
                    adjective = radio.Content.ToString();
            }

            ListBoxItem item = lstVerb.SelectedItem as ListBoxItem;
            string verb = item == null ? "" : item.Content.ToString();
            string noun = cmbNoun.SelectedItem as string ?? "";

            string phrase = string.Join(" ", new[] { adjective, noun, verb }).Trim();
            if (phrase.Length > 0)
                phrase = char.ToUpper(phrase[0]) + phrase.Substring(1) + (chkExclaim.IsChecked == true ? "!" : ".");

            lblPhrase.Content = phrase;
        }

        private void Selection_Changed(object sender, RoutedEventArgs e)
        {
            // События приходят и во время загрузки разметки, когда созданы не все элементы
            if (IsInitialized)
                BuildPhrase();
        }

        private void Noun_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbNoun.SelectedItem != null)
                txtNoun.Text = cmbNoun.SelectedItem.ToString();
            Selection_Changed(sender, e);
        }

        // ---------- Часть II: операции с ComboBox ----------
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string word = txtNoun.Text.Trim();
            if (word == "" || cmbNoun.Items.Contains(word)) return;
            cmbNoun.Items.Add(word);
            cmbNoun.SelectedItem = word;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            string word = txtNoun.Text.Trim();
            int index = cmbNoun.SelectedIndex;
            if (index < 0 || word == "" || cmbNoun.Items.Contains(word)) return;
            cmbNoun.Items[index] = word;
            cmbNoun.SelectedIndex = index;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            int index = cmbNoun.SelectedIndex;
            if (index < 0) return;
            cmbNoun.Items.RemoveAt(index);
            txtNoun.Clear();
            cmbNoun.SelectedIndex = Math.Min(index, cmbNoun.Items.Count - 1);
            BuildPhrase();
        }

        // Проверка ввода: запрещаем цифры (событие PreviewKeyDown)
        private void txtNoun_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            bool digit = (e.Key >= Key.D0 && e.Key <= Key.D9) ||
                         (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9);
            if (digit)
                e.Handled = true;
        }

        // Новый переключатель добавляется в начало группы
        private void AddAdjective_Click(object sender, RoutedEventArgs e)
        {
            string word = txtAdj.Text.Trim();
            if (word == "") return;
            RadioButton radio = new RadioButton { Content = word, Margin = new Thickness(3) };
            pnlAdj.Children.Insert(0, radio);
            radio.IsChecked = true;
            txtAdj.Clear();
        }
    }
}
