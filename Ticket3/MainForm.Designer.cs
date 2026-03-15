namespace day6
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridViewClient = new System.Windows.Forms.DataGridView();
            this.comboBoxSort = new System.Windows.Forms.ComboBox();
            this.DelBtn = new System.Windows.Forms.Button();
            this.textBoxAddSurname = new System.Windows.Forms.TextBox();
            this.textBoxAddName = new System.Windows.Forms.TextBox();
            this.textBoxAddLast = new System.Windows.Forms.TextBox();
            this.textBoxAddNumber = new System.Windows.Forms.TextBox();
            this.textBoxRdctNumber = new System.Windows.Forms.TextBox();
            this.textBoxRdctLast = new System.Windows.Forms.TextBox();
            this.textBoxRdctName = new System.Windows.Forms.TextBox();
            this.textBoxRdctSurname = new System.Windows.Forms.TextBox();
            this.AddBtn = new System.Windows.Forms.Button();
            this.RdctBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClient)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.button1.Location = new System.Drawing.Point(900, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(27, 29);
            this.button1.TabIndex = 1;
            this.button1.Text = "x";
            this.button1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridViewClient
            // 
            this.dataGridViewClient.AllowUserToAddRows = false;
            this.dataGridViewClient.AllowUserToDeleteRows = false;
            this.dataGridViewClient.AllowUserToResizeRows = false;
            this.dataGridViewClient.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewClient.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewClient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewClient.Location = new System.Drawing.Point(12, 37);
            this.dataGridViewClient.Name = "dataGridViewClient";
            this.dataGridViewClient.ReadOnly = true;
            this.dataGridViewClient.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dataGridViewClient.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewClient.Size = new System.Drawing.Size(546, 347);
            this.dataGridViewClient.TabIndex = 2;
            this.dataGridViewClient.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewClients_CellContentClick);
            // 
            // comboBoxSort
            // 
            this.comboBoxSort.FormattingEnabled = true;
            this.comboBoxSort.Location = new System.Drawing.Point(196, 10);
            this.comboBoxSort.Name = "comboBoxSort";
            this.comboBoxSort.Size = new System.Drawing.Size(169, 21);
            this.comboBoxSort.TabIndex = 3;
            this.comboBoxSort.SelectedIndexChanged += new System.EventHandler(this.comboBoxSort_SelectedIndexChanged);
            // 
            // DelBtn
            // 
            this.DelBtn.Location = new System.Drawing.Point(227, 410);
            this.DelBtn.Name = "DelBtn";
            this.DelBtn.Size = new System.Drawing.Size(91, 23);
            this.DelBtn.TabIndex = 4;
            this.DelBtn.Text = "Удалить";
            this.DelBtn.UseVisualStyleBackColor = true;
            this.DelBtn.Click += new System.EventHandler(this.DelBtn_Click);
            // 
            // textBoxAddSurname
            // 
            this.textBoxAddSurname.Location = new System.Drawing.Point(690, 50);
            this.textBoxAddSurname.Name = "textBoxAddSurname";
            this.textBoxAddSurname.Size = new System.Drawing.Size(194, 20);
            this.textBoxAddSurname.TabIndex = 5;
            // 
            // textBoxAddName
            // 
            this.textBoxAddName.Location = new System.Drawing.Point(690, 88);
            this.textBoxAddName.Name = "textBoxAddName";
            this.textBoxAddName.Size = new System.Drawing.Size(194, 20);
            this.textBoxAddName.TabIndex = 6;
            // 
            // textBoxAddLast
            // 
            this.textBoxAddLast.Location = new System.Drawing.Point(690, 126);
            this.textBoxAddLast.Name = "textBoxAddLast";
            this.textBoxAddLast.Size = new System.Drawing.Size(194, 20);
            this.textBoxAddLast.TabIndex = 7;
            // 
            // textBoxAddNumber
            // 
            this.textBoxAddNumber.Location = new System.Drawing.Point(690, 163);
            this.textBoxAddNumber.Name = "textBoxAddNumber";
            this.textBoxAddNumber.Size = new System.Drawing.Size(194, 20);
            this.textBoxAddNumber.TabIndex = 8;
            // 
            // textBoxRdctNumber
            // 
            this.textBoxRdctNumber.Location = new System.Drawing.Point(690, 356);
            this.textBoxRdctNumber.Name = "textBoxRdctNumber";
            this.textBoxRdctNumber.Size = new System.Drawing.Size(194, 20);
            this.textBoxRdctNumber.TabIndex = 13;
            // 
            // textBoxRdctLast
            // 
            this.textBoxRdctLast.Location = new System.Drawing.Point(690, 319);
            this.textBoxRdctLast.Name = "textBoxRdctLast";
            this.textBoxRdctLast.Size = new System.Drawing.Size(194, 20);
            this.textBoxRdctLast.TabIndex = 12;
            // 
            // textBoxRdctName
            // 
            this.textBoxRdctName.Location = new System.Drawing.Point(690, 281);
            this.textBoxRdctName.Name = "textBoxRdctName";
            this.textBoxRdctName.Size = new System.Drawing.Size(194, 20);
            this.textBoxRdctName.TabIndex = 11;
            // 
            // textBoxRdctSurname
            // 
            this.textBoxRdctSurname.Location = new System.Drawing.Point(690, 243);
            this.textBoxRdctSurname.Name = "textBoxRdctSurname";
            this.textBoxRdctSurname.Size = new System.Drawing.Size(194, 20);
            this.textBoxRdctSurname.TabIndex = 10;
            // 
            // AddBtn
            // 
            this.AddBtn.Location = new System.Drawing.Point(744, 202);
            this.AddBtn.Name = "AddBtn";
            this.AddBtn.Size = new System.Drawing.Size(92, 23);
            this.AddBtn.TabIndex = 14;
            this.AddBtn.Text = "Добавить";
            this.AddBtn.UseVisualStyleBackColor = true;
            this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
            // 
            // RdctBtn
            // 
            this.RdctBtn.Location = new System.Drawing.Point(744, 391);
            this.RdctBtn.Name = "RdctBtn";
            this.RdctBtn.Size = new System.Drawing.Size(92, 23);
            this.RdctBtn.TabIndex = 15;
            this.RdctBtn.Text = "Редактировать";
            this.RdctBtn.UseVisualStyleBackColor = true;
            this.RdctBtn.Click += new System.EventHandler(this.EditBtn_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 445);
            this.Controls.Add(this.RdctBtn);
            this.Controls.Add(this.AddBtn);
            this.Controls.Add(this.textBoxRdctNumber);
            this.Controls.Add(this.textBoxRdctLast);
            this.Controls.Add(this.textBoxRdctName);
            this.Controls.Add(this.textBoxRdctSurname);
            this.Controls.Add(this.textBoxAddNumber);
            this.Controls.Add(this.textBoxAddLast);
            this.Controls.Add(this.textBoxAddName);
            this.Controls.Add(this.textBoxAddSurname);
            this.Controls.Add(this.DelBtn);
            this.Controls.Add(this.comboBoxSort);
            this.Controls.Add(this.dataGridViewClient);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClient)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridViewClient;
        private System.Windows.Forms.ComboBox comboBoxSort;
        private System.Windows.Forms.Button DelBtn;
        private System.Windows.Forms.TextBox textBoxAddSurname;
        private System.Windows.Forms.TextBox textBoxAddName;
        private System.Windows.Forms.TextBox textBoxAddLast;
        private System.Windows.Forms.TextBox textBoxAddNumber;
        private System.Windows.Forms.TextBox textBoxRdctNumber;
        private System.Windows.Forms.TextBox textBoxRdctLast;
        private System.Windows.Forms.TextBox textBoxRdctName;
        private System.Windows.Forms.TextBox textBoxRdctSurname;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.Button RdctBtn;
    }
}