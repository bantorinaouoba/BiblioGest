namespace BiblioGest
{
    partial class FrmModifierLivre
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
            lblTitre = new Label();
            lblISBN = new Label();
            txtISBN = new TextBox();
            txtTitre = new TextBox();
            lblTitreLivre = new Label();
            lblAuteur = new Label();
            txtAuteur = new TextBox();
            lblCategorie = new Label();
            cmbCategorie = new ComboBox();
            lblAnnee = new Label();
            numAnnee = new NumericUpDown();
            numExemplaires = new NumericUpDown();
            lblNombreExemplaires = new Label();
            btnModifier = new Button();
            btnAnnuler = new Button();
            ((System.ComponentModel.ISupportInitialize)numAnnee).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numExemplaires).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.ForeColor = Color.FromArgb(24, 38, 64);
            lblTitre.Location = new Point(25, 20);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(530, 45);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "MODIFIER UN LIVRE";
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblISBN.Location = new Point(40, 100);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(109, 28);
            lblISBN.TabIndex = 1;
            lblISBN.Text = "Code ISBN";
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(190, 96);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(340, 31);
            txtISBN.TabIndex = 2;
            // 
            // txtTitre
            // 
            txtTitre.Location = new Point(190, 147);
            txtTitre.Name = "txtTitre";
            txtTitre.Size = new Size(340, 31);
            txtTitre.TabIndex = 3;
            // 
            // lblTitreLivre
            // 
            lblTitreLivre.AutoSize = true;
            lblTitreLivre.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitreLivre.Location = new Point(40, 150);
            lblTitreLivre.Name = "lblTitreLivre";
            lblTitreLivre.Size = new Size(135, 28);
            lblTitreLivre.TabIndex = 4;
            lblTitreLivre.Text = "Titre du texte";
            // 
            // lblAuteur
            // 
            lblAuteur.AutoSize = true;
            lblAuteur.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAuteur.Location = new Point(40, 200);
            lblAuteur.Name = "lblAuteur";
            lblAuteur.Size = new Size(74, 28);
            lblAuteur.TabIndex = 5;
            lblAuteur.Text = "Auteur";
            // 
            // txtAuteur
            // 
            txtAuteur.Location = new Point(190, 200);
            txtAuteur.Name = "txtAuteur";
            txtAuteur.Size = new Size(340, 31);
            txtAuteur.TabIndex = 6;
            // 
            // lblCategorie
            // 
            lblCategorie.AutoSize = true;
            lblCategorie.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategorie.Location = new Point(40, 250);
            lblCategorie.Name = "lblCategorie";
            lblCategorie.Size = new Size(99, 28);
            lblCategorie.TabIndex = 7;
            lblCategorie.Text = "Catégorie";
            lblCategorie.Click += label1_Click;
            // 
            // cmbCategorie
            // 
            cmbCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategorie.FormattingEnabled = true;
            cmbCategorie.Location = new Point(190, 246);
            cmbCategorie.Name = "cmbCategorie";
            cmbCategorie.Size = new Size(340, 33);
            cmbCategorie.TabIndex = 8;
            // 
            // lblAnnee
            // 
            lblAnnee.AutoSize = true;
            lblAnnee.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnnee.Location = new Point(40, 300);
            lblAnnee.Name = "lblAnnee";
            lblAnnee.Size = new Size(207, 28);
            lblAnnee.TabIndex = 9;
            lblAnnee.Text = "Année de publication";
            // 
            // numAnnee
            // 
            numAnnee.Location = new Point(273, 285);
            numAnnee.Maximum = new decimal(new int[] { 2027, 0, 0, 0 });
            numAnnee.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numAnnee.Name = "numAnnee";
            numAnnee.Size = new Size(257, 31);
            numAnnee.TabIndex = 10;
            numAnnee.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // numExemplaires
            // 
            numExemplaires.Location = new Point(273, 347);
            numExemplaires.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numExemplaires.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numExemplaires.Name = "numExemplaires";
            numExemplaires.Size = new Size(257, 31);
            numExemplaires.TabIndex = 11;
            numExemplaires.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblNombreExemplaires
            // 
            lblNombreExemplaires.AutoSize = true;
            lblNombreExemplaires.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreExemplaires.Location = new Point(40, 350);
            lblNombreExemplaires.Name = "lblNombreExemplaires";
            lblNombreExemplaires.Size = new Size(219, 28);
            lblNombreExemplaires.TabIndex = 12;
            lblNombreExemplaires.Text = "Nombre d'exemplaires";
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.FromArgb(24, 38, 64);
            btnModifier.Cursor = Cursors.Hand;
            btnModifier.FlatStyle = FlatStyle.Flat;
            btnModifier.ForeColor = Color.White;
            btnModifier.Location = new Point(106, 427);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(120, 40);
            btnModifier.TabIndex = 13;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.BackColor = Color.IndianRed;
            btnAnnuler.Cursor = Cursors.Hand;
            btnAnnuler.FlatStyle = FlatStyle.Flat;
            btnAnnuler.ForeColor = Color.White;
            btnAnnuler.Location = new Point(430, 430);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(112, 34);
            btnAnnuler.TabIndex = 14;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = false;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // FrmModifierLivre
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 494);
            Controls.Add(btnAnnuler);
            Controls.Add(btnModifier);
            Controls.Add(lblNombreExemplaires);
            Controls.Add(numExemplaires);
            Controls.Add(numAnnee);
            Controls.Add(lblAnnee);
            Controls.Add(cmbCategorie);
            Controls.Add(lblCategorie);
            Controls.Add(txtAuteur);
            Controls.Add(lblAuteur);
            Controls.Add(lblTitreLivre);
            Controls.Add(txtTitre);
            Controls.Add(txtISBN);
            Controls.Add(lblISBN);
            Controls.Add(lblTitre);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmModifierLivre";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modifier un Livre";
            Load += FrmModifierLivre_Load;
            ((System.ComponentModel.ISupportInitialize)numAnnee).EndInit();
            ((System.ComponentModel.ISupportInitialize)numExemplaires).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblISBN;
        private TextBox txtISBN;
        private TextBox txtTitre;
        private Label lblTitreLivre;
        private Label lblAuteur;
        private TextBox txtAuteur;
        private Label lblCategorie;
        private ComboBox cmbCategorie;
        private Label lblAnnee;
        private NumericUpDown numAnnee;
        private NumericUpDown numExemplaires;
        private Label lblNombreExemplaires;
        private Button btnModifier;
        private Button btnAnnuler;
    }
}