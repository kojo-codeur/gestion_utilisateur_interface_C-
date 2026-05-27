using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace Gestion_utilisateur
{
    public partial class Form1 : Form
    {

        private string connectionString = "server=localhost;user=root;password=;database=GestionEtudiants;";
        private MySqlConnection connection;
        private DataTable dataTable;

        private DataTable toutesLesDonnees;


        public Form1()
        {
            InitializeComponent();
            connection = new MySqlConnection(connectionString);
            dataGridView1.CellClick += dataGridView1_CellClick;


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ActualiserDataGridView();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.CellClick += dataGridView1_CellClick;
            textBoxRecherce.TextChanged += textBoxRecherce_TextChanged;
        }



        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string query = "SELECT nom, postnom, age, adresse, telephone, sexe FROM etudiant";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.AutoGenerateColumns = false;

                dataGridView1.Columns.Clear();

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "GridNom", HeaderText = "NOM", DataPropertyName = "nom" });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "GridPostnom", HeaderText = "POST NOM", DataPropertyName = "postnom" });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "GridAge", HeaderText = "AGE", DataPropertyName = "age" });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "GridAdresse", HeaderText = "ADRESSE", DataPropertyName = "adresse" });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "GridTelephone", HeaderText = "TELEPHONE", DataPropertyName = "telephone" });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "GridSexe", HeaderText = "SEXE", DataPropertyName = "sexe" });

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement : " + ex.Message);
            }

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBoxNom.Text = row.Cells["GridNom"].Value?.ToString();
                textBoxPostnom.Text = row.Cells["GridPostnom"].Value?.ToString();
                textBoxAge.Text = row.Cells["GridAge"].Value?.ToString();
                textBoxAdresse.Text = row.Cells["GridAdresse"].Value?.ToString();
                textBoxTelephone.Text = row.Cells["GridTelephone"].Value?.ToString();
                string sexe = row.Cells["GridSexe"].Value?.ToString();
                radioButtonHomme.Checked = (sexe == "HOMME");
                radioButtonFemme.Checked = (sexe == "FEMME");
            }
        }

        private void buttonAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxNom.Text))
            {
                MessageBox.Show("Le nom est obligatoire.");
                return;
            }

            string sexe = radioButtonHomme.Checked ? "HOMME" : (radioButtonFemme.Checked ? "FEMME" : "");
            string query = "INSERT INTO etudiant (nom, postnom, age, adresse, telephone, sexe) VALUES (@nom, @postnom, @age, @adresse, @telephone, @sexe)";

            try
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@nom", textBoxNom.Text.Trim());
                cmd.Parameters.AddWithValue("@postnom", textBoxPostnom.Text.Trim());
                cmd.Parameters.AddWithValue("@age", string.IsNullOrEmpty(textBoxAge.Text) ? (object)DBNull.Value : int.Parse(textBoxAge.Text));
                cmd.Parameters.AddWithValue("@adresse", textBoxAdresse.Text.Trim());
                cmd.Parameters.AddWithValue("@telephone", textBoxTelephone.Text.Trim());
                cmd.Parameters.AddWithValue("@sexe", sexe);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Étudiant ajouté avec succès.");
                ActualiserDataGridView();
                ViderChamps();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
        }


        private void buttonActualiser_Click(object sender, EventArgs e)
        {
            ActualiserDataGridView();
            ViderChamps();
            textBoxRecherce.Clear();
        }


        private void buttonRecherche_Click(object sender, EventArgs e)
        {
            string recherche = textBoxRecherce.Text.Trim();
            if (string.IsNullOrEmpty(recherche))
            {
                ActualiserDataGridView();
                return;
            }

            string query = "SELECT nom, postnom, age, adresse, telephone, sexe FROM etudiant WHERE nom LIKE @recherche OR postnom LIKE @recherche";
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@recherche", "%" + recherche + "%");
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex) 
            { 
                MessageBox.Show("Erreur recherche : " + ex.Message); 
            }
        }

        private void buttonSupprimer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un étudiant à supprimer.");
                return;
            }

            string nom = dataGridView1.CurrentRow.Cells["GridNom"].Value?.ToString();
            string postnom = dataGridView1.CurrentRow.Cells["GridPostnom"].Value?.ToString();

            DialogResult result = MessageBox.Show($"Supprimer {nom} {postnom} ?", "Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM etudiant WHERE nom=@nom AND postnom=@postnom";
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@nom", nom);
                    cmd.Parameters.AddWithValue("@postnom", postnom);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Étudiant supprimé.");
                    ActualiserDataGridView();
                    ViderChamps();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la suppression : " + ex.Message);
                }
                finally
                {
                    if (connection.State == ConnectionState.Open) connection.Close();
                }
            }
        }

        private void buttonModifier_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un étudiant à modifier.");
                return;
            }

            string nomOriginal = dataGridView1.CurrentRow.Cells[0].Value?.ToString();
            string postnomOriginal = dataGridView1.CurrentRow.Cells[1].Value?.ToString();

            if (string.IsNullOrWhiteSpace(nomOriginal))
            {
                MessageBox.Show("L'étudiant sélectionné n'a pas de nom valide.");
                return;
            }

            string sexe = radioButtonHomme.Checked ? "HOMME" : (radioButtonFemme.Checked ? "FEMME" : "");

            string query = @"UPDATE etudiant SET nom = @nom,postnom = @postnom,                age = @age, 
                         adresse = @adresse, telephone = @telephone, 
                         sexe = @sexe WHERE nom = @nom_original AND postnom = @postnom_original";

            try
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@nom", textBoxNom.Text.Trim());
                cmd.Parameters.AddWithValue("@postnom", textBoxPostnom.Text.Trim());
                cmd.Parameters.AddWithValue("@age", string.IsNullOrEmpty(textBoxAge.Text) ? (object)DBNull.Value : int.Parse(textBoxAge.Text));
                cmd.Parameters.AddWithValue("@adresse", textBoxAdresse.Text.Trim());
                cmd.Parameters.AddWithValue("@telephone", textBoxTelephone.Text.Trim());
                cmd.Parameters.AddWithValue("@sexe", sexe);

                cmd.Parameters.AddWithValue("@nom_original", nomOriginal);
                cmd.Parameters.AddWithValue("@postnom_original", postnomOriginal);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Étudiant modifié avec succès.");
                    ActualiserDataGridView();
                    ViderChamps();            
                }
                else
                {
                    MessageBox.Show("Aucun étudiant trouvé avec ces critères. La modification a échoué.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        private void textBoxRecherce_TextChanged(object sender, EventArgs e)
        {
            if (toutesLesDonnees == null) return;
            string filtre = textBoxRecherce.Text.Trim();
            if (string.IsNullOrEmpty(filtre))
                toutesLesDonnees.DefaultView.RowFilter = "";
            else
                toutesLesDonnees.DefaultView.RowFilter = $"nom LIKE '%{filtre}%' OR postnom LIKE '%{filtre}%' OR telephone LIKE '%{filtre}%'";
        }

        private void ActualiserDataGridView()
        {
            try
            {
                string query = "SELECT nom, postnom, age, adresse, telephone, sexe FROM etudiant";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message);
            }
        }

        private void ViderChamps()
        {
            textBoxNom.Clear();
            textBoxPostnom.Clear();
            textBoxAge.Clear();
            textBoxAdresse.Clear();
            textBoxTelephone.Clear();
            radioButtonHomme.Checked = false;
            radioButtonFemme.Checked = false;
        }

    }
}
