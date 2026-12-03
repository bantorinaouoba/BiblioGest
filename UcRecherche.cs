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
    public partial class UcRecherche : UserControl
    {
        public UcRecherche()
        {
            InitializeComponent();
        }

        private void btnRecherche_Click(object sender, EventArgs e)
        {
            Database db = new Database();

            string recherche = txtRecherche.Text.Trim();

            if (string.IsNullOrWhiteSpace(recherche))
            {
                MessageBox.Show("Veuillez saisir un titre, un auteur ou un ISBN.");
                return;
            }

            dgvResultats.DataSource = db.RechercherLivres(recherche);
        }
    }
}
