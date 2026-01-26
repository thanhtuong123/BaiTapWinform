namespace BaiTapCSDL
{
	partial class Form1
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
				components.Dispose();
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			this.btRead = new Button();
			this.btNew = new Button();
			this.btDelete = new Button();
			this.btEdit = new Button();
			this.btExit = new Button();
			this.dataGridView1 = new DataGridView();
			this.id = new DataGridViewTextBoxColumn();
			this.name = new DataGridViewTextBoxColumn();

			this.txtId = new TextBox();
			this.txtName = new TextBox();
			this.lblId = new Label();
			this.lblName = new Label();

			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.SuspendLayout();

			// dataGridView1
			this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.id, this.name });
			this.dataGridView1.Location = new Point(12, 12);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowHeadersWidth = 51;
			this.dataGridView1.Size = new Size(450, 333);
			this.dataGridView1.TabIndex = 0;

			// id
			this.id.HeaderText = "Mã";
			this.id.MinimumWidth = 6;
			this.id.Name = "id";
			this.id.Width = 125;

			// name
			this.name.HeaderText = "Tên";
			this.name.MinimumWidth = 6;
			this.name.Name = "name";
			this.name.Width = 200;

			// lblId
			this.lblId.AutoSize = true;
			this.lblId.Location = new Point(490, 30);
			this.lblId.Name = "lblId";
			this.lblId.Size = new Size(29, 20);
			this.lblId.Text = "Mã";

			// txtId
			this.txtId.Location = new Point(490, 55);
			this.txtId.Name = "txtId";
			this.txtId.Size = new Size(260, 27);
			this.txtId.TabIndex = 1;

			// lblName
			this.lblName.AutoSize = true;
			this.lblName.Location = new Point(490, 100);
			this.lblName.Name = "lblName";
			this.lblName.Size = new Size(32, 20);
			this.lblName.Text = "Tên";

			// txtName
			this.txtName.Location = new Point(490, 125);
			this.txtName.Name = "txtName";
			this.txtName.Size = new Size(260, 27);
			this.txtName.TabIndex = 2;

			// btRead
			this.btRead.Location = new Point(35, 391);
			this.btRead.Name = "btRead";
			this.btRead.Size = new Size(94, 29);
			this.btRead.TabIndex = 3;
			this.btRead.Text = "Đọc dữ liệu";
			this.btRead.UseVisualStyleBackColor = true;

			// btNew
			this.btNew.Location = new Point(171, 391);
			this.btNew.Name = "btNew";
			this.btNew.Size = new Size(94, 29);
			this.btNew.TabIndex = 4;
			this.btNew.Text = "Thêm";
			this.btNew.UseVisualStyleBackColor = true;

			// btDelete
			this.btDelete.Location = new Point(317, 391);
			this.btDelete.Name = "btDelete";
			this.btDelete.Size = new Size(94, 29);
			this.btDelete.TabIndex = 5;
			this.btDelete.Text = "Xóa";
			this.btDelete.UseVisualStyleBackColor = true;

			// btEdit
			this.btEdit.Location = new Point(480, 391);
			this.btEdit.Name = "btEdit";
			this.btEdit.Size = new Size(94, 29);
			this.btEdit.TabIndex = 6;
			this.btEdit.Text = "Sửa";
			this.btEdit.UseVisualStyleBackColor = true;

			// btExit
			this.btExit.Location = new Point(651, 391);
			this.btExit.Name = "btExit";
			this.btExit.Size = new Size(94, 29);
			this.btExit.TabIndex = 7;
			this.btExit.Text = "Thoát";
			this.btExit.UseVisualStyleBackColor = true;

			// Form1
			this.AutoScaleDimensions = new SizeF(8F, 20F);
			this.AutoScaleMode = AutoScaleMode.Font;
			this.ClientSize = new Size(800, 450);

			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.lblId);
			this.Controls.Add(this.txtId);
			this.Controls.Add(this.lblName);
			this.Controls.Add(this.txtName);

			this.Controls.Add(this.btRead);
			this.Controls.Add(this.btNew);
			this.Controls.Add(this.btDelete);
			this.Controls.Add(this.btEdit);
			this.Controls.Add(this.btExit);

			this.Name = "Form1";
			this.Text = "Form1";
			this.Load += new System.EventHandler(this.Form1_Load);

			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private Button btRead;
		private Button btNew;
		private Button btDelete;
		private Button btEdit;
		private Button btExit;

		private DataGridView dataGridView1;
		private DataGridViewTextBoxColumn id;
		private DataGridViewTextBoxColumn name;

		private TextBox txtId;
		private TextBox txtName;
		private Label lblId;
		private Label lblName;
	}
}
