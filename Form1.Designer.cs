namespace MoviesProgram
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvMovies = new DataGridView();
            panel1 = new Panel();
            btnDelete = new Button();
            btnClear = new Button();
            btnSave = new Button();
            groupBox1 = new GroupBox();
            Директор = new Label();
            Автор = new Label();
            Год = new Label();
            Название = new Label();
            txtDirector = new TextBox();
            txtAuthor = new TextBox();
            txtYear = new TextBox();
            txtTitle = new TextBox();
            label1 = new Label();
            txtSearch = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovies).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(dgvMovies, 1, 0);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // dgvMovies
            // 
            dgvMovies.AllowUserToAddRows = false;
            dgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovies.BackgroundColor = SystemColors.MenuHighlight;
            dgvMovies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovies.Dock = DockStyle.Fill;
            dgvMovies.GridColor = SystemColors.InactiveBorder;
            dgvMovies.Location = new Point(253, 3);
            dgvMovies.MultiSelect = false;
            dgvMovies.Name = "dgvMovies";
            dgvMovies.ReadOnly = true;
            dgvMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovies.Size = new Size(544, 444);
            dgvMovies.TabIndex = 0;
            dgvMovies.CellClick += dgvMovies_CellClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtSearch);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(244, 444);
            panel1.TabIndex = 1;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(15, 397);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(201, 38);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить выбранное";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(15, 353);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(201, 38);
            btnClear.TabIndex = 4;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(15, 309);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(201, 38);
            btnSave.TabIndex = 3;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Директор);
            groupBox1.Controls.Add(Автор);
            groupBox1.Controls.Add(Год);
            groupBox1.Controls.Add(Название);
            groupBox1.Controls.Add(txtDirector);
            groupBox1.Controls.Add(txtAuthor);
            groupBox1.Controls.Add(txtYear);
            groupBox1.Controls.Add(txtTitle);
            groupBox1.Location = new Point(9, 82);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(222, 221);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            // 
            // Директор
            // 
            Директор.AutoSize = true;
            Директор.Location = new Point(6, 139);
            Директор.Name = "Директор";
            Директор.Size = new Size(61, 15);
            Директор.TabIndex = 7;
            Директор.Text = "Режиссер";
            // 
            // Автор
            // 
            Автор.AutoSize = true;
            Автор.Location = new Point(6, 96);
            Автор.Name = "Автор";
            Автор.Size = new Size(40, 15);
            Автор.TabIndex = 6;
            Автор.Text = "Автор";
            // 
            // Год
            // 
            Год.AutoSize = true;
            Год.Location = new Point(6, 51);
            Год.Name = "Год";
            Год.Size = new Size(26, 15);
            Год.TabIndex = 5;
            Год.Text = "Год";
            // 
            // Название
            // 
            Название.AutoSize = true;
            Название.Location = new Point(6, 4);
            Название.Name = "Название";
            Название.Size = new Size(59, 15);
            Название.TabIndex = 4;
            Название.Text = "Название";
            // 
            // txtDirector
            // 
            txtDirector.Location = new Point(6, 157);
            txtDirector.Name = "txtDirector";
            txtDirector.Size = new Size(201, 23);
            txtDirector.TabIndex = 3;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(6, 114);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(201, 23);
            txtAuthor.TabIndex = 2;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(6, 69);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(201, 23);
            txtYear.TabIndex = 1;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(6, 22);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(201, 23);
            txtTitle.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 6);
            label1.Name = "label1";
            label1.Size = new Size(116, 15);
            label1.TabIndex = 1;
            label1.Text = "Поиск по названию";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(9, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(157, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Коллекция фильмов";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMovies).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #region Поля компонентов
        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView dgvMovies;
        private Panel panel1;
        private GroupBox groupBox1;
        private TextBox txtDirector;
        private TextBox txtAuthor;
        private TextBox txtYear;
        private TextBox txtTitle;
        private Label label1;
        private TextBox txtSearch;
        private Button btnClear;
        private Button btnSave;
        private Label Директор;
        private Label Автор;
        private Label Год;
        private Label Название;
        private Button btnDelete;
        #endregion
    }
}