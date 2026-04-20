namespace FimonManager.Forms;
partial class FimondexForm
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
        components = new System.ComponentModel.Container();
        FimondexGrid = new DataGridView();
        fimonBindingSource3 = new BindingSource(components);
        AddFimon = new Button();
        fimonBindingSource = new BindingSource(components);
        RemoveFimons = new Button();
        AddFimonType = new Button();
        Logout = new Button();
        EditFimonButton = new Button();
        FilterFimonBox = new ComboBox();
        FilterByType = new Button();
        SortByButton = new Button();
        SortByBox = new ComboBox();
        ExportToJsonButton = new Button();
        ClearSelection = new Button();
        IdColumn = new DataGridViewTextBoxColumn();
        NameColumn = new DataGridViewTextBoxColumn();
        TypeColumn = new DataGridViewTextBoxColumn();
        AttackColumn = new DataGridViewTextBoxColumn();
        HpColumn = new DataGridViewTextBoxColumn();
        SpeedColumn = new DataGridViewTextBoxColumn();
        LevelColumn = new DataGridViewTextBoxColumn();
        DescriptionColumn = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)FimondexGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)fimonBindingSource3).BeginInit();
        ((System.ComponentModel.ISupportInitialize)fimonBindingSource).BeginInit();
        SuspendLayout();
        // 
        // FimondexGrid
        // 
        FimondexGrid.AllowUserToAddRows = false;
        FimondexGrid.AllowUserToDeleteRows = false;
        FimondexGrid.AutoGenerateColumns = false;
        FimondexGrid.BackgroundColor = Color.GreenYellow;
        FimondexGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        FimondexGrid.Columns.AddRange(new DataGridViewColumn[] { IdColumn, NameColumn, TypeColumn, AttackColumn, HpColumn, SpeedColumn, LevelColumn, DescriptionColumn });
        FimondexGrid.DataSource = fimonBindingSource3;
        FimondexGrid.Location = new Point(12, 12);
        FimondexGrid.Name = "FimondexGrid";
        FimondexGrid.ReadOnly = true;
        FimondexGrid.RowHeadersWidth = 51;
        FimondexGrid.Size = new Size(1115, 460);
        FimondexGrid.TabIndex = 0;
        // 
        // fimonBindingSource3
        // 
        fimonBindingSource3.DataSource = typeof(Fimon);
        // 
        // AddFimon
        // 
        AddFimon.BackColor = Color.Aqua;
        AddFimon.Location = new Point(1170, 146);
        AddFimon.Name = "AddFimon";
        AddFimon.Size = new Size(158, 46);
        AddFimon.TabIndex = 4;
        AddFimon.Text = "Add Fimon\r\n";
        AddFimon.UseVisualStyleBackColor = false;
        AddFimon.Click += AddFimon_Click;
        // 
        // RemoveFimons
        // 
        RemoveFimons.BackColor = Color.Aqua;
        RemoveFimons.Location = new Point(1170, 250);
        RemoveFimons.Name = "RemoveFimons";
        RemoveFimons.Size = new Size(158, 46);
        RemoveFimons.TabIndex = 5;
        RemoveFimons.Text = "Remove Fimons";
        RemoveFimons.UseVisualStyleBackColor = false;
        RemoveFimons.Click += RemoveFimons_Click;
        // 
        // AddFimonType
        // 
        AddFimonType.BackColor = Color.Aqua;
        AddFimonType.Location = new Point(1170, 349);
        AddFimonType.Name = "AddFimonType";
        AddFimonType.Size = new Size(158, 46);
        AddFimonType.TabIndex = 6;
        AddFimonType.Text = "AddFimonType";
        AddFimonType.UseVisualStyleBackColor = false;
        AddFimonType.Click += AddFimonType_Click;
        // 
        // Logout
        // 
        Logout.BackColor = Color.DeepPink;
        Logout.Location = new Point(1166, 12);
        Logout.Name = "Logout";
        Logout.Size = new Size(162, 63);
        Logout.TabIndex = 1;
        Logout.Text = "Logout";
        Logout.UseVisualStyleBackColor = false;
        Logout.Click += Logout_Click;
        // 
        // EditFimonButton
        // 
        EditFimonButton.BackColor = Color.Aqua;
        EditFimonButton.Location = new Point(1170, 198);
        EditFimonButton.Name = "EditFimonButton";
        EditFimonButton.Size = new Size(158, 46);
        EditFimonButton.TabIndex = 3;
        EditFimonButton.Text = "Edit Fimon";
        EditFimonButton.UseVisualStyleBackColor = false;
        EditFimonButton.Click += EditButton_Click;
        // 
        // FilterFimonBox
        // 
        FilterFimonBox.DropDownStyle = ComboBoxStyle.DropDownList;
        FilterFimonBox.FormattingEnabled = true;
        FilterFimonBox.Location = new Point(1133, 401);
        FilterFimonBox.Name = "FilterFimonBox";
        FilterFimonBox.Size = new Size(151, 28);
        FilterFimonBox.TabIndex = 7;
        // 
        // FilterByType
        // 
        FilterByType.BackColor = Color.Yellow;
        FilterByType.Location = new Point(1290, 401);
        FilterByType.Name = "FilterByType";
        FilterByType.Size = new Size(94, 29);
        FilterByType.TabIndex = 8;
        FilterByType.Text = "Filter by type";
        FilterByType.UseVisualStyleBackColor = false;
        FilterByType.Click += FilterByType_Click;
        // 
        // SortByButton
        // 
        SortByButton.BackColor = Color.Yellow;
        SortByButton.Location = new Point(1290, 444);
        SortByButton.Name = "SortByButton";
        SortByButton.Size = new Size(94, 29);
        SortByButton.TabIndex = 10;
        SortByButton.Text = "Sort by";
        SortByButton.UseVisualStyleBackColor = false;
        SortByButton.Click += SortByButton_Click;
        // 
        // SortByBox
        // 
        SortByBox.DropDownStyle = ComboBoxStyle.DropDownList;
        SortByBox.FormattingEnabled = true;
        SortByBox.Location = new Point(1133, 444);
        SortByBox.Name = "SortByBox";
        SortByBox.Size = new Size(151, 28);
        SortByBox.TabIndex = 9;
        // 
        // ExportToJsonButton
        // 
        ExportToJsonButton.BackColor = Color.Cyan;
        ExportToJsonButton.Location = new Point(1170, 81);
        ExportToJsonButton.Name = "ExportToJsonButton";
        ExportToJsonButton.Size = new Size(158, 59);
        ExportToJsonButton.TabIndex = 2;
        ExportToJsonButton.Text = "ExportToJson";
        ExportToJsonButton.UseVisualStyleBackColor = false;
        ExportToJsonButton.Click += ExportToJsonButton_Click;
        // 
        // ClearSelection
        // 
        ClearSelection.BackColor = Color.Aqua;
        ClearSelection.ForeColor = Color.Black;
        ClearSelection.Location = new Point(1170, 302);
        ClearSelection.Name = "ClearSelection";
        ClearSelection.Size = new Size(158, 41);
        ClearSelection.TabIndex = 11;
        ClearSelection.Text = "Clear Selection";
        ClearSelection.UseVisualStyleBackColor = false;
        ClearSelection.Click += ClearSelection_Click;
        // 
        // IdColumn
        // 
        IdColumn.DataPropertyName = "Id";
        IdColumn.HeaderText = "Id";
        IdColumn.MinimumWidth = 6;
        IdColumn.Name = "IdColumn";
        IdColumn.ReadOnly = true;
        IdColumn.Visible = false;
        IdColumn.Width = 300;
        // 
        // NameColumn
        // 
        NameColumn.DataPropertyName = "Name";
        NameColumn.HeaderText = "Name";
        NameColumn.MinimumWidth = 6;
        NameColumn.Name = "NameColumn";
        NameColumn.ReadOnly = true;
        NameColumn.Width = 200;
        // 
        // TypeColumn
        // 
        TypeColumn.DataPropertyName = "Type";
        TypeColumn.HeaderText = "Type";
        TypeColumn.MinimumWidth = 6;
        TypeColumn.Name = "TypeColumn";
        TypeColumn.ReadOnly = true;
        TypeColumn.Width = 125;
        // 
        // AttackColumn
        // 
        AttackColumn.DataPropertyName = "Attack";
        AttackColumn.HeaderText = "Attack";
        AttackColumn.MinimumWidth = 6;
        AttackColumn.Name = "AttackColumn";
        AttackColumn.ReadOnly = true;
        AttackColumn.Width = 125;
        // 
        // HpColumn
        // 
        HpColumn.DataPropertyName = "Hp";
        HpColumn.HeaderText = "Hp";
        HpColumn.MinimumWidth = 6;
        HpColumn.Name = "HpColumn";
        HpColumn.ReadOnly = true;
        HpColumn.Width = 125;
        // 
        // SpeedColumn
        // 
        SpeedColumn.DataPropertyName = "Speed";
        SpeedColumn.HeaderText = "Speed";
        SpeedColumn.MinimumWidth = 6;
        SpeedColumn.Name = "SpeedColumn";
        SpeedColumn.ReadOnly = true;
        SpeedColumn.Width = 125;
        // 
        // LevelColumn
        // 
        LevelColumn.DataPropertyName = "Level";
        LevelColumn.HeaderText = "Level";
        LevelColumn.MinimumWidth = 6;
        LevelColumn.Name = "LevelColumn";
        LevelColumn.ReadOnly = true;
        LevelColumn.Width = 125;
        // 
        // DescriptionColumn
        // 
        DescriptionColumn.DataPropertyName = "Description";
        DescriptionColumn.HeaderText = "Description";
        DescriptionColumn.MinimumWidth = 6;
        DescriptionColumn.Name = "DescriptionColumn";
        DescriptionColumn.ReadOnly = true;
        DescriptionColumn.Width = 500;
        // 
        // FimondexForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Chartreuse;
        ClientSize = new Size(1396, 499);
        Controls.Add(ClearSelection);
        Controls.Add(ExportToJsonButton);
        Controls.Add(SortByBox);
        Controls.Add(SortByButton);
        Controls.Add(FilterByType);
        Controls.Add(FilterFimonBox);
        Controls.Add(EditFimonButton);
        Controls.Add(Logout);
        Controls.Add(AddFimonType);
        Controls.Add(RemoveFimons);
        Controls.Add(AddFimon);
        Controls.Add(FimondexGrid);
        Name = "FimondexForm";
        Text = "Fimondex";
        ((System.ComponentModel.ISupportInitialize)FimondexGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)fimonBindingSource3).EndInit();
        ((System.ComponentModel.ISupportInitialize)fimonBindingSource).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DataGridView FimondexGrid;
    private Button AddFimon;
    private BindingSource fimonBindingSource;
    private Button RemoveFimons;
    private Button AddFimonType;
    private Button Logout;
    private Button EditFimonButton;
    private ComboBox FilterFimonBox;
    private Button FilterByType;
    private Button SortByButton;
    private ComboBox SortByBox;
    private Button ExportToJsonButton;
    private Button ClearSelection;
    private BindingSource fimonBindingSource3;
    private DataGridViewTextBoxColumn IdColumn;
    private DataGridViewTextBoxColumn NameColumn;
    private DataGridViewTextBoxColumn TypeColumn;
    private DataGridViewTextBoxColumn AttackColumn;
    private DataGridViewTextBoxColumn HpColumn;
    private DataGridViewTextBoxColumn SpeedColumn;
    private DataGridViewTextBoxColumn LevelColumn;
    private DataGridViewTextBoxColumn DescriptionColumn;
}
