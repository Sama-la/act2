using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static act2.Form1;

namespace act2
{
    public partial class Form3 : Form
    {

        Form1 objFormulario1 = new Form1();
        int idModificar = 0;

        public Form3(Form1 formulario1)
        {
            InitializeComponent();
            objFormulario1 = formulario1;

            InitializeComponent();
            inicializarCajas();
        }

        private void inicializarCajas()
        {
           
           textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            idModificar = 0;
        }

        private void iniciar_Click(object sender, EventArgs e)
        {
            int id=0;
            string nombre, apellidoP, apellidoM;

            nombre = textBox1.Text;
            apellidoP = textBox2.Text;
            apellidoM = textBox3.Text;
            id= objFormulario1.obtenerTamañoLista() + 1;
            prueba nuevo= new prueba(nombre, apellidoP, apellidoM, id);
            objFormulario1.agregarNuevoRegistro(nuevo);
            inicializarCajas();
        }
    }
}
