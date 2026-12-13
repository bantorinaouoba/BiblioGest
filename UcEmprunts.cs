using BiblioGest.Data;

namespace BiblioGest
{
    public partial class UcEmprunts : UserControl
    {
        private readonly Database db = new Database();

        public UcEmprunts()
        {
            InitializeComponent();
            ChargerSelections();
            ChargerEmprunts();
        }

        private void ChargerSelections()
        {
            cboAdherent.DataSource = db.GetAdherentsActifs();
            cboAdherent.DisplayMember = "Affichage";
            cboAdherent.ValueMember = "IdAdherent";

            cboLivre.DataSource = db.GetLivresDisponibles();
            cboLivre.DisplayMember = "Affichage";
            cboLivre.ValueMember = "IdLivre";

            dtpRetour.Value = DateTime.Today.AddDays(14);
        }

        private void ChargerEmprunts()
        {
            dgvEmprunts.DataSource = db.GetEmpruntsEnCours();
            dgvEmprunts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmprunts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmprunts.MultiSelect = false;

            if (dgvEmprunts.Columns.Contains("DateRetourPrevue"))
                dgvEmprunts.Columns["DateRetourPrevue"].HeaderText = "Retour prévu";

            foreach (DataGridViewRow ligne in dgvEmprunts.Rows)
            {
                if (ligne.Cells["DateRetourPrevue"].Value is DateTime date && date.Date < DateTime.Today)
                {
                    ligne.DefaultCellStyle.BackColor = Color.MistyRose;
                    ligne.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }
        }

        private void btnEmprunter_Click(object sender, EventArgs e)
        {
            if (cboAdherent.SelectedValue == null || cboLivre.SelectedValue == null)
            {
                MessageBox.Show("Sélectionnez un adhérent actif et un livre disponible.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpRetour.Value.Date <= DateTime.Today)
            {
                MessageBox.Show("La date de retour prévue doit être postérieure à aujourd'hui.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                db.EnregistrerEmprunt(Convert.ToInt32(cboAdherent.SelectedValue), Convert.ToInt32(cboLivre.SelectedValue), dtpRetour.Value.Date);
                MessageBox.Show("Prêt enregistré avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChargerSelections();
                ChargerEmprunts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Prêt refusé", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            if (dgvEmprunts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un emprunt en cours.", "Sélection requise", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idEmprunt = Convert.ToInt32(dgvEmprunts.SelectedRows[0].Cells["IdEmprunt"].Value);

            try
            {
                db.EnregistrerRetour(idEmprunt);
                MessageBox.Show("Retour enregistré. La disponibilité du livre a été mise à jour.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChargerSelections();
                ChargerEmprunts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Impossible d'enregistrer le retour", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerSelections();
            ChargerEmprunts();
        }
    }
}
