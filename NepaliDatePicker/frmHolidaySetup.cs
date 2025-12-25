using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BSDateLibrary;

namespace NepaliDatePickerTest
{
    public partial class frmHolidaySetup : Form
    {
        private int editingHolidayId = -1; // -1 means adding new, > 0 means editing

        public frmHolidaySetup()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            try
            {
                // Initialize database
                DatabaseHelper.InitializeDatabase();

                // Populate fiscal year dropdown
                PopulateFiscalYears();

                // Load existing holidays
                LoadHolidays();

                // Set default dates to today
                dtpStartDate.Value = new BsDate(DateTime.Today);
                dtpEndDate.Value = new BsDate(DateTime.Today);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing form: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateFiscalYears()
        {
            // Add fiscal years from 2075/76 to 2090/91
            cmbFiscalYear.Items.Clear();

            for (int year = 2075; year <= 2090; year++)
            {
                cmbFiscalYear.Items.Add($"{year}/{(year + 1) % 100:00}");
            }

            // Set current fiscal year as default
            int currentNepaliYear = new BsDate(DateTime.Today).Year;
            int currentMonth = new BsDate(DateTime.Today).Month;

            // Fiscal year starts from Shrawan (month 4)
            string currentFiscalYear;
            if (currentMonth >= 4) // Shrawan onwards
            {
                currentFiscalYear = $"{currentNepaliYear}/{(currentNepaliYear + 1) % 100:00}";
            }
            else // Before Shrawan
            {
                currentFiscalYear = $"{currentNepaliYear - 1}/{currentNepaliYear % 100:00}";
            }

            if (cmbFiscalYear.Items.Contains(currentFiscalYear))
            {
                cmbFiscalYear.SelectedItem = currentFiscalYear;
            }
            else
            {
                cmbFiscalYear.SelectedIndex = 0;
            }
        }

        private void LoadHolidays()
        {
            try
            {
                string selectedFiscalYear = cmbFiscalYear.SelectedItem?.ToString();

                List<Holiday> holidays;
                if (string.IsNullOrEmpty(selectedFiscalYear))
                {
                    holidays = HolidayManager.GetAllHolidays();
                }
                else
                {
                    holidays = HolidayManager.GetHolidaysByFiscalYear(selectedFiscalYear);
                }

                // Clear and populate DataGridView
                dgvHolidays.Rows.Clear();

                foreach (var holiday in holidays)
                {
                    dgvHolidays.Rows.Add(
                        holiday.Id,
                        holiday.FiscalYear,
                        holiday.HolidayName,
                        holiday.StartDateBS,
                        holiday.EndDateBS,
                        holiday.StartDateAD,
                        holiday.EndDateAD
                    );
                }

                lblTotalHolidays.Text = $"Total Holidays: {holidays.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading holidays: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtHolidayName.Text))
                {
                    MessageBox.Show("Please enter holiday name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHolidayName.Focus();
                    return;
                }

                if (cmbFiscalYear.SelectedItem == null)
                {
                    MessageBox.Show("Please select fiscal year.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbFiscalYear.Focus();
                    return;
                }

                // Check if end date is after start date
                if (dtpEndDate.Value.EngDate < dtpStartDate.Value.EngDate)
                {
                    MessageBox.Show("End date must be after or equal to start date.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string fiscalYear = cmbFiscalYear.SelectedItem.ToString();
                string holidayName = txtHolidayName.Text.Trim();
                BsDate startDate = dtpStartDate.Value;
                BsDate endDate = dtpEndDate.Value;

                bool success;

                if (editingHolidayId > 0)
                {
                    // Update existing holiday
                    success = HolidayManager.UpdateHoliday(editingHolidayId, fiscalYear,
                        holidayName, startDate, endDate);

                    if (success)
                    {
                        MessageBox.Show("Holiday updated successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    // Add new holiday
                    success = HolidayManager.AddHoliday(fiscalYear, holidayName,
                        startDate, endDate);

                    if (success)
                    {
                        MessageBox.Show("Holiday added successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                if (success)
                {
                    ClearForm();
                    LoadHolidays();
                }
                else
                {
                    MessageBox.Show("Failed to save holiday.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving holiday: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtHolidayName.Clear();
            dtpStartDate.Value = new BsDate(DateTime.Today);
            dtpEndDate.Value = new BsDate(DateTime.Today);
            editingHolidayId = -1;
            btnSave.Text = "Save";
            txtHolidayName.Focus();
        }

        private void cmbFiscalYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHolidays();
        }

        private void dgvHolidays_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Get selected holiday data
                    DataGridViewRow row = dgvHolidays.Rows[e.RowIndex];

                    editingHolidayId = Convert.ToInt32(row.Cells["colId"].Value);
                    cmbFiscalYear.SelectedItem = row.Cells["colFiscalYear"].Value.ToString();
                    txtHolidayName.Text = row.Cells["colHolidayName"].Value.ToString();

                    // Parse BS dates
                    string startDateBS = row.Cells["colStartDateBS"].Value.ToString();
                    string endDateBS = row.Cells["colEndDateBS"].Value.ToString();

                    dtpStartDate.Value = new BsDate(startDateBS);
                    dtpEndDate.Value = new BsDate(endDateBS);

                    btnSave.Text = "Update";
                    txtHolidayName.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading holiday for edit: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvHolidays.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a holiday to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int selectedId = Convert.ToInt32(
                    dgvHolidays.SelectedRows[0].Cells["colId"].Value);

                string holidayName = dgvHolidays.SelectedRows[0]
                    .Cells["colHolidayName"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete '{holidayName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bool success = HolidayManager.DeleteHoliday(selectedId);

                    if (success)
                    {
                        MessageBox.Show("Holiday deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadHolidays();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete holiday.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting holiday: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewCalendar_Click(object sender, EventArgs e)
        {
            try
            {
                frmHolidayCalendar calendarForm = new frmHolidayCalendar();
                calendarForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening calendar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}