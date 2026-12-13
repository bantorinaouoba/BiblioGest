namespace BiblioGest
{
    partial class UcEmprunts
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
            grpNouvelEmprunt = new GroupBox();
            lblAdherent = new Label();
            cboAdherent = new ComboBox();
            lblLivre = new Label();
            cboLivre = new ComboBox();
            lblRetour = new Label();
            dtpRetour = new DateTimePicker();
            btnEmprunter = new Button();
            dgvEmprunts = new DataGridView();
            btnRetour = new Button();
            btnActualiser = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvEmprunts).BeginInit();
            grpNouvelEmprunt.SuspendLayout();
            SuspendLayout();

            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitre.Location = new Point(20, 15);
            lblTitre.Text = "Gestion des emprunts";

            grpNouvelEmprunt.Location = new Point(20, 55);
            grpNouvelEmprunt.Size = new Size(970, 125);
            grpNouvelEmprunt.Text = "Nouvel emprunt";

            lblAdherent.Location = new Point(20, 35); lblAdherent.Size = new Size(80, 23); lblAdherent.Text = "Adhérent";
            cboAdherent.Location = new Point(100, 31); cboAdherent.Size = new Size(260, 27);
            lblLivre.Location = new Point(380, 35); lblLivre.Size = new Size(80, 23); lblLivre.Text = "Livre";
            cboLivre.Location = new Point(430, 31); cboLivre.Size = new Size(320, 27);
            lblRetour.Location = new Point(20, 75); lblRetour.Size = new Size(100, 23); lblRetour.Text = "Retour prévu";
            dtpRetour.Location = new Point(100, 71); dtpRetour.Size = new Size(260, 27); dtpRetour.Format = DateTimePickerFormat.Short;
            btnEmprunter.Location = new Point(430, 68); btnEmprunter.Size = new Size(150, 35); btnEmprunter.Text = "Enregistrer le prêt"; btnEmprunter.Click += btnEmprunter_Click;

            grpNouvelEmprunt.Controls.AddRange(new Control[] { lblAdherent, cboAdherent, lblLivre, cboLivre, lblRetour, dtpRetour, btnEmprunter });

            dgvEmprunts.Location = new Point(20, 195);
            dgvEmprunts.Size = new Size(970, 320);
            dgvEmprunts.ReadOnly = true;

            btnRetour.Location = new Point(20, 525); btnRetour.Size = new Size(150, 35); btnRetour.Text = "Enregistrer le retour"; btnRetour.Click += btnRetour_Click;
            btnActualiser.Location = new Point(180, 525); btnActualiser.Size = new Size(120, 35); btnActualiser.Text = "Actualiser"; btnActualiser.Click += btnActualiser_Click;

            Controls.Add(lblTitre);
            Controls.Add(grpNouvelEmprunt);
            Controls.Add(dgvEmprunts);
            Controls.Add(btnRetour);
            Controls.Add(btnActualiser);

            BackColor = Color.White;
            Name = "UcEmprunts";
            Size = new Size(1020, 580);

            grpNouvelEmprunt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEmprunts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitre;
        private GroupBox grpNouvelEmprunt;
        private Label lblAdherent;
        private ComboBox cboAdherent;
        private Label lblLivre;
        private ComboBox cboLivre;
        private Label lblRetour;
        private DateTimePicker dtpRetour;
        private Button btnEmprunter;
        private DataGridView dgvEmprunts;
        private Button btnRetour;
        private Button btnActualiser;
    }
}
