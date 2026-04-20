
using FimonManager.Forms.FimonEditorForms;
using System.ComponentModel;
namespace FimonManager.Forms;

public partial class FimondexForm : Form
{
    private readonly Fimondex Fimondex;

    private void SetFilterFimonBox()
    {
        List<string> types = [.. Fimondex.FimonTypes]; // ToList
        types.Add("default");
        FilterFimonBox.DataSource = types;
    }

    private void SetSortByBox()
    {
        SortByBox.DataSource = new List<string> { "name", "attack", "hp", "speed", "level", "default" };
    }

    private void SetWindowSize()
    {
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = MaximumSize = Size;
    }

    private void SetGrid()
    {
        FimondexGrid.DataSource = Fimondex.Fimons;
        FimondexGrid.DefaultCellStyle.BackColor = Color.Beige;
        FimondexGrid.ClearSelection();
    }

    public FimondexForm(string username)
    {
        InitializeComponent();
        Fimondex = new(username);
        SetWindowSize();
        SetFilterFimonBox();
        SetSortByBox();
        SetGrid();
    }

    private void AddFimon_Click(object sender, EventArgs e)
    {
        Hide();
        AddFimonForm addFimonForm = new(Fimondex);
        addFimonForm.ShowDialog();
        Show();
    }

    private void RemoveFimons_Click(object sender, EventArgs e)
    {
        foreach (DataGridViewRow row in FimondexGrid.SelectedRows)
        {
            Fimon? Fimon = row.DataBoundItem as Fimon ?? throw new Exception("Selected Fimon is null");
            FimondexGrid.Rows.Remove(row);
            Fimondex.RemoveFimon(Fimon);
        }
        FimondexGrid.DataSource = Fimondex.Fimons;
    }

    private void AddFimonType_Click(object sender, EventArgs e)
    {
        Hide();
        AddFimonTypeForm fimonTypeForm = new(Fimondex);
        fimonTypeForm.ShowDialog();
        Show();
        FilterFimonBox.DataSource = null;
        SetFilterFimonBox();
    }

    private void Logout_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void EditButton_Click(object sender, EventArgs e)
    {
        foreach (DataGridViewRow row in FimondexGrid.SelectedRows)
        {
            Fimon? Fimon = row.DataBoundItem as Fimon ?? throw new Exception("Selected Fimon is null");
            Hide();
            EditFimonForm fimonTypeForm = new(Fimondex, Fimon);
            fimonTypeForm.ShowDialog();
            Show();
        }
    }
    private static BindingList<Fimon> ToBindingList(List<Fimon> list)
    {
        return new BindingList<Fimon>(list);
    }

    private BindingList<Fimon> FilterFimonsByType()
    {
        return ToBindingList(Fimondex.Fimons
            .Where(fimon => fimon.Type.Equals(FilterFimonBox.SelectedValue))
            .ToList());
    }

    private void FilterByType_Click(object sender, EventArgs e)
    {
        if (FilterFimonBox.SelectedValue!.Equals("default"))
        {
            SetGrid();
            return;
        }
        FimondexGrid.DataSource = FilterFimonsByType();
    }

    private void SetGridSourceToOrdered(List<Fimon> sortedFimons)
    {
        FimondexGrid.DataSource = ToBindingList(sortedFimons);
    }

    private void SortByButton_Click(object sender, EventArgs e)
    {
        BindingList<Fimon> DataSourceToBindingList = (BindingList<Fimon>)FimondexGrid.DataSource;
        switch (SortByBox.SelectedValue)
        {
            case "name":
                SetGridSourceToOrdered([.. DataSourceToBindingList.OrderByDescending(item => item.Name)]); //ToList
                return;
            case "attack":
                SetGridSourceToOrdered([.. DataSourceToBindingList.OrderByDescending(item => item.Attack)]); //ToList
                return;
            case "hp":
                SetGridSourceToOrdered([.. DataSourceToBindingList.OrderByDescending(item => item.Hp)]); //ToList
                return;
            case "speed":
                SetGridSourceToOrdered([.. DataSourceToBindingList.OrderByDescending(item => item.Speed)]); //ToList
                return;
            case "level":
                SetGridSourceToOrdered([.. DataSourceToBindingList.OrderByDescending(item => item.Level)]); //ToList
                return;
            default:
                FimondexGrid.DataSource = Fimondex.Fimons;
                return;
        }
    }


    private async void ExportToJsonButton_Click(object sender, EventArgs e)
    {
        List<Fimon> fimonsCopy = Fimondex.Fimons.Select(fimon => fimon.Clone()).ToList();
        bool status = await JsonExport.ExportFimondexToJson(fimonsCopy, Fimondex.Username, JsonExport.GetOptions());
        string message = "Fimons were successfully exported";
        if (!status)
        {
            message = "There was error exporting data";
        }
        MessageBox.Show(message, "Export Status");
    }

    private void ClearSelection_Click(object sender, EventArgs e)
    {
        FimondexGrid.ClearSelection();
    }
}
