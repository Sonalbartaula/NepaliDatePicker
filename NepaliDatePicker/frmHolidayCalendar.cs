using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BSDateLibrary;

namespace NepaliDatePickerTest
{
    public partial class frmHolidayCalendar : Form
    {
        private BsDate currentDate;
        private List<Holiday> monthHolidays;
        private const int DAYS_IN_WEEK = 7;
        private Button[,] dayButtons;

        public frmHolidayCalendar()
        {
            InitializeComponent();
            currentDate = new BsDate(DateTime.Today);

            lstHolidays.DrawMode = DrawMode.OwnerDrawVariable;
            lstHolidays.DrawItem += LstHolidays_DrawItem;
            lstHolidays.MeasureItem += LstHolidays_MeasureItem;

            InitializeCalendar();
            LoadCalendarData();
        }

        #region Holiday List UI

        private void LstHolidays_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            if (e.Index < 0) return;

            string item = lstHolidays.Items[e.Index].ToString();

            if (!item.StartsWith(" ") && !string.IsNullOrWhiteSpace(item))
                e.ItemHeight = 30;
            else if (string.IsNullOrWhiteSpace(item))
                e.ItemHeight = 5;
            else
                e.ItemHeight = 20;
        }

        private void LstHolidays_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();
            string item = lstHolidays.Items[e.Index].ToString();

            Font font;
            Brush brush;

            if (!item.StartsWith(" ") && !string.IsNullOrWhiteSpace(item))
            {
                font = new Font("Arial", 11, FontStyle.Bold);
                brush = Brushes.Red;
            }
            else if (string.IsNullOrWhiteSpace(item))
            {
                return;
            }
            else
            {
                font = new Font("Arial", 9);
                brush = Brushes.Gray;
            }

