using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace Ado.Net_SQLite_Example
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase(); // Create table if not exists
            
       
        }

        private void RefreshList()
        {
            listView1.Items.Clear();
            foreach (var p in DatabaseHelper.GetAllPersons())
            {
                var item = new ListViewItem(p.Id.ToString());
                item.SubItems.Add(p.Name);
                item.SubItems.Add(p.Age.ToString());
                listView1.Items.Add(item);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

      

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = textBoxName.Text.Trim();
                if (name == "")
                {
                    MessageBox.Show("Please enter a name.");
                    return;
                }

                if (!int.TryParse(textBoxAge.Text, out int age))
                {
                    MessageBox.Show("Age must be a number.");
                    return;
                }

                var person = new Person(name, age);
                DatabaseHelper.InsertPerson(person);
                textBoxName.Clear();
                textBoxAge.Clear();
                RefreshList();
                statusDB.Text = "Added new person successfully.";
                statusDB.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding person: " + ex.Message);
            }
        }

        private void refreshList_Click(object sender, EventArgs e)
        {
            statusDB.ForeColor = Color.Red;
            statusDB.Text = "Refreshing...";
            RefreshList();
            statusDB.ForeColor = Color.Green;
            statusDB.Text = "List refreshed.";
        }
    }
}
