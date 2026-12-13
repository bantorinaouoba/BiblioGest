
using Microsoft.Data.SqlClient;
using System.Data;

namespace BiblioGest.Data
{
    public class Database
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=DataBase;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;

                }
            }
            catch
            {
                return false;
            }
        }

        public int GetNombreLivres()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();

                    string requete = "SELECT COUNT(*) FROM Livres";

                    using (SqlCommand command = new SqlCommand(requete, connection))
                    {
                        return (int)command.ExecuteScalar();
                    }
                }
            }
            catch
            {
                return 0;
            }
        }
        public int GetNombreCategories()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();

                    string requete = "SELECT COUNT(*) FROM Categories";

                    using (SqlCommand command = new SqlCommand(requete, connection))
                    {
                        return (int)command.ExecuteScalar();
                    }
                }
            }
            catch
            {
                return 0;
            }
        }
        public int GetNombreAdherents()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();

                    string requete = "SELECT COUNT(*) FROM Adherents";

                    using (SqlCommand command = new SqlCommand(requete, connection))
                    {
                        return (int)command.ExecuteScalar();
                    }
                }
            }
            catch
            {
                return 0;
            }
        }
        public DataTable RechercherAdherents(string recherche)
        {
            DataTable table = new DataTable();

            using (SqlConnection connexion = GetConnection())
            {
                string requete = @"
                    SELECT IdAdherent, Matricule, Nom, Prenom, Contact,
                                   DateInscription, Actif
                    FROM Adherents
                    WHERE (@recherche = '' OR
                           Matricule LIKE @filtre OR
                           Nom LIKE @filtre OR
                           Prenom LIKE @filtre OR
                           Contact LIKE @filtre)
                    ORDER BY Nom, Prenom";

                using (SqlDataAdapter adapter = new SqlDataAdapter(requete, connexion))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@recherche", recherche.Trim());
                    adapter.SelectCommand.Parameters.AddWithValue("@filtre", "%" + recherche.Trim() + "%");
                    adapter.Fill(table);
                }
            }

            return table;
        }

        public void AjouterAdherent(string matricule, string nom, string prenom,
            string contact, bool actif)
        {
            using (SqlConnection connexion = GetConnection())
            {
                connexion.Open();

                using (SqlCommand verification = new SqlCommand(
                    "SELECT COUNT(*) FROM Adherents WHERE Matricule = @Matricule", connexion))
                {
                    verification.Parameters.AddWithValue("@Matricule", matricule);
                    if ((int)verification.ExecuteScalar() > 0)
                        throw new Exception("Ce matricule existe déjà.");
                }

                string requete = @"
                    INSERT INTO Adherents
                        (Matricule, Nom, Prenom, Contact, DateInscription, Actif)
                    VALUES
                        (@Matricule, @Nom, @Prenom, @Contact, @DateInscription, @Actif)";

                using (SqlCommand commande = new SqlCommand(requete, connexion))
                {
                    commande.Parameters.AddWithValue("@Matricule", matricule);
                    commande.Parameters.AddWithValue("@Nom", nom);
                    commande.Parameters.AddWithValue("@Prenom", prenom);
                    commande.Parameters.AddWithValue("@Contact", contact);
                    commande.Parameters.AddWithValue("@DateInscription", DateTime.Today);
                    commande.Parameters.AddWithValue("@Actif", actif);
                    commande.ExecuteNonQuery();
                }
            }
        }

        public void ModifierAdherent(string ancienMatricule, string matricule, string nom, string prenom,
            string contact, bool actif)
        {
            using (SqlConnection connexion = GetConnection())
            {
                connexion.Open();

                using (SqlCommand verification = new SqlCommand(
                    "SELECT COUNT(*) FROM Adherents WHERE Matricule = @Matricule AND Matricule <> @AncienMatricule",
                    connexion))
                {
                    verification.Parameters.AddWithValue("@Matricule", matricule);
                    verification.Parameters.AddWithValue("@AncienMatricule", ancienMatricule);
                    if ((int)verification.ExecuteScalar() > 0)
                        throw new Exception("Ce matricule existe déjà.");
                }

                string requete = @"
                    UPDATE Adherents
                    SET Matricule = @Matricule, Nom = @Nom, Prenom = @Prenom,
                        Contact = @Contact, Actif = @Actif
                    WHERE Matricule = @AncienMatricule";

                using (SqlCommand commande = new SqlCommand(requete, connexion))
                {
                    commande.Parameters.AddWithValue("@Matricule", matricule);
                    commande.Parameters.AddWithValue("@AncienMatricule", ancienMatricule);
                    commande.Parameters.AddWithValue("@Nom", nom);
                    commande.Parameters.AddWithValue("@Prenom", prenom);
                    commande.Parameters.AddWithValue("@Contact", contact);
                    commande.Parameters.AddWithValue("@Actif", actif);
                    commande.ExecuteNonQuery();
                }
            }
        }

        public void DesactiverAdherent(string matricule)
        {
            using (SqlConnection connexion = GetConnection())
            {
                using (SqlCommand commande = new SqlCommand(
                    "UPDATE Adherents SET Actif = 0 WHERE Matricule = @Matricule", connexion))
                {
                    commande.Parameters.AddWithValue("@Matricule", matricule);
                    connexion.Open();
                    commande.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetHistoriqueEmprunts(string matricule)
        {
            DataTable table = new DataTable();

            using (SqlConnection connexion = GetConnection())
            {
                string requete = @"
                    SELECT e.IdEmprunt, l.ISBN, l.Titre, e.DateEmprunt,
                           e.DateRetourPrevue, e.DateRetourReelle
                    FROM Emprunts e
                    INNER JOIN Livres l ON l.IdLivre = e.IdLivre
                    INNER JOIN Adherents a ON a.IdAdherent = e.IdAdherent
                    WHERE e.IdAdherent = (SELECT IdAdherent FROM Adherents WHERE Matricule = @Matricule)
                    ORDER BY e.DateEmprunt DESC";

                using (SqlDataAdapter adapter = new SqlDataAdapter(requete, connexion))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@Matricule", matricule);
                    adapter.Fill(table);
                }
            }

            return table;
        }

        public DataTable GetAdherentsActifs()
        {
            DataTable table = new DataTable();

            using (SqlConnection connexion = GetConnection())
            {
                string requete = @"
                    SELECT IdAdherent, Matricule,
                           (Nom + ' ' + Prenom + ' (' + Matricule + ')') AS Affichage
                    FROM Adherents
                    WHERE Actif = 1
                    ORDER BY Nom, Prenom";

                using (SqlDataAdapter adapter = new SqlDataAdapter(requete, connexion))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        public DataTable GetLivresDisponibles()
        {
            DataTable table = new DataTable();

            using (SqlConnection connexion = GetConnection())
            {
                string requete = @"
                    SELECT IdLivre, ISBN, (Titre + ' (' + ISBN + ')') AS Affichage
                    FROM Livres
                    WHERE ExemplairesDisponibles > 0
                    ORDER BY Titre";

                using (SqlDataAdapter adapter = new SqlDataAdapter(requete, connexion))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        public DataTable GetEmpruntsEnCours()
        {
            DataTable table = new DataTable();

            using (SqlConnection connexion = GetConnection())
            {
                string requete = @"
                    SELECT e.IdEmprunt, a.Matricule,
                           (a.Nom + ' ' + a.Prenom) AS Adherent,
                           l.ISBN, l.Titre, e.DateEmprunt,
                           e.DateRetourPrevue
                    FROM Emprunts e
                    INNER JOIN Adherents a ON a.IdAdherent = e.IdAdherent
                    INNER JOIN Livres l ON l.IdLivre = e.IdLivre
                    WHERE e.DateRetourReelle IS NULL
                    ORDER BY e.DateRetourPrevue";

                using (SqlDataAdapter adapter = new SqlDataAdapter(requete, connexion))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        public void EnregistrerEmprunt(int idAdherent, int idLivre, DateTime dateRetourPrevue)
        {
            using (SqlConnection connexion = GetConnection())
            {
                connexion.Open();
                using (SqlTransaction transaction = connexion.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand actif = new SqlCommand(
                            "SELECT COUNT(*) FROM Adherents WHERE IdAdherent = @IdAdherent AND Actif = 1",
                            connexion, transaction))
                        {
                            actif.Parameters.AddWithValue("@IdAdherent", idAdherent);
                            if ((int)actif.ExecuteScalar() != 1)
                                throw new Exception("Seuls les adhérents actifs peuvent emprunter un livre.");
                        }

                        using (SqlCommand nombre = new SqlCommand(
                            "SELECT COUNT(*) FROM Emprunts WHERE IdAdherent = @IdAdherent AND DateRetourReelle IS NULL",
                            connexion, transaction))
                        {
                            nombre.Parameters.AddWithValue("@IdAdherent", idAdherent);
                            if ((int)nombre.ExecuteScalar() >= 3)
                                throw new Exception("Cet adhérent a déjà atteint la limite de 3 emprunts simultanés.");
                        }

                        int disponibles;
                        using (SqlCommand stock = new SqlCommand(
                            "SELECT ExemplairesDisponibles FROM Livres WHERE IdLivre = @IdLivre",
                            connexion, transaction))
                        {
                            stock.Parameters.AddWithValue("@IdLivre", idLivre);
                            object? valeur = stock.ExecuteScalar();
                            if (valeur == null)
                                throw new Exception("Le livre sélectionné est introuvable.");
                            disponibles = Convert.ToInt32(valeur);
                        }

                        if (disponibles <= 0)
                            throw new Exception("Ce livre n'a plus d'exemplaire disponible.");

                        using (SqlCommand emprunt = new SqlCommand(@"
                            INSERT INTO Emprunts
                                (IdLivre, IdAdherent, DateEmprunt, DateRetourPrevue, DateRetourReelle)
                            VALUES
                                (@IdLivre, @IdAdherent, @DateEmprunt, @DateRetourPrevue, NULL)", connexion, transaction))
                        {
                            emprunt.Parameters.AddWithValue("@IdLivre", idLivre);
                            emprunt.Parameters.AddWithValue("@IdAdherent", idAdherent);
                            emprunt.Parameters.AddWithValue("@DateEmprunt", DateTime.Today);
                            emprunt.Parameters.AddWithValue("@DateRetourPrevue", dateRetourPrevue);
                            emprunt.ExecuteNonQuery();
                        }

                        using (SqlCommand stockUpdate = new SqlCommand(
                            "UPDATE Livres SET ExemplairesDisponibles = ExemplairesDisponibles - 1 WHERE IdLivre = @IdLivre",
                            connexion, transaction))
                        {
                            stockUpdate.Parameters.AddWithValue("@IdLivre", idLivre);
                            stockUpdate.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void EnregistrerRetour(int idEmprunt)
        {
            using (SqlConnection connexion = GetConnection())
            {
                connexion.Open();
                using (SqlTransaction transaction = connexion.BeginTransaction())
                {
                    try
                    {
                        int idLivre;
                        using (SqlCommand lecture = new SqlCommand(@"
                            SELECT IdLivre FROM Emprunts
                            WHERE IdEmprunt = @IdEmprunt AND DateRetourReelle IS NULL",
                            connexion, transaction))
                        {
                            lecture.Parameters.AddWithValue("@IdEmprunt", idEmprunt);
                            object? valeur = lecture.ExecuteScalar();
                            if (valeur == null)
                                throw new Exception("Cet emprunt est introuvable ou déjà retourné.");
                            idLivre = Convert.ToInt32(valeur);
                        }

                        using (SqlCommand retour = new SqlCommand(@"
                            UPDATE Emprunts SET DateRetourReelle = @DateRetour
                            WHERE IdEmprunt = @IdEmprunt AND DateRetourReelle IS NULL",
                            connexion, transaction))
                        {
                            retour.Parameters.AddWithValue("@IdEmprunt", idEmprunt);
                            retour.Parameters.AddWithValue("@DateRetour", DateTime.Today);
                            retour.ExecuteNonQuery();
                        }

                        using (SqlCommand stock = new SqlCommand(@"
                            UPDATE Livres
                            SET ExemplairesDisponibles = CASE
                                WHEN ExemplairesDisponibles < NombreExemplaires
                                THEN ExemplairesDisponibles + 1
                                ELSE ExemplairesDisponibles END
                            WHERE IdLivre = @IdLivre",
                            connexion, transaction))
                        {
                            stock.Parameters.AddWithValue("@IdLivre", idLivre);
                            stock.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable RechercherLivres(string recherche)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = GetConnection())
            {
                string requete = @"
            SELECT ISBN, Titre, AUTEUR, IdCategorie,
                   Annee, NombreExemplaires,
                   ExemplairesDisponibles
            FROM Livres
            WHERE ISBN LIKE @recherche
               OR Titre LIKE @recherche
               OR AUTEUR LIKE @recherche";

                using (SqlDataAdapter adapter = new SqlDataAdapter(requete, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue(
                        "@recherche", "%" + recherche + "%");

                    adapter.Fill(table);
                }
            }

            return table;
        }
        public DataTable GetTousLesLivres()
        {
            DataTable table = new DataTable();

            using (SqlConnection connexion = GetConnection())
            {
                string requete = @"
            SELECT ISBN, Titre, Auteur, IdCategorie,
                   Annee, NombreExemplaires,
                   ExemplairesDisponibles
            FROM Livres";

                using (SqlDataAdapter adapter = new SqlDataAdapter(requete, connexion))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }
        public DataTable GetToutesLesCategories()
        {
            DataTable table = new DataTable();

            using (SqlConnection connexion = GetConnection())
            {
                string requete = "SELECT IdCategorie, NomCategorie FROM Categories";

                using (SqlDataAdapter adapter = new SqlDataAdapter(requete, connexion))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }
        public void AjouterLivre(
    string isbn,
    string titre,
    string auteur,
    int idCategorie,
    int annee,
    int nombreExemplaires)
        {
            using (SqlConnection connexion = GetConnection())
            {
                string requete = @"
            INSERT INTO Livres
            (ISBN, Titre, Auteur, IdCategorie, Annee,
             NombreExemplaires, ExemplairesDisponibles)
            VALUES
            (@ISBN, @Titre, @Auteur, @IdCategorie, @Annee,
             @Nombre, @Nombre)";

                using (SqlCommand commande = new SqlCommand(requete, connexion))
                {
                    commande.Parameters.AddWithValue("@ISBN", isbn);
                    commande.Parameters.AddWithValue("@Titre", titre);
                    commande.Parameters.AddWithValue("@Auteur", auteur);
                    commande.Parameters.AddWithValue("@IdCategorie", idCategorie);
                    commande.Parameters.AddWithValue("@Annee", annee);
                    commande.Parameters.AddWithValue("@Nombre", nombreExemplaires);

                    connexion.Open();
                    commande.ExecuteNonQuery();
                }
            }
        }
        public void SupprimerLivre(string isbn)
        {
            using (SqlConnection connexion = GetConnection())
            {
                string requete = "DELETE FROM Livres WHERE ISBN = @ISBN";

                using (SqlCommand commande = new SqlCommand(requete, connexion))
                {
                    commande.Parameters.AddWithValue("@ISBN", isbn);

                    connexion.Open();
                    commande.ExecuteNonQuery();
                }
            }
        }
        public void ModifierLivre(
    string isbn,
    string titre,
    string auteur,
    int idCategorie,
    int annee,
    int nombreExemplaires)
        {
            using (SqlConnection connexion = GetConnection())
            {
                string requete = @"
            UPDATE Livres
            SET Titre = @Titre,
                Auteur = @Auteur,
                IdCategorie = @IdCategorie,
                Annee = @Annee,
                NombreExemplaires = @Nombre,
                ExemplairesDisponibles = @Nombre
            WHERE ISBN = @ISBN";

                using (SqlCommand commande = new SqlCommand(requete, connexion))
                {
                    commande.Parameters.AddWithValue("@ISBN", isbn);
                    commande.Parameters.AddWithValue("@Titre", titre);
                    commande.Parameters.AddWithValue("@Auteur", auteur);
                    commande.Parameters.AddWithValue("@IdCategorie", idCategorie);
                    commande.Parameters.AddWithValue("@Annee", annee);
                    commande.Parameters.AddWithValue("@Nombre", nombreExemplaires);

                    connexion.Open();
                    commande.ExecuteNonQuery();
                }
            }
        }
        public void AjouterCategorie(string nomCategorie)
        {
            using (SqlConnection connexion = GetConnection())
            {
                string requete = "INSERT INTO Categories (NomCategorie) VALUES (@Nom)";

                using (SqlCommand commande = new SqlCommand(requete, connexion))
                {
                    commande.Parameters.AddWithValue("@Nom", nomCategorie);

                    connexion.Open();
                    commande.ExecuteNonQuery();
                }
            }
        }
        public void SupprimerCategorie(int idCategorie)
        {
            using (SqlConnection connexion = GetConnection())
            {
                string requete = "DELETE FROM Categories WHERE IdCategorie = @Id";

                using (SqlCommand commande = new SqlCommand(requete, connexion))
                {
                    commande.Parameters.AddWithValue("@Id", idCategorie);

                    connexion.Open();
                    commande.ExecuteNonQuery();
                }
            }
        }

    }
}
