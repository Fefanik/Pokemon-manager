namespace FimonManager.Forms;
partial class RegisterForm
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
        RegisterButton = new Button();
        PasswordRepeatBox = new TextBox();
        PasswordBox = new TextBox();
        UsernameBox = new TextBox();
        UsernameLabel = new Label();
        PasswordLabel = new Label();
        PasswordRepeatLabel = new Label();
        RegisterText = new Label();
        StatusLabel = new Label();
        LoginButton = new Button();
        StatusTextLabel = new Label();
        SuspendLayout();
        // 
        // RegisterButton
        // 
        RegisterButton.BackColor = Color.Violet;
        RegisterButton.Location = new Point(203, 309);
        RegisterButton.Name = "RegisterButton";
        RegisterButton.Size = new Size(125, 29);
        RegisterButton.TabIndex = 4;
        RegisterButton.Text = "Register";
        RegisterButton.UseVisualStyleBackColor = false;
        RegisterButton.Click += RegisterButton_Click;
        // 
        // PasswordRepeatBox
        // 
        PasswordRepeatBox.Location = new Point(203, 201);
        PasswordRepeatBox.MaxLength = 60;
        PasswordRepeatBox.Name = "PasswordRepeatBox";
        PasswordRepeatBox.PasswordChar = '*';
        PasswordRepeatBox.Size = new Size(125, 27);
        PasswordRepeatBox.TabIndex = 3;
        // 
        // PasswordBox
        // 
        PasswordBox.Location = new Point(203, 158);
        PasswordBox.MaxLength = 60;
        PasswordBox.Name = "PasswordBox";
        PasswordBox.PasswordChar = '*';
        PasswordBox.Size = new Size(125, 27);
        PasswordBox.TabIndex = 2;
        // 
        // UsernameBox
        // 
        UsernameBox.Location = new Point(203, 117);
        UsernameBox.MaxLength = 60;
        UsernameBox.Name = "UsernameBox";
        UsernameBox.Size = new Size(125, 27);
        UsernameBox.TabIndex = 1;
        // 
        // UsernameLabel
        // 
        UsernameLabel.AutoSize = true;
        UsernameLabel.BackColor = Color.Transparent;
        UsernameLabel.ForeColor = Color.RoyalBlue;
        UsernameLabel.Location = new Point(88, 124);
        UsernameLabel.Name = "UsernameLabel";
        UsernameLabel.Size = new Size(78, 20);
        UsernameLabel.TabIndex = 4;
        UsernameLabel.Text = "Username:";
        // 
        // PasswordLabel
        // 
        PasswordLabel.AutoSize = true;
        PasswordLabel.ForeColor = Color.RoyalBlue;
        PasswordLabel.Location = new Point(88, 165);
        PasswordLabel.Name = "PasswordLabel";
        PasswordLabel.Size = new Size(73, 20);
        PasswordLabel.TabIndex = 5;
        PasswordLabel.Text = "Password:";
        // 
        // PasswordRepeatLabel
        // 
        PasswordRepeatLabel.AutoSize = true;
        PasswordRepeatLabel.ForeColor = Color.RoyalBlue;
        PasswordRepeatLabel.Location = new Point(88, 204);
        PasswordRepeatLabel.Name = "PasswordRepeatLabel";
        PasswordRepeatLabel.Size = new Size(73, 20);
        PasswordRepeatLabel.TabIndex = 6;
        PasswordRepeatLabel.Text = "Password:";
        // 
        // RegisterText
        // 
        RegisterText.AutoSize = true;
        RegisterText.Font = new Font("Segoe UI", 12F);
        RegisterText.ForeColor = Color.DarkOrchid;
        RegisterText.Location = new Point(33, 9);
        RegisterText.Name = "RegisterText";
        RegisterText.Size = new Size(465, 28);
        RegisterText.TabIndex = 7;
        RegisterText.Text = "Please type your username and password to register\r\n";
        // 
        // StatusLabel
        // 
        StatusLabel.AutoSize = true;
        StatusLabel.BackColor = Color.Transparent;
        StatusLabel.ForeColor = Color.Indigo;
        StatusLabel.Location = new Point(108, 267);
        StatusLabel.Name = "StatusLabel";
        StatusLabel.Size = new Size(253, 20);
        StatusLabel.TabIndex = 8;
        StatusLabel.Text = "Please enter username and password";
        // 
        // LoginButton
        // 
        LoginButton.BackColor = Color.Yellow;
        LoginButton.Location = new Point(433, 309);
        LoginButton.Name = "LoginButton";
        LoginButton.Size = new Size(88, 29);
        LoginButton.TabIndex = 5;
        LoginButton.Text = "Login";
        LoginButton.UseVisualStyleBackColor = false;
        LoginButton.Click += LoginButton_Click;
        // 
        // StatusTextLabel
        // 
        StatusTextLabel.AutoSize = true;
        StatusTextLabel.Font = new Font("Segoe UI", 12F);
        StatusTextLabel.ForeColor = Color.Red;
        StatusTextLabel.Location = new Point(33, 260);
        StatusTextLabel.Name = "StatusTextLabel";
        StatusTextLabel.Size = new Size(69, 28);
        StatusTextLabel.TabIndex = 10;
        StatusTextLabel.Text = "Status:";
        // 
        // RegisterForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Chartreuse;
        ClientSize = new Size(542, 353);
        Controls.Add(StatusTextLabel);
        Controls.Add(LoginButton);
        Controls.Add(StatusLabel);
        Controls.Add(RegisterText);
        Controls.Add(PasswordRepeatLabel);
        Controls.Add(PasswordLabel);
        Controls.Add(UsernameLabel);
        Controls.Add(UsernameBox);
        Controls.Add(PasswordBox);
        Controls.Add(PasswordRepeatBox);
        Controls.Add(RegisterButton);
        Name = "RegisterForm";
        Text = "Register";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button RegisterButton;
    private TextBox PasswordRepeatBox;
    private TextBox PasswordBox;
    private TextBox UsernameBox;
    private Label UsernameLabel;
    private Label PasswordLabel;
    private Label PasswordRepeatLabel;
    private Label RegisterText;
    private Label StatusLabel;
    private Button LoginButton;
    private Label StatusTextLabel;
    }
