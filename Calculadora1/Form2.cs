using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnsuma_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(textnum1.Text);
            int num2 = int.Parse(textnum2.Text);
            int suma = num2 + num2;
            MessageBox.Show("el resultado de la suma es " + suma);

        }

        private void btnresta_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(textnum1.Text);
            int num2 = int.Parse(textnum2.Text);
            int resta = num2 - num2;
            MessageBox.Show("el resultado de la resta es " + resta);
        }

        private void btndivision_Click(object sender, EventArgs e)
        {
            float num1 = float.Parse(textnum1.Text);
            float num2 = float.Parse(textnum2.Text);
            
            if(num2>0)
            {
                float division = num1 / num2;
                MessageBox.Show("el resultado es" + division);
            }
            else
            {
                MessageBox.Show("la division es definida");
            }

        }

        private void btnproducto_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(textnum1.Text);
            int num2 = int.Parse(textnum2.Text);
            int multiplicacion = num2 * num2;
            MessageBox.Show("el resultado de la resta es " + multiplicacion);
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
