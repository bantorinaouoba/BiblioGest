namespace BiblioGest
{
    partial class UcAdherents
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitre = new Label();
            txtRecherche = new TextBox();
            dgvAdherents = new DataGridView();
            grpFiche = new GroupBox();
            txtMatricule = new TextBox();
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            txtEmail = new TextBox();
            txtTelephone = new TextBox();
            chkActif = new CheckBox();
            btnNouveau = new Button();
            btnEnregistrer = new Button();
            btnDesactiver = new Button();
            dgvHistorique = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)dgvAdherents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorique).BeginInit();
            grpFiche.SuspendLayout();
            SuspendLayout();

            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitre.Location = new Point(20, 15);
            lblTitre.Text = "Gestion des adhérents";

            txtRecherche.Location = new Point(20, 55);
            txtRecherche.Size = new Size(330, 27);
            txtRecherche.TextChanged += txtRecherche_TextChanged;

            dgvAdherents.Location = new Point(20, 90);
            dgvAdherents.Size = new Size(620, 300);
            dgvAdherents.ReadOnly = true;
            dgvAdherents.SelectionChanged += dgvAdherents_SelectionChanged;

            grpFiche.Location = new Point(660, 55);
            grpFiche.Size = new Size(330, 335);
            grpFiche.Text = "Fiche adhérent";

            txtMatricule.Location = new Point(125, 35); txtMatricule.Size = new Size(180, 27);
            txtNom.Location = new Point(125, 75); txtNom.Size = new Size(180, 27);
            txtPrenom.Location = new Point(125, 115); txtPrenom.Size = new Size(180, 27);
            txtEmail.Location = new Point(125, 155); txtEmail.Size = new Size(180, 27);
            txtTelephone.Location = new Point(125, 195); txtTelephone.Size = new Size(180, 27);

            grpFiche.Controls.AddRange(new Control[] {
                new Label { Text="Matricule", Location=new Point(20,38), AutoSize=true },
                txtMatricule,
                new Label { Text="Nom", Location=new Point(20,78), AutoSize=true }, txtNom,
                new Label { Text="Prénom", Location=new Point(20,118), AutoSize=true }, txtPrenom,
                new Label { Text="E-mail", Location=new Point(20,158), AutoSize=true }, txtEmail,
                new Label { Text="Téléphone", Location=new Point(20,198), AutoSize=true }, txtTelephone
            });

            chkActif.Location = new Point(125, 235);
            chkActif.Text = "Adhérent actif";
            chkActif.Checked = true;
            grpFiche.Controls.Add(chkActif);

            btnNouveau.Location = new Point(20, 275); btnNouveau.Size = new Size(90, 35); btnNouveau.Text = "Nouveau"; btnNouveau.Click += btnNouveau_Click;
            btnEnregistrer.Location = new Point(120, 275); btnEnregistrer.Size = new Size(90, 35); btnEnregistrer.Text = "Enregistrer"; btnEnregistrer.Click += btnEnregistrer_Click;
            btnDesactiver.Location = new Point(220, 275); btnDesactiver.Size = new Size(90, 35); btnDesactiver.Text = "Désactiver"; btnDesactiver.Click += btnDesactiver_Click;
            grpFiche.Controls.AddRange(new Control[] { btnNouveau, btnEnregistrer, btnDesactiver });

            dgvHistorique.Location = new Point(20, 410);
            dgvHistorique.Size = new Size(970, 170);
            dgvHistorique.ReadOnly = true;

            Controls.Add(lblTitre);
            Controls.Add(txtRecherche);
            Controls.Add(dgvAdherents);
            Controls.Add(grpFiche);
            Controls.Add(dgvHistorique);

            BackColor = Color.White;
            Name = "UcAdherents";
            Size = new Size(1020, 600);

            grpFiche.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAdherents).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorique).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitre;
        private TextBox txtRecherche;
        private DataGridView dgvAdherents;
        private GroupBox grpFiche;
        private TextBox txtMatricule;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtEmail;
        private TextBox txtTelephone;
        private CheckBox chkActif;
        private Button btnNouveau;
        private Button btnEnregistrer;
        private Button btnDesactiver;
        private DataGridView dgvHistorique;
    }
}
