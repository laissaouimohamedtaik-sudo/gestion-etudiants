using System.Data;
using MySqlConnector;

namespace GestionEtudiants;

internal sealed class EtudiantRepository
{
    private readonly string connexion = Environment.GetEnvironmentVariable("STUDENTS_DB")
        ?? "Server=localhost;Port=3306;Database=gestion_etudiants;User ID=root;Password=;";

    public DataTable Lister(string recherche)
    {
        using var db = new MySqlConnection(connexion);
        db.Open();
        using var cmd = new MySqlCommand(
            "SELECT id, nom, email, filiere FROM etudiants WHERE nom LIKE @q OR email LIKE @q OR filiere LIKE @q ORDER BY nom, id", db);
        cmd.Parameters.AddWithValue("@q", "%" + recherche + "%");
        using var reader = cmd.ExecuteReader();
        var resultat = new DataTable();
        resultat.Load(reader);
        return resultat;
    }

    private int Executer(string sql, params (string cle, object valeur)[] valeurs)
    {
        using var db = new MySqlConnection(connexion);
        db.Open();
        using var cmd = new MySqlCommand(sql, db);
        foreach (var (cle, valeur) in valeurs) cmd.Parameters.AddWithValue(cle, valeur);
        return cmd.ExecuteNonQuery();
    }

    public int Ajouter(string nom, string email, string filiere) => Executer(
        "INSERT INTO etudiants(nom,email,filiere) VALUES(@n,@e,@f)", ("@n",nom),("@e",email),("@f",filiere));
    public int Modifier(int id, string nom, string email, string filiere) => Executer(
        "UPDATE etudiants SET nom=@n,email=@e,filiere=@f WHERE id=@id", ("@n",nom),("@e",email),("@f",filiere),("@id",id));
    public int Supprimer(int id) => Executer("DELETE FROM etudiants WHERE id=@id", ("@id",id));
}
