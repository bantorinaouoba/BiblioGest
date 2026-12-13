namespace BiblioGest
{
    public partial class Form1 : Form
        
    {
        private Control[] controlesAccueil;

        public Form1()
        {
            InitializeComponent();
            controlesAccueil = new Control[panelPrincipal.Controls.Count];
            panelPrincipal.Controls.CopyTo(controlesAccueil, 0);

            BiblioGest.Data.Database db = new BiblioGest.Data.Database();

            int nombre = db.GetNombreLivres();

            lblNombreLivres.Text = nombre.ToString();

            int nombreCategories = db.GetNombreCategories();

            lblNombreCategories.Text = nombreCategories.ToString();
            int nombreAdherents = db.GetNombreAdherents();

            LblNombreAdherents.Text = nombreAdherents.ToString();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitreAdherents_Click(object sender, EventArgs e)
        {

        }

        private void picCategories_Click(object sender, EventArgs e)
        {

        }

        private void panelPrincipal_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnadherents_Click(object sender, EventArgs e)
        {
            ActiverBouton(btnAdherents);
            panelPrincipal.Controls.Clear();

            UcAdherents page = new UcAdherents();
            page.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Add(page);
        }

        private void btnEmprunts_Click(object sender, EventArgs e)
        {
            ActiverBouton(btnEmprunts);
            panelPrincipal.Controls.Clear();

            UcEmprunts page = new UcEmprunts();
            page.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Add(page);
        }

        private void btnLivres_Click(object sender, EventArgs e)
        {
            ActiverBouton(btnLivres);
            panelPrincipal.Controls.Clear();

            UcLivres page = new UcLivres();
            page.Dock = DockStyle.Fill;

            panelPrincipal.Controls.Add(page);
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            ActiverBouton(btnCategories);
            panelPrincipal.Controls.Clear();

            UcCategories page = new UcCategories();
            page.Dock = DockStyle.Fill;

            panelPrincipal.Controls.Add(page);
        }

        private void panelEntete_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelPrincipal_Paint_1(object sender, PaintEventArgs e)
        {
            
        }

        private void btnRecherche_Click(object sender, EventArgs e)
        {
            ActiverBouton(btnRecherche);

            panelPrincipal.Controls.Clear();

            UcRecherche page = new UcRecherche();
            page.Dock = DockStyle.Fill;

            panelPrincipal.Controls.Add(page);
        }

        private void btnAccueil_Click(object sender, EventArgs e)
        {
            ActiverBouton(btnAccueil);
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.AddRange(controlesAccueil);
            BiblioGest.Data.Database db = new BiblioGest.Data.Database();

            int nombre = db.GetNombreLivres();
            lblNombreLivres.Text = nombre.ToString();

            int nombreCategories = db.GetNombreCategories();
            lblNombreCategories.Text = nombreCategories.ToString();

            int nombreAdherents = db.GetNombreAdherents();
            LblNombreAdherents.Text = nombreAdherents.ToString();
        }
        private void ActiverBouton(Button boutonActif)
        {
            Button[] boutons =
            {
        btnAccueil,
        btnLivres,
        btnCategories,
        btnAdherents,
        btnEmprunts,
        btnRecherche
    };

            foreach (Button bouton in boutons)
            {
                bouton.BackColor = Color.FromArgb(24, 38, 64);
            }

            boutonActif.BackColor = Color.FromArgb(124, 58, 237);
        }
    }
}
