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
    public partial class UcCategories : UserControl
    {
        public UcCategories()
        {
            InitializeComponent();
            ChargerCategories();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void ChargerCategories()
        {
            Database db = new Database();

            dgvCategories.DataSource = db.GetToutesLesCategories();

            dgvCategories.Columns["IdCategorie"].HeaderText = "N°";
            dgvCategories.Columns["NomCategorie"].HeaderText = "Nom de la catégorie";
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            FrmAjouterCategorie formulaire = new FrmAjouterCategorie();

            if (formulaire.ShowDialog() == DialogResult.OK)
            {
                ChargerCategories();
            }
        }

        private void btnSuprimer_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une catégorie à supprimer.");
                return;
            }

            int idCategorie = Convert.ToInt32(
                dgvCategories.SelectedRows[0].Cells["IdCategorie"].Value);

            DialogResult resultat = MessageBox.Show(
                "Voulez-vous vraiment supprimer cette catégorie ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultat == DialogResult.Yes)
            {
                try
                {
                    Database db = new Database();
                    db.SupprimerCategorie(idCategorie);

                    MessageBox.Show("Catégorie supprimée avec succès !");
                    ChargerCategories();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Impossible de supprimer cette catégorie.\n" + ex.Message);
                }
            }
        }
    }
}
