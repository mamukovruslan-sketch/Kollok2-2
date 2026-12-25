namespace Kollok2_2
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
            menuStripSum = new MenuStrip();
            labelRas = new Label();
            labelKat = new Label();
            txtAmount = new TextBox();
            cmbCategory = new ComboBox();
            btnAdd = new Button();
            rbFood = new RadioButton();
            rbAll = new RadioButton();
            rbTransport = new RadioButton();
            rbHousing = new RadioButton();
            rbOther = new RadioButton();
            btnSort = new Button();
            btnDelete = new Button();
            lblSummary = new Label();
            listViewExpenses = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            menuStrip1 = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            всеToolStripMenuItem = new ToolStripMenuItem();
            едаToolStripMenuItem = new ToolStripMenuItem();
            транспортToolStripMenuItem = new ToolStripMenuItem();
            жильёToolStripMenuItem = new ToolStripMenuItem();
            прочееToolStripMenuItem = new ToolStripMenuItem();
            menuStripSum.SuspendLayout();
            // 
            // menuStripSum
            // 
            menuStripSum.ImageScalingSize = new Size(20, 20);
            menuStripSum.Items.AddRange(new ToolStripItem[] { menuStrip1, справкаToolStripMenuItem });
            menuStripSum.Location = new Point(0, 0);
            menuStripSum.Name = "menuStripSum";
            menuStripSum.Size = new Size(669, 28);
            menuStripSum.TabIndex = 0;
            menuStripSum.Text = "menuStrip1";
            // 
            // labelRas
            // 
            labelRas.AutoSize = true;
            labelRas.Location = new Point(12, 35);
            labelRas.Name = "labelRas";
            labelRas.Size = new Size(115, 20);
            labelRas.TabIndex = 1;
            labelRas.Text = "Сумма расхода";
            // 
            // labelKat
            // 
            labelKat.AutoSize = true;
            labelKat.Location = new Point(164, 35);
            labelKat.Name = "labelKat";
            labelKat.Size = new Size(84, 20);
            labelKat.TabIndex = 2;
            labelKat.Text = "Категория:";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(12, 58);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(125, 27);
            txtAmount.TabIndex = 3;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(164, 58);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(151, 28);
            cmbCategory.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(333, 56);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // rbFood
            // 
            rbFood.AutoSize = true;
            rbFood.Location = new Point(83, 112);
            rbFood.Name = "rbFood";
            rbFood.Size = new Size(54, 24);
            rbFood.TabIndex = 6;
            rbFood.Text = "Еда";
            rbFood.UseVisualStyleBackColor = true;
            // 
            // rbAll
            // 
            rbAll.AutoSize = true;
            rbAll.Checked = true;
            rbAll.Location = new Point(12, 112);
            rbAll.Name = "rbAll";
            rbAll.Size = new Size(54, 24);
            rbAll.TabIndex = 7;
            rbAll.TabStop = true;
            rbAll.Text = "Все";
            rbAll.UseVisualStyleBackColor = true;
            // 
            // rbTransport
            // 
            rbTransport.AutoSize = true;
            rbTransport.Location = new Point(144, 112);
            rbTransport.Name = "rbTransport";
            rbTransport.Size = new Size(104, 24);
            rbTransport.TabIndex = 8;
            rbTransport.TabStop = true;
            rbTransport.Text = "Транспорт";
            rbTransport.UseVisualStyleBackColor = true;
            // 
            // rbHousing
            // 
            rbHousing.AutoSize = true;
            rbHousing.Location = new Point(254, 112);
            rbHousing.Name = "rbHousing";
            rbHousing.Size = new Size(76, 24);
            rbHousing.TabIndex = 9;
            rbHousing.TabStop = true;
            rbHousing.Text = "Жильё";
            rbHousing.UseVisualStyleBackColor = true;
            // 
            // rbOther
            // 
            rbOther.AutoSize = true;
            rbOther.Location = new Point(336, 112);
            rbOther.Name = "rbOther";
            rbOther.Size = new Size(83, 24);
            rbOther.TabIndex = 10;
            rbOther.TabStop = true;
            rbOther.Text = "Прочее";
            rbOther.UseVisualStyleBackColor = true;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(12, 142);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(183, 29);
            btnSort.TabIndex = 11;
            btnSort.Text = "Сортировать по сумме";
            btnSort.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(546, 177);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(12, 311);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(236, 20);
            lblSummary.TabIndex = 13;
            lblSummary.Text = "Записей: 0   Общая сумма: 0,00 Р";
            // 
            // listViewExpenses
            // 
            listViewExpenses.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            listViewExpenses.FullRowSelect = true;
            listViewExpenses.GridLines = true;
            listViewExpenses.Location = new Point(12, 177);
            listViewExpenses.Name = "listViewExpenses";
            listViewExpenses.Size = new Size(515, 121);
            listViewExpenses.TabIndex = 14;
            listViewExpenses.UseCompatibleStateImageBehavior = false;
            listViewExpenses.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Категория";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Сумма";
            // 
            // menuStrip1
            // 
            menuStrip1.DropDownItems.AddRange(new ToolStripItem[] { всеToolStripMenuItem, едаToolStripMenuItem, транспортToolStripMenuItem, жильёToolStripMenuItem, прочееToolStripMenuItem });
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(85, 24);
            menuStrip1.Text = "Фильтры";
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(81, 24);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // всеToolStripMenuItem
            // 
            всеToolStripMenuItem.Name = "всеToolStripMenuItem";
            всеToolStripMenuItem.Size = new Size(224, 26);
            всеToolStripMenuItem.Text = "Все";
            // 
            // едаToolStripMenuItem
            // 
            едаToolStripMenuItem.Name = "едаToolStripMenuItem";
            едаToolStripMenuItem.Size = new Size(224, 26);
            едаToolStripMenuItem.Text = "еда";
            // 
            // транспортToolStripMenuItem
            // 
            транспортToolStripMenuItem.Name = "транспортToolStripMenuItem";
            транспортToolStripMenuItem.Size = new Size(224, 26);
            транспортToolStripMenuItem.Text = "Транспорт";
            // 
            // жильёToolStripMenuItem
            // 
            жильёToolStripMenuItem.Name = "жильёToolStripMenuItem";
            жильёToolStripMenuItem.Size = new Size(224, 26);
            жильёToolStripMenuItem.Text = "Жильё";
            // 
            // прочееToolStripMenuItem
            // 
            прочееToolStripMenuItem.Name = "прочееToolStripMenuItem";
            прочееToolStripMenuItem.Size = new Size(224, 26);
            прочееToolStripMenuItem.Text = "Прочее";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(669, 450);
            Controls.Add(listViewExpenses);
            Controls.Add(lblSummary);
            Controls.Add(btnDelete);
            Controls.Add(btnSort);
            Controls.Add(rbOther);
            Controls.Add(rbHousing);
            Controls.Add(rbTransport);
            Controls.Add(rbAll);
            Controls.Add(rbFood);
            Controls.Add(btnAdd);
            Controls.Add(cmbCategory);
            Controls.Add(txtAmount);
            Controls.Add(labelKat);
            Controls.Add(labelRas);
            Controls.Add(menuStripSum);
            MainMenuStrip = menuStripSum;
            Name = "FormMain";
            Text = "Учёт расходов";
            menuStripSum.ResumeLayout(false);
            menuStripSum.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripSum;
        private Label labelRas;
        private Label labelKat;
        private TextBox txtAmount;
        private ComboBox cmbCategory;
        private Button btnAdd;
        private RadioButton rbFood;
        private RadioButton rbAll;
        private RadioButton rbTransport;
        private RadioButton rbHousing;
        private RadioButton rbOther;
        private Button btnSort;
        private Button btnDelete;
        private Label lblSummary;
        private ListView listViewExpenses;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ToolStripMenuItem menuStrip1;
        private ToolStripMenuItem всеToolStripMenuItem;
        private ToolStripMenuItem едаToolStripMenuItem;
        private ToolStripMenuItem транспортToolStripMenuItem;
        private ToolStripMenuItem жильёToolStripMenuItem;
        private ToolStripMenuItem прочееToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
    }
}
