using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace АВТОМАТИЗАЦИЯ_СКЛАДА
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tabPage_Должность_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.товарный_чек". При необходимости она может быть перемещена или удалена.
            this.товарный_чекTableAdapter.Fill(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.товарный_чек);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Товар". При необходимости она может быть перемещена или удалена.
            this.товарTableAdapter.Fill(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Товар);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Сотрудник". При необходимости она может быть перемещена или удалена.
            this.сотрудникTableAdapter.Fill(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Сотрудник);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Склад". При необходимости она может быть перемещена или удалена.
            this.складTableAdapter.Fill(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Склад);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Позиция_Заказа". При необходимости она может быть перемещена или удалена.
            this.позиция_ЗаказаTableAdapter.Fill(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Позиция_Заказа);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Остаток". При необходимости она может быть перемещена или удалена.
            this.остатокTableAdapter.Fill(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Остаток);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Контрагент". При необходимости она может быть перемещена или удалена.
            this.контрагентTableAdapter.Fill(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Контрагент);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Заказ". При необходимости она может быть перемещена или удалена.
            this.заказTableAdapter.Fill(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Заказ);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Должность". При необходимости она может быть перемещена или удалена.
            this.должностьTableAdapter.Fill(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Должность);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.должностьTableAdapter.Update(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Должность);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.заказTableAdapter.Update(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Заказ);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.контрагентTableAdapter.Update(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Контрагент);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.остатокTableAdapter.Update(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Остаток);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.позиция_ЗаказаTableAdapter.Update(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Позиция_Заказа);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.складTableAdapter.Update(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Склад);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.сотрудникTableAdapter.Update(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Сотрудник);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.товарTableAdapter.Update(this.аВТОМАТИЗАЦИЯ_СКЛАДАDataSet.Товар);
        }

        private void dataGridView9_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
