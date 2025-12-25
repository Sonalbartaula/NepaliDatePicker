namespace NepaliDatePickerTest
{
    partial class frmHolidaySetup
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFiscalYear;
        private System.Windows.Forms.ComboBox cmbFiscalYear;
        private System.Windows.Forms.Label lblHolidayName;
        private System.Windows.Forms.TextBox txtHolidayName;
        private System.Windows.Forms.Label lblStartDate;
        private BSDateLibrary.BsDatePicker dtpStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private BSDateLibrary.BsDatePicker dtpEndDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnViewCalendar;
        private System.Windows.Forms.DataGridView dgvHolidays;
        private System.Windows.Forms.Label lblTotalHolidays;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFiscalYear;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHolidayName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStartDateBS;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEndDateBS;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStartDateAD;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEndDateAD;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFiscalYear = new System.Windows.Forms.Label();
            this.cmbFiscalYear = new System.Windows.Forms.ComboBox();
            this.lblHolidayName = new System.Windows.Forms.Label();
            this.txtHolidayName = new System.Windows.Forms.TextBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new BSDateLibrary.BsDatePicker();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpEndDate = new BSDateLibrary.BsDatePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnViewCalendar = new System.Windows.Forms.Button();
            this.dgvHolidays = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFiscalYear = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHolidayName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStartDateBS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEndDateBS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStartDateAD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEndDateAD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotalHolidays = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHolidays)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(300, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Company Holiday Setup";

            // lblFiscalYear
            this.lblFiscalYear.AutoSize = true;
            this.lblFiscalYear.Location = new System.Drawing.Point(30, 70);
            this.lblFiscalYear.Name = "lblFiscalYear";
            this.lblFiscalYear.Size = new System.Drawing.Size(70, 13);
            this.lblFiscalYear.TabIndex = 1;
            this.lblFiscalYear.Text = "Fiscal Year:";

            // cmbFiscalYear
            this.cmbFiscalYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiscalYear.FormattingEnabled = true;
            this.cmbFiscalYear.Location = new System.Drawing.Point(120, 67);
            this.cmbFiscalYear.Name = "cmbFiscalYear";
            this.cmbFiscalYear.Size = new System.Drawing.Size(150, 21);
            this.cmbFiscalYear.TabIndex = 2;
            this.cmbFiscalYear.SelectedIndexChanged += new System.EventHandler(this.cmbFiscalYear_SelectedIndexChanged);

            // lblHolidayName
            this.lblHolidayName.AutoSize = true;
            this.lblHolidayName.Location = new System.Drawing.Point(30, 110);
            this.lblHolidayName.Name = "lblHolidayName";
            this.lblHolidayName.Size = new System.Drawing.Size(85, 13);
            this.lblHolidayName.TabIndex = 3;
            this.lblHolidayName.Text = "Holiday Name:";

            // txtHolidayName
            this.txtHolidayName.Location = new System.Drawing.Point(120, 107);
            this.txtHolidayName.Name = "txtHolidayName";
            this.txtHolidayName.Size = new System.Drawing.Size(250, 20);
            this.txtHolidayName.TabIndex = 4;

            // lblStartDate
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(30, 150);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(63, 13);
            this.lblStartDate.TabIndex = 5;
            this.lblStartDate.Text = "Start Date:";

            // dtpStartDate
            this.dtpStartDate.Location = new System.Drawing.Point(120, 147);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(150, 20);
            this.dtpStartDate.TabIndex = 6;

            // lblEndDate
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new System.Drawing.Point(30, 190);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(58, 13);
            this.lblEndDate.TabIndex = 7;
            this.lblEndDate.Text = "End Date:";

            // dtpEndDate
            this.dtpEndDate.Location = new System.Drawing.Point(120, 187);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(150, 20);
            this.dtpEndDate.TabIndex = 8;

            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(120, 230);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(220, 230);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 30);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // btnDelete
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(320, 230);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 30);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnViewCalendar
            this.btnViewCalendar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnViewCalendar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewCalendar.ForeColor = System.Drawing.Color.White;
            this.btnViewCalendar.Location = new System.Drawing.Point(650, 230);
            this.btnViewCalendar.Name = "btnViewCalendar";
            this.btnViewCalendar.Size = new System.Drawing.Size(120, 30);
            this.btnViewCalendar.TabIndex = 12;
            this.btnViewCalendar.Text = "View Calendar";
            this.btnViewCalendar.UseVisualStyleBackColor = false;
            this.btnViewCalendar.Click += new System.EventHandler(this.btnViewCalendar_Click);

            // dgvHolidays
            this.dgvHolidays.AllowUserToAddRows = false;
            this.dgvHolidays.AllowUserToDeleteRows = false;
            this.dgvHolidays.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHolidays.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHolidays.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colFiscalYear,
            this.colHolidayName,
            this.colStartDateBS,
            this.colEndDateBS,
            this.colStartDateAD,
            this.colEndDateAD});
            this.dgvHolidays.Location = new System.Drawing.Point(30, 280);
            this.dgvHolidays.MultiSelect = false;
            this.dgvHolidays.Name = "dgvHolidays";
            this.dgvHolidays.ReadOnly = true;
            this.dgvHolidays.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHolidays.Size = new System.Drawing.Size(740, 250);
            this.dgvHolidays.TabIndex = 13;
            this.dgvHolidays.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHolidays_CellDoubleClick);

            // colId
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Visible = false;

            // colFiscalYear
            this.colFiscalYear.HeaderText = "Fiscal Year";
            this.colFiscalYear.Name = "colFiscalYear";
            this.colFiscalYear.ReadOnly = true;

            // colHolidayName
            this.colHolidayName.HeaderText = "Holiday Name";
            this.colHolidayName.Name = "colHolidayName";
            this.colHolidayName.ReadOnly = true;

            // colStartDateBS
            this.colStartDateBS.HeaderText = "Start (BS)";
            this.colStartDateBS.Name = "colStartDateBS";
            this.colStartDateBS.ReadOnly = true;

            // colEndDateBS
            this.colEndDateBS.HeaderText = "End (BS)";
            this.colEndDateBS.Name = "colEndDateBS";
            this.colEndDateBS.ReadOnly = true;

            // colStartDateAD
            this.colStartDateAD.HeaderText = "Start (AD)";
            this.colStartDateAD.Name = "colStartDateAD";
            this.colStartDateAD.ReadOnly = true;

            // colEndDateAD
            this.colEndDateAD.HeaderText = "End (AD)";
            this.colEndDateAD.Name = "colEndDateAD";
            this.colEndDateAD.ReadOnly = true;

            // lblTotalHolidays
            this.lblTotalHolidays.AutoSize = true;
            this.lblTotalHolidays.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalHolidays.Location = new System.Drawing.Point(30, 540);
            this.lblTotalHolidays.Name = "lblTotalHolidays";
            this.lblTotalHolidays.Size = new System.Drawing.Size(120, 17);
            this.lblTotalHolidays.TabIndex = 14;
            this.lblTotalHolidays.Text = "Total Holidays: 0";

            // frmHolidaySetup
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 580);
            this.Controls.Add(this.lblTotalHolidays);
            this.Controls.Add(this.dgvHolidays);
            this.Controls.Add(this.btnViewCalendar);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.txtHolidayName);
            this.Controls.Add(this.lblHolidayName);
            this.Controls.Add(this.cmbFiscalYear);
            this.Controls.Add(this.lblFiscalYear);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmHolidaySetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Holiday Setup";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHolidays)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}