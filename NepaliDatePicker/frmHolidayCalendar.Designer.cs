namespace NepaliDatePickerTest
{
    partial class frmHolidayCalendar
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMonthYear;
        private System.Windows.Forms.Button btnPrevMonth;
        private System.Windows.Forms.Button btnNextMonth;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Button btnAddHoliday;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Panel pnlLegend;
        private System.Windows.Forms.Label lblLegendTitle;
        private System.Windows.Forms.Label lblTodayLegend;
        private System.Windows.Forms.Label lblHolidayLegend;
        private System.Windows.Forms.Label lblWeekendLegend;
        private System.Windows.Forms.Panel pnlToday;
        private System.Windows.Forms.Panel pnlHoliday;
        private System.Windows.Forms.Panel pnlWeekend;
        private System.Windows.Forms.GroupBox grpHolidays;
        private System.Windows.Forms.ListBox lstHolidays;
        private System.Windows.Forms.ToolTip toolTip1;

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
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMonthYear = new System.Windows.Forms.Label();
            this.btnPrevMonth = new System.Windows.Forms.Button();
            this.btnNextMonth = new System.Windows.Forms.Button();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnAddHoliday = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.pnlLegend = new System.Windows.Forms.Panel();
            this.lblLegendTitle = new System.Windows.Forms.Label();
            this.pnlToday = new System.Windows.Forms.Panel();
            this.lblTodayLegend = new System.Windows.Forms.Label();
            this.pnlHoliday = new System.Windows.Forms.Panel();
            this.lblHolidayLegend = new System.Windows.Forms.Label();
            this.pnlWeekend = new System.Windows.Forms.Panel();
            this.lblWeekendLegend = new System.Windows.Forms.Label();
            this.grpHolidays = new System.Windows.Forms.GroupBox();
            this.lstHolidays = new System.Windows.Forms.ListBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.pnlLegend.SuspendLayout();
            this.grpHolidays.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(100, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Holiday Calendar";

            // lblMonthYear
            this.lblMonthYear.AutoSize = true;
            this.lblMonthYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblMonthYear.Location = new System.Drawing.Point(130, 60);
            this.lblMonthYear.Name = "lblMonthYear";
            this.lblMonthYear.Size = new System.Drawing.Size(150, 24);
            this.lblMonthYear.TabIndex = 1;
            this.lblMonthYear.Text = "Ashwin 2082";

            // btnPrevMonth
            this.btnPrevMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnPrevMonth.Location = new System.Drawing.Point(20, 55);
            this.btnPrevMonth.Name = "btnPrevMonth";
            this.btnPrevMonth.Size = new System.Drawing.Size(40, 35);
            this.btnPrevMonth.TabIndex = 2;
            this.btnPrevMonth.Text = "◀";
            this.btnPrevMonth.UseVisualStyleBackColor = true;
            this.btnPrevMonth.Click += new System.EventHandler(this.btnPrevMonth_Click);

            // btnNextMonth
            this.btnNextMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnNextMonth.Location = new System.Drawing.Point(300, 55);
            this.btnNextMonth.Name = "btnNextMonth";
            this.btnNextMonth.Size = new System.Drawing.Size(40, 35);
            this.btnNextMonth.TabIndex = 3;
            this.btnNextMonth.Text = "▶";
            this.btnNextMonth.UseVisualStyleBackColor = true;
            this.btnNextMonth.Click += new System.EventHandler(this.btnNextMonth_Click);

            // btnToday
            this.btnToday.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.btnToday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToday.ForeColor = System.Drawing.Color.White;
            this.btnToday.Location = new System.Drawing.Point(360, 55);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(70, 35);
            this.btnToday.TabIndex = 4;
            this.btnToday.Text = "Today";
            this.btnToday.UseVisualStyleBackColor = false;
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);

            // btnAddHoliday
            this.btnAddHoliday.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnAddHoliday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddHoliday.ForeColor = System.Drawing.Color.White;
            this.btnAddHoliday.Location = new System.Drawing.Point(450, 20);
            this.btnAddHoliday.Name = "btnAddHoliday";
            this.btnAddHoliday.Size = new System.Drawing.Size(80, 30);
            this.btnAddHoliday.TabIndex = 5;
            this.btnAddHoliday.Text = "Add";
            this.btnAddHoliday.UseVisualStyleBackColor = false;
            this.btnAddHoliday.Click += new System.EventHandler(this.btnAddHoliday_Click);

            // btnPrint
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(103, 58, 183);
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(540, 20);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(80, 30);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);

            // pnlLegend
            this.pnlLegend.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLegend.Controls.Add(this.lblWeekendLegend);
            this.pnlLegend.Controls.Add(this.pnlWeekend);
            this.pnlLegend.Controls.Add(this.lblHolidayLegend);
            this.pnlLegend.Controls.Add(this.pnlHoliday);
            this.pnlLegend.Controls.Add(this.lblTodayLegend);
            this.pnlLegend.Controls.Add(this.pnlToday);
            this.pnlLegend.Controls.Add(this.lblLegendTitle);
            this.pnlLegend.Location = new System.Drawing.Point(20, 410);
            this.pnlLegend.Name = "pnlLegend";
            this.pnlLegend.Size = new System.Drawing.Size(330, 100);
            this.pnlLegend.TabIndex = 7;

            // lblLegendTitle
            this.lblLegendTitle.AutoSize = true;
            this.lblLegendTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblLegendTitle.Location = new System.Drawing.Point(10, 10);
            this.lblLegendTitle.Name = "lblLegendTitle";
            this.lblLegendTitle.Size = new System.Drawing.Size(60, 17);
            this.lblLegendTitle.TabIndex = 0;
            this.lblLegendTitle.Text = "Legend";

            // pnlToday
            this.pnlToday.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.pnlToday.Location = new System.Drawing.Point(20, 40);
            this.pnlToday.Name = "pnlToday";
            this.pnlToday.Size = new System.Drawing.Size(20, 20);
            this.pnlToday.TabIndex = 1;

            // lblTodayLegend
            this.lblTodayLegend.AutoSize = true;
            this.lblTodayLegend.Location = new System.Drawing.Point(45, 43);
            this.lblTodayLegend.Name = "lblTodayLegend";
            this.lblTodayLegend.Size = new System.Drawing.Size(40, 13);
            this.lblTodayLegend.TabIndex = 2;
            this.lblTodayLegend.Text = "Today";

            // pnlHoliday
            this.pnlHoliday.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.pnlHoliday.Location = new System.Drawing.Point(120, 40);
            this.pnlHoliday.Name = "pnlHoliday";
            this.pnlHoliday.Size = new System.Drawing.Size(20, 20);
            this.pnlHoliday.TabIndex = 3;

            // lblHolidayLegend
            this.lblHolidayLegend.AutoSize = true;
            this.lblHolidayLegend.Location = new System.Drawing.Point(145, 43);
            this.lblHolidayLegend.Name = "lblHolidayLegend";
            this.lblHolidayLegend.Size = new System.Drawing.Size(45, 13);
            this.lblHolidayLegend.TabIndex = 4;
            this.lblHolidayLegend.Text = "Holiday";

            // pnlWeekend
            this.pnlWeekend.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.pnlWeekend.Location = new System.Drawing.Point(220, 40);
            this.pnlWeekend.Name = "pnlWeekend";
            this.pnlWeekend.Size = new System.Drawing.Size(20, 20);
            this.pnlWeekend.TabIndex = 5;

            // lblWeekendLegend
            this.lblWeekendLegend.AutoSize = true;
            this.lblWeekendLegend.Location = new System.Drawing.Point(245, 43);
            this.lblWeekendLegend.Name = "lblWeekendLegend";
            this.lblWeekendLegend.Size = new System.Drawing.Size(55, 13);
            this.lblWeekendLegend.TabIndex = 6;
            this.lblWeekendLegend.Text = "Weekend";

            // grpHolidays
            this.grpHolidays.Controls.Add(this.lstHolidays);
            this.grpHolidays.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.grpHolidays.Location = new System.Drawing.Point(360, 120);
            this.grpHolidays.Name = "grpHolidays";
            this.grpHolidays.Size = new System.Drawing.Size(300, 390);
            this.grpHolidays.TabIndex = 8;
            this.grpHolidays.TabStop = false;
            this.grpHolidays.Text = "Public Holidays";

            // lstHolidays
            this.lstHolidays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstHolidays.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lstHolidays.FormattingEnabled = true;
            this.lstHolidays.ItemHeight = 16;
            this.lstHolidays.Location = new System.Drawing.Point(15, 30);
            this.lstHolidays.Name = "lstHolidays";
            this.lstHolidays.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstHolidays.Size = new System.Drawing.Size(270, 345);
            this.lstHolidays.TabIndex = 0;

            // toolTip1
            this.toolTip1.AutoPopDelay = 5000;
            this.toolTip1.InitialDelay = 500;
            this.toolTip1.ReshowDelay = 100;

            // frmHolidayCalendar
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 530);
            this.Controls.Add(this.grpHolidays);
            this.Controls.Add(this.pnlLegend);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnAddHoliday);
            this.Controls.Add(this.btnToday);
            this.Controls.Add(this.btnNextMonth);
            this.Controls.Add(this.btnPrevMonth);
            this.Controls.Add(this.lblMonthYear);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmHolidayCalendar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Holiday Calendar - Nepali Date";
            this.pnlLegend.ResumeLayout(false);
            this.pnlLegend.PerformLayout();
            this.grpHolidays.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}