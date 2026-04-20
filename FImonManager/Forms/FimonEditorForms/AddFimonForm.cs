namespace FimonManager.Forms.FimonEditorForms;

public partial class AddFimonForm : FimonForm
{
    public AddFimonForm(Fimondex fimondex) : base(fimondex)
    {
        InitializeComponent();
    }

    public AddFimonForm() : base()
    {
        InitializeComponent();
    }

    private void AddFimon_Click(object sender, EventArgs e)
    {
        string name = FimonNameBox.Text;
        string type = FimonTypeBox.Text;
        int attack = (int)FimonAttackNumeric.Value;
        int hp = (int)FimonHpNumeric.Value;
        int speed = (int)FimonSpeedNumeric.Value;
        int level = (int)FimonLevelNumeric.Value;
        string description = FimonDescriptionBox.Text;
        Fimondex.AddFimon(name, type, attack, hp, speed, level, description);
        CurrentStatusLabel.Text = "Fimon was successfully added";
    }
}
