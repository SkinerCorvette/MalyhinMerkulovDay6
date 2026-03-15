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

namespace day6
{
    public partial class Auth : Form
    {
        public Auth()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void EnterBtn_Click(object sender, EventArgs e)
        {
            string LoginUser = logField.Text;
            string PasswordUser = passField.Text;
            if(string.IsNullOrWhiteSpace(logField.Text))
            {
                MessageBox.Show("Введите логин", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            if(string.IsNullOrWhiteSpace(passField.Text))
            {
                MessageBox.Show("Введите пароль", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            DB db =new DB();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            MySqlCommand commandAuth = new MySqlCommand("SELECT * FROM `Sellers` WHERE `Login` = @log AND `Password` = @pas", db.GetConnection());
            commandAuth.Parameters.Add("@log", MySqlDbType.VarChar).Value = LoginUser;
            commandAuth.Parameters.Add("@pas", MySqlDbType.VarChar).Value = PasswordUser;
            adapter.SelectCommand = commandAuth;
            adapter.Fill(table);
            if (table.Rows.Count == 1)
            {
                MessageBox.Show("Успешно вошли в систему");
                this.Hide();
                MainForm main = new MainForm();
                main.Show();
            }
            else
            {
                MessageBox.Show("Введён неправильный логин или пароль");
                logField.Clear();
                passField.Clear();
            }
        }
    }
}
