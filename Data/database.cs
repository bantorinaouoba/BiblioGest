
using Microsoft.Data.SqlClient;
using System.Data;

namespace BiblioGest.Data
{
    public class Database
    {
        private readonly string connectionString =
            @"Server=.\SQLEXPRESS;Database=BiblioGest;Trusted_Connection=True;TrustServerCertificate=True;";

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
        public DataTable RechercherLivres(string recherche)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = GetConnection())
            {
                string requete = @"
            SELECT ISBN, Titre, AUTEUR, IdCategorie,
                   ANNEEPublication, NombreExemplaires,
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
                   AnneePublication, NombreExemplaires,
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
            (ISBN, Titre, Auteur, IdCategorie, AnneePublication,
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
                AnneePublication = @Annee,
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
