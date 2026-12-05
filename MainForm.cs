using System.Drawing;
using System.Net.Mail;
using System.Windows.Forms;
using MySqlConnector;

namespace GestionEtudiants;

internal sealed class MainForm : Form
{
    private readonly EtudiantRepository repo = new();
    private readonly TextBox nom = new() { MaxLength = 100 };
    private readonly TextBox email = new() { MaxLength = 150 };
    private readonly TextBox filiere = new() { MaxLength = 80 };
    private readonly TextBox recherche = new() { PlaceholderText = "Rechercher par nom, email ou filière..." };
    private readonly DataGridView tableau = new();
    private readonly Label statut = new() { AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private int? idSelectionne;
    private bool actualisation;
    private readonly Button modifier = Bouton("Modifier", "#2563EB");
    private readonly Button supprimer = Bouton("Supprimer", "#B91C1C");

    private static Color Couleur(string hex) => ColorTranslator.FromHtml(hex);
    private static Button Bouton(string texte, string fond) => new()
    {
        Text = texte, AutoSize = false, Size = new Size(120, 40), MinimumSize = new Size(110, 40),
        FlatStyle = FlatStyle.Flat, BackColor = Couleur(fond), ForeColor = Color.White,
        Margin = new Padding(0, 3, 10, 3), Cursor = Cursors.Hand,
        UseVisualStyleBackColor = false
    };

    public MainForm()
    {
        Text = "Gestion des étudiants | V3 - Design corrigé";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 630);
        MinimumSize = new Size(790, 520);
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Couleur("#F1F5F9");
        var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(16) };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 114));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 154));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        Controls.Add(page);

        var entete = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            BackColor = Couleur("#173354"), Margin = new Padding(0,0,0,12), Padding = new Padding(18,8,18,8) };
        entete.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        entete.RowStyles.Add(new RowStyle(SizeType.Percent, 62));
        entete.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
        entete.Controls.Add(new Label { Text = "Gestion des étudiants — V3", ForeColor = Color.White,
            Font = new Font("Segoe UI", 20, FontStyle.Bold), Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0) }, 0, 0);
        entete.Controls.Add(new Label { Text = "Application Desktop  •  C# Windows Forms / MySQL",
            ForeColor = Couleur("#CBD5E1"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0) }, 0, 1);
        page.Controls.Add(entete, 0, 0);

        var fiche = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 3, BackColor = Color.White, Padding = new Padding(14,10,14,10), Margin = new Padding(0,0,0,8) };
        fiche.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        fiche.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        fiche.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27));
        fiche.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        fiche.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        fiche.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Champ(fiche, "Nom complet", nom, 0);
        Champ(fiche, "Email", email, 1);
        Champ(fiche, "Filière", filiere, 2);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = new Padding(0), Padding = new Padding(0,4,0,0) };
        var ajouter = Bouton("Ajouter", "#15803D");
        var nouveau = Bouton("Nouveau", "#64748B");
        actions.Controls.AddRange(new Control[] { ajouter, modifier, supprimer, nouveau });
        fiche.Controls.Add(actions, 0, 2); fiche.SetColumnSpan(actions, 3);
        page.Controls.Add(fiche, 0, 1);

        var barre = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Padding = new Padding(0,6,0,5), Margin = new Padding(0) };
        barre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        barre.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142));
        barre.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142));
        recherche.Dock = DockStyle.Fill; recherche.Margin = new Padding(0,5,10,0);
        var chercher = Bouton("Rechercher", "#2563EB");
        var actualiser = Bouton("Actualiser", "#475569");
        barre.Controls.Add(recherche,0,0); barre.Controls.Add(chercher,1,0); barre.Controls.Add(actualiser,2,0);
        page.Controls.Add(barre,0,2);

        tableau.Dock = DockStyle.Fill;
        tableau.BackgroundColor = Color.White; tableau.BorderStyle = BorderStyle.None;
        tableau.ReadOnly = true; tableau.AllowUserToAddRows = false; tableau.AllowUserToDeleteRows = false;
        tableau.MultiSelect = false; tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tableau.RowHeadersVisible = false; tableau.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tableau.RowTemplate.Height = 32; tableau.ColumnHeadersHeight = 34;
        tableau.EnableHeadersVisualStyles = false;
        tableau.ColumnHeadersDefaultCellStyle.BackColor = Couleur("#DCE5F0");
        tableau.ColumnHeadersDefaultCellStyle.ForeColor = Couleur("#173354");
        tableau.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        tableau.AlternatingRowsDefaultCellStyle.BackColor = Couleur("#F1F5F9");
        tableau.DefaultCellStyle.SelectionBackColor = Couleur("#DBEAFE");
        tableau.DefaultCellStyle.SelectionForeColor = Couleur("#173354");
        tableau.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tableau.GridColor = Couleur("#E2E8F0");
        page.Controls.Add(tableau, 0, 3); page.Controls.Add(statut, 0, 4);
        ajouter.Click += (_, _) => Enregistrer(false);
        modifier.Click += (_, _) => Enregistrer(true);
        supprimer.Click += (_, _) => Supprimer();
        nouveau.Click += (_, _) => Vider();
        chercher.Click += (_, _) => Charger();
        actualiser.Click += (_, _) => { recherche.Clear(); Charger(); };
        recherche.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Charger(); } };
        tableau.CellClick += (_, e) => { if (e.RowIndex >= 0) Selectionner(); };
        tableau.SelectionChanged += (_, _) => { if (!actualisation) Selectionner(); };
        Shown += (_, _) => Charger();
        modifier.EnabledChanged += (_, _) => modifier.BackColor = Couleur(modifier.Enabled ? "#2563EB" : "#E2E8F0");
        supprimer.EnabledChanged += (_, _) => supprimer.BackColor = Couleur(supprimer.Enabled ? "#B91C1C" : "#E2E8F0");
        modifier.Enabled = supprimer.Enabled = false;
    }

    private static void Champ(TableLayoutPanel panel, string titre, TextBox champ, int col)
    {
        panel.Controls.Add(new Label { Text = titre, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Couleur("#334155") }, col, 0);
        champ.Dock = DockStyle.Fill; champ.Margin = new Padding(0,0,12,3);
        panel.Controls.Add(champ,col,1);
    }

    private void Message(string texte, bool erreur = false)
    {
        statut.Text = texte; statut.ForeColor = Couleur(erreur ? "#B91C1C" : "#166534");
    }

    private void Erreur(Exception e)
    {
        string texte = e is MySqlException { Number: 1062 } ? "Cet email existe déjà." : e.Message;
        Message(texte, true);
        MessageBox.Show(this, texte, "Erreur — vérifiez MySQL / les données", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void Charger(string? confirmation = null)
    {
        actualisation = true;
        try
        {
            var donnees = repo.Lister(recherche.Text.Trim());
            tableau.DataSource = donnees;
            tableau.Columns["id"].HeaderText = "ID"; tableau.Columns["id"].FillWeight = 15;
            tableau.Columns["nom"].HeaderText = "Nom complet"; tableau.Columns["nom"].FillWeight = 95;
            tableau.Columns["email"].HeaderText = "Email"; tableau.Columns["email"].FillWeight = 135;
            tableau.Columns["filiere"].HeaderText = "Filière"; tableau.Columns["filiere"].FillWeight = 70;
            Vider();
            Message((confirmation is null ? "" : confirmation + "  •  ") + $"{donnees.Rows.Count} étudiant(s) affiché(s)");
        }
        catch (MySqlException e) { Erreur(e); }
        finally { actualisation = false; }
    }

    private void Selectionner()
    {
        if (actualisation || tableau.SelectedRows.Count == 0) return;
        var ligne = tableau.SelectedRows[0];
        if (ligne.Cells["id"].Value is null) return;
        idSelectionne = Convert.ToInt32(ligne.Cells["id"].Value);
        nom.Text = Convert.ToString(ligne.Cells["nom"].Value) ?? "";
        email.Text = Convert.ToString(ligne.Cells["email"].Value) ?? "";
        filiere.Text = Convert.ToString(ligne.Cells["filiere"].Value) ?? "";
        modifier.Enabled = supprimer.Enabled = true;
    }

    private void Vider()
    {
        idSelectionne = null; tableau.ClearSelection(); tableau.CurrentCell = null;
        nom.Clear(); email.Clear(); filiere.Clear(); modifier.Enabled = supprimer.Enabled = false; nom.Focus();
    }

    private void Enregistrer(bool modification)
    {
        var n = nom.Text.Trim(); var e = email.Text.Trim(); var f = filiere.Text.Trim();
        if (n.Length == 0 || f.Length == 0 || !MailAddress.TryCreate(e, out var adresse) || adresse.Address != e)
        { MessageBox.Show(this, "Renseignez le nom, la filière et un email valide.", "Champs obligatoires"); return; }
        if (modification && !idSelectionne.HasValue) return;
        try
        {
            int lignes = modification ? repo.Modifier(idSelectionne!.Value,n,e,f) : repo.Ajouter(n,e,f);
            recherche.Clear();
            Charger(lignes == 0 ? "Aucune ligne modifiée" : modification ? "Étudiant modifié" : "Étudiant ajouté");
        }
        catch (MySqlException ex) { Erreur(ex); }
    }

    private void Supprimer()
    {
        if (!idSelectionne.HasValue) return;
        if (MessageBox.Show(this, $"Supprimer l'étudiant {nom.Text} ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        try { int lignes = repo.Supprimer(idSelectionne.Value); Charger(lignes > 0 ? "Étudiant supprimé" : "Étudiant introuvable"); }
        catch (MySqlException ex) { Erreur(ex); }
    }
}
