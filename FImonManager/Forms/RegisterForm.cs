using FimonManager.DatabaseAccessClasses;

namespace FimonManager.Forms;
public partial class RegisterForm : Form
{
    private void SetWindowSize()
    {
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = MaximumSize = Size;
    }

    public RegisterForm()
    {
        InitializeComponent();
        SetWindowSize();
    }

    private void RegisterButton_Click(object sender, EventArgs e)
    {
        string username = UsernameBox.Text;
        string password = PasswordBox.Text;
        string password2 = PasswordRepeatBox.Text;
        if (username == "")
        {
            StatusLabel.Text = "Username is empty, please enter username";
            return;
        }
        if (!password.Equals(password2))
        {
            StatusLabel.Text = "Your passwords do not match";
            return;
        }
        if (UserLoginsTableAccess.CheckUsernameExistence(username))
        {
            StatusLabel.Text = "Username already exits, choose different username";
            return;
        }
        UserLoginsTableAccess.AddUser(username, password);
        StatusLabel.Text = "You were successfully registered, you may return to login screen";
    }

    private void LoginButton_Click(object sender, EventArgs e)
    {
        Close();
    }
}
