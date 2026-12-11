using System.Windows.Forms;
using Tyuiu.Krylovvs.Sprint6.Task7.V15.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.Krylovvs.Sprint6.Task7.V15
{
    public partial class FormMain : Form
    {
        private int[,]? _inputMatrix;
        private int[,]? _outputMatrix;
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonRez_KVS_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Выберите файл InPutFileTask7V15.csv",
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                FileName = "InPutFileTask7V15.csv"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {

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
