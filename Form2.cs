using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void заказыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.заказыBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.система_управления_продажами_плодовощной_продукцииDataSet);

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "система_управления_продажами_плодовощной_продукцииDataSet.Заказы". При необходимости она может быть перемещена или удалена.
            this.заказыTableAdapter.Fill(this.система_управления_продажами_плодовощной_продукцииDataSet.Заказы);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            заказыBindingSource.MoveNext();//
        }

        private void button2_Click(object sender, EventArgs e)
        {
            заказыBindingSource.MovePrevious(); // показывает предыдущую запись
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form nF1 = Application.OpenForms[0];
            nF1.Show(); // отображаем Form1
        }
    }
}
