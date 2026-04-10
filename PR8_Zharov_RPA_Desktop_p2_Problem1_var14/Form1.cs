using System;
using System.Data;
using System.Windows.Forms;

namespace PR8_Zharov_RPA_Desktop_p2_Problem1_var14
{
    public partial class PR8_Zharov_RPA_Desktop_p2_Problem1_var14 : Form
    {

        private DataTable table;
        private int currentId = 1;

        public PR8_Zharov_RPA_Desktop_p2_Problem1_var14()
        {
            InitializeComponent();
            InitializeTable();
            InitializeComboBoxes();
            UpdateAddButtonState();

            ConfirmButton.Enabled = false;
            AssignButton.Enabled = false;
        }

        private void InitializeTable()
        {
            table = new DataTable();

            table.Columns.Add("ID");
            table.Columns.Add("Passenger");
            table.Columns.Add("Agent");
            table.Columns.Add("Destination");
            table.Columns.Add("Priority");
            table.Columns.Add("Status");

            BookingsDataGridView.DataSource = table;
            BookingsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            BookingsDataGridView.MultiSelect = false;

            foreach (DataGridViewColumn column in BookingsDataGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void InitializeComboBoxes()
        {
            DestinationComboBox.Items.AddRange(new string[] { "Europe", "Asia", "America" });
            PriorityComboBox.Items.AddRange(new string[] { "Low", "Medium", "High" });

            DestinationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            PriorityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            DestinationComboBox.SelectedIndexChanged += (s, e) => UpdateAddButtonState();
            PriorityComboBox.SelectedIndexChanged += (s, e) => UpdateAddButtonState();

            PassengerTextBox.TextChanged += (s, e) => UpdateAddButtonState();
            AgentTextBox.TextChanged += (s, e) => UpdateAddButtonState();
        }

        private void UpdateAddButtonState()
        {
            bool isValid =
                !string.IsNullOrWhiteSpace(PassengerTextBox.Text) &&
                !string.IsNullOrWhiteSpace(AgentTextBox.Text) &&
                DestinationComboBox.SelectedIndex != -1 &&
                PriorityComboBox.SelectedIndex != -1;

            AddButton.Enabled = isValid;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            table.Rows.Add(
                currentId++,
                PassengerTextBox.Text,
                AgentTextBox.Text,
                DestinationComboBox.SelectedItem.ToString(),
                PriorityComboBox.SelectedItem.ToString(),
                "New"
            );

            ClearForm();
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            PassengerTextBox.Clear();
            AgentTextBox.Clear();
            DestinationComboBox.SelectedIndex = -1;
            PriorityComboBox.SelectedIndex = -1;

            UpdateAddButtonState();
        }

        private void BookingsDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActionButtonsState();
        }

        private void UpdateActionButtonsState()
        {
            bool rowSelected = BookingsDataGridView.CurrentRow != null;

            if (!rowSelected)
            {
                ConfirmButton.Enabled = false;
                AssignButton.Enabled = false;
                return;
            }

            AssignButton.Enabled = true;

            string status = BookingsDataGridView.CurrentRow.Cells["Status"].Value?.ToString();

            ConfirmButton.Enabled = status != "Confirmed";
        }

        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            if (BookingsDataGridView.CurrentRow == null) return;

            BookingsDataGridView.CurrentRow.Cells["Status"].Value = "Confirmed";

            UpdateActionButtonsState();
        }

        private void AssignButton_Click(object sender, EventArgs e)
        {
            if (BookingsDataGridView.CurrentRow == null) return;

            if (string.IsNullOrWhiteSpace(AgentTextBox.Text))
            {
                MessageBox.Show("Введите агента!");
                return;
            }

            BookingsDataGridView.CurrentRow.Cells["Agent"].Value = AgentTextBox.Text;
            AgentTextBox.Clear();
        }
    }
}
