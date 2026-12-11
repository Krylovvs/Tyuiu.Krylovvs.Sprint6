using Tyuiu.Krylovvs.Sprint6.Task1.V16.Lib;

namespace Tyuiu.Krylovvs.Sprint6.Task1.V16
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonRez_KVS_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                string[] Input = textBoxZnac_KVS.Text.Split(',');

                int[] Date = new int[2] { Convert.ToInt32(Input[0]), Convert.ToInt32(Input[1]) };

                var OutPut = ds.GetMassFunction(Date[0], Date[1]);

                foreach(var i in OutPut) {
                    textBoxRez_KVS.Text += i.ToString() + " ";
                }

                //textBoxRez_KVS.Text = Convert.ToString(ds.GetMassFunction(Date[0], Date[1]));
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
