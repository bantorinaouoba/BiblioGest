namespace BiblioGest
{
    partial class UcCategories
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
            lblTitreCategories = new Label();
            dgvCategories = new DataGridView();
            btnAjouter = new Button();
            btnSuprimer = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // lblTitreCategories
            // 
            lblTitreCategories.AutoSize = true;
            lblTitreCategories.ForeColor = Color.FromArgb(24, 38, 64);
            lblTitreCategories.Location = new Point(25, 25);
            lblTitreCategories.Margin = new Padding(4, 0, 4, 0);
            lblTitreCategories.Name = "lblTitreCategories";
            lblTitreCategories.Size = new Size(316, 32);
            lblTitreCategories.TabIndex = 0;
            lblTitreCategories.Text = "GESTION DES CATEGORIES";
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(25, 105);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersWidth = 62;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(750, 400);
            dgvCategories.TabIndex = 1;
            dgvCategories.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.FromArgb(24, 38, 64);
            btnAjouter.Cursor = Cursors.Hand;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(673, 22);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(112, 35);
            btnAjouter.TabIndex = 2;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnSuprimer
            // 
            btnSuprimer.BackColor = Color.Brown;
            btnSuprimer.FlatStyle = FlatStyle.Flat;
            btnSuprimer.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuprimer.ForeColor = Color.White;
            btnSuprimer.Location = new Point(873, 22);
            btnSuprimer.Name = "btnSuprimer";
            btnSuprimer.Size = new Size(123, 34);
            btnSuprimer.TabIndex = 3;
            btnSuprimer.Text = "Suprimer";
            btnSuprimer.UseVisualStyleBackColor = false;
            btnSuprimer.Click += btnSuprimer_Click;
            // 
            // UcCategories
            // 
            AutoScaleDimensions = new SizeF(14F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(btnSuprimer);
            Controls.Add(btnAjouter);
            Controls.Add(dgvCategories);
            Controls.Add(lblTitreCategories);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UcCategories";
            Size = new Size(1026, 435);
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitreCategories;
        private DataGridView dgvCategories;
        private Button btnAjouter;
        private Button btnSuprimer;
    }
}
