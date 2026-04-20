namespace FimonManager.Forms;

public partial class AddFimonTypeForm : Form
{
    private readonly Fimondex Fimondex;
    private void SetWindowSize()
    {
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = MaximumSize = Size;
    }

    public AddFimonTypeForm(Fimondex fimondex)
    {
        InitializeComponent();
        Fimondex = fimondex;
        SetWindowSize();
    }

    private void AddFimonType_Click(object sender, EventArgs e)
    {
        string fimonTypeText = FimonTypeBox.Text.ToLower().Trim();
        if (Fimondex.FimonTypes.Contains(fimonTypeText) || fimonTypeText == "default")
        {
            CurrentStatusLabel.Text = "Type you entered already exists";
            return;
        }
        Fimondex.AddFimonCategory(fimonTypeText);
        CurrentStatusLabel.Text = "Type was successfully added";
    }

    private void ExitFimonTypeForm_Click(object sender, EventArgs e)
    {
        Close();
    }
}
