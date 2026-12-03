using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BiblioGest.Data;

namespace BiblioGest
{
    public partial class FrmAjouterCategorie : Form
    {
        public FrmAjouterCategorie()
        {
            InitializeComponent();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (txtNomCategorie.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez saisir le nom de la catégorie.");
                return;
            }

            Database db = new Database();

            db.AjouterCategorie(txtNomCategorie.Text.Trim());

            MessageBox.Show("Catégorie ajoutée avec succès !");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
