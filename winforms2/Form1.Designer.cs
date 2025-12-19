namespace winforms2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            comboBox4 = new ComboBox();
            buttonRegister = new Button();
            labelPrice = new Label();
            mainRichTextBox = new RichTextBox();
            secondaryPictureBox = new PictureBox();
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            textBoxDelete = new TextBox();
            buttonDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)secondaryPictureBox).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 33);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 83);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(126, 25);
            label2.TabIndex = 1;
            label2.Text = "Enrollment No";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 183);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(56, 25);
            label3.TabIndex = 2;
            label3.Text = "Sport";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 133);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(69, 25);
            label4.TabIndex = 3;
            label4.Text = "Gender";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(29, 283);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(118, 25);
            label6.TabIndex = 4;
            label6.Text = "Payment Plan";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(29, 233);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(86, 25);
            label7.TabIndex = 5;
            label7.Text = "Time Slot";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(186, 33);
            textBox1.Margin = new Padding(4, 5, 4, 5);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(213, 31);
            textBox1.TabIndex = 6;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(186, 83);
            textBox2.Margin = new Padding(4, 5, 4, 5);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(213, 31);
            textBox2.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.Location = new Point(186, 133);
            comboBox1.Margin = new Padding(4, 5, 4, 5);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(213, 33);
            comboBox1.TabIndex = 8;
            // 
            // comboBox2
            // 
            comboBox2.Location = new Point(186, 183);
            comboBox2.Margin = new Padding(4, 5, 4, 5);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(213, 33);
            comboBox2.TabIndex = 9;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBox3
            // 
            comboBox3.Location = new Point(186, 233);
            comboBox3.Margin = new Padding(4, 5, 4, 5);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(213, 33);
            comboBox3.TabIndex = 10;
            // 
            // comboBox4
            // 
            comboBox4.Location = new Point(186, 283);
            comboBox4.Margin = new Padding(4, 5, 4, 5);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(213, 33);
            comboBox4.TabIndex = 11;
            comboBox4.SelectedIndexChanged += comboBox4_SelectedIndexChanged;
            // 
            // buttonRegister
            // 
            buttonRegister.Location = new Point(29, 350);
            buttonRegister.Margin = new Padding(4, 5, 4, 5);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(371, 50);
            buttonRegister.TabIndex = 12;
            buttonRegister.Text = "Register";
            buttonRegister.Click += buttonRegister_Click;
            // 
            // labelPrice
            // 
            labelPrice.AutoSize = true;
            labelPrice.Location = new Point(29, 417);
            labelPrice.Margin = new Padding(4, 0, 4, 0);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new Size(92, 25);
            labelPrice.TabIndex = 13;
            labelPrice.Text = "Price: Rs 0";
            // 
            // mainRichTextBox
            // 
            mainRichTextBox.Location = new Point(29, 467);
            mainRichTextBox.Margin = new Padding(4, 5, 4, 5);
            mainRichTextBox.Name = "mainRichTextBox";
            mainRichTextBox.Size = new Size(1227, 247);
            mainRichTextBox.TabIndex = 14;
            mainRichTextBox.Text = "";
            // 
            // secondaryPictureBox
            // 
            secondaryPictureBox.BackColor = Color.WhiteSmoke;
            secondaryPictureBox.Location = new Point(429, 33);
            secondaryPictureBox.Margin = new Padding(4, 5, 4, 5);
            secondaryPictureBox.Name = "secondaryPictureBox";
            secondaryPictureBox.Size = new Size(371, 383);
            secondaryPictureBox.TabIndex = 15;
            secondaryPictureBox.TabStop = false;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(829, 33);
            textBoxSearch.Margin = new Padding(4, 5, 4, 5);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(213, 31);
            textBoxSearch.TabIndex = 16;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(1057, 33);
            buttonSearch.Margin = new Padding(4, 5, 4, 5);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(143, 38);
            buttonSearch.TabIndex = 17;
            buttonSearch.Text = "Search";
            buttonSearch.Click += buttonSearch_Click;
            // 
            // textBoxDelete
            // 
            textBoxDelete.Location = new Point(829, 100);
            textBoxDelete.Margin = new Padding(4, 5, 4, 5);
            textBoxDelete.Name = "textBoxDelete";
            textBoxDelete.Size = new Size(213, 31);
            textBoxDelete.TabIndex = 18;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(1057, 100);
            buttonDelete.Margin = new Padding(4, 5, 4, 5);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(143, 38);
            buttonDelete.TabIndex = 19;
            buttonDelete.Text = "Delete";
            buttonDelete.Click += buttonDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1286, 750);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(textBox1);
            Controls.Add(textBox2);
            Controls.Add(comboBox1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox3);
            Controls.Add(comboBox4);
            Controls.Add(buttonRegister);
            Controls.Add(labelPrice);
            Controls.Add(mainRichTextBox);
            Controls.Add(secondaryPictureBox);
            Controls.Add(textBoxSearch);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxDelete);
            Controls.Add(buttonDelete);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Sports Registration System";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)secondaryPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1, label2, label3, label4, label6, label7;
        private TextBox textBox1, textBox2;
        private ComboBox comboBox1, comboBox2, comboBox3, comboBox4;
        private Button buttonRegister;
        private Label labelPrice;
        private RichTextBox mainRichTextBox;
        private PictureBox secondaryPictureBox;

        private TextBox textBoxSearch, textBoxDelete;
        private Button buttonSearch, buttonDelete;
    }
}
