namespace FimonManager.Forms;
partial class LoginForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        WelcomeLabel = new Label();
        UsernameLabel = new Label();
        PasswordLabel = new Label();
        registerLabel = new Label();
        UsernameBox = new TextBox();
        PasswordBox = new TextBox();
        Register = new Button();
        Login = new Button();
        StatusLabel = new Label();
        CurrentStatusLabel = new Label();
        SuspendLayout();
        // 
        // WelcomeLabel
        // 
        WelcomeLabel.AutoSize = true;
        WelcomeLabel.BackColor = Color.Chartreuse;
        WelcomeLabel.Font = new Font("MV Boli", 15F);
        WelcomeLabel.Location = new Point(65, 23);
        WelcomeLabel.Name = "WelcomeLabel";
        WelcomeLabel.Size = new Size(338, 32);
        WelcomeLabel.TabIndex = 0;
        WelcomeLabel.Text = "Welcome to Fimon Manager";
        // 
        // UsernameLabel
        // 
        UsernameLabel.AutoSize = true;
        UsernameLabel.BackColor = Color.Chartreuse;
        UsernameLabel.ForeColor = Color.MediumBlue;
        UsernameLabel.Location = new Point(95, 130);
        UsernameLabel.Name = "UsernameLabel";
        UsernameLabel.Size = new Size(78, 20);
        UsernameLabel.TabIndex = 1;
        UsernameLabel.Text = "Username:";
        // 
        // PasswordLabel
        // 
        PasswordLabel.AutoSize = true;
        PasswordLabel.ForeColor = Color.MediumBlue;
        PasswordLabel.Location = new Point(95, 163);
        PasswordLabel.Name = "PasswordLabel";
        PasswordLabel.Size = new Size(73, 20);
        PasswordLabel.TabIndex = 2;
        PasswordLabel.Text = "Password:";
        // 
        // registerLabel
        // 
        registerLabel.AutoSize = true;
        registerLabel.Location = new Point(12, 324);
        registerLabel.Name = "registerLabel";
        registerLabel.Size = new Size(292, 20);
        registerLabel.TabIndex = 3;
        registerLabel.Text = "Please register if you don´t have an account";
        // 
        // UsernameBox
        // 
        UsernameBox.Location = new Point(179, 127);
        UsernameBox.Name = "UsernameBox";
        UsernameBox.Size = new Size(125, 27);
        UsernameBox.TabIndex = 1;
        // 
        // PasswordBox
        // 
        PasswordBox.Location = new Point(179, 160);
        PasswordBox.Name = "PasswordBox";
        PasswordBox.PasswordChar = '*';
        PasswordBox.Size = new Size(125, 27);
        PasswordBox.TabIndex = 2;
        // 
        // Register
        // 
        Register.BackColor = Color.Violet;
        Register.Location = new Point(376, 315);
        Register.Name = "Register";
        Register.Size = new Size(94, 29);
        Register.TabIndex = 4;
        Register.Text = "Register";
        Register.UseVisualStyleBackColor = false;
        Register.Click += Register_Click;
        // 
        // Login
        // 
        Login.BackColor = Color.Yellow;
        Login.Location = new Point(189, 240);
        Login.Name = "Login";
        Login.Size = new Size(94, 29);
        Login.TabIndex = 3;
        Login.Text = "Login";
        Login.UseVisualStyleBackColor = false;
        Login.Click += Login_Click;
        // 
        // StatusLabel
        // 
        StatusLabel.AutoSize = true;
        StatusLabel.BackColor = Color.Chartreuse;
        StatusLabel.ForeColor = Color.MediumBlue;
        StatusLabel.Location = new Point(95, 197);
        StatusLabel.Name = "StatusLabel";
        StatusLabel.Size = new Size(52, 20);
        StatusLabel.TabIndex = 9;
        StatusLabel.Text = "Status:";
        // 
        // CurrentStatusLabel
        // 
        CurrentStatusLabel.AutoSize = true;
        CurrentStatusLabel.ForeColor = Color.Black;
        CurrentStatusLabel.Location = new Point(179, 197);
        CurrentStatusLabel.Name = "CurrentStatusLabel";
        CurrentStatusLabel.Size = new Size(263, 20);
        CurrentStatusLabel.TabIndex = 10;
        CurrentStatusLabel.Text = "Enter username and password to login";
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Chartreuse;
        BackgroundImageLayout = ImageLayout.Stretch;
        ClientSize = new Size(482, 353);
        Controls.Add(CurrentStatusLabel);
        Controls.Add(StatusLabel);
        Controls.Add(Login);
        Controls.Add(Register);
        Controls.Add(PasswordBox);
        Controls.Add(UsernameBox);
        Controls.Add(registerLabel);
        Controls.Add(PasswordLabel);
        Controls.Add(UsernameLabel);
        Controls.Add(WelcomeLabel);
        Font = new Font("Segoe UI", 9F);
        Name = "LoginForm";
        Text = "Login";
        Enter += Login_Click;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label WelcomeLabel;
    private Label UsernameLabel;
    private Label PasswordLabel;
    private Label registerLabel;
    private TextBox UsernameBox;
    private TextBox PasswordBox;
    private Button Register;
    private Button Login;
    private Label StatusLabel;
    private Label CurrentStatusLabel;
}
