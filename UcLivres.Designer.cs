namespace BiblioGest
{
    partial class UcLivres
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
            lblTitreLivres = new Label();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSuprimer = new Button();
            dgvLivres = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvLivres).BeginInit();
            SuspendLayout();
            // 
            // lblTitreLivres
            // 
            lblTitreLivres.AutoSize = true;
            lblTitreLivres.BackColor = Color.White;
            lblTitreLivres.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitreLivres.ForeColor = Color.FromArgb(24, 38, 64);
            lblTitreLivres.Location = new Point(25, 25);
            lblTitreLivres.Name = "lblTitreLivres";
            lblTitreLivres.Size = new Size(374, 48);
            lblTitreLivres.TabIndex = 0;
            lblTitreLivres.Text = "GESTION DES LIVRES";
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.FromArgb(24, 38, 64);
            btnAjouter.Cursor = Cursors.Hand;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(450, 40);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(110, 35);
            btnAjouter.TabIndex = 1;
            btnAjouter.Text = "+Ajouter";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.FromArgb(24, 38, 64);
            btnModifier.FlatStyle = FlatStyle.Flat;
            btnModifier.ForeColor = Color.White;
            btnModifier.Location = new Point(624, 38);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(110, 35);
            btnModifier.TabIndex = 2;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSuprimer
            // 
            btnSuprimer.BackColor = Color.FromArgb(24, 38, 64);
            btnSuprimer.FlatStyle = FlatStyle.Flat;
            btnSuprimer.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuprimer.ForeColor = Color.White;
            btnSuprimer.Location = new Point(790, 40);
            btnSuprimer.Name = "btnSuprimer";
            btnSuprimer.Size = new Size(110, 35);
            btnSuprimer.TabIndex = 3;
            btnSuprimer.Text = "Suprimer";
            btnSuprimer.UseVisualStyleBackColor = false;
            btnSuprimer.Click += btnSuprimer_Click;
            // 
            // dgvLivres
            // 
            dgvLivres.AllowUserToAddRows = false;
            dgvLivres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLivres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLivres.Location = new Point(25, 105);
            dgvLivres.MultiSelect = false;
            dgvLivres.Name = "dgvLivres";
            dgvLivres.ReadOnly = true;
            dgvLivres.RowHeadersWidth = 62;
            dgvLivres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLivres.Size = new Size(750, 400);
            dgvLivres.TabIndex = 4;
            // 
            // UcLivres
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(dgvLivres);
            Controls.Add(btnSuprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(lblTitreLivres);
            Name = "UcLivres";
            Size = new Size(970, 558);
            Load += UcLivres_Load;
            DockChanged += fill;
            ((System.ComponentModel.ISupportInitialize)dgvLivres).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitreLivres;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSuprimer;
        private DataGridView dgvLivres;
    }
}
