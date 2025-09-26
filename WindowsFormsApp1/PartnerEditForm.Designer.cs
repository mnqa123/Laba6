namespace WindowsFormsApp1
{
	partial class PartnerEditForm
	{
		private System.ComponentModel.IContainer components = null;
		protected override void Dispose(bool disposing){ if(disposing && components!=null) components.Dispose(); base.Dispose(disposing);} 
		private void InitializeComponent()
		{
			this.labelTitle = new System.Windows.Forms.Label();
			this.textName = new System.Windows.Forms.TextBox();
			this.textType = new System.Windows.Forms.TextBox();
			this.numericRating = new System.Windows.Forms.NumericUpDown();
			this.textAddress = new System.Windows.Forms.TextBox();
			this.textDirector = new System.Windows.Forms.TextBox();
			this.textPhone = new System.Windows.Forms.TextBox();
			this.textEmail = new System.Windows.Forms.TextBox();
			this.btnSave = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.numericRating)).BeginInit();
			this.SuspendLayout();
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(700, 420);
			this.Text = "Редактирование партнёра";
			this.labelTitle.AutoSize = true; this.labelTitle.Font = new System.Drawing.Font("Segoe UI",14F,System.Drawing.FontStyle.Bold); this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(72,160,103); this.labelTitle.Location = new System.Drawing.Point(16,16); this.labelTitle.Text = "Добавление партнёра";
			int x1 = 20, x2 = 220, y = 60, step = 36, w = 440;
			AddLabel("Наименование компании *:", x1, y); this.textName.Location = new System.Drawing.Point(x2, y); this.textName.Width = w; y += step;
			AddLabel("Тип партнёра:", x1, y); this.textType.Location = new System.Drawing.Point(x2, y); this.textType.Width = w; y += step;
			AddLabel("Рейтинг:", x1, y); this.numericRating.Location = new System.Drawing.Point(x2, y); this.numericRating.Minimum = 0; this.numericRating.Maximum = 10; y += step;
			AddLabel("Адрес:", x1, y); this.textAddress.Location = new System.Drawing.Point(x2, y); this.textAddress.Width = w; this.textAddress.Height = 60; this.textAddress.Multiline = true; y += 68;
			AddLabel("ФИО директора:", x1, y); this.textDirector.Location = new System.Drawing.Point(x2, y); this.textDirector.Width = w; y += step;
			AddLabel("Телефон компании *:", x1, y); this.textPhone.Location = new System.Drawing.Point(x2, y); this.textPhone.Width = w; y += step;
			AddLabel("Email:", x1, y); this.textEmail.Location = new System.Drawing.Point(x2, y); this.textEmail.Width = w; y += 50;
			this.btnSave.Location = new System.Drawing.Point(x2, y); this.btnSave.Size = new System.Drawing.Size(140, 36); this.btnSave.Text = "Сохранить"; this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
			this.btnCancel.Location = new System.Drawing.Point(x2+160, y); this.btnCancel.Size = new System.Drawing.Size(140, 36); this.btnCancel.Text = "Отмена"; this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			this.Controls.AddRange(new System.Windows.Forms.Control[]{this.labelTitle,this.textName,this.textType,this.numericRating,this.textAddress,this.textDirector,this.textPhone,this.textEmail,this.btnSave,this.btnCancel});
			((System.ComponentModel.ISupportInitialize)(this.numericRating)).EndInit();
			this.ResumeLayout(false);
		}

		private void AddLabel(string text, int x, int y){ var l=new System.Windows.Forms.Label(); l.Text=text; l.Location=new System.Drawing.Point(x,y+3); l.AutoSize=true; this.Controls.Add(l);} 

		private System.Windows.Forms.Label labelTitle; private System.Windows.Forms.TextBox textName; private System.Windows.Forms.TextBox textType; private System.Windows.Forms.NumericUpDown numericRating; private System.Windows.Forms.TextBox textAddress; private System.Windows.Forms.TextBox textDirector; private System.Windows.Forms.TextBox textPhone; private System.Windows.Forms.TextBox textEmail; private System.Windows.Forms.Button btnSave; private System.Windows.Forms.Button btnCancel;
	}
}
