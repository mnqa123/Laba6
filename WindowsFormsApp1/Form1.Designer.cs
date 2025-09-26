namespace WindowsFormsApp1
{
	partial class Form1
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.numericPartnerId = new System.Windows.Forms.NumericUpDown();
            this.buttonOpenHistory = new System.Windows.Forms.Button();
            this.labelCalc = new System.Windows.Forms.Label();
            this.numericProdType = new System.Windows.Forms.NumericUpDown();
            this.numericMatType = new System.Windows.Forms.NumericUpDown();
            this.numericQty = new System.Windows.Forms.NumericUpDown();
            this.textA = new System.Windows.Forms.TextBox();
            this.textB = new System.Windows.Forms.TextBox();
            this.buttonCalc = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericPartnerId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericProdType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericQty)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID партнёра для истории:";
            // 
            // numericPartnerId
            // 
            this.numericPartnerId.Location = new System.Drawing.Point(150, 12);
            this.numericPartnerId.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericPartnerId.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericPartnerId.Name = "numericPartnerId";
            this.numericPartnerId.Size = new System.Drawing.Size(120, 20);
            this.numericPartnerId.TabIndex = 1;
            this.numericPartnerId.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // buttonOpenHistory
            // 
            this.buttonOpenHistory.Location = new System.Drawing.Point(300, 10);
            this.buttonOpenHistory.Name = "buttonOpenHistory";
            this.buttonOpenHistory.Size = new System.Drawing.Size(180, 23);
            this.buttonOpenHistory.TabIndex = 2;
            this.buttonOpenHistory.Text = "Открыть историю продаж";
            this.buttonOpenHistory.UseVisualStyleBackColor = true;
            this.buttonOpenHistory.Click += new System.EventHandler(this.buttonOpenHistory_Click);
            // 
            // labelCalc
            // 
            this.labelCalc.AutoSize = true;
            this.labelCalc.Location = new System.Drawing.Point(12, 60);
            this.labelCalc.Name = "labelCalc";
            this.labelCalc.Size = new System.Drawing.Size(174, 13);
            this.labelCalc.TabIndex = 3;
            this.labelCalc.Text = "Калькулятор материалов (демо):";
            // 
            // numericProdType
            // 
            this.numericProdType.Location = new System.Drawing.Point(15, 80);
            this.numericProdType.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericProdType.Name = "numericProdType";
            this.numericProdType.Size = new System.Drawing.Size(120, 20);
            this.numericProdType.TabIndex = 4;
            this.numericProdType.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericMatType
            // 
            this.numericMatType.Location = new System.Drawing.Point(120, 80);
            this.numericMatType.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericMatType.Name = "numericMatType";
            this.numericMatType.Size = new System.Drawing.Size(120, 20);
            this.numericMatType.TabIndex = 5;
            this.numericMatType.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericQty
            // 
            this.numericQty.Location = new System.Drawing.Point(225, 80);
            this.numericQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericQty.Name = "numericQty";
            this.numericQty.Size = new System.Drawing.Size(120, 20);
            this.numericQty.TabIndex = 6;
            this.numericQty.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // textA
            // 
            this.textA.Location = new System.Drawing.Point(330, 80);
            this.textA.Name = "textA";
            this.textA.Size = new System.Drawing.Size(100, 20);
            this.textA.TabIndex = 7;
            this.textA.Text = "1.5";
            // 
            // textB
            // 
            this.textB.Location = new System.Drawing.Point(400, 80);
            this.textB.Name = "textB";
            this.textB.Size = new System.Drawing.Size(100, 20);
            this.textB.TabIndex = 8;
            this.textB.Text = "2.0";
            // 
            // buttonCalc
            // 
            this.buttonCalc.Location = new System.Drawing.Point(470, 78);
            this.buttonCalc.Name = "buttonCalc";
            this.buttonCalc.Size = new System.Drawing.Size(75, 23);
            this.buttonCalc.TabIndex = 9;
            this.buttonCalc.Text = "Рассчитать";
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(560, 83);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(0, 13);
            this.labelResult.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericPartnerId);
            this.Controls.Add(this.buttonOpenHistory);
            this.Controls.Add(this.labelCalc);
            this.Controls.Add(this.numericProdType);
            this.Controls.Add(this.numericMatType);
            this.Controls.Add(this.numericQty);
            this.Controls.Add(this.textA);
            this.Controls.Add(this.textB);
            this.Controls.Add(this.buttonCalc);
            this.Controls.Add(this.labelResult);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Главное окно";
            ((System.ComponentModel.ISupportInitialize)(this.numericPartnerId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericProdType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.NumericUpDown numericPartnerId;
		private System.Windows.Forms.Button buttonOpenHistory;
		private System.Windows.Forms.Label labelCalc;
		private System.Windows.Forms.NumericUpDown numericProdType;
		private System.Windows.Forms.NumericUpDown numericMatType;
		private System.Windows.Forms.NumericUpDown numericQty;
		private System.Windows.Forms.TextBox textA;
		private System.Windows.Forms.TextBox textB;
		private System.Windows.Forms.Button buttonCalc;
		private System.Windows.Forms.Label labelResult;
	}
}