            e.Graphics.DrawString(item, font, brush, e.Bounds);
            e.DrawFocusRectangle();
        }

        #endregion

        #region Calendar UI

        private void InitializeCalendar()
        {
            dayButtons = new Button[6, DAYS_IN_WEEK];

            int startX = 20;
            int startY = 120;
            int size = 45;
            int gap = 2;

            string[] days = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };

            for (int i = 0; i < DAYS_IN_WEEK; i++)
            {
                Label lbl = new Label
                {
                    Text = days[i],
                    Location = new Point(startX + i * (size + gap), startY - 25),
                    Size = new Size(size, 20),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Arial", 9, FontStyle.Bold)
                };
                Controls.Add(lbl);
            }

            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < DAYS_IN_WEEK; c++)
                {
                    Button btn = new Button
                    {
                        Size = new Size(size, size),
                        Location = new Point(startX + c * (size + gap), startY + r * (size + gap)),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Arial", 10),
                        Cursor = Cursors.Hand
                    };

                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.LightGray;

                    btn.Click += DayButton_Click;
                    btn.MouseEnter += DayButton_MouseEnter;
                    btn.MouseLeave += (s, e) => toolTip1.Hide(this);

                    dayButtons[r, c] = btn;
                    Controls.Add(btn);
                }
            }
        }

        #endregion

        #region Calendar Logic (IMPORTANT)

        private void LoadCalendarData()
        {
            string monthName = BsDate.GetMonthNameByValue(currentDate.Month, false);
            lblMonthYear.Text = $"{monthName} {currentDate.Year}";

           
            int daysInMonth = BsDate.GetDaysInMonth(currentDate.Year, currentDate.Month);

            monthHolidays = GetHolidaysForCurrentMonth();

            BsDate firstDay = new BsDate(currentDate.Year, currentDate.Month, 1);
            DayOfWeek startDay = firstDay.EngDate.DayOfWeek;

            int day = 1;
            bool started = false;

            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < DAYS_IN_WEEK; c++)
                {
                    Button btn = dayButtons[r, c];

                    if (!started && (DayOfWeek)c == startDay)
                        started = true;

                    if (started && day <= daysInMonth)
                    {
                        BsDate date = new BsDate(currentDate.Year, currentDate.Month, day);

                        btn.Text = day.ToString();
                        btn.Tag = date;
                        btn.Visible = true;

                        StyleDayButton(btn, date, (DayOfWeek)c);
                        day++;
                    }
                    else
                    {
                        btn.Text = "";
                        btn.Tag = null;
                        btn.Visible = false;
                    }
                }
            }

            LoadHolidayList();
        }

        private List<Holiday> GetHolidaysForCurrentMonth()
        {
            List<Holiday> list = new List<Holiday>();

            BsDate first = new BsDate(currentDate.Year, currentDate.Month, 1);
            BsDate last = new BsDate(currentDate.Year, currentDate.Month,
                BsDate.GetDaysInMonth(currentDate.Year, currentDate.Month));

            DateTime start = first.EngDate.Date;
            DateTime end = last.EngDate.Date;

            foreach (var h in HolidayManager.GetAllHolidays())
            {
                DateTime hs = DateTime.Parse(h.StartDateAD).Date;
                DateTime he = DateTime.Parse(h.EndDateAD).Date;

                if (hs <= end && he >= start)
                    list.Add(h);
            }

            return list;
        }

        #endregion

        #region Styling & Helpers

        private void StyleDayButton(Button btn, BsDate date, DayOfWeek dow)
        {
            // 🔥 FULL RESET (fixes red border bug)
            btn.BackColor = Color.White;
            btn.ForeColor = Color.Black;
            btn.Font = new Font("Arial", 10);
            btn.FlatAppearance.BorderColor = Color.LightGray;

            BsDate today = new BsDate(DateTime.Today);
            bool isToday = date.Year == today.Year && date.Month == today.Month && date.Day == today.Day;
            bool isHoliday = IsDateInHolidayRange(date);
            bool isSaturday = dow == DayOfWeek.Saturday;

            if (isHoliday)
            {
                btn.BackColor = Color.Red;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Arial", 10, FontStyle.Bold);
                btn.FlatAppearance.BorderColor = Color.Red;
            }
            else if (isToday)
            {
                btn.BackColor = Color.DodgerBlue;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Arial", 10, FontStyle.Bold);
                btn.FlatAppearance.BorderColor = Color.DodgerBlue;
            }
            else if (isSaturday)
            {
                btn.BackColor = Color.Orange;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Arial", 10, FontStyle.Bold);
                btn.FlatAppearance.BorderColor = Color.Orange;
            }
        }

        private bool IsDateInHolidayRange(BsDate date)
        {
            DateTime check = date.EngDate.Date;

            return monthHolidays.Any(h =>
            {
                DateTime s = DateTime.Parse(h.StartDateAD).Date;
                DateTime e = DateTime.Parse(h.EndDateAD).Date;
                return check >= s && check <= e;
            });
        }

        private string GetHolidayNameForDate(BsDate date)
        {
            DateTime check = date.EngDate.Date;

            return monthHolidays
                .FirstOrDefault(h =>
                {
                    DateTime s = DateTime.Parse(h.StartDateAD).Date;
                    DateTime e = DateTime.Parse(h.EndDateAD).Date;
                    return check >= s && check <= e;
                })?.HolidayName;
        }

        private void LoadHolidayList()
        {
            lstHolidays.Items.Clear();

            if (monthHolidays.Count == 0)
            {
                lstHolidays.Items.Add("No holidays this month");
                return;
            }

            foreach (var h in monthHolidays)
            {
                lstHolidays.Items.Add(h.HolidayName);
                lstHolidays.Items.Add($"  {h.StartDateBS}");
                lstHolidays.Items.Add($"  {h.EndDateBS}");
                lstHolidays.Items.Add("");
            }
        }

        #endregion

        #region Events

        private void btnPrevMonth_Click(object sender, EventArgs e)
        {
            int m = currentDate.Month - 1;
            int y = currentDate.Year;

            if (m < 1) { m = 12; y--; }

            currentDate = new BsDate(y, m, 1);
            LoadCalendarData();
        }

        private void btnNextMonth_Click(object sender, EventArgs e)
        {
            int m = currentDate.Month + 1;
            int y = currentDate.Year;

            if (m > 12) { m = 1; y++; }

            currentDate = new BsDate(y, m, 1);
            LoadCalendarData();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            currentDate = new BsDate(DateTime.Today);
            LoadCalendarData();
        }

        private void btnAddHoliday_Click(object sender, EventArgs e)
        {
            new frmHolidaySetup().ShowDialog();
            LoadCalendarData();
        }

        private void DayButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is BsDate date)
            {
                string h = GetHolidayNameForDate(date);

                MessageBox.Show(
                    $"BS: {date.ToString('/')}\nAD: {date.EngDate:yyyy-MM-dd}\n\n" +
                    (h != null ? $"🎉 {h}" : "Working Day"),
                    "Date Info");
            }
        }

        private void DayButton_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is BsDate date)
            {
                string h = GetHolidayNameForDate(date);
                toolTip1.SetToolTip(btn, h != null ? $"{h}\n{date.ToString('/')}" : date.ToString('/'));
            }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print feature coming soon.");
        }

        #endregion
    }
}
