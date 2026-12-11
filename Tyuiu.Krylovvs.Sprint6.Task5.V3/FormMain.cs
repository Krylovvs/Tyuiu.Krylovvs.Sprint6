using System.Windows.Forms;
using Tyuiu.Krylovvs.Sprint6.Task5.V3.Lib;

namespace Tyuiu.Krylovvs.Sprint6.Task5.V3
{
    public partial class FormMain : Form
    {
        string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint6\Sprint6Task5\InPutDataFileTask5V3.txt";
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonRez_KVS_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                double[] data = ds.LoadFromDataFile(Path);

                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.RowHeadersVisible = false;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.ColumnCount = data.Length;
                dataGridView1.RowCount = 1;
                dataGridView1.ColumnHeadersVisible = false;

                for (int i = 0; i < data.Length; i++)
                {
                    dataGridView1.Rows[0].Cells[i].Value = data[i];
                }
            }
            catch 
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxZnac_KVS_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if ((e.KeyChar <= 47 ||  e.KeyChar >= 58) && (e.KeyChar != '.') && (e.KeyChar != 8))
            //{
                //e.Handled = true;
            //}
        }

        private void buttonHelp_KVS_Click (object sender, EventArgs e)
        {
            MessageBox.Show("Task намутил Крылов В.С. группа ПИНб-26-1", "Сообщение авторства", MessageBoxButtons.OK);
        }
    }
}
