using Tyuiu.Krylovvs.Sprint6.Task3.V23.Lib;

namespace Tyuiu.Krylovvs.Sprint6.Task3.V23
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            dataGridView1.RowCount = 5;
            dataGridView1.ColumnCount = 5;
            dataGridView2.RowCount = 5;
            dataGridView2.ColumnCount = 5;
        }

        private void buttonRez_KVS_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int[,] matrix = new int[5, 5];

                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        var cellValue = dataGridView1.Rows[i].Cells[j].Value?.ToString();

                        if (!int.TryParse(cellValue, out matrix[i, j]))
                        {
                            MessageBox.Show($"Ошибка в ячейке [{i + 1}, {j + 1}]. Введите целое число.");
                            return;
                        }

                        dataGridView2.Rows[i].Cells[j].Value = matrix[i, j];
                    }
                }

                ds.Calculate(matrix);

                for (int y = 0; y < 5; y++)
                {
                    dataGridView2.Rows[1].Cells[y].Value = matrix[1, y];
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
