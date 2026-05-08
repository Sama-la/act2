using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace act2
{
    public partial class Form1 : Form
    {
        List<prueba> listaP = new List<prueba>();
        private BindingSource dosb;
        private DataGridView unod;

        public Form1()
        {
            InitializeComponent();

            unoD = new DataGridView();

            dosB = new BindingSource();
            this.Controls.Add(unoD);
            unoD.Dock = DockStyle.Fill;
            iniciar();
        }

        public class prueba
        {
            public string nombre { get; set; }
            public string apellidoP { get; set; }
            public string apellidoM { get; set; }
            public int id { get; set; }

            public prueba(string nombre, string apellidoP, string apellidoM, int id)
            {
                this.nombre = nombre;
                this.apellidoP = apellidoP;
                this.apellidoM = apellidoM;
                this.id = id;
            }



        }
        public void iniciar()
        {
            listaP.Add(new prueba("juan", "perez", "lopez", 1));
            listaP.Add(new prueba("maria", "gomez", "sanchez", 2));
            listaP.Add(new prueba("carlos", "garcia", "martinez", 3));
            listaP.Add(new prueba("ana", "rodriguez", "diaz", 4));

            dosB.DataSource = listaP;
            unoD.DataSource = dosB;
            //bindingSource1.resetBindings(false);

            unoD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            unoD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            unoD.MultiSelect = false;
            unoD.ReadOnly = true;

            unoD.Columns["id"].HeaderText = "id";
            unoD.Columns["nombre"].HeaderText = "Nombre";
            unoD.Columns["apellidoP"].HeaderText = "Apellido Paterno";
            unoD.Columns["apellidoM"].HeaderText = "Apellido Materno";



        }

        private void agregar_Click(object sender, EventArgs e)
        {
            //nuevo dato
            prueba nuevo = new prueba("luis", "hernandez", "sosa", 5);
            listaP.Add(nuevo);
            dosB.ResetBindings(false);
        }

        private void eliminar_Click(object sender, EventArgs e)
        {
            prueba datosEliminar = (prueba)unoD.CurrentRow.DataBoundItem;
            DialogResult resultado = MessageBox.Show("¿Desea eliminar el registro seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                listaP.Remove(datosEliminar);
                dosB.ResetBindings(false);
            }
        }

        private void modificar_Click(object sender, EventArgs e)
        {
            //modifica
            //prueba datosModificar = (prueba)unoD.CurrentRow.DataBoundItem;
            //datosModificar.nombre = "luis";
            //dosB.ResetBindings(false);
            Form2 objfor = new Form2(this);
            objfor.ShowDialog();

        }
        public void actualizarLista(prueba registroModificado)
        {
            prueba datosModif = listaP.FirstOrDefault(p => p.id.Equals(registroModificado.id));


            datosModif.nombre = registroModificado.nombre;
            datosModif.apellidoP = registroModificado.apellidoP;
            datosModif.apellidoM = registroModificado.apellidoM;
            dosB.ResetBindings(false);

        }

        public prueba ObtenerRegistroSeleccionado()
        {
            return (prueba)unoD.CurrentRow.DataBoundItem;
        }

        private void nuevoRegistro_Click(object sender, EventArgs e)
        {
            Form3 objfor3 = new Form3(this);
            objfor3.ShowDialog();
        }

        public void agregarNuevoRegistro(prueba registroModificado)
        {
           
            listaP.Add(registroModificado);
            dosB.ResetBindings(false);
            listaP.Add(registroModificado);
            dosB.ResetBindings(false);
        }

        public int obtenerTamañoLista()
        {
            return listaP.Count;
        }
    }


}








