namespace FimonManager.Forms.FimonEditorForms;

partial class EditFimonForm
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
        EditFimon = new Button();
        ((System.ComponentModel.ISupportInitialize)FimonAttackNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)FimonHpNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)FimonSpeedNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)FimonLevelNumeric).BeginInit();
        SuspendLayout();
        // 
        // EditFimon
        // 
        EditFimon.BackColor = Color.Yellow;
        EditFimon.Location = new Point(12, 353);
        EditFimon.Name = "EditFimon";
        EditFimon.Size = new Size(94, 29);
        EditFimon.TabIndex = 8;
        EditFimon.Text = "Edit Fimon";
        EditFimon.UseVisualStyleBackColor = false;
        EditFimon.Click += EditFimon_Click;
        // 
        // EditFimonForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(562, 408);
        Controls.Add(EditFimon);
        Name = "EditFimonForm";
        Text = "EditFimonForm";
        Controls.SetChildIndex(FimonTypeBox, 0);
        Controls.SetChildIndex(FimonNameBox, 0);
        Controls.SetChildIndex(FimonDescriptionBox, 0);
        Controls.SetChildIndex(CurrentStatusLabel, 0);
        Controls.SetChildIndex(FimonAttackNumeric, 0);
        Controls.SetChildIndex(FimonHpNumeric, 0);
        Controls.SetChildIndex(FimonSpeedNumeric, 0);
        Controls.SetChildIndex(FimonLevelNumeric, 0);
        Controls.SetChildIndex(EditFimon, 0);
        ((System.ComponentModel.ISupportInitialize)FimonAttackNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)FimonHpNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)FimonSpeedNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)FimonLevelNumeric).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button EditFimon;
}