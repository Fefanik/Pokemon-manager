namespace FimonManager.Forms.FimonEditorForms;

public partial class FimonForm : Form
{
    protected Fimondex Fimondex;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Constructor is required for Windows forms designer.
    public FimonForm()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Constructor is required for Windows forms designer.
    {
        InitializeComponent();
    }

    private void SetWindowSize()
    {
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = MaximumSize = Size;
    }

    public FimonForm(Fimondex fimondex)
    {
        InitializeComponent();
        Fimondex = fimondex;
        FimonTypeBox.DataSource = Fimondex.FimonTypes.ToList();
        SetWindowSize();
    }

    private void ExitButton_Click(object sender, EventArgs e)
    {
        Close();
    }
}
