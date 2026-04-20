using FimonManager.DatabaseAccessClasses;

namespace FimonManager.Forms.FimonEditorForms;

public partial class EditFimonForm : FimonForm
{
    private readonly Fimon Fimon;
    private void SetLabels()
    {
        FimonNameBox.Text = Fimon.Name;
        FimonTypeBox.Text = Fimon.Type;
        FimonAttackNumeric.Value = Fimon.Attack;
        FimonHpNumeric.Value = Fimon.Hp;
        FimonSpeedNumeric.Value = Fimon.Speed;
        FimonLevelNumeric.Value = Fimon.Level;
        FimonDescriptionBox.Text = Fimon.Description;
    }
    public EditFimonForm(Fimondex fimondex, Fimon fimon) : base(fimondex)
    {
        InitializeComponent();
        Fimon = fimon;
        SetLabels();
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Constructor is required for Windows forms designer.
    public EditFimonForm() : base()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Constructor is required for Windows forms designer.
    {
        InitializeComponent();
    }

    private void EditFimon_Click(object sender, EventArgs e)
    {
        Fimon.SetFimonAttributes(FimonNameBox.Text, FimonTypeBox.Text, (int)FimonAttackNumeric.Value,
            (int)FimonHpNumeric.Value, (int)FimonSpeedNumeric.Value,
            (int)FimonLevelNumeric.Value, FimonDescriptionBox.Text);
        AllFimonTableAccess.ModifyFimon(Fimon);
        CurrentStatusLabel.Text = "Fimon was successfully modified";
    }
}
