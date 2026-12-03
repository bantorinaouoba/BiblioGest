namespace BiblioGest
{
    partial class FrmAjouterLivres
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
            lblTitreLivre = new Label();
            txtTitre = new TextBox();
            lblAuteur = new Label();
            txtAuteur = new TextBox();
            lblCategorie = new Label();
            cmbCategorie = new ComboBox();
            lblAnnee = new Label();
            numAnnee = new NumericUpDown();
            lblNombreExemplaire = new Label();
            numExemplaires = new NumericUpDown();
            btnEnregistrer = new Button();
            btnAnnuler = new Button();
            ((System.ComponentModel.ISupportInitialize)numAnnee).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numExemplaires).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.ForeColor = Color.FromArgb(24, 38, 64);
            lblTitre.Location = new Point(28, 22);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(583, 50);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Ajouter un nouveau livre";
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Location = new Point(44, 112);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(105, 28);
            lblISBN.TabIndex = 1;
            lblISBN.Text = "Code ISBN";
            // 
            // txtISBN
            // 
            txtISBN.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtISBN.Location = new Point(209, 108);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(374, 34);
            txtISBN.TabIndex = 2;
            // 
            // lblTitreLivre
            // 
            lblTitreLivre.AutoSize = true;
            lblTitreLivre.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitreLivre.Location = new Point(44, 168);
            lblTitreLivre.Name = "lblTitreLivre";
            lblTitreLivre.Size = new Size(125, 28);
            lblTitreLivre.TabIndex = 3;
            lblTitreLivre.Text = "Titre du Livre";
            // 
            // txtTitre
            // 
            txtTitre.Location = new Point(209, 168);
            txtTitre.Name = "txtTitre";
            txtTitre.Size = new Size(374, 34);
            txtTitre.TabIndex = 4;
            // 
            // lblAuteur
            // 
            lblAuteur.AutoSize = true;
            lblAuteur.Location = new Point(50, 220);
            lblAuteur.Name = "lblAuteur";
            lblAuteur.Size = new Size(71, 28);
            lblAuteur.TabIndex = 5;
            lblAuteur.Text = "Auteur";
            // 
            // txtAuteur
            // 
            txtAuteur.Location = new Point(209, 220);
            txtAuteur.Name = "txtAuteur";
            txtAuteur.Size = new Size(374, 34);
            txtAuteur.TabIndex = 6;
            // 
            // lblCategorie
            // 
            lblCategorie.AutoSize = true;
            lblCategorie.Location = new Point(50, 274);
            lblCategorie.Name = "lblCategorie";
            lblCategorie.Size = new Size(97, 28);
            lblCategorie.TabIndex = 7;
            lblCategorie.Text = "Catégorie";
            // 
            // cmbCategorie
            // 
            cmbCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategorie.FormattingEnabled = true;
            cmbCategorie.Location = new Point(209, 274);
            cmbCategorie.Name = "cmbCategorie";
            cmbCategorie.Size = new Size(374, 36);
            cmbCategorie.TabIndex = 8;
            // 
            // lblAnnee
            // 
            lblAnnee.AutoSize = true;
            lblAnnee.Location = new Point(50, 340);
            lblAnnee.Name = "lblAnnee";
            lblAnnee.Size = new Size(198, 28);
            lblAnnee.TabIndex = 9;
            lblAnnee.Text = "Année de publication";
            // 
            // numAnnee
            // 
            numAnnee.Location = new Point(334, 339);
            numAnnee.Maximum = new decimal(new int[] { 2026, 0, 0, 0 });
            numAnnee.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numAnnee.Name = "numAnnee";
            numAnnee.Size = new Size(249, 34);
            numAnnee.TabIndex = 10;
            numAnnee.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // lblNombreExemplaire
            // 
            lblNombreExemplaire.AutoSize = true;
            lblNombreExemplaire.Location = new Point(80, 390);
            lblNombreExemplaire.Name = "lblNombreExemplaire";
            lblNombreExemplaire.Size = new Size(218, 28);
            lblNombreExemplaire.TabIndex = 11;
            lblNombreExemplaire.Text = "Nombres d'exemplaires";
            // 
            // numExemplaires
            // 
            numExemplaires.Location = new Point(334, 388);
            numExemplaires.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numExemplaires.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numExemplaires.Name = "numExemplaires";
            numExemplaires.Size = new Size(249, 34);
            numExemplaires.TabIndex = 12;
            numExemplaires.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.BackColor = Color.FromArgb(24, 38, 64);
            btnEnregistrer.Cursor = Cursors.Hand;
            btnEnregistrer.FlatStyle = FlatStyle.Flat;
            btnEnregistrer.ForeColor = Color.White;
            btnEnregistrer.Location = new Point(80, 480);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(120, 40);
            btnEnregistrer.TabIndex = 13;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = false;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.BackColor = Color.FromArgb(220, 53, 69);
            btnAnnuler.Cursor = Cursors.Hand;
            btnAnnuler.FlatStyle = FlatStyle.Flat;
            btnAnnuler.ForeColor = Color.White;
            btnAnnuler.Location = new Point(419, 480);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(130, 40);
            btnAnnuler.TabIndex = 14;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = false;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // FrmAjouterLivres
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(622, 553);
            Controls.Add(btnAnnuler);
            Controls.Add(btnEnregistrer);
            Controls.Add(numExemplaires);
            Controls.Add(lblNombreExemplaire);
            Controls.Add(numAnnee);
            Controls.Add(lblAnnee);
            Controls.Add(cmbCategorie);
            Controls.Add(lblCategorie);
            Controls.Add(txtAuteur);
            Controls.Add(lblAuteur);
            Controls.Add(txtTitre);
            Controls.Add(lblTitreLivre);
            Controls.Add(txtISBN);
            Controls.Add(lblISBN);
            Controls.Add(lblTitre);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAjouterLivres";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ajouter un livre";
            Load += FrmAjouterLivres_Load;
            ((System.ComponentModel.ISupportInitialize)numAnnee).EndInit();
            ((System.ComponentModel.ISupportInitialize)numExemplaires).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblISBN;
        private TextBox txtISBN;
        private Label lblTitreLivre;
        private TextBox txtTitre;
        private Label lblAuteur;
        private TextBox txtAuteur;
        private Label lblCategorie;
        private ComboBox cmbCategorie;
        private Label lblAnnee;
        private NumericUpDown numAnnee;
        private Label lblNombreExemplaire;
        private NumericUpDown numExemplaires;
        private Button btnEnregistrer;
        private Button btnAnnuler;
    }
}