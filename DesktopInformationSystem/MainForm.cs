using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace DesktopInformationSystem
{
    public partial class MainForm : Form
    {
        // MVC ARCHITECTURE: The View (this form) never talks to the database directly. 
        // It delegates all data operations to this DataController instance.
        private DataController controller = new DataController();

        // Tracks the currently selected user from the DataGridView in order to perform Update or Delete operations. 
        // -1 acts as a flag indicating that no row is currently selected.
        private int selectedUserId = -1;

        public MainForm()
        {
            InitializeComponent();
            SetupUI(); // Initialize interface settings as soon as the form loads
        }

        // UI MANAGEMENT & INITIALIZATION
        private void SetupUI()
        {
            // Populate the dropdown menus with predefined roles to prevent user typing errors
            cmbRole.Items.AddRange(new string[] { "Teacher", "Admin", "Student" });
            cmbViewGroup.Items.AddRange(new string[] { "All", "Teacher", "Admin", "Student" });

            // Wire up event handlers: These tell the UI to listen for specific user actions
            cmbRole.SelectedIndexChanged += CmbRole_SelectedIndexChanged;
            cmbViewGroup.SelectedIndexChanged += CmbViewGroup_SelectedIndexChanged;
            btnAdd.Click += BtnAdd_Click;
            btnViewAll.Click += BtnViewAll_Click;

            // Ensure a clean state by hiding role-specific inputs until a role is actually selected
            HideAllSpecialFields();
        }

        // GRID FORMATTING & DATA PROJECTION        
        private void BindGrid(List<Person> users)
        {
            // DATA PROJECTION (LINQ): The DataGridView cannot natively display properties from derived classes (like Teacher's Salary).
            // We use LINQ to flatten the polymorphic objects into a single, unified anonymous data structure in order to display them cleanly.
            var displayData = users.Select(p => new
            {
                Id = p.Id, // Kept in the background to serve as the reference key for Edit/Delete actions
                Name = p.Name,
                Telephone = p.Telephone,
                Email = p.Email,
                Role = p.Role,
                // Use pattern matching to extract derived properties. If the property doesn't apply, show a dash ("-").
                Salary = (p is Teacher t) ? t.Salary.ToString("C") : (p is Admin a) ? a.Salary.ToString("C") : "-",
                Subject_1 = (p is Teacher t1) ? t1.Subject1 : (p is Student s1) ? s1.Subject1 : "-",
                Subject_2 = (p is Teacher t2) ? t2.Subject2 : (p is Student s2) ? s2.Subject2 : "-",
                Subject_3 = (p is Student s3) ? s3.Subject3 : "-",
                FullTime = (p is Admin a2) ? (a2.IsFullTime ? "Yes" : "No") : "-",
                Hours = (p is Admin a3) ? a3.WorkingHours.ToString() : "-"
            }).ToList();

            // Reset the data source to force the grid to refresh with the new data
            dgvRecords.DataSource = null;
            dgvRecords.DataSource = displayData;

            // Hide the database ID column to keep the UI clean, as the user does not need to see it
            if (dgvRecords.Columns["Id"] != null)
            {
                dgvRecords.Columns["Id"].Visible = false;
            }

            // Automatically expand columns to fit their widest content, creating a horizontal scrollbar if necessary
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void CmbViewGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Safety check: Do nothing if the user somehow cleared the selection
            if (cmbViewGroup.SelectedItem == null) return;

            string selectedGroup = cmbViewGroup.SelectedItem.ToString();

            // Route the request to the appropriate controller method based on the selected filter
            if (selectedGroup == "All")
            {
                BindGrid(controller.GetAllUsers());
            }
            else
            {
                BindGrid(controller.GetUsersByRole(selectedGroup));
            }
        }

        // DYNAMIC INTERFACE LOGIC
        private void HideAllSpecialFields()
        {
            // Helper method to reset the UI canvas before showing role-specific fields
            txtSalary.Visible = false;
            txtSubject1.Visible = false;
            txtSubject2.Visible = false;
            txtSubject3.Visible = false;
            txtWorkingHours.Visible = false;
            chkboxFullTime.Visible = false;
        }

        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideAllSpecialFields(); // Clear previous fields to prevent data entry overlap
            if (cmbRole.SelectedItem == null)
            {
                return;
            }
            string selectedRole = cmbRole.SelectedItem.ToString();

            // Dynamically reveal only the specific input controls required for the newly selected Role
            if (selectedRole == "Teacher")
            {
                txtSalary.Visible = true;
                txtSubject1.Visible = true;
                txtSubject2.Visible = true;
            }
            else if (selectedRole == "Admin")
            {
                txtSalary.Visible = true;
                txtWorkingHours.Visible = true;
                chkboxFullTime.Visible = true;
            }
            else if (selectedRole == "Student")
            {
                txtSubject1.Visible = true;
                txtSubject2.Visible = true;
                txtSubject3.Visible = true;
            }
        }

        // CRUD OPERATION EVENT HANDLERS (Create, Read, Update, Delete)
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Validation: Ensure a role is chosen so the system knows which class to instantiate
            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please select a role first!");
                return;
            }

            // Extract base information shared by all Person types
            string role = cmbRole.SelectedItem.ToString();
            string name = txtName.Text;
            string phone = txtTelephone.Text;
            string email = txtEmail.Text;

            Person newUser = null;

            // Polymorphic Instantiation: Parse role-specific textboxes and build the correct derived object
            if (role == "Teacher")
            {
                double.TryParse(txtSalary.Text, out double salary); // Safely converts text to numbers to prevent crashes
                newUser = new Teacher(name, phone, email, salary, txtSubject1.Text, txtSubject2.Text);
            }
            else if (role == "Admin")
            {
                double.TryParse(txtSalary.Text, out double salary);
                int.TryParse(txtWorkingHours.Text, out int hours);
                newUser = new Admin(name, phone, email, salary, chkboxFullTime.Checked, hours);
            }
            else if (role == "Student")
            {
                newUser = new Student(name, phone, email, txtSubject1.Text, txtSubject2.Text, txtSubject3.Text);
            }

            // Delegate the actual database insertion to the Controller
            controller.AddUser(newUser);
            MessageBox.Show($"{role} added successfully!");

            // Clear input fields to prepare the form for the next user entry
            txtName.Clear(); txtTelephone.Clear(); txtEmail.Clear();
            cmbRole.SelectedItem = null;
            HideAllSpecialFields();
            cmbRole.Enabled = true;
        }

        private void BtnViewAll_Click(object sender, EventArgs e)
        {
            // Fetches the complete list from the controller and passes it to our formatting method
            BindGrid(controller.GetAllUsers());
        }

        // This method triggers whenever a user clicks a cell inside the DataGridView
        private void dgvRecords_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure the user clicked a valid data row, not the column headers (-1)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRecords.Rows[e.RowIndex];

                // 1. Extract the hidden database ID to keep track of exactly which user we are editing
                selectedUserId = Convert.ToInt32(row.Cells["Id"].Value);

                // 2. Query the controller to retrieve the full, unflattened Object from memory using LINQ
                List<Person> allUsers = controller.GetAllUsers();
                Person selectedPerson = allUsers.FirstOrDefault(u => u.Id == selectedUserId);

                if (selectedPerson != null)
                {
                    // Lock the role dropdown to enforce strict OOP immutability
                    cmbRole.Enabled = false;

                    // 3. Populate the base textboxes with the retrieved object's data
                    txtName.Text = selectedPerson.Name;
                    txtTelephone.Text = selectedPerson.Telephone;
                    txtEmail.Text = selectedPerson.Email;

                    // Changing the selected item here automatically triggers CmbRole_SelectedIndexChanged,
                    // which handles the dynamic hiding/showing of the special fields for us.
                    cmbRole.SelectedItem = selectedPerson.Role;

                    // 4. Use pattern matching to extract and populate the role-specific fields
                    if (selectedPerson is Teacher t)
                    {
                        txtSalary.Text = t.Salary.ToString();
                        txtSubject1.Text = t.Subject1;
                        txtSubject2.Text = t.Subject2;
                    }
                    else if (selectedPerson is Admin a)
                    {
                        txtSalary.Text = a.Salary.ToString();
                        txtWorkingHours.Text = a.WorkingHours.ToString();
                        chkboxFullTime.Checked = a.IsFullTime;
                    }
                    else if (selectedPerson is Student s)
                    {
                        txtSubject1.Text = s.Subject1;
                        txtSubject2.Text = s.Subject2;
                        txtSubject3.Text = s.Subject3;
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Validation: Prevent accidental clicks when no user is loaded
            if (selectedUserId == -1)
            {
                MessageBox.Show("Please select a record from the list to delete.");
                return;
            }

            // Safety prompt: Force user confirmation before executing a permanent database deletion
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                // Pass the tracked ID to the controller for removal
                controller.DeleteUser(selectedUserId);
                MessageBox.Show("User deleted.");

                // Programmatically click the 'View All' button to refresh the grid display
                btnViewAll.PerformClick();

                // Reset the tracker so the system knows the row is gone
                selectedUserId = -1;
            }
            cmbRole.Enabled = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Validation: Ensure a user is actively selected for editing
            if (selectedUserId == -1)
            {
                MessageBox.Show("Please select a record from the list to edit.");
                return;
            }

            string role = cmbRole.SelectedItem.ToString();
            Person updatedUser = null;

            // Re-package the newly edited text back into a fresh Object
            if (role == "Teacher")
            {
                double.TryParse(txtSalary.Text, out double salary);
                updatedUser = new Teacher(txtName.Text, txtTelephone.Text, txtEmail.Text, salary, txtSubject1.Text, txtSubject2.Text);
            }
            else if (role == "Admin")
            {
                double.TryParse(txtSalary.Text, out double salary);
                int.TryParse(txtWorkingHours.Text, out int hours);
                updatedUser = new Admin(txtName.Text, txtTelephone.Text, txtEmail.Text, salary, chkboxFullTime.Checked, hours);
            }
            else if (role == "Student")
            {
                updatedUser = new Student(txtName.Text, txtTelephone.Text, txtEmail.Text, txtSubject1.Text, txtSubject2.Text, txtSubject3.Text);
            }

            // CRITICAL: Attach the original, tracked ID to the new object. 
            // This is how the Controller knows which specific row in the database to overwrite.
            updatedUser.Id = selectedUserId;

            // Delegate the update command to the Controller
            controller.UpdateUser(updatedUser);
            MessageBox.Show("User updated successfully!");

            btnViewAll.PerformClick(); // Refresh the grid to show the edited data
            selectedUserId = -1; // Reset the tracker
            cmbRole.Enabled = true;
        }
    }
}
