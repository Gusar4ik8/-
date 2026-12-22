using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4_V4
{
    // Вариант 4, предметная область - география.
    // GroupBox - прилагательное, ComboBox - существительное, ListBox - глагол.
    public partial class Form1 : Form
    {
        // Номер выбранной строки ComboBox: при редактировании текста SelectedIndex становится -1
        private int nounIndex = -1;

        public Form1()
        {
            InitializeComponent();

            // Часть I, вариант Б: заполнение методом AddRange()
            cmbNoun.Items.AddRange(new object[] { "вулкан", "ледник", "водопад", "остров", "ручей", "каньон" });
            lstVerb.Items.AddRange(new object[] { "растёт", "шумит", "сверкает", "меняется", "исчезает" });
            cmbNoun.SelectedIndex = 0;
            lstVerb.SelectedIndex = 0;
            BuildPhrase();
        }

        // ---------- Построение фразы ----------
        private string GetAdjective()
        {
            // Часть III: цикл foreach (в части I для варианта IV был while):
            // int i = 0;
            // while (i < grpAdj.Controls.Count)
            // {
            //     if (grpAdj.Controls[i] is RadioButton && ((RadioButton)grpAdj.Controls[i]).Checked)
            //         return grpAdj.Controls[i].Text;
            //     i++;
            // }
            foreach (Control control in grpAdj.Controls)
            {
                if (control is RadioButton && ((RadioButton)control).Checked)
                    return control.Text;
            }
            return "";
        }

        private void BuildPhrase()
        {
            string verb = lstVerb.SelectedItem == null ? "" : lstVerb.SelectedItem.ToString();
            string phrase = (GetAdjective() + " " + cmbNoun.Text + " " + verb).Trim();

            if (phrase.Length > 0)
                phrase = char.ToUpper(phrase[0]) + phrase.Substring(1) + (chkExclaim.Checked ? "!" : ".");

            lblPhrase.Text = phrase;
        }

        private void SelectionChanged(object sender, EventArgs e)
        {
            BuildPhrase();
        }

        // ---------- Часть II: операции с ListBox ----------
        private void lstVerb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstVerb.SelectedIndex > -1)
                txtVerb.Text = lstVerb.SelectedItem.ToString();
            BuildPhrase();
        }

        private void btnAddVerb_Click(object sender, EventArgs e)
        {
            string word = txtVerb.Text.Trim();
            if (word == "") return;
            lstVerb.SelectedIndex = lstVerb.Items.Add(word);
        }

        private void btnEditVerb_Click(object sender, EventArgs e)
        {
            string word = txtVerb.Text.Trim();
            int index = lstVerb.SelectedIndex;
            if (index < 0 || word == "") return;
            lstVerb.Items[index] = word;
            BuildPhrase();
        }

        private void btnDeleteVerb_Click(object sender, EventArgs e)
        {
            int index = lstVerb.SelectedIndex;
            if (index < 0) return;
            lstVerb.Items.RemoveAt(index);
            txtVerb.Clear();
            if (lstVerb.Items.Count > 0)
                lstVerb.SelectedIndex = Math.Min(index, lstVerb.Items.Count - 1);
            BuildPhrase();
        }

        // ---------- Часть III: новые RadioButton в начало группы ----------
        private void btnAddAdj_Click(object sender, EventArgs e)
        {
            string word = txtAdj.Text.Trim();
            if (word == "") return;
            if (grpAdj.Controls.Count >= 10)
            {
                MessageBox.Show("В группе может быть не более 10 слов.");
                return;
            }

            RadioButton radio = new RadioButton();
            radio.Text = word;
            radio.Size = new Size(150, 24);
            radio.CheckedChanged += SelectionChanged;
            grpAdj.Controls.Add(radio);
            grpAdj.Controls.SetChildIndex(radio, 0);

            // Расставляем переключатели по порядку в коллекции
            int y = 22;
            foreach (Control control in grpAdj.Controls)
            {
                control.Location = new Point(12, y);
                control.TabIndex = (y - 22) / 26;
                y += 26;
            }
            radio.Checked = true;
            txtAdj.Clear();
        }

        // ---------- Часть IV: операции с ComboBox по клавишам ----------
        private void cmbNoun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNoun.SelectedIndex > -1)
                nounIndex = cmbNoun.SelectedIndex;
            BuildPhrase();
        }

        private void cmbNoun_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == (Keys.Shift | Keys.U))      // добавить (по варианту 4)
                AddNoun();
            else if (e.KeyData == Keys.F2)               // изменить
                EditNoun();
            else if (e.KeyData == Keys.F8)               // удалить
                DeleteNoun();
            else
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;                   // чтобы буква не попала в поле
        }

        private void AddNoun()
        {
            string word = cmbNoun.Text.Trim();
            if (word == "" || cmbNoun.FindStringExact(word) > -1) return;
            cmbNoun.SelectedIndex = cmbNoun.Items.Add(word);
        }

        private void EditNoun()
        {
            string word = cmbNoun.Text.Trim();
            if (nounIndex < 0 || word == "") return;
            cmbNoun.Items[nounIndex] = word;
            cmbNoun.SelectedIndex = nounIndex;
            BuildPhrase();
        }

        private void DeleteNoun()
        {
            if (nounIndex < 0) return;
            int index = nounIndex;
            cmbNoun.Items.RemoveAt(index);
            nounIndex = -1;
            cmbNoun.SelectedIndex = -1;
            cmbNoun.Text = "";
            if (cmbNoun.Items.Count > 0)
                cmbNoun.SelectedIndex = Math.Min(index, cmbNoun.Items.Count - 1);
            BuildPhrase();
        }

        // DropDown-событие и свойство: ширина списка по самому длинному слову
        private void cmbNoun_DropDown(object sender, EventArgs e)
        {
            int width = cmbNoun.Width;
            foreach (object item in cmbNoun.Items)
                width = Math.Max(width, TextRenderer.MeasureText(item.ToString(), cmbNoun.Font).Width + 20);
            cmbNoun.DropDownWidth = width;
        }
    }
}
