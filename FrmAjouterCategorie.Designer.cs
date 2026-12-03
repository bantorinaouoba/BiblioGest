namespace BiblioGest
{
    partial class FrmAjouterCategorie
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
            lblNomCategorie = new Label();
            txtNomCategorie = new TextBox();
            btnEnregistrer = new Button();
            btnAnnuler = new Button();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.ForeColor = Color.FromArgb(24, 38, 64);
            lblTitre.Location = new Point(25, 20);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(450, 45);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "AJOUTER UNE CATEGORIE";
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNomCategorie
            // 
            lblNomCategorie.AutoSize = true;
            lblNomCategorie.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomCategorie.Location = new Point(40, 100);
            lblNomCategorie.Name = "lblNomCategorie";
            lblNomCategorie.Size = new Size(197, 28);
            lblNomCategorie.TabIndex = 1;
            lblNomCategorie.Text = "Nom de la categorie";
            // 
            // txtNomCategorie
            // 
            txtNomCategorie.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNomCategorie.Location = new Point(250, 95);
            txtNomCategorie.Name = "txtNomCategorie";
            txtNomCategorie.Size = new Size(250, 34);
            txtNomCategorie.TabIndex = 2;
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.BackColor = Color.FromArgb(24, 38, 64);
            btnEnregistrer.Cursor = Cursors.Hand;
            btnEnregistrer.FlatStyle = FlatStyle.Flat;
            btnEnregistrer.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnregistrer.ForeColor = Color.White;
            btnEnregistrer.Location = new Point(40, 200);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(146, 40);
            btnEnregistrer.TabIndex = 3;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = false;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.BackColor = Color.IndianRed;
            btnAnnuler.Cursor = Cursors.Hand;
            btnAnnuler.FlatStyle = FlatStyle.Flat;
            btnAnnuler.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnnuler.ForeColor = Color.White;
            btnAnnuler.Location = new Point(322, 200);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(142, 40);
            btnAnnuler.TabIndex = 4;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = false;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // FrmAjouterCategorie
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 280);
            Controls.Add(btnAnnuler);
            Controls.Add(btnEnregistrer);
            Controls.Add(txtNomCategorie);
            Controls.Add(lblNomCategorie);
            Controls.Add(lblTitre);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAjouterCategorie";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ajouter une categorie";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblNomCategorie;
        private TextBox txtNomCategorie;
        private Button btnEnregistrer;
        private Button btnAnnuler;
    }
}