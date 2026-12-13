using BiblioGest.Data;
using System.Data;

namespace BiblioGest
{
    public partial class UcAdherents : UserControl
    {
        private readonly Database db = new Database();
        private string matriculeSelectionne = string.Empty;

        public UcAdherents()
        {
            InitializeComponent();
            ChargerAdherents();
        }

        private void ChargerAdherents()
        {
            dgvAdherents.DataSource = db.RechercherAdherents(txtRecherche.Text.Trim());
            ConfigurerGrille();
        }

        private void ConfigurerGrille()
        {
            if (dgvAdherents.Columns.Count == 0)
                return;

            dgvAdherents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAdherents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAdherents.MultiSelect = false;

            if (dgvAdherents.Columns.Contains("Matricule"))
                dgvAdherents.Columns["Matricule"].HeaderText = "Matricule";
            if (dgvAdherents.Columns.Contains("Nom"))
                dgvAdherents.Columns["Nom"].HeaderText = "Nom";
            if (dgvAdherents.Columns.Contains("Prenom"))
                dgvAdherents.Columns["Prenom"].HeaderText = "Prénom";
            if (dgvAdherents.Columns.Contains("Contact"))
                dgvAdherents.Columns["Contact"].HeaderText = "Contact";
            if (dgvAdherents.Columns.Contains("DateInscription"))
                dgvAdherents.Columns["DateInscription"].HeaderText = "Inscription";
            if (dgvAdherents.Columns.Contains("Actif"))
                dgvAdherents.Columns["Actif"].HeaderText = "Actif";
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            ChargerAdherents();
        }

        private void dgvAdherents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAdherents.SelectedRows.Count == 0)
                return;

            DataGridViewRow ligne = dgvAdherents.SelectedRows[0];
            matriculeSelectionne = ligne.Cells["Matricule"].Value?.ToString() ?? string.Empty;
            txtMatricule.Text = matriculeSelectionne;
            txtNom.Text = ligne.Cells["Nom"].Value?.ToString() ?? string.Empty;
            txtPrenom.Text = ligne.Cells["Prenom"].Value?.ToString() ?? string.Empty;
            string contact = ligne.Cells["Contact"].Value?.ToString() ?? string.Empty;
            string[] contacts = contact.Split('|');
            txtEmail.Text = contacts.Length > 0 ? contacts[0].Trim() : string.Empty;
            txtTelephone.Text = contacts.Length > 1 ? contacts[1].Trim() : string.Empty;

            if (ligne.Cells["Actif"].Value is bool actif)
                chkActif.Checked = actif;
            else
                chkActif.Checked = Convert.ToInt32(ligne.Cells["Actif"].Value) == 1;

            ChargerHistorique(txtMatricule.Text);
        }

        private void ChargerHistorique(string matricule)
        {
            dgvHistorique.DataSource = db.GetHistoriqueEmprunts(matricule);
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            matriculeSelectionne = string.Empty;
            txtMatricule.Clear();
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtTelephone.Clear();
            chkActif.Checked = true;
            txtMatricule.Focus();
        }

        private bool ValiderSaisie()
        {
            if (string.IsNullOrWhiteSpace(txtMatricule.Text) ||
                string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtTelephone.Text))
            {
                MessageBox.Show("Tous les champs sont obligatoires.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text.Trim(), @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
            {
                MessageBox.Show("Le format de l'adresse e-mail est invalide.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtTelephone.Text.Trim(), @"^\+?[0-9][0-9 .-]{7,19}$"))
            {
                MessageBox.Show("Le format du téléphone est invalide.", "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!ValiderSaisie())
                return;

            try
            {
                if (string.IsNullOrWhiteSpace(matriculeSelectionne))
                {
                    db.AjouterAdherent(txtMatricule.Text.Trim(), txtNom.Text.Trim(), txtPrenom.Text.Trim(),
                        txtEmail.Text.Trim() + " | " + txtTelephone.Text.Trim(), chkActif.Checked);
                    MessageBox.Show("Adhérent ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    db.ModifierAdherent(matriculeSelectionne, txtMatricule.Text.Trim(), txtNom.Text.Trim(), txtPrenom.Text.Trim(),
                        txtEmail.Text.Trim() + " | " + txtTelephone.Text.Trim(), chkActif.Checked);
                    MessageBox.Show("Adhérent modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ChargerAdherents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Impossible d'enregistrer", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDesactiver_Click(object sender, EventArgs e)
        {
            if (dgvAdherents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un adhérent.", "Sélection requise", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string matricule = dgvAdherents.SelectedRows[0].Cells["Matricule"].Value?.ToString() ?? string.Empty;
            DialogResult resultat = MessageBox.Show("Désactiver cet adhérent ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultat != DialogResult.Yes)
                return;

            try
            {
                db.DesactiverAdherent(matricule);
                MessageBox.Show("Adhérent désactivé.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChargerAdherents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Impossible de désactiver", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
