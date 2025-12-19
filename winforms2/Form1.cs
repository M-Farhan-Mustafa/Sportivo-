using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;



namespace winforms2
{
    struct Details
    {
        public string Name;
        public string EnrollmentNo;
        public string Gender;
        public string Sport;
        public string TimeSlot;
        public string PaymentPlan;
        public int Price;
        public string RegDate;
        public string ValidTill;
    }

    public partial class Form1 : Form
    {
        List<Details> allMembers = new List<Details>();
        int currentPrice = 0;
        string filePath = "members.json";


        public Form1()
        {
            InitializeComponent();
            FillComboBoxes();
            SetupTooltips();
            SetupHoverEffects();
            this.FormClosing += Form1_FormClosing;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackgroundImage = Properties.Resources.background;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // Load data from file if exists
            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    string[] lines = System.IO.File.ReadAllLines(filePath);
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split(',');
                        if (parts.Length == 9)
                        {
                            Details d = new Details
                            {
                                Name = parts[0],
                                EnrollmentNo = parts[1],
                                Gender = parts[2],
                                Sport = parts[3],
                                TimeSlot = parts[4],
                                PaymentPlan = parts[5],
                                Price = int.Parse(parts[6]),
                                RegDate = parts[7],
                                ValidTill = parts[8]
                            };
                            allMembers.Add(d);
                        }
                    }
                    UpdateDisplay();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(filePath))
                {
                    foreach (var member in allMembers)
                    {
                        sw.WriteLine($"{member.Name},{member.EnrollmentNo},{member.Gender},{member.Sport},{member.TimeSlot},{member.PaymentPlan},{member.Price},{member.RegDate},{member.ValidTill}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message);
            }
        }



        private void FillComboBoxes()
        {
            comboBox1.Items.AddRange(new string[] { "Male", "Female" });
            comboBox2.Items.AddRange(new string[] { "Gym", "Badminton", "Swimming", "Table Tennis" });
            comboBox3.Items.AddRange(new string[] { "Morning", "Afternoon", "Evening" });
            comboBox4.Items.AddRange(new string[] { "Daily", "Monthly", "Yearly" });

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox4.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void SetupTooltips()
        {
            ToolTip tip = new ToolTip();
            tip.SetToolTip(textBox1, "Enter full name");
            tip.SetToolTip(textBox2, "Enter enrollment number");
            tip.SetToolTip(comboBox1, "Select gender");
            tip.SetToolTip(comboBox2, "Select sport");
            tip.SetToolTip(comboBox3, "Select time slot");
            tip.SetToolTip(comboBox4, "Select payment plan: Daily, Monthly, Yearly");
            tip.SetToolTip(buttonRegister, "Click to register member");
            tip.SetToolTip(buttonSearch, "Search member by ID");
            tip.SetToolTip(buttonDelete, "Delete member by ID");
        }

        private void SetupHoverEffects()
        {
            buttonRegister.MouseEnter += (s, e) => buttonRegister.BackColor = Color.LightSkyBlue;
            buttonRegister.MouseLeave += (s, e) => buttonRegister.BackColor = Color.White;

            buttonSearch.MouseEnter += (s, e) => buttonSearch.BackColor = Color.LightSkyBlue;
            buttonSearch.MouseLeave += (s, e) => buttonSearch.BackColor = Color.White;

            buttonDelete.MouseEnter += (s, e) => buttonDelete.BackColor = Color.OrangeRed;
            buttonDelete.MouseLeave += (s, e) => buttonDelete.BackColor = Color.White;
        }

        private void UpdatePrice()
        {
            currentPrice = 0;
            switch (comboBox2.Text)
            {
                case "Gym":
                    currentPrice = comboBox4.Text == "Daily" ? 200 : comboBox4.Text == "Monthly" ? 3000 : 32000;
                    secondaryPictureBox.Image = Properties.Resources.gym;
                    break;
                case "Badminton":
                    currentPrice = comboBox4.Text == "Daily" ? 100 : comboBox4.Text == "Monthly" ? 1500 : 16000;
                    secondaryPictureBox.Image = Properties.Resources.badminton;
                    break;
                case "Swimming":
                    currentPrice = comboBox4.Text == "Daily" ? 75 : comboBox4.Text == "Monthly" ? 1200 : 12000;
                    secondaryPictureBox.Image = Properties.Resources.swimming;
                    break;
                case "Table Tennis":
                    currentPrice = comboBox4.Text == "Daily" ? 125 : comboBox4.Text == "Monthly" ? 2750 : 25000;
                    secondaryPictureBox.Image = Properties.Resources.tabletennis;
                    break;
            }

            secondaryPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;

            labelPrice.Text = "Price: Rs " + currentPrice;
        }

        private string GetValidTill()
        {
            DateTime today = DateTime.Today;
            if (comboBox4.Text == "Daily") return today.ToShortDateString();
            if (comboBox4.Text == "Monthly")
            {
                int m = today.Month + 1;
                int y = today.Year;
                if (m > 12) { m = 1; y++; }
                return new DateTime(y, m, today.Day).ToShortDateString();
            }
            return new DateTime(today.Year + 1, today.Month, today.Day).ToShortDateString();
        }

        private void RegisterMember()
        {
            Details d;
            d.Name = textBox1.Text;
            d.EnrollmentNo = textBox2.Text;
            d.Gender = comboBox1.Text;
            d.Sport = comboBox2.Text;
            d.TimeSlot = comboBox3.Text;
            d.PaymentPlan = comboBox4.Text;
            d.Price = currentPrice;
            d.RegDate = DateTime.Today.ToShortDateString();
            d.ValidTill = GetValidTill();

            allMembers.Add(d);
        }
        private void SaveDataToFile()
        {
            try
            {
                string json = JsonSerializer.Serialize(allMembers, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message);
            }
        }

        private void LoadDataFromFile()
        {
            try
            {
                if (!File.Exists(filePath)) return;

                string json = File.ReadAllText(filePath);
                allMembers = JsonSerializer.Deserialize<List<Details>>(json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }



        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            labelPrice.Text = "Price: Rs 0";
            secondaryPictureBox.Image = null;
            textBox1.Focus();
        }

        private void UpdateDisplay()
        {
            mainRichTextBox.Clear();
            mainRichTextBox.SelectionFont = new Font("Consolas", 10, FontStyle.Bold);
            mainRichTextBox.SelectionColor = Color.DarkBlue;
            mainRichTextBox.AppendText("NAME\tID\tSPORT\tPLAN\tPRICE\tDATE\tVALID TILL\n");
            mainRichTextBox.AppendText("---------------------------------------------------------------\n");

            int totalRevenue = 0;
            foreach (Details d in allMembers)
            {
                totalRevenue += d.Price;
                mainRichTextBox.AppendText($"{d.Name}\t{d.EnrollmentNo}\t{d.Sport}\t{d.PaymentPlan}\tRs {d.Price}\t{d.RegDate}\t{d.ValidTill}\n");
            }

            mainRichTextBox.AppendText($"\nTOTAL MEMBERS: {allMembers.Count}");
            mainRichTextBox.AppendText($"\nTOTAL REVENUE: Rs {totalRevenue}");
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) ||
                comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1 ||
                comboBox3.SelectedIndex == -1 || comboBox4.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            if (allMembers.Exists(m => m.EnrollmentNo == textBox2.Text))
            {
                MessageBox.Show("Enrollment already exists");
                return;
            }

            RegisterMember();
            UpdateDisplay();
            ClearInputs();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) => UpdatePrice();
        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e) => UpdatePrice();

        // Search
        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string id = textBoxSearch.Text.Trim();
            if (string.IsNullOrEmpty(id)) { MessageBox.Show("Enter Enrollment No"); return; }

            var member = allMembers.Find(m => m.EnrollmentNo == id);
            if (member.Name == null) { MessageBox.Show("Member not found"); return; }

            mainRichTextBox.Clear();
            mainRichTextBox.AppendText($"Name: {member.Name}\nID: {member.EnrollmentNo}\nGender: {member.Gender}\nSport: {member.Sport}\nTime Slot: {member.TimeSlot}\nPlan: {member.PaymentPlan}\nPrice: Rs {member.Price}\nRegistered: {member.RegDate}\nValid Till: {member.ValidTill}");
        }

        // Delete
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            string id = textBoxDelete.Text.Trim();
            if (string.IsNullOrEmpty(id)) { MessageBox.Show("Enter Enrollment No"); return; }

            int index = allMembers.FindIndex(m => m.EnrollmentNo == id);
            if (index == -1) { MessageBox.Show("Member not found"); return; }

            allMembers.RemoveAt(index);
            UpdateDisplay();
            MessageBox.Show("Member deleted successfully");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
