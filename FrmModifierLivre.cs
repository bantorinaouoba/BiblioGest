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
    public partial class FrmModifierLivre : Form
    {
        public FrmModifierLivre(string isbn, string titre, string auteur,
     int idCategorie, int annee, int nombreExemplaires)
        {
            InitializeComponent();
            ChargerCategories();
            txtISBN.Text = isbn;
            txtISBN.ReadOnly = true;

            txtTitre.Text = titre;
            txtAuteur.Text = auteur;

            cmbCategorie.SelectedValue = idCategorie;

            numAnnee.Value = annee;
            numExemplaires.Value = nombreExemplaires;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmModifierLivre_Load(object sender, EventArgs e)
        {

        }
        private void ChargerCategories()
        {
            Database db = new Database();

            cmbCategorie.DataSource = db.GetToutesLesCategories();

            cmbCategorie.DisplayMember = "NomCategorie";
            cmbCategorie.ValueMember = "IdCategorie";
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (txtTitre.Text.Trim() == "" ||
    txtAuteur.Text.Trim() == "" ||
    cmbCategorie.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            Database db = new Database();

            db.ModifierLivre(
                txtISBN.Text,
                txtTitre.Text.Trim(),
                txtAuteur.Text.Trim(),
                Convert.ToInt32(cmbCategorie.SelectedValue),
                Convert.ToInt32(numAnnee.Value),
                Convert.ToInt32(numExemplaires.Value)
            );

            MessageBox.Show("Livre modifié avec succès !");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
