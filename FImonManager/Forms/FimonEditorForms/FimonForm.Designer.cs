namespace FimonManager.Forms.FimonEditorForms;

partial class FimonForm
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
        FimonTypeBox = new ComboBox();
        FimonTypeLabel = new Label();
        FimonNameLabel = new Label();
        FimonNameBox = new TextBox();
        FimonAttackLabel = new Label();
        FimonHpLabel = new Label();
        FimonSpeedLabel = new Label();
        FimonLevelLabel = new Label();
        FimonDescriptionLabel = new Label();
        FimonDescriptionBox = new TextBox();
        StatusLabel = new Label();
        CurrentStatusLabel = new Label();
        FimonAttackNumeric = new NumericUpDown();
        FimonHpNumeric = new NumericUpDown();
        FimonSpeedNumeric = new NumericUpDown();
        FimonLevelNumeric = new NumericUpDown();
        ExitButton = new Button();
        ((System.ComponentModel.ISupportInitialize)FimonAttackNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)FimonHpNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)FimonSpeedNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)FimonLevelNumeric).BeginInit();
        SuspendLayout();
        // 
        // FimonTypeBox
        // 
        FimonTypeBox.DropDownStyle = ComboBoxStyle.DropDownList;
        FimonTypeBox.FormattingEnabled = true;
        FimonTypeBox.Location = new Point(161, 91);
        FimonTypeBox.Name = "FimonTypeBox";
        FimonTypeBox.Size = new Size(125, 28);
        FimonTypeBox.TabIndex = 2;
        // 
        // FimonTypeLabel
        // 
        FimonTypeLabel.AutoSize = true;
        FimonTypeLabel.BackColor = Color.Cyan;
        FimonTypeLabel.Location = new Point(12, 94);
        FimonTypeLabel.Name = "FimonTypeLabel";
        FimonTypeLabel.Size = new Size(86, 20);
        FimonTypeLabel.TabIndex = 1;
        FimonTypeLabel.Text = "Fimon type:";
        // 
        // FimonNameLabel
        // 
        FimonNameLabel.AutoSize = true;
        FimonNameLabel.BackColor = Color.Cyan;
        FimonNameLabel.Location = new Point(12, 64);
        FimonNameLabel.Name = "FimonNameLabel";
        FimonNameLabel.Size = new Size(94, 20);
        FimonNameLabel.TabIndex = 2;
        FimonNameLabel.Text = "Fimon name:";
        // 
        // FimonNameBox
        // 
        FimonNameBox.Location = new Point(161, 61);
        FimonNameBox.MaxLength = 30;
        FimonNameBox.Name = "FimonNameBox";
        FimonNameBox.Size = new Size(125, 27);
        FimonNameBox.TabIndex = 1;
        // 
        // FimonAttackLabel
        // 
        FimonAttackLabel.AutoSize = true;
        FimonAttackLabel.BackColor = Color.Cyan;
        FimonAttackLabel.Location = new Point(15, 128);
        FimonAttackLabel.Name = "FimonAttackLabel";
        FimonAttackLabel.Size = new Size(97, 20);
        FimonAttackLabel.TabIndex = 8;
        FimonAttackLabel.Text = "Fimon attack:";
        // 
        // FimonHpLabel
        // 
        FimonHpLabel.AutoSize = true;
        FimonHpLabel.BackColor = Color.Cyan;
        FimonHpLabel.Location = new Point(15, 161);
        FimonHpLabel.Name = "FimonHpLabel";
        FimonHpLabel.Size = new Size(74, 20);
        FimonHpLabel.TabIndex = 9;
        FimonHpLabel.Text = "Fimon hp:";
        // 
        // FimonSpeedLabel
        // 
        FimonSpeedLabel.AutoSize = true;
        FimonSpeedLabel.BackColor = Color.Cyan;
        FimonSpeedLabel.Location = new Point(15, 194);
        FimonSpeedLabel.Name = "FimonSpeedLabel";
        FimonSpeedLabel.Size = new Size(97, 20);
        FimonSpeedLabel.TabIndex = 10;
        FimonSpeedLabel.Text = "Fimon speed:";
        // 
        // FimonLevelLabel
        // 
        FimonLevelLabel.AutoSize = true;
        FimonLevelLabel.BackColor = Color.Cyan;
        FimonLevelLabel.Location = new Point(15, 227);
        FimonLevelLabel.Name = "FimonLevelLabel";
        FimonLevelLabel.Size = new Size(88, 20);
        FimonLevelLabel.TabIndex = 11;
        FimonLevelLabel.Text = "Fimon level:";
        // 
        // FimonDescriptionLabel
        // 
        FimonDescriptionLabel.AutoSize = true;
        FimonDescriptionLabel.BackColor = Color.Cyan;
        FimonDescriptionLabel.Location = new Point(15, 260);
        FimonDescriptionLabel.Name = "FimonDescriptionLabel";
        FimonDescriptionLabel.Size = new Size(131, 20);
        FimonDescriptionLabel.TabIndex = 12;
        FimonDescriptionLabel.Text = "Fimon description:";
        // 
        // FimonDescriptionBox
        // 
        FimonDescriptionBox.Location = new Point(161, 257);
        FimonDescriptionBox.MaxLength = 60;
        FimonDescriptionBox.Multiline = true;
        FimonDescriptionBox.Name = "FimonDescriptionBox";
        FimonDescriptionBox.Size = new Size(219, 45);
        FimonDescriptionBox.TabIndex = 7;
        // 
        // StatusLabel
        // 
        StatusLabel.AutoSize = true;
        StatusLabel.BackColor = Color.Cyan;
        StatusLabel.Location = new Point(15, 305);
        StatusLabel.Name = "StatusLabel";
        StatusLabel.Size = new Size(52, 20);
        StatusLabel.TabIndex = 14;
        StatusLabel.Text = "Status:";
        // 
        // CurrentStatusLabel
        // 
        CurrentStatusLabel.AutoSize = true;
        CurrentStatusLabel.BackColor = Color.Chartreuse;
        CurrentStatusLabel.Location = new Point(161, 305);
        CurrentStatusLabel.Name = "CurrentStatusLabel";
        CurrentStatusLabel.Size = new Size(167, 20);
        CurrentStatusLabel.TabIndex = 15;
        CurrentStatusLabel.Text = "Enter Fimon parameters";
        // 
        // FimonAttackNumeric
        // 
        FimonAttackNumeric.Location = new Point(161, 126);
        FimonAttackNumeric.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        FimonAttackNumeric.Name = "FimonAttackNumeric";
        FimonAttackNumeric.Size = new Size(150, 27);
        FimonAttackNumeric.TabIndex = 3;
        // 
        // FimonHpNumeric
        // 
        FimonHpNumeric.Location = new Point(161, 159);
        FimonHpNumeric.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        FimonHpNumeric.Name = "FimonHpNumeric";
        FimonHpNumeric.Size = new Size(150, 27);
        FimonHpNumeric.TabIndex = 4;
        // 
        // FimonSpeedNumeric
        // 
        FimonSpeedNumeric.Location = new Point(161, 192);
        FimonSpeedNumeric.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        FimonSpeedNumeric.Name = "FimonSpeedNumeric";
        FimonSpeedNumeric.Size = new Size(150, 27);
        FimonSpeedNumeric.TabIndex = 5;
        // 
        // FimonLevelNumeric
        // 
        FimonLevelNumeric.Location = new Point(161, 225);
        FimonLevelNumeric.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        FimonLevelNumeric.Name = "FimonLevelNumeric";
        FimonLevelNumeric.Size = new Size(150, 27);
        FimonLevelNumeric.TabIndex = 6;
        // 
        // ExitButton
        // 
        ExitButton.BackColor = Color.Violet;
        ExitButton.Location = new Point(448, 353);
        ExitButton.Name = "ExitButton";
        ExitButton.Size = new Size(94, 29);
        ExitButton.TabIndex = 9;
        ExitButton.Text = "Exit";
        ExitButton.UseVisualStyleBackColor = false;
        ExitButton.Click += ExitButton_Click;
        // 
        // FimonForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Chartreuse;
        ClientSize = new Size(554, 394);
        Controls.Add(ExitButton);
        Controls.Add(FimonLevelNumeric);
        Controls.Add(FimonSpeedNumeric);
        Controls.Add(FimonHpNumeric);
        Controls.Add(FimonAttackNumeric);
        Controls.Add(CurrentStatusLabel);
        Controls.Add(StatusLabel);
        Controls.Add(FimonDescriptionBox);
        Controls.Add(FimonDescriptionLabel);
        Controls.Add(FimonLevelLabel);
        Controls.Add(FimonSpeedLabel);
        Controls.Add(FimonHpLabel);
        Controls.Add(FimonAttackLabel);
        Controls.Add(FimonNameBox);
        Controls.Add(FimonNameLabel);
        Controls.Add(FimonTypeLabel);
        Controls.Add(FimonTypeBox);
        Name = "FimonForm";
        Text = "AddFimon";
        ((System.ComponentModel.ISupportInitialize)FimonAttackNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)FimonHpNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)FimonSpeedNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)FimonLevelNumeric).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    protected ComboBox FimonTypeBox;
    private Label FimonTypeLabel;
    private Label FimonNameLabel;
    protected TextBox FimonNameBox;
    private Label FimonAttackLabel;
    private Label FimonHpLabel;
    private Label FimonSpeedLabel;
    private Label FimonLevelLabel;
    private Label FimonDescriptionLabel;
    protected TextBox FimonDescriptionBox;
    private Label StatusLabel;
    protected Label CurrentStatusLabel;
    protected NumericUpDown FimonAttackNumeric;
    protected NumericUpDown FimonHpNumeric;
    protected NumericUpDown FimonSpeedNumeric;
    protected NumericUpDown FimonLevelNumeric;
    private Button ExitButton;
}