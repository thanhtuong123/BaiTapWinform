using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BaiTapCSDL
{
	public partial class Form1 : Form
	{
		private readonly string _connStr =
			"Server=.;Database=sale;Integrated Security=True;TrustServerCertificate=True;";

		private bool _idIsIdentity;

		public Form1()
		{
			InitializeComponent();

			// Grid setup
			dataGridView1.AutoGenerateColumns = false;
			dataGridView1.ReadOnly = true;
			dataGridView1.AllowUserToAddRows = false;
			dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.MultiSelect = false;

			// Map columns -> DB fields
			id.DataPropertyName = "id";
			name.DataPropertyName = "name";

			// Events
			btRead.Click += BtRead_Click;
			btNew.Click += BtNew_Click;
			btDelete.Click += BtDelete_Click;
			btEdit.Click += BtEdit_Click;
			btExit.Click += BtExit_Click;
			dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;

			txtId.ReadOnly = true;
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			_idIsIdentity = CheckIdIsIdentity();
			LoadData();
		}

		private bool CheckIdIsIdentity()
		{
			try
			{
				using var conn = new SqlConnection(_connStr);
				conn.Open();
				using var cmd = new SqlCommand(
					"SELECT COLUMNPROPERTY(OBJECT_ID('dbo.Customer'), 'id', 'IsIdentity');",
					conn
				);
				var result = cmd.ExecuteScalar();
				return Convert.ToInt32(result) == 1;
			}
			catch
			{
				// Nếu không check được thì cứ coi như NOT identity để insert theo id+1 (an toàn cho bài)
				return false;
			}
		}

		private void LoadData()
		{
			using var da = new SqlDataAdapter(
				"SELECT id, name FROM dbo.Customer ORDER BY id",
				_connStr
			);
			var dt = new DataTable();
			da.Fill(dt);
			dataGridView1.DataSource = dt;
		}

		private void DataGridView1_SelectionChanged(object sender, EventArgs e)
		{
			var row = dataGridView1.CurrentRow;
			if (row == null) return;

			// Dùng index để khỏi lệch Name cột
			txtId.Text = row.Cells[0].Value?.ToString() ?? "";
			txtName.Text = row.Cells[1].Value?.ToString() ?? "";
		}

		private void BtRead_Click(object sender, EventArgs e)
		{
			LoadData();
		}

		private void BtExit_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void BtNew_Click(object sender, EventArgs e)
		{
			var nameVal = txtName.Text.Trim();
			if (nameVal.Length == 0)
			{
				MessageBox.Show("Nhập tên trước đã.");
				return;
			}

			using var conn = new SqlConnection(_connStr);
			conn.Open();

			SqlCommand cmd;

			if (_idIsIdentity)
			{
				// id tự tăng -> chỉ insert name
				cmd = new SqlCommand("INSERT INTO dbo.Customer(name) VALUES (@name);", conn);
				cmd.Parameters.AddWithValue("@name", nameVal);
			}
			else
			{
				// id không tự tăng -> tự tạo id = max+1
				cmd = new SqlCommand(@"
INSERT INTO dbo.Customer(id, name)
SELECT ISNULL(MAX(id),0)+1, @name
FROM dbo.Customer;", conn);
				cmd.Parameters.AddWithValue("@name", nameVal);
			}

			cmd.ExecuteNonQuery();

			LoadData();
			txtName.Clear();
		}

		private void BtEdit_Click(object sender, EventArgs e)
		{
			if (!int.TryParse(txtId.Text, out int idVal))
			{
				MessageBox.Show("Chọn 1 dòng để sửa.");
				return;
			}

			var nameVal = txtName.Text.Trim();
			if (nameVal.Length == 0)
			{
				MessageBox.Show("Nhập tên mới.");
				return;
			}

			using var conn = new SqlConnection(_connStr);
			conn.Open();

			using var cmd = new SqlCommand(
				"UPDATE dbo.Customer SET name=@name WHERE id=@id;",
				conn
			);
			cmd.Parameters.AddWithValue("@name", nameVal);
			cmd.Parameters.AddWithValue("@id", idVal);
			cmd.ExecuteNonQuery();

			LoadData();
		}

		private void BtDelete_Click(object sender, EventArgs e)
		{
			if (!int.TryParse(txtId.Text, out int idVal))
			{
				MessageBox.Show("Chọn 1 dòng để xoá.");
				return;
			}

			var ok = MessageBox.Show("Xoá khách hàng này?", "Confirm",
				MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

			if (ok != DialogResult.Yes) return;

			using var conn = new SqlConnection(_connStr);
			conn.Open();

			using var cmd = new SqlCommand(
				"DELETE FROM dbo.Customer WHERE id=@id;",
				conn
			);
			cmd.Parameters.AddWithValue("@id", idVal);
			cmd.ExecuteNonQuery();

			LoadData();
			txtId.Clear();
			txtName.Clear();
		}
	}
}
