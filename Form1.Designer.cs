namespace БАА_11_ПиТПМ
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstTrains = new ListBox();
            txtSearchNumber = new TextBox();
            btnFindByNumber = new Button();
            btnSortByNumber = new Button();
            btnSortByDestination = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            txtDestination = new TextBox();
            txtTrainNumber = new TextBox();
            txtDepartureTime = new TextBox();
            btnAdd = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // lstTrains
            // 
            lstTrains.FormattingEnabled = true;
            lstTrains.ItemHeight = 15;
            lstTrains.Location = new Point(231, 85);
            lstTrains.Name = "lstTrains";
            lstTrains.Size = new Size(254, 139);
            lstTrains.TabIndex = 0;
            // 
            // txtSearchNumber
            // 
            txtSearchNumber.Location = new Point(125, 23);
            txtSearchNumber.Name = "txtSearchNumber";
            txtSearchNumber.Size = new Size(100, 23);
            txtSearchNumber.TabIndex = 1;
            txtSearchNumber.TextChanged += txtSearchNumber_TextChanged;
            // 
            // btnFindByNumber
            // 
            btnFindByNumber.Location = new Point(231, 23);
            btnFindByNumber.Name = "btnFindByNumber";
            btnFindByNumber.Size = new Size(111, 23);
            btnFindByNumber.TabIndex = 2;
            btnFindByNumber.Text = "Найти по номеру";
            btnFindByNumber.UseVisualStyleBackColor = true;
            btnFindByNumber.Click += btnFindByNumber_Click;
            // 
            // btnSortByNumber
            // 
            btnSortByNumber.Location = new Point(12, 114);
            btnSortByNumber.Name = "btnSortByNumber";
            btnSortByNumber.Size = new Size(161, 23);
            btnSortByNumber.TabIndex = 3;
            btnSortByNumber.Text = "Сортировать по номеру";
            btnSortByNumber.UseVisualStyleBackColor = true;
            btnSortByNumber.Click += btnSortByNumber_Click;
            // 
            // btnSortByDestination
            // 
            btnSortByDestination.Location = new Point(12, 143);
            btnSortByDestination.Name = "btnSortByDestination";
            btnSortByDestination.Size = new Size(161, 23);
            btnSortByDestination.TabIndex = 4;
            btnSortByDestination.Text = "Сортировать по пункту";
            btnSortByDestination.UseVisualStyleBackColor = true;
            btnSortByDestination.Click += btnSortByDestination_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(12, 172);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 23);
            btnSave.TabIndex = 5;
            btnSave.Text = "Сохранить в файл";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(12, 201);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(161, 23);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Загрузить из файла";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // txtDestination
            // 
            txtDestination.Location = new Point(137, 237);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(100, 23);
            txtDestination.TabIndex = 7;
            // 
            // txtTrainNumber
            // 
            txtTrainNumber.Location = new Point(137, 266);
            txtTrainNumber.Name = "txtTrainNumber";
            txtTrainNumber.Size = new Size(100, 23);
            txtTrainNumber.TabIndex = 8;
            // 
            // txtDepartureTime
            // 
            txtDepartureTime.Location = new Point(137, 295);
            txtDepartureTime.Name = "txtDepartureTime";
            txtDepartureTime.Size = new Size(100, 23);
            txtDepartureTime.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 85);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(161, 23);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Добавить поезд";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 240);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 11;
            label1.Text = "Пункт назначения:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 269);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 12;
            label2.Text = "Номер поезда:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 298);
            label3.Name = "label3";
            label3.Size = new Size(119, 15);
            label3.TabIndex = 13;
            label3.Text = "Время отправления:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 27);
            label4.Name = "label4";
            label4.Size = new Size(107, 15);
            label4.TabIndex = 14;
            label4.Text = "Поиск по номеру:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAdd);
            Controls.Add(txtDepartureTime);
            Controls.Add(txtTrainNumber);
            Controls.Add(txtDestination);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(btnSortByDestination);
            Controls.Add(btnSortByNumber);
            Controls.Add(btnFindByNumber);
            Controls.Add(txtSearchNumber);
            Controls.Add(lstTrains);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstTrains;
        private TextBox txtSearchNumber;
        private Button btnFindByNumber;
        private Button btnSortByNumber;
        private Button btnSortByDestination;
        private Button btnSave;
        private Button btnLoad;
        private TextBox txtDestination;
        private TextBox txtTrainNumber;
        private TextBox txtDepartureTime;
        private Button btnAdd;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
