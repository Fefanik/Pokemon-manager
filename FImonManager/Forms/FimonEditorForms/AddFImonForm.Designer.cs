namespace FimonManager.Forms.FimonEditorForms;

partial class AddFimonForm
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
        AddFimon = new Button();
        ((System.ComponentModel.ISupportInitialize)FimonAttackNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)FimonHpNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)FimonSpeedNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)FimonLevelNumeric).BeginInit();
        SuspendLayout();
        // 
        // AddFimon
        // 
        AddFimon.BackColor = Color.Yellow;
        AddFimon.Location = new Point(15, 353);
        AddFimon.Name = "AddFimon";
        AddFimon.Size = new Size(94, 29);
        AddFimon.TabIndex = 8;
        AddFimon.Text = "Add Fimon";
        AddFimon.UseVisualStyleBackColor = false;
        AddFimon.Click += AddFimon_Click;
        // 
        // AddFimonForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(557, 400);
        Controls.Add(AddFimon);
        Name = "AddFimonForm";
        Text = "AddFimonForm";
        Controls.SetChildIndex(FimonTypeBox, 0);
        Controls.SetChildIndex(FimonNameBox, 0);
        Controls.SetChildIndex(FimonDescriptionBox, 0);
        Controls.SetChildIndex(CurrentStatusLabel, 0);
        Controls.SetChildIndex(FimonAttackNumeric, 0);
        Controls.SetChildIndex(FimonHpNumeric, 0);
        Controls.SetChildIndex(FimonSpeedNumeric, 0);
        Controls.SetChildIndex(FimonLevelNumeric, 0);
        Controls.SetChildIndex(AddFimon, 0);
        ((System.ComponentModel.ISupportInitialize)FimonAttackNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)FimonHpNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)FimonSpeedNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)FimonLevelNumeric).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button AddFimon;
}