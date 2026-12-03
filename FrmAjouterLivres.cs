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
    public partial class FrmAjouterLivres : Form
    {
        public FrmAjouterLivres()
        {
            InitializeComponent();
            ChargerCategories();
        }
        private void ChargerCategories()
        {
            Database db = new Database();

            cmbCategorie.DataSource = db.GetToutesLesCategories();

            cmbCategorie.DisplayMember = "NomCategorie";
            cmbCategorie.ValueMember = "IdCategorie";
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (txtISBN.Text.Trim() == "" ||
    txtTitre.Text.Trim() == "" ||
    txtAuteur.Text.Trim() == "" ||
    cmbCategorie.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }
            Database db = new Database();

            db.AjouterLivre(
                txtISBN.Text.Trim(),
                txtTitre.Text.Trim(),
                txtAuteur.Text.Trim(),
                Convert.ToInt32(cmbCategorie.SelectedValue),
                Convert.ToInt32(numAnnee.Value),
                Convert.ToInt32(numExemplaires.Value)
            );
            MessageBox.Show("Livre ajouté avec succès !");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }


        private void FrmAjouterLivres_Load(object sender, EventArgs e)
        {

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
