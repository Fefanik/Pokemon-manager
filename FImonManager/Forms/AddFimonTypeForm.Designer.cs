namespace FimonManager.Forms
{
    partial class AddFimonTypeForm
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
            AddFimonType = new Button();
            StatusLabel = new Label();
            FimonTypeBox = new TextBox();
            FimonTypeLabel = new Label();
            CurrentStatusLabel = new Label();
            ExitFimonTypeForm = new Button();
            SuspendLayout();
            // 
            // AddFimonType
            // 
            AddFimonType.BackColor = Color.Lime;
            AddFimonType.ForeColor = Color.Black;
            AddFimonType.Location = new Point(111, 126);
            AddFimonType.Name = "AddFimonType";
            AddFimonType.Size = new Size(134, 30);
            AddFimonType.TabIndex = 2;
            AddFimonType.Text = "AddFimonType";
            AddFimonType.UseVisualStyleBackColor = false;
            AddFimonType.Click += AddFimonType_Click;
            // 
            // StatusLabel
            // 
            StatusLabel.AutoSize = true;
            StatusLabel.BackColor = Color.DeepSkyBlue;
            StatusLabel.ForeColor = Color.Black;
            StatusLabel.Location = new Point(12, 75);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(52, 20);
            StatusLabel.TabIndex = 1;
            StatusLabel.Text = "Status:";
            // 
            // FimonTypeBox
            // 
            FimonTypeBox.Location = new Point(111, 30);
            FimonTypeBox.MaxLength = 10;
            FimonTypeBox.Name = "FimonTypeBox";
            FimonTypeBox.Size = new Size(125, 27);
            FimonTypeBox.TabIndex = 1;
            // 
            // FimonTypeLabel
            // 
            FimonTypeLabel.AutoSize = true;
            FimonTypeLabel.BackColor = Color.DeepPink;
            FimonTypeLabel.ForeColor = Color.Black;
            FimonTypeLabel.Location = new Point(12, 33);
            FimonTypeLabel.Name = "FimonTypeLabel";
            FimonTypeLabel.Size = new Size(86, 20);
            FimonTypeLabel.TabIndex = 3;
            FimonTypeLabel.Text = "Fimon type:";
            // 
            // CurrentStatusLabel
            // 
            CurrentStatusLabel.AutoSize = true;
            CurrentStatusLabel.ForeColor = Color.Black;
            CurrentStatusLabel.Location = new Point(111, 75);
            CurrentStatusLabel.Name = "CurrentStatusLabel";
            CurrentStatusLabel.Size = new Size(152, 20);
            CurrentStatusLabel.TabIndex = 4;
            CurrentStatusLabel.Text = "Enter new Fimon type";
            // 
            // ExitFimonTypeForm
            // 
            ExitFimonTypeForm.BackColor = Color.PaleVioletRed;
            ExitFimonTypeForm.ForeColor = Color.Black;
            ExitFimonTypeForm.Location = new Point(318, 169);
            ExitFimonTypeForm.Name = "ExitFimonTypeForm";
            ExitFimonTypeForm.Size = new Size(94, 29);
            ExitFimonTypeForm.TabIndex = 3;
            ExitFimonTypeForm.Text = "Exit";
            ExitFimonTypeForm.UseVisualStyleBackColor = false;
            ExitFimonTypeForm.Click += ExitFimonTypeForm_Click;
            // 
            // AddFimonTypeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Chartreuse;
            ClientSize = new Size(424, 210);
            Controls.Add(ExitFimonTypeForm);
            Controls.Add(CurrentStatusLabel);
            Controls.Add(FimonTypeLabel);
            Controls.Add(FimonTypeBox);
            Controls.Add(StatusLabel);
            Controls.Add(AddFimonType);
            ForeColor = SystemColors.Control;
            Name = "AddFimonTypeForm";
            Text = "AddFimonTypeForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AddFimonType;
        private Label StatusLabel;
        private TextBox FimonTypeBox;
        private Label FimonTypeLabel;
        private Label CurrentStatusLabel;
        private Button ExitFimonTypeForm;
    }
}