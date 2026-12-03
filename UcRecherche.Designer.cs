namespace BiblioGest
{
    partial class UcRecherche
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitreRecherche = new Label();
            txtRecherche = new TextBox();
            btnRecherche = new Button();
            dgvResultats = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvResultats).BeginInit();
            SuspendLayout();
            // 
            // lblTitreRecherche
            // 
            lblTitreRecherche.AutoSize = true;
            lblTitreRecherche.BackColor = Color.FromArgb(245, 247, 250);
            lblTitreRecherche.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitreRecherche.ForeColor = Color.FromArgb(24, 38, 64);
            lblTitreRecherche.Location = new Point(25, 25);
            lblTitreRecherche.Name = "lblTitreRecherche";
            lblTitreRecherche.Size = new Size(287, 32);
            lblTitreRecherche.TabIndex = 0;
            lblTitreRecherche.Text = "RECHERCHE DES LIVRES";
            // 
            // txtRecherche
            // 
            txtRecherche.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtRecherche.Location = new Point(25, 85);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.Size = new Size(350, 37);
            txtRecherche.TabIndex = 1;
            // 
            // btnRecherche
            // 
            btnRecherche.BackColor = Color.FromArgb(24, 38, 64);
            btnRecherche.FlatStyle = FlatStyle.Flat;
            btnRecherche.Font = new Font("Arial", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRecherche.ForeColor = Color.White;
            btnRecherche.Location = new Point(390, 82);
            btnRecherche.Name = "btnRecherche";
            btnRecherche.Size = new Size(125, 37);
            btnRecherche.TabIndex = 2;
            btnRecherche.Text = "SEARCH";
            btnRecherche.UseVisualStyleBackColor = false;
            btnRecherche.Click += btnRecherche_Click;
            // 
            // dgvResultats
            // 
            dgvResultats.AllowUserToAddRows = false;
            dgvResultats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultats.Location = new Point(25, 140);
            dgvResultats.Name = "dgvResultats";
            dgvResultats.ReadOnly = true;
            dgvResultats.RowHeadersWidth = 62;
            dgvResultats.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultats.Size = new Size(700, 350);
            dgvResultats.TabIndex = 3;
            // 
            // UcRecherche
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(dgvResultats);
            Controls.Add(btnRecherche);
            Controls.Add(txtRecherche);
            Controls.Add(lblTitreRecherche);
            Name = "UcRecherche";
            Size = new Size(522, 337);
            ((System.ComponentModel.ISupportInitialize)dgvResultats).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitreRecherche;
        private TextBox txtRecherche;
        private Button btnRecherche;
        private DataGridView dgvResultats;
    }
}
