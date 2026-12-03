using BiblioGest.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BiblioGest
{
    public partial class UcLivres : UserControl
    {
        public UcLivres()
        {
            InitializeComponent();
            ChargerLivres();

        }
        private void ChargerLivres()
        {
            Database db = new Database();

            dgvLivres.DataSource = db.GetTousLesLivres();

            dgvLivres.Columns["ISBN"].HeaderText = "Code ISBN";
            dgvLivres.Columns["Titre"].HeaderText = "Titre du livre";
            dgvLivres.Columns["Auteur"].HeaderText = "Auteur";
            dgvLivres.Columns["IdCategorie"].HeaderText = "Catégorie";
            dgvLivres.Columns["AnneePublication"].HeaderText = "Année";
            dgvLivres.Columns["NombreExemplaires"].HeaderText = "Total exemplaires";
            dgvLivres.Columns["ExemplairesDisponibles"].HeaderText = "Disponibles";
        }

        private void fill(object sender, EventArgs e)
        {

        }

        private void UcLivres_Load(object sender, EventArgs e)
        {

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            FrmAjouterLivres formulaire = new FrmAjouterLivres();

            formulaire.ShowDialog();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvLivres.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un livre à modifier.");
                return;
            }

            DataGridViewRow ligne = dgvLivres.SelectedRows[0];

            string isbn = ligne.Cells["ISBN"].Value.ToString();
            string titre = ligne.Cells["Titre"].Value.ToString();
            string auteur = ligne.Cells["Auteur"].Value.ToString();

            int idCategorie = Convert.ToInt32(ligne.Cells["IdCategorie"].Value);
            int annee = Convert.ToInt32(ligne.Cells["AnneePublication"].Value);
            int nombre = Convert.ToInt32(ligne.Cells["NombreExemplaires"].Value);

            FrmModifierLivre formulaire = new FrmModifierLivre(
                isbn, titre, auteur, idCategorie, annee, nombre);

            if (formulaire.ShowDialog() == DialogResult.OK)
            {
                ChargerLivres();
            }
        }

        private void btnSuprimer_Click(object sender, EventArgs e)
        {
            if (dgvLivres.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un livre à supprimer.");
                return;
            }

            string isbn = dgvLivres.SelectedRows[0].Cells["ISBN"].Value.ToString();

            DialogResult resultat = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce livre ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultat == DialogResult.Yes)
            {
                Database db = new Database();
                db.SupprimerLivre(isbn);

                MessageBox.Show("Livre supprimé avec succès.");

                ChargerLivres();
            }
        }
    }
}
