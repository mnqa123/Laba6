namespace WindowsFormsApp1
{
	partial class ProductionCalculatorForm
	{
		private System.ComponentModel.IContainer components = null;
		protected override void Dispose(bool disposing){ if(disposing && components!=null) components.Dispose(); base.Dispose(disposing);} 
		private void InitializeComponent()
		{
			this.labelTitle = new System.Windows.Forms.Label();
			this.comboProdType = new System.Windows.Forms.ComboBox();
			this.comboMatType = new System.Windows.Forms.ComboBox();
			this.numQty = new System.Windows.Forms.NumericUpDown();
			this.numA = new System.Windows.Forms.NumericUpDown();
			this.numB = new System.Windows.Forms.NumericUpDown();
			this.buttonCalc = new System.Windows.Forms.Button();
			this.buttonHelp = new System.Windows.Forms.Button();
			this.labelResult = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numA)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numB)).BeginInit();
			this.SuspendLayout();
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(700, 360);
			this.Text = "Калькулятор материалов для производства";
			this.labelTitle.AutoSize = true; this.labelTitle.Font = new System.Drawing.Font("Segoe UI",14F,System.Drawing.FontStyle.Bold); this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(72,160,103); this.labelTitle.Location = new System.Drawing.Point(16,16); this.labelTitle.Text = "Калькулятор материалов для производства";
			int x=20,y=64,step=36; AddLabel("Тип продукции:",x,y); this.comboProdType.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList; this.comboProdType.Location=new System.Drawing.Point(180,y); this.comboProdType.Width=360; y+=step;
			AddLabel("Тип материала:",x,y); this.comboMatType.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList; this.comboMatType.Location=new System.Drawing.Point(180,y); this.comboMatType.Width=360; y+=step;
			AddLabel("Количество продукции:",x,y); this.numQty.Location=new System.Drawing.Point(180,y); this.numQty.Minimum=1; this.numQty.Maximum=1000000; this.numQty.Value=25; y+=step;
			AddLabel("Параметр продукции 1:",x,y); this.numA.Location=new System.Drawing.Point(180,y); this.numA.DecimalPlaces=2; this.numA.Minimum=0; this.numA.Maximum=1000000; this.numA.Value=3; y+=step;
			AddLabel("Параметр продукции 2:",x,y); this.numB.Location=new System.Drawing.Point(180,y); this.numB.DecimalPlaces=2; this.numB.Minimum=0; this.numB.Maximum=1000000; this.numB.Value=2; y+=step+10;
			this.buttonCalc.Location=new System.Drawing.Point(180,y); this.buttonCalc.Size=new System.Drawing.Size(180,40); this.buttonCalc.Text="Рассчитать"; this.buttonCalc.Click+=new System.EventHandler(this.buttonCalc_Click);
			this.buttonHelp.Location=new System.Drawing.Point(370,y); this.buttonHelp.Size=new System.Drawing.Size(120,40); this.buttonHelp.Text="Справка"; this.buttonHelp.Click+=new System.EventHandler(this.buttonHelp_Click);
			this.labelResult.AutoSize=true; this.labelResult.ForeColor=System.Drawing.Color.FromArgb(72,160,103); this.labelResult.Location=new System.Drawing.Point(180,y+56); this.labelResult.Width=460;
			this.Controls.AddRange(new System.Windows.Forms.Control[]{this.labelTitle,this.comboProdType,this.comboMatType,this.numQty,this.numA,this.numB,this.buttonCalc,this.buttonHelp,this.labelResult});
			((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numA)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numB)).EndInit();
			this.ResumeLayout(false);
		}
		private void AddLabel(string t,int x,int y){var l=new System.Windows.Forms.Label();l.Text=t;l.Location=new System.Drawing.Point(x,y+6);l.AutoSize=true;this.Controls.Add(l);} 
		private System.Windows.Forms.Label labelTitle; private System.Windows.Forms.ComboBox comboProdType; private System.Windows.Forms.ComboBox comboMatType; private System.Windows.Forms.NumericUpDown numQty; private System.Windows.Forms.NumericUpDown numA; private System.Windows.Forms.NumericUpDown numB; private System.Windows.Forms.Button buttonCalc; private System.Windows.Forms.Button buttonHelp; private System.Windows.Forms.Label labelResult;
	}
}
