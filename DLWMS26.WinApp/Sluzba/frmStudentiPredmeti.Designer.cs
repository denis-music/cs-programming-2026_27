namespace DLWMS26.WinApp.Sluzba
{
    partial class frmStudentiPredmeti
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            cmbPredmeti = new ComboBox();
            cmbOcjene = new ComboBox();
            dtpDatumPolaganja = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnDodaj = new Button();
            dgvPolozeniPredmeti = new DataGridView();
            label4 = new Label();
            err = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)dgvPolozeniPredmeti).BeginInit();
            ((System.ComponentModel.ISupportInitialize)err).BeginInit();
            SuspendLayout();
            // 
            // cmbPredmeti
            // 
            cmbPredmeti.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPredmeti.FormattingEnabled = true;
            cmbPredmeti.Location = new Point(12, 84);
            cmbPredmeti.Name = "cmbPredmeti";
            cmbPredmeti.Size = new Size(244, 23);
            cmbPredmeti.TabIndex = 0;
            // 
            // cmbOcjene
            // 
            cmbOcjene.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOcjene.FormattingEnabled = true;
            cmbOcjene.Items.AddRange(new object[] { "6", "7", "8", "9", "10" });
            cmbOcjene.Location = new Point(262, 84);
            cmbOcjene.Name = "cmbOcjene";
            cmbOcjene.Size = new Size(69, 23);
            cmbOcjene.TabIndex = 1;
            // 
            // dtpDatumPolaganja
            // 
            dtpDatumPolaganja.Location = new Point(337, 84);
            dtpDatumPolaganja.Name = "dtpDatumPolaganja";
            dtpDatumPolaganja.Size = new Size(200, 23);
            dtpDatumPolaganja.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 64);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 3;
            label1.Text = "Predmet:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(262, 64);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 4;
            label2.Text = "Ocjena:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(337, 66);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 5;
            label3.Text = "Datum:";
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(543, 83);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(100, 23);
            btnDodaj.TabIndex = 6;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // dgvPolozeniPredmeti
            // 
            dgvPolozeniPredmeti.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPolozeniPredmeti.Location = new Point(12, 131);
            dgvPolozeniPredmeti.Name = "dgvPolozeniPredmeti";
            dgvPolozeniPredmeti.Size = new Size(631, 202);
            dgvPolozeniPredmeti.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 113);
            label4.Name = "label4";
            label4.Size = new Size(155, 15);
            label4.TabIndex = 8;
            label4.Text = "Položeni predmeti studenta:";
            // 
            // err
            // 
            err.ContainerControl = this;
            // 
            // frmStudentiPredmeti
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(657, 348);
            Controls.Add(label4);
            Controls.Add(dgvPolozeniPredmeti);
            Controls.Add(btnDodaj);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpDatumPolaganja);
            Controls.Add(cmbOcjene);
            Controls.Add(cmbPredmeti);
            Name = "frmStudentiPredmeti";
            Text = "Položeni predmeti";
            Load += frmStudentiPredmeti_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPolozeniPredmeti).EndInit();
            ((System.ComponentModel.ISupportInitialize)err).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbPredmeti;
        private ComboBox cmbOcjene;
        private DateTimePicker dtpDatumPolaganja;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnDodaj;
        private DataGridView dgvPolozeniPredmeti;
        private Label label4;
        private ErrorProvider err;
    }
}