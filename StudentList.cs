using MySqlX.XDevAPI.Relational;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CRUD_APP
{
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
        }

        private void StudentList_Load(object sender, EventArgs e)
        {
            LoadStudents();

            cmbCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cmbSection.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });

            //Optional:no selection by default
            cmbCourse.SelectedIndex = -1;
            cmbSection.SelectedIndex = -1;
        }
        private void LoadStudents()
        {
            string search = txtSearch.Text.Trim();

            //Create a new database connection using the simplified DBConnect class
            DBConnect db = new DBConnect();
            try
            {
                //Open the connection to my SQL
                db.Open();

                //SQL query to select all columns from the students table
                string query = @"SELECT id, firstname, lastname, course, section, age FROM students WHERE firstname LIKE @search OR lastname LIKE @search OR section LIKE @search";

                //Create a command to execute the SQL query
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //Add wildcards for partial search
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                //DataAdapater is useed to fill a DataTable with the query results
                MySql.Data.MySqlClient.MySqlDataAdapter adapter = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);

                System.Data.DataTable table = new System.Data.DataTable();

                //Fill the DataTable with data from the database
                adapter.Fill(table);

                //Bind the DataTable to the DataGridView to display data
                dgvStudents.DataSource = table;

                //Change column headers to be more readable
                dgvStudents.Columns["id"].HeaderText = "Student ID";
                dgvStudents.Columns["firstname"].HeaderText = "First Name";
                dgvStudents.Columns["lastname"].HeaderText = "Last Name";
                dgvStudents.Columns["course"].HeaderText = "Course";
                dgvStudents.Columns["section"].HeaderText = "Section";
                dgvStudents.Columns["age"].HeaderText = "Age";

                //Dispose command and adapter to free resources
                adapter.Dispose();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally { db.Close(); }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                //Transfer values to controls
                txtID.Text = row.Cells["id"].Value.ToString();
                txtFirstName.Text = row.Cells["firstname"].Value.ToString();
                txtLastName.Text = row.Cells["lastname"].Value.ToString();
                cmbCourse.Text = row.Cells["course"].Value.ToString();
                cmbSection.Text = row.Cells["section"].Value.ToString();
                txtAge.Text = row.Cells["age"].Value.ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Declare inputs
            string firstname = txtFirstName.Text.Trim();
            string lastname = txtLastName.Text.Trim();
            string course = cmbCourse.SelectedItem.ToString();
            string section = cmbSection.SelectedItem.ToString();
            int age;
            int ID;

            //Validate ID
            if (!int.TryParse(txtID.Text.Trim(), out ID))
            {
                MessageBox.Show("Please Click Record to Update");
                return;
            }
            //Validate inputs
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter a valid age");
                return;
            }

            //Call connecting string
            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = @"UPDATE students SET firstname=@firstname, lastname=@lastname, section=@section, course=@course, age=@age, WHERE id=@id";

                //Create the command
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection))
                {
                    //Add parameters
                    cmd.Parameters.AddWithValue("@id", txtID.Text);
                    cmd.Parameters.AddWithValue("@firstname", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@lastname", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@course", cmbCourse.Text);
                    cmd.Parameters.AddWithValue("@section", cmbSection.Text);
                    cmd.Parameters.AddWithValue("@age", txtAge.Text);

                    //Execute the command
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    MessageBox.Show("Record Updated Successfully!");

                    //Clear all fields after UPDATE
                    txtID.Clear();
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    cmbCourse.SelectedIndex = -1;
                    cmbSection.SelectedIndex = -1;
                    txtAge.Clear();

                    LoadStudents();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //DELETE BUTTON
            int ID;

            //Validate ID
            if (!int.TryParse(txtID.Text, out ID))
            {
                MessageBox.Show("Please select a student first.");
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                return;
            }

            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                //SQL Delete command
                string query = "DELETE FROM students WHERE id=@id";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@ID", ID);

                //Execute delete
                cmd.ExecuteNonQuery();

                cmd.Dispose();

                MessageBox.Show("Student deleted successfuly!");

                //Refresh DataGridView
                //Clear all fields after UPDATE
                txtID.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                cmbCourse.SelectedIndex = -1;
                cmbSection.SelectedIndex = -1;
                txtAge.Clear();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
