using System.Windows.Forms;
using Tyuiu.Krylovvs.Sprint6.Task6.V29.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.Krylovvs.Sprint6.Task6.V29
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        static int rows;
        static int cols;
        static string openFilePath;

        DataService ds = new DataService();

        // Вспомогательный метод чтения исходного файла без изменений (для dataGridViewIn)
        public static int[,] LoadFromFileData(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath)
                                 .Where(line => !string.IsNullOrWhiteSpace(line))
                                 .ToArray();

            rows = lines.Length;
            cols = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] line_r = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    arrayValues[i, j] = Convert.ToInt32(line_r[j].Trim());
                }
            }
            return arrayValues;
        }

        // 1. Кнопка "Открыть файл" -> загружаем InPutFileTask7V15.csv в dataGridViewIn
        private void buttonOpenFile_KVS_Click(object sender, EventArgs e)
        {
            openFileDialogTask_KVS.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogTask_KVS.FileName = "InPutFileTask7V15.csv";

            if (openFileDialogTask_KVS.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_KVS.FileName;

                int[,] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewIn.ColumnCount = cols;
                dataGridViewIn.RowCount = rows;
                dataGridViewIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dataGridViewOut.ColumnCount = cols;
                dataGridViewOut.RowCount = rows;
                dataGridViewOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        dataGridViewIn.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }
            }
        }

        private void buttonRez_KVS_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Выберите файл InPutFileTask6V29.txt",
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                FileName = "InPutFileTask6V29.txt"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = openFileDialog.FileName;

                    textBoxIn.Text = File.ReadAllText(filePath);

                    textBoxOut.Text = ds.CollectTextFromFile(filePath);
                }
                catch
                {
                    MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
