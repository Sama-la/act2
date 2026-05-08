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
    public partial class Form2 : Form
    {
        Form1 objFormulario1=new Form1();
        int idModificar=0;
        public Form2(Form1 formulario1)
        {
            InitializeComponent();
            objFormulario1 = formulario1;

            inicializarCajas();
        }

        private void inicializarCajas()
        {
           prueba registroSeleccionado= objFormulario1.ObtenerRegistroSeleccionado();
          Nombre.Text = registroSeleccionado.nombre;
            ApellidoP.Text = registroSeleccionado.apellidoP;
            ApellidoM.Text = registroSeleccionado.apellidoM;
              idModificar = registroSeleccionado.id;
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void guardar_Click(object sender, EventArgs e)
        {
            prueba registroModificado = new prueba(Nombre.Text, ApellidoP.Text, ApellidoM.Text, idModificar);
            objFormulario1.actualizarLista(registroModificado);
        }
    }
}
