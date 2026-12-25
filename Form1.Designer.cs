namespace ComputerClub;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView gridHall = null!;
    private DataGridViewTextBoxColumn colNumber = null!;
    private DataGridViewTextBoxColumn colStatus = null!;
    private Label lblNick = null!;
    private TextBox txtNick = null!;
    private Label lblMinutes = null!;
    private NumericUpDown numMinutes = null!;
    private Button btnStart = null!;
    private Button btnFinish = null!;
    private Button btnReport = null!;
    private Label lblPayment = null!;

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
        gridHall = new DataGridView();
        colNumber = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        lblNick = new Label();
        txtNick = new TextBox();
        lblMinutes = new Label();
        numMinutes = new NumericUpDown();
        btnStart = new Button();
        btnFinish = new Button();
        btnReport = new Button();
        lblPayment = new Label();
        ((System.ComponentModel.ISupportInitialize)gridHall).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numMinutes).BeginInit();
        SuspendLayout();

        gridHall.AllowUserToAddRows = false;
        gridHall.AllowUserToDeleteRows = false;
        gridHall.AllowUserToResizeRows = false;
        gridHall.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridHall.BackgroundColor = SystemColors.Window;
        gridHall.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridHall.Columns.AddRange(new DataGridViewColumn[] { colNumber, colStatus });
        gridHall.Location = new Point(16, 16);
        gridHall.MultiSelect = false;
        gridHall.Name = "gridHall";
        gridHall.ReadOnly = true;
        gridHall.RowHeadersVisible = false;
        gridHall.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridHall.Size = new Size(260, 226);
        gridHall.TabIndex = 0;

        colNumber.FillWeight = 25F;
        colNumber.HeaderText = "№";
        colNumber.Name = "colNumber";
        colNumber.ReadOnly = true;
        colNumber.SortMode = DataGridViewColumnSortMode.NotSortable;

        colStatus.FillWeight = 75F;
        colStatus.HeaderText = "Состояние места";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;

        lblNick.AutoSize = true;
        lblNick.Location = new Point(296, 19);
        lblNick.Name = "lblNick";
        lblNick.Size = new Size(29, 15);
        lblNick.TabIndex = 1;
        lblNick.Text = "Ник";

        txtNick.Location = new Point(358, 16);
        txtNick.Name = "txtNick";
        txtNick.Size = new Size(116, 23);
        txtNick.TabIndex = 2;

        lblMinutes.AutoSize = true;
        lblMinutes.Location = new Point(296, 51);
        lblMinutes.Name = "lblMinutes";
        lblMinutes.Size = new Size(51, 15);
        lblMinutes.TabIndex = 3;
        lblMinutes.Text = "Минуты";

        numMinutes.Location = new Point(358, 49);
        numMinutes.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
        numMinutes.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numMinutes.Name = "numMinutes";
        numMinutes.Size = new Size(116, 23);
        numMinutes.TabIndex = 4;

        btnStart.Location = new Point(296, 86);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(178, 30);
        btnStart.TabIndex = 5;
        btnStart.Text = "Начать сеанс";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += btnStart_Click;

        btnFinish.Location = new Point(296, 124);
        btnFinish.Name = "btnFinish";
        btnFinish.Size = new Size(178, 30);
        btnFinish.TabIndex = 6;
        btnFinish.Text = "Завершить сеанс";
        btnFinish.UseVisualStyleBackColor = true;
        btnFinish.Click += btnFinish_Click;

        btnReport.Location = new Point(296, 162);
        btnReport.Name = "btnReport";
        btnReport.Size = new Size(178, 30);
        btnReport.TabIndex = 7;
        btnReport.Text = "Отчёт за смену";
        btnReport.UseVisualStyleBackColor = true;
        btnReport.Click += btnReport_Click;

        lblPayment.AutoSize = false;
        lblPayment.Location = new Point(296, 206);
        lblPayment.Name = "lblPayment";
        lblPayment.Size = new Size(178, 36);
        lblPayment.TabIndex = 8;
        lblPayment.Text = "Оплат пока нет";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(490, 260);
        Controls.Add(lblPayment);
        Controls.Add(btnReport);
        Controls.Add(btnFinish);
        Controls.Add(btnStart);
        Controls.Add(numMinutes);
        Controls.Add(lblMinutes);
        Controls.Add(txtNick);
        Controls.Add(lblNick);
        Controls.Add(gridHall);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Компьютерный клуб";
        ((System.ComponentModel.ISupportInitialize)gridHall).EndInit();
        ((System.ComponentModel.ISupportInitialize)numMinutes).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
