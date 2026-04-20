using FimonManager.DatabaseAccessClasses;

namespace FimonManager.Forms;

public partial class LoginForm : Form
{
    private void SetWindowSize()
    {
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = MaximumSize = Size;
    }

    public LoginForm()
    {
        InitializeComponent();
        SetWindowSize();
    }

    private void Login_Click(object sender, EventArgs e)
    {
        string username = UsernameBox.Text;
        string password = PasswordBox.Text;
        if (UserLoginsTableAccess.CheckUserExistence(username, password))
        {
            Hide();
            FimondexForm form = new(username);
            form.ShowDialog();
            Show();
            UsernameBox.Text = "";
            PasswordBox.Text = "";
            CurrentStatusLabel.Text = "Enter username and password to login";
            return;
        }
        CurrentStatusLabel.Text = "User with this password does not exist";
    }

    private void Register_Click(object sender, EventArgs e)
    {
        Hide();
        RegisterForm registerForm = new();
        registerForm.ShowDialog();
        Show();
    }
}
