namespace BiblioGest
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panelMenu = new Panel();
            btnAdherents = new Button();
            btnEmprunts = new Button();
            btnRecherche = new Button();
            btnLivres = new Button();
            btnCategories = new Button();
            btnAccueil = new Button();
            panelPrincipal = new Panel();
            lblSlogan = new Label();
            pnlAccentAdherents = new Panel();
            pnlAccentCategories = new Panel();
            panel2 = new Panel();
            panelAdherents = new Panel();
            picAdherents = new PictureBox();
            LblNombreAdherents = new Label();
            lblTitreAdherents = new Label();
            panel1 = new Panel();
            picCategories = new PictureBox();
            lblNombreCategories = new Label();
            lblTitrecategories = new Label();
            lblBienvenue = new Label();
            panelLivres = new Panel();
            picLivres = new PictureBox();
            lblNombreLivres = new Label();
            lblTitreLivres = new Label();
            panelEntete = new FlowLayoutPanel();
            lblNomApplication = new Label();
            panelMenu.SuspendLayout();
            panelPrincipal.SuspendLayout();
            panelAdherents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAdherents).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCategories).BeginInit();
            panelLivres.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLivres).BeginInit();
            panelEntete.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(24, 38, 64);
            panelMenu.BorderStyle = BorderStyle.Fixed3D;
            panelMenu.Controls.Add(btnAdherents);
            panelMenu.Controls.Add(btnEmprunts);
            panelMenu.Controls.Add(btnRecherche);
            panelMenu.Controls.Add(btnLivres);
            panelMenu.Controls.Add(btnCategories);
            panelMenu.Controls.Add(btnAccueil);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(250, 549);
            panelMenu.TabIndex = 0;
            // 
            // btnAdherents
            // 
            btnAdherents.BackColor = Color.FromArgb(24, 38, 64);
            btnAdherents.Cursor = Cursors.Hand;
            btnAdherents.FlatAppearance.BorderSize = 0;
            btnAdherents.FlatAppearance.MouseOverBackColor = Color.FromArgb(139, 92, 246);
            btnAdherents.FlatStyle = FlatStyle.Flat;
            btnAdherents.ForeColor = Color.White;
            btnAdherents.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdherents.Location = new Point(29, 396);
            btnAdherents.Margin = new Padding(5);
            btnAdherents.Name = "btnAdherents";
            btnAdherents.Padding = new Padding(15, 0, 5, 0);
            btnAdherents.Size = new Size(280, 45);
            btnAdherents.TabIndex = 6;
            btnAdherents.Text = "Adherents";
            btnAdherents.TextAlign = ContentAlignment.MiddleLeft;
            btnAdherents.UseVisualStyleBackColor = false;
            btnAdherents.Click += btnadherents_Click;
            // 
            // btnEmprunts
            // 
            btnEmprunts.BackColor = Color.FromArgb(24, 38, 64);
            btnEmprunts.Cursor = Cursors.Hand;
            btnEmprunts.FlatAppearance.BorderSize = 0;
            btnEmprunts.FlatAppearance.MouseOverBackColor = Color.FromArgb(139, 92, 246);
            btnEmprunts.FlatStyle = FlatStyle.Flat;
            btnEmprunts.ForeColor = Color.White;
            btnEmprunts.ImageAlign = ContentAlignment.MiddleLeft;
            btnEmprunts.Location = new Point(29, 325);
            btnEmprunts.Margin = new Padding(5);
            btnEmprunts.Name = "btnEmprunts";
            btnEmprunts.Padding = new Padding(15, 0, 5, 0);
            btnEmprunts.Size = new Size(280, 45);
            btnEmprunts.TabIndex = 5;
            btnEmprunts.Text = "Emprunts";
            btnEmprunts.TextAlign = ContentAlignment.MiddleLeft;
            btnEmprunts.UseVisualStyleBackColor = false;
            btnEmprunts.Click += btnEmprunts_Click;
            // 
            // btnRecherche
            // 
            btnRecherche.BackColor = Color.FromArgb(24, 38, 64);
            btnRecherche.Cursor = Cursors.Hand;
            btnRecherche.FlatAppearance.BorderSize = 0;
            btnRecherche.FlatAppearance.MouseOverBackColor = Color.FromArgb(139, 92, 246);
            btnRecherche.FlatStyle = FlatStyle.Flat;
            btnRecherche.ForeColor = Color.White;
            btnRecherche.ImageAlign = ContentAlignment.MiddleLeft;
            btnRecherche.Location = new Point(29, 260);
            btnRecherche.Margin = new Padding(5);
            btnRecherche.Name = "btnRecherche";
            btnRecherche.Padding = new Padding(15, 0, 5, 0);
            btnRecherche.Size = new Size(280, 45);
            btnRecherche.TabIndex = 4;
            btnRecherche.Text = "Recherche";
            btnRecherche.TextAlign = ContentAlignment.MiddleLeft;
            btnRecherche.UseVisualStyleBackColor = false;
            btnRecherche.Click += btnRecherche_Click;
            // 
            // btnLivres
            // 
            btnLivres.BackColor = Color.FromArgb(24, 38, 64);
            btnLivres.Cursor = Cursors.Hand;
            btnLivres.FlatAppearance.BorderSize = 0;
            btnLivres.FlatAppearance.MouseOverBackColor = Color.FromArgb(139, 92, 246);
            btnLivres.FlatStyle = FlatStyle.Flat;
            btnLivres.ForeColor = Color.White;
            btnLivres.ImageAlign = ContentAlignment.MiddleLeft;
            btnLivres.Location = new Point(0, 185);
            btnLivres.Margin = new Padding(5);
            btnLivres.Name = "btnLivres";
            btnLivres.Padding = new Padding(15, 0, 5, 0);
            btnLivres.Size = new Size(180, 45);
            btnLivres.TabIndex = 3;
            btnLivres.Text = "Livres";
            btnLivres.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLivres.UseCompatibleTextRendering = true;
            btnLivres.UseVisualStyleBackColor = false;
            btnLivres.Click += btnLivres_Click;
            // 
            // btnCategories
            // 
            btnCategories.BackColor = Color.FromArgb(24, 38, 64);
            btnCategories.Cursor = Cursors.Hand;
            btnCategories.FlatAppearance.BorderSize = 0;
            btnCategories.FlatAppearance.MouseOverBackColor = Color.FromArgb(139, 92, 246);
            btnCategories.FlatStyle = FlatStyle.Flat;
            btnCategories.ForeColor = Color.White;
            btnCategories.ImageAlign = ContentAlignment.MiddleLeft;
            btnCategories.Location = new Point(29, 122);
            btnCategories.Margin = new Padding(5);
            btnCategories.Name = "btnCategories";
            btnCategories.Padding = new Padding(15, 0, 5, 0);
            btnCategories.Size = new Size(280, 45);
            btnCategories.TabIndex = 2;
            btnCategories.Text = "Categories";
            btnCategories.TextAlign = ContentAlignment.MiddleLeft;
            btnCategories.UseVisualStyleBackColor = false;
            btnCategories.Click += btnCategories_Click;
            // 
            // btnAccueil
            // 
            btnAccueil.BackColor = Color.FromArgb(24, 38, 64);
            btnAccueil.Cursor = Cursors.Hand;
            btnAccueil.DialogResult = DialogResult.OK;
            btnAccueil.FlatAppearance.BorderSize = 0;
            btnAccueil.FlatAppearance.MouseDownBackColor = Color.DarkBlue;
            btnAccueil.FlatAppearance.MouseOverBackColor = Color.FromArgb(139, 92, 246);
            btnAccueil.FlatStyle = FlatStyle.Flat;
            btnAccueil.ForeColor = Color.White;
            btnAccueil.ImageAlign = ContentAlignment.MiddleLeft;
            btnAccueil.Location = new Point(29, 53);
            btnAccueil.Margin = new Padding(5);
            btnAccueil.Name = "btnAccueil";
            btnAccueil.Padding = new Padding(15, 0, 5, 0);
            btnAccueil.Size = new Size(280, 45);
            btnAccueil.TabIndex = 1;
            btnAccueil.Text = "Accueil";
            btnAccueil.TextAlign = ContentAlignment.MiddleLeft;
            btnAccueil.UseVisualStyleBackColor = false;
            btnAccueil.Click += btnAccueil_Click;
            // 
            // panelPrincipal
            // 
            panelPrincipal.AutoSize = true;
            panelPrincipal.BackColor = Color.FromArgb(245, 247, 250);
            panelPrincipal.BorderStyle = BorderStyle.Fixed3D;
            panelPrincipal.Controls.Add(panelLivres);
            panelPrincipal.Controls.Add(lblSlogan);
            panelPrincipal.Controls.Add(pnlAccentAdherents);
            panelPrincipal.Controls.Add(pnlAccentCategories);
            panelPrincipal.Controls.Add(panel2);
            panelPrincipal.Controls.Add(panelAdherents);
            panelPrincipal.Controls.Add(panel1);
            panelPrincipal.Controls.Add(lblBienvenue);
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.Font = new Font("SimSun-ExtB", 11F, FontStyle.Italic, GraphicsUnit.Point, 0);
            panelPrincipal.ForeColor = Color.MidnightBlue;
            panelPrincipal.Location = new Point(250, 0);
            panelPrincipal.Name = "panelPrincipal";
            panelPrincipal.Size = new Size(1165, 549);
            panelPrincipal.TabIndex = 1;
            panelPrincipal.Paint += panelPrincipal_Paint_1;
            // 
            // lblSlogan
            // 
            lblSlogan.AutoSize = true;
            lblSlogan.Font = new Font("Ink Free", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSlogan.ForeColor = Color.MediumBlue;
            lblSlogan.Location = new Point(363, 498);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new Size(417, 30);
            lblSlogan.TabIndex = 5;
            lblSlogan.Text = "La connaissance commence par une page";
            lblSlogan.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlAccentAdherents
            // 
            pnlAccentAdherents.BackColor = Color.DarkOrchid;
            pnlAccentAdherents.Location = new Point(277, 291);
            pnlAccentAdherents.Name = "pnlAccentAdherents";
            pnlAccentAdherents.Size = new Size(300, 5);
            pnlAccentAdherents.TabIndex = 3;
            // 
            // pnlAccentCategories
            // 
            pnlAccentCategories.BackColor = Color.SeaGreen;
            pnlAccentCategories.Location = new Point(426, 93);
            pnlAccentCategories.Name = "pnlAccentCategories";
            pnlAccentCategories.Size = new Size(300, 5);
            pnlAccentCategories.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.BackColor = Color.RoyalBlue;
            panel2.Location = new Point(73, 93);
            panel2.Name = "panel2";
            panel2.Size = new Size(300, 5);
            panel2.TabIndex = 3;
            // 
            // panelAdherents
            // 
            panelAdherents.BackColor = Color.White;
            panelAdherents.BorderStyle = BorderStyle.Fixed3D;
            panelAdherents.Controls.Add(picAdherents);
            panelAdherents.Controls.Add(LblNombreAdherents);
            panelAdherents.Controls.Add(lblTitreAdherents);
            panelAdherents.Location = new Point(277, 291);
            panelAdherents.Name = "panelAdherents";
            panelAdherents.Size = new Size(300, 150);
            panelAdherents.TabIndex = 3;
            // 
            // picAdherents
            // 
            picAdherents.BackColor = Color.White;
            picAdherents.BorderStyle = BorderStyle.Fixed3D;
            picAdherents.Image = (Image)resources.GetObject("picAdherents.Image");
            picAdherents.Location = new Point(41, 52);
            picAdherents.Name = "picAdherents";
            picAdherents.Size = new Size(60, 60);
            picAdherents.SizeMode = PictureBoxSizeMode.Zoom;
            picAdherents.TabIndex = 2;
            picAdherents.TabStop = false;
            // 
            // LblNombreAdherents
            // 
            LblNombreAdherents.AutoSize = true;
            LblNombreAdherents.Font = new Font("Arial", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNombreAdherents.ForeColor = Color.DarkOrchid;
            LblNombreAdherents.Location = new Point(148, 52);
            LblNombreAdherents.Name = "LblNombreAdherents";
            LblNombreAdherents.Size = new Size(59, 65);
            LblNombreAdherents.TabIndex = 1;
            LblNombreAdherents.Text = "0";
            // 
            // lblTitreAdherents
            // 
            lblTitreAdherents.AutoSize = true;
            lblTitreAdherents.BackColor = Color.White;
            lblTitreAdherents.BorderStyle = BorderStyle.Fixed3D;
            lblTitreAdherents.FlatStyle = FlatStyle.Flat;
            lblTitreAdherents.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitreAdherents.ForeColor = Color.DarkViolet;
            lblTitreAdherents.Location = new Point(32, 9);
            lblTitreAdherents.Name = "lblTitreAdherents";
            lblTitreAdherents.Size = new Size(251, 31);
            lblTitreAdherents.TabIndex = 0;
            lblTitreAdherents.Text = "Nombre d'Adherents";
            lblTitreAdherents.Click += lblTitreAdherents_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(picCategories);
            panel1.Controls.Add(lblNombreCategories);
            panel1.Controls.Add(lblTitrecategories);
            panel1.ForeColor = SystemColors.Window;
            panel1.Location = new Point(426, 96);
            panel1.Name = "panel1";
            panel1.Size = new Size(300, 150);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // picCategories
            // 
            picCategories.BackColor = Color.Transparent;
            picCategories.BorderStyle = BorderStyle.Fixed3D;
            picCategories.Image = (Image)resources.GetObject("picCategories.Image");
            picCategories.Location = new Point(54, 59);
            picCategories.Name = "picCategories";
            picCategories.Size = new Size(60, 60);
            picCategories.SizeMode = PictureBoxSizeMode.Zoom;
            picCategories.TabIndex = 3;
            picCategories.TabStop = false;
            picCategories.Click += picCategories_Click;
            // 
            // lblNombreCategories
            // 
            lblNombreCategories.AutoSize = true;
            lblNombreCategories.Font = new Font("Arial", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreCategories.ForeColor = Color.SeaGreen;
            lblNombreCategories.Location = new Point(132, 54);
            lblNombreCategories.Name = "lblNombreCategories";
            lblNombreCategories.Size = new Size(59, 65);
            lblNombreCategories.TabIndex = 2;
            lblNombreCategories.Text = "0";
            // 
            // lblTitrecategories
            // 
            lblTitrecategories.AutoSize = true;
            lblTitrecategories.BorderStyle = BorderStyle.Fixed3D;
            lblTitrecategories.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitrecategories.ForeColor = Color.DarkGreen;
            lblTitrecategories.Location = new Point(33, 11);
            lblTitrecategories.Name = "lblTitrecategories";
            lblTitrecategories.Size = new Size(266, 31);
            lblTitrecategories.TabIndex = 1;
            lblTitrecategories.Text = "Nombre de categories";
            // 
            // lblBienvenue
            // 
            lblBienvenue.AutoSize = true;
            lblBienvenue.Font = new Font("Arial", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBienvenue.ForeColor = Color.MidnightBlue;
            lblBienvenue.Location = new Point(59, 33);
            lblBienvenue.Name = "lblBienvenue";
            lblBienvenue.Size = new Size(321, 46);
            lblBienvenue.TabIndex = 0;
            lblBienvenue.Text = "Tableau de bord";
            // 
            // panelLivres
            // 
            panelLivres.BackColor = Color.White;
            panelLivres.BorderStyle = BorderStyle.Fixed3D;
            panelLivres.Controls.Add(picLivres);
            panelLivres.Controls.Add(lblNombreLivres);
            panelLivres.Controls.Add(lblTitreLivres);
            panelLivres.Location = new Point(72, 96);
            panelLivres.Name = "panelLivres";
            panelLivres.Size = new Size(300, 150);
            panelLivres.TabIndex = 1;
            // 
            // picLivres
            // 
            picLivres.BackColor = Color.Transparent;
            picLivres.BorderStyle = BorderStyle.Fixed3D;
            picLivres.Image = (Image)resources.GetObject("picLivres.Image");
            picLivres.Location = new Point(28, 53);
            picLivres.Name = "picLivres";
            picLivres.Size = new Size(60, 60);
            picLivres.SizeMode = PictureBoxSizeMode.Zoom;
            picLivres.TabIndex = 2;
            picLivres.TabStop = false;
            // 
            // lblNombreLivres
            // 
            lblNombreLivres.AutoSize = true;
            lblNombreLivres.Font = new Font("Arial Black", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreLivres.ForeColor = Color.RoyalBlue;
            lblNombreLivres.Location = new Point(114, 34);
            lblNombreLivres.Name = "lblNombreLivres";
            lblNombreLivres.Size = new Size(71, 79);
            lblNombreLivres.TabIndex = 1;
            lblNombreLivres.Text = "0";
            // 
            // lblTitreLivres
            // 
            lblTitreLivres.AutoSize = true;
            lblTitreLivres.BorderStyle = BorderStyle.Fixed3D;
            lblTitreLivres.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitreLivres.ForeColor = Color.MidnightBlue;
            lblTitreLivres.Location = new Point(58, 10);
            lblTitreLivres.Name = "lblTitreLivres";
            lblTitreLivres.Size = new Size(217, 31);
            lblTitreLivres.TabIndex = 0;
            lblTitreLivres.Text = "Nombre de Livres";
            // 
            // panelEntete
            // 
            panelEntete.BackColor = Color.FromArgb(24, 38, 64);
            panelEntete.Controls.Add(lblNomApplication);
            panelEntete.ForeColor = SystemColors.Control;
            panelEntete.Location = new Point(0, 0);
            panelEntete.Name = "panelEntete";
            panelEntete.Size = new Size(1434, 32);
            panelEntete.TabIndex = 2;
            panelEntete.Paint += panelEntete_Paint;
            // 
            // lblNomApplication
            // 
            lblNomApplication.Anchor = AnchorStyles.Right;
            lblNomApplication.AutoSize = true;
            lblNomApplication.BackColor = Color.Transparent;
            lblNomApplication.Font = new Font("Arial", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomApplication.ForeColor = Color.White;
            lblNomApplication.Location = new Point(3, 0);
            lblNomApplication.Name = "lblNomApplication";
            lblNomApplication.Size = new Size(154, 32);
            lblNomApplication.TabIndex = 6;
            lblNomApplication.Text = "BiblioGest";
            lblNomApplication.TextAlign = ContentAlignment.TopCenter;
            lblNomApplication.UseCompatibleTextRendering = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1415, 549);
            Controls.Add(panelEntete);
            Controls.Add(panelPrincipal);
            Controls.Add(panelMenu);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BiblioGest - Gestion de bibliotèque";
            panelMenu.ResumeLayout(false);
            panelPrincipal.ResumeLayout(false);
            panelPrincipal.PerformLayout();
            panelAdherents.ResumeLayout(false);
            panelAdherents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAdherents).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCategories).EndInit();
            panelLivres.ResumeLayout(false);
            panelLivres.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLivres).EndInit();
            panelEntete.ResumeLayout(false);
            panelEntete.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelMenu;
        private Button btnAccueil;
        private Button btnCategories;
        private Button btnRecherche;
        private Button btnLivres;
        private Panel panelPrincipal;
        private Label lblBienvenue;
        private Panel panelLivres;
        private Label lblTitreLivres;
        private Label lblNombreLivres;
        private Label PanelCategories;
        private Panel panelAdherents;
        private Label lblTitreAdherents;
        private Label LblNombreAdherents;
        private PictureBox picLivres;
        private Panel panel1;
        private PictureBox picCategories;
        private Label lblNombreCategories;
        private Label lblTitrecategories;
        private PictureBox picAdherents;
        private Panel panel2;
        private Panel pnlAccentAdherents;
        private Panel pnlAccentCategories;
        private Label lblSlogan;
        private Button btnAdherents;
        private Button btnEmprunts;
        private FlowLayoutPanel panelEntete;
        private Label lblNomApplication;
    }
}
