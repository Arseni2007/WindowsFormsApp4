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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void продуктыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.продуктыBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.система_управления_продажами_плодовощной_продукцииDataSet);

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "система_управления_продажами_плодовощной_продукцииDataSet.Продукты". При необходимости она может быть перемещена или удалена.
            this.продуктыTableAdapter.Fill(this.система_управления_продажами_плодовощной_продукцииDataSet.Продукты);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form nF1 = Application.OpenForms[0];
            nF1.Show(); // отображаем Form1
        }

        private void button2_Click(object sender, EventArgs e)
        {
            продуктыBindingSource.MovePrevious(); //
        }

        private void button3_Click(object sender, EventArgs e)
        {
            продуктыBindingSource.MoveNext();//
        }
    }
}
