namespace WindowsFormsApp1
{
	partial class LoginForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null)) components.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.labelTitle = new System.Windows.Forms.Label();
			this.labelUser = new System.Windows.Forms.Label();
			this.labelPass = new System.Windows.Forms.Label();
			this.textUser = new System.Windows.Forms.TextBox();
			this.textPass = new System.Windows.Forms.TextBox();
			this.buttonLogin = new System.Windows.Forms.Button();
			this.buttonExit = new System.Windows.Forms.Button();
			this.SuspendLayout();
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(480, 320);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Вход в систему";
			this.labelTitle.AutoSize = true;
			this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
			this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(72, 160, 103);
			this.labelTitle.Location = new System.Drawing.Point(140, 24);
			this.labelTitle.Text = "Авторизация";
			this.labelUser.AutoSize = true;
			this.labelUser.Location = new System.Drawing.Point(64, 96);
			this.labelUser.Text = "Имя пользователя:";
			this.labelPass.AutoSize = true;
			this.labelPass.Location = new System.Drawing.Point(64, 152);
			this.labelPass.Text = "Пароль:";
			this.textUser.Location = new System.Drawing.Point(200, 92);
			this.textUser.Width = 220;
			this.textPass.Location = new System.Drawing.Point(200, 148);
			this.textPass.Width = 220;
			this.textPass.UseSystemPasswordChar = true;
			this.buttonLogin.Location = new System.Drawing.Point(96, 220);
			this.buttonLogin.Size = new System.Drawing.Size(120, 36);
			this.buttonLogin.Text = "Войти";
			this.buttonLogin.Click += new System.EventHandler(this.buttonLogin_Click);
			this.buttonExit.Location = new System.Drawing.Point(264, 220);
			this.buttonExit.Size = new System.Drawing.Size(120, 36);
			this.buttonExit.Text = "Выход";
			this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
			this.Controls.Add(this.labelTitle);
			this.Controls.Add(this.labelUser);
			this.Controls.Add(this.labelPass);
			this.Controls.Add(this.textUser);
			this.Controls.Add(this.textPass);
			this.Controls.Add(this.buttonLogin);
			this.Controls.Add(this.buttonExit);
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private System.Windows.Forms.Label labelTitle;
		private System.Windows.Forms.Label labelUser;
		private System.Windows.Forms.Label labelPass;
		private System.Windows.Forms.TextBox textUser;
		private System.Windows.Forms.TextBox textPass;
		private System.Windows.Forms.Button buttonLogin;
		private System.Windows.Forms.Button buttonExit;
	}
}
