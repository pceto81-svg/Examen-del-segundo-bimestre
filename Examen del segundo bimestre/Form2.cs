using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen_del_segundo_bimestre
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            float nota1 = float.Parse(textNota1.Text);
            float nota2 = float.Parse(textNota2.Text);
            float nota3 = float.Parse(textNota3.Text);
            float nota4 = float.Parse(textNota4.Text);
            float Promedio = (nota1 + nota2 + nota3 + nota4) / 4;
            MessageBox.Show("El Promedio es" + Promedio);
        }
    }
}
