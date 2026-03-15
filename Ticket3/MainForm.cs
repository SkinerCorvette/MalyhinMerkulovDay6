using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace day6
{
    public partial class MainForm : Form
    {
        private MySqlDataAdapter dataAdapter;
        private DataTable maintable;
        private BindingSource bindingSource = new BindingSource();
        public MainForm()
        {
            InitializeComponent();
            LoadMainData();
            LoadSortOptions();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void LoadMainData()
        {
            try
            {
                DB db = new DB();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Clients";
                    dataAdapter = new MySqlDataAdapter(query, conn);
                    maintable = new DataTable();
                    dataAdapter.Fill(maintable);
                    bindingSource.DataSource = maintable;
                    dataGridViewClient.DataSource = bindingSource;
                    dataGridViewClient.Columns[0].Visible = false;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка подлючения к базе данных или выполнении запроса" + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Общая ошибка" + ex.Message);
            }
        }
        private async void AddBtn_Click(object sender, EventArgs e)
        {
            DB db = new DB();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            db.OpenConnection();
            MySqlCommand commandAdd = new MySqlCommand("INSERT INTO Clients (Surname, Name, Last, `Number`)" + "VALUES (@Sur, @N, @L, @Num);", db.GetConnection());
            commandAdd.Parameters.AddWithValue("@Sur", textBoxAddSurname.Text);
            commandAdd.Parameters.AddWithValue("@N", textBoxAddName.Text);
            commandAdd.Parameters.AddWithValue("L", textBoxAddLast.Text);
            commandAdd.Parameters.AddWithValue("Num", textBoxAddNumber.Text);
            if (string.IsNullOrWhiteSpace(textBoxAddSurname.Text) || string.IsNullOrWhiteSpace(textBoxAddName.Text) || string.IsNullOrWhiteSpace(textBoxAddLast.Text) || string.IsNullOrWhiteSpace(textBoxAddNumber.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int rowAffected = await commandAdd.ExecuteNonQueryAsync();
            if (rowAffected > 0)
            {
                MessageBox.Show("Клиент успешно добавлен!");
                LoadMainData();
            }
            else
            {
                MessageBox.Show("Ошибка при добавлении");
                db.CloseConnection();
            }
        }
        private void dataGridViewClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBoxRdctSurname.Text = dataGridViewClient.CurrentRow.Cells[1].Value.ToString();
            textBoxRdctName.Text = dataGridViewClient.CurrentRow.Cells[2].Value.ToString();
            textBoxRdctLast.Text = dataGridViewClient.CurrentRow.Cells[3].Value.ToString();
            textBoxRdctNumber.Text = dataGridViewClient.CurrentRow.Cells[4].Value.ToString();
        }
        private void EditBtn_Click(object sender, EventArgs e)
        {
            DB db = new DB();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            db.OpenConnection();
            MySqlCommand commandEdit = new MySqlCommand("UPDATE Clients SET Surname = @Sur, Name = @N, Last = @L, `Number` = @Num WHERE idClients = @id", db.GetConnection());
            commandEdit.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridViewClient.CurrentRow.Cells[0].Value));
            commandEdit.Parameters.AddWithValue("@Sur", textBoxRdctSurname.Text);
            commandEdit.Parameters.AddWithValue("@N", textBoxRdctName.Text);
            commandEdit.Parameters.AddWithValue("@L", textBoxRdctLast.Text);
            commandEdit.Parameters.AddWithValue("@Num", textBoxRdctNumber.Text);
            if (string.IsNullOrWhiteSpace(textBoxRdctSurname.Text) || string.IsNullOrWhiteSpace(textBoxRdctName.Text) || string.IsNullOrWhiteSpace(textBoxRdctLast.Text) || string.IsNullOrWhiteSpace(textBoxRdctNumber.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int rowAffected = commandEdit.ExecuteNonQuery();
            if (rowAffected > 0)
            {
                MessageBox.Show("Клиент отредактирован");
                LoadMainData();
            }
            else
            {
                MessageBox.Show("Ошибка при редактировании");
                db.CloseConnection();
            }
        }
        private void DelBtn_Click(object sender, EventArgs e)
        {
            DB db = new DB();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            db.OpenConnection();
            MySqlCommand commandDel = new MySqlCommand("DELETE FROM Clients WHERE idClients = @id;", db.GetConnection());
            commandDel.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridViewClient.CurrentRow.Cells[0].Value));
            int rowAffected = commandDel.ExecuteNonQuery();
            if (rowAffected > 0)
            {
                MessageBox.Show("Клиент удалён");
                LoadMainData();
            }
            else
            {
                MessageBox.Show("Ошибка при удалении");
                db.CloseConnection();
            }
        }
        private void LoadSortOptions()
        {
            comboBoxSort.Items.Add("По умолчанию");
            comboBoxSort.Items.Add("Фамилия (а-я)");
            comboBoxSort.Items.Add("Фамилия (я-а)");
            comboBoxSort.Items.Add("Имя (а-я)");
            comboBoxSort.Items.Add("Имя (я-а)");
            comboBoxSort.Items.Add("Отчество (а-я)");
            comboBoxSort.Items.Add("Отчество (я-а)");
            comboBoxSort.SelectedIndex = 0;
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sortOption = comboBoxSort.SelectedItem.ToString();
            switch (sortOption)
            {
                case "По умолчанию":
                    bindingSource.Sort = "";
                    break;
                case "Фамилия (а-я)":
                    bindingSource.Sort = "Surname ASC";
                    break;
                case "Фамилия (я-а)":
                    bindingSource.Sort = "Surname DESC";
                    break;
                case "Имя (а-я)":
                    bindingSource.Sort = "Name ASC";
                    break;
                case "Имя (я-а)":
                    bindingSource.Sort = "Name DESC";
                    break;
                case "Отчество (а-я)":
                    bindingSource.Sort = "Last ASC";
                    break;
                case "Отчество (я-а)":
                    bindingSource.Sort = "Last DESC";
                    break;

            }
        }
    }
}
