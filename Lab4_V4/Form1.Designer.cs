namespace Lab4_V4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpAdj = new System.Windows.Forms.GroupBox();
            this.rbHigh = new System.Windows.Forms.RadioButton();
            this.rbNorth = new System.Windows.Forms.RadioButton();
            this.rbAncient = new System.Windows.Forms.RadioButton();
            this.lblNoun = new System.Windows.Forms.Label();
            this.cmbNoun = new System.Windows.Forms.ComboBox();
            this.lblKeys = new System.Windows.Forms.Label();
            this.lblVerb = new System.Windows.Forms.Label();
            this.lstVerb = new System.Windows.Forms.ListBox();
            this.txtVerb = new System.Windows.Forms.TextBox();
            this.btnAddVerb = new System.Windows.Forms.Button();
            this.btnEditVerb = new System.Windows.Forms.Button();
            this.btnDeleteVerb = new System.Windows.Forms.Button();
            this.txtAdj = new System.Windows.Forms.TextBox();
            this.btnAddAdj = new System.Windows.Forms.Button();
            this.chkExclaim = new System.Windows.Forms.CheckBox();
            this.lblPhrase = new System.Windows.Forms.Label();
            this.grpAdj.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpAdj
            // 
            this.grpAdj.Controls.Add(this.rbHigh);
            this.grpAdj.Controls.Add(this.rbNorth);
            this.grpAdj.Controls.Add(this.rbAncient);
            this.grpAdj.Location = new System.Drawing.Point(16, 15);
            this.grpAdj.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpAdj.Name = "grpAdj";
            this.grpAdj.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpAdj.Size = new System.Drawing.Size(243, 361);
            this.grpAdj.TabIndex = 0;
            this.grpAdj.TabStop = false;
            this.grpAdj.Text = "Прилагательное";
            // 
            // rbHigh
            // 
            this.rbHigh.Checked = true;
            this.rbHigh.Location = new System.Drawing.Point(16, 27);
            this.rbHigh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbHigh.Name = "rbHigh";
            this.rbHigh.Size = new System.Drawing.Size(200, 30);
            this.rbHigh.TabIndex = 1;
            this.rbHigh.TabStop = true;
            this.rbHigh.Text = "высокий";
            this.rbHigh.CheckedChanged += new System.EventHandler(this.SelectionChanged);
            // 
            // rbNorth
            // 
            this.rbNorth.Location = new System.Drawing.Point(16, 59);
            this.rbNorth.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbNorth.Name = "rbNorth";
            this.rbNorth.Size = new System.Drawing.Size(200, 30);
            this.rbNorth.TabIndex = 2;
            this.rbNorth.Text = "северный";
            this.rbNorth.CheckedChanged += new System.EventHandler(this.SelectionChanged);
            // 
            // rbAncient
            // 
            this.rbAncient.Location = new System.Drawing.Point(16, 91);
            this.rbAncient.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbAncient.Name = "rbAncient";
            this.rbAncient.Size = new System.Drawing.Size(200, 30);
            this.rbAncient.TabIndex = 3;
            this.rbAncient.Text = "древний";
            this.rbAncient.CheckedChanged += new System.EventHandler(this.SelectionChanged);
            // 
            // lblNoun
            // 
            this.lblNoun.Location = new System.Drawing.Point(267, 15);
            this.lblNoun.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNoun.Name = "lblNoun";
            this.lblNoun.Size = new System.Drawing.Size(240, 22);
            this.lblNoun.TabIndex = 4;
            this.lblNoun.Text = "Существительное";
            // 
            // cmbNoun
            // 
            this.cmbNoun.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbNoun.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbNoun.Location = new System.Drawing.Point(267, 42);
            this.cmbNoun.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbNoun.Name = "cmbNoun";
            this.cmbNoun.Size = new System.Drawing.Size(239, 24);
            this.cmbNoun.TabIndex = 5;
            this.cmbNoun.DropDown += new System.EventHandler(this.cmbNoun_DropDown);
            this.cmbNoun.SelectedIndexChanged += new System.EventHandler(this.cmbNoun_SelectedIndexChanged);
            this.cmbNoun.TextChanged += new System.EventHandler(this.SelectionChanged);
            this.cmbNoun.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbNoun_KeyDown);
            // 
            // lblKeys
            // 
            this.lblKeys.Location = new System.Drawing.Point(267, 76);
            this.lblKeys.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKeys.Name = "lblKeys";
            this.lblKeys.Size = new System.Drawing.Size(240, 62);
            this.lblKeys.TabIndex = 6;
            this.lblKeys.Text = "Shift+U - добавить\nF2 - изменить\nF8 - удалить";
            // 
            // lblVerb
            // 
            this.lblVerb.Location = new System.Drawing.Point(527, 15);
            this.lblVerb.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVerb.Name = "lblVerb";
            this.lblVerb.Size = new System.Drawing.Size(240, 22);
            this.lblVerb.TabIndex = 7;
            this.lblVerb.Text = "Глагол";
            // 
            // lstVerb
            // 
            this.lstVerb.IntegralHeight = false;
            this.lstVerb.ItemHeight = 16;
            this.lstVerb.Location = new System.Drawing.Point(527, 42);
            this.lstVerb.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lstVerb.Name = "lstVerb";
            this.lstVerb.Size = new System.Drawing.Size(239, 196);
            this.lstVerb.TabIndex = 8;
            this.lstVerb.SelectedIndexChanged += new System.EventHandler(this.lstVerb_SelectedIndexChanged);
            // 
            // txtVerb
            // 
            this.txtVerb.Location = new System.Drawing.Point(527, 252);
            this.txtVerb.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtVerb.Name = "txtVerb";
            this.txtVerb.Size = new System.Drawing.Size(239, 22);
            this.txtVerb.TabIndex = 9;
            // 
            // btnAddVerb
            // 
            this.btnAddVerb.Location = new System.Drawing.Point(527, 286);
            this.btnAddVerb.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddVerb.Name = "btnAddVerb";
            this.btnAddVerb.Size = new System.Drawing.Size(240, 32);
            this.btnAddVerb.TabIndex = 10;
            this.btnAddVerb.Text = "Добавить";
            this.btnAddVerb.Click += new System.EventHandler(this.btnAddVerb_Click);
            // 
            // btnEditVerb
            // 
            this.btnEditVerb.Location = new System.Drawing.Point(527, 325);
            this.btnEditVerb.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEditVerb.Name = "btnEditVerb";
            this.btnEditVerb.Size = new System.Drawing.Size(240, 32);
            this.btnEditVerb.TabIndex = 11;
            this.btnEditVerb.Text = "Изменить";
            this.btnEditVerb.Click += new System.EventHandler(this.btnEditVerb_Click);
            // 
            // btnDeleteVerb
            // 
            this.btnDeleteVerb.Location = new System.Drawing.Point(527, 364);
            this.btnDeleteVerb.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDeleteVerb.Name = "btnDeleteVerb";
            this.btnDeleteVerb.Size = new System.Drawing.Size(240, 32);
            this.btnDeleteVerb.TabIndex = 12;
            this.btnDeleteVerb.Text = "Удалить";
            this.btnDeleteVerb.Click += new System.EventHandler(this.btnDeleteVerb_Click);
            // 
            // txtAdj
            // 
            this.txtAdj.Location = new System.Drawing.Point(16, 384);
            this.txtAdj.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAdj.Name = "txtAdj";
            this.txtAdj.Size = new System.Drawing.Size(232, 22);
            this.txtAdj.TabIndex = 13;
            // 
            // btnAddAdj
            // 
            this.btnAddAdj.Location = new System.Drawing.Point(16, 418);
            this.btnAddAdj.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddAdj.Name = "btnAddAdj";
            this.btnAddAdj.Size = new System.Drawing.Size(233, 32);
            this.btnAddAdj.TabIndex = 14;
            this.btnAddAdj.Text = "Добавить в группу";
            this.btnAddAdj.Click += new System.EventHandler(this.btnAddAdj_Click);
            // 
            // chkExclaim
            // 
            this.chkExclaim.Location = new System.Drawing.Point(267, 418);
            this.chkExclaim.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkExclaim.Name = "chkExclaim";
            this.chkExclaim.Size = new System.Drawing.Size(240, 30);
            this.chkExclaim.TabIndex = 15;
            this.chkExclaim.Text = "Восклицание";
            this.chkExclaim.CheckedChanged += new System.EventHandler(this.SelectionChanged);
            // 
            // lblPhrase
            // 
            this.lblPhrase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPhrase.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblPhrase.Location = new System.Drawing.Point(16, 474);
            this.lblPhrase.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPhrase.Name = "lblPhrase";
            this.lblPhrase.Size = new System.Drawing.Size(750, 49);
            this.lblPhrase.TabIndex = 16;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(787, 542);
            this.Controls.Add(this.grpAdj);
            this.Controls.Add(this.lblNoun);
            this.Controls.Add(this.cmbNoun);
            this.Controls.Add(this.lblKeys);
            this.Controls.Add(this.lblVerb);
            this.Controls.Add(this.lstVerb);
            this.Controls.Add(this.txtVerb);
            this.Controls.Add(this.btnAddVerb);
            this.Controls.Add(this.btnEditVerb);
            this.Controls.Add(this.btnDeleteVerb);
            this.Controls.Add(this.txtAdj);
            this.Controls.Add(this.btnAddAdj);
            this.Controls.Add(this.chkExclaim);
            this.Controls.Add(this.lblPhrase);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Построитель предложений: география";
            this.grpAdj.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.GroupBox grpAdj;
        private System.Windows.Forms.RadioButton rbHigh;
        private System.Windows.Forms.RadioButton rbNorth;
        private System.Windows.Forms.RadioButton rbAncient;
        private System.Windows.Forms.Label lblNoun;
        private System.Windows.Forms.ComboBox cmbNoun;
        private System.Windows.Forms.Label lblKeys;
        private System.Windows.Forms.Label lblVerb;
        private System.Windows.Forms.ListBox lstVerb;
        private System.Windows.Forms.TextBox txtVerb;
        private System.Windows.Forms.Button btnAddVerb;
        private System.Windows.Forms.Button btnEditVerb;
        private System.Windows.Forms.Button btnDeleteVerb;
        private System.Windows.Forms.TextBox txtAdj;
        private System.Windows.Forms.Button btnAddAdj;
        private System.Windows.Forms.CheckBox chkExclaim;
        private System.Windows.Forms.Label lblPhrase;
    }
}
