using ProyectoPOS_1CA_A.CapaEntidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ProyectoPOS_1CA_A.CapaPresentacion
{
    public partial class FrmClientes : Form
    {
        public FrmClientes()
        {
            InitializeComponent();
        }


        public static List<Clientes> listaClientes = new List<Clientes>();






        private void FrmClientes_Load(object sender, EventArgs e)
        {
            if (!listaClientes.Any())
            {// cada vez que se cargue el formulario, si la lista esta vacia,
             // se agregan los productos iniciales
                listaClientes.Add(new Clientes
                {
                    Id = 1,
                    Nombre = "Raul Cuellar",
                    FechaRegistro = "3/4/2025",

                });
                listaClientes.Add(new Clientes
                {
                    Id = 2,
                    Nombre = "Arturo Escobar",
                    FechaRegistro = "6/3/2024",
                });
                listaClientes.Add(new Clientes
                {
                    Id = 3,
                    Nombre = "Oscar Aguilar",
                    FechaRegistro = "4/5/2024",
                });
            }
            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            dgvClientes.DataSource = null; // Limpiar el DataSource antes de reasignarlo
            dgvClientes.DataSource = listaClientes; // Asignar la lista como DataSource
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del cliente es obligatorio.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
            }



            int nuevoId = listaClientes.Any() ? listaClientes.Max(x => x.Id) + 1 : 1;
            var p = new Clientes
            {
                Id = nuevoId,
                Nombre = txtNombre.Text,
                FechaRegistro = dtpFechaRegistro.Text,
            };

            listaClientes.Add(p);
            RefrescarGrid(); //refresca el datagrid
                             //Limpia los controles
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            
        }



        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;
            //obtener el producto seleccionado
            txtId.Text = dgvClientes.CurrentRow.Cells["Id"].Value.ToString();
            txtNombre.Text = dgvClientes.CurrentRow.Cells["Nombre"].Value.ToString();
           
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {

                MessageBox.Show("seleccione un cliente valido para eliminar.", "error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var prod = listaClientes.FirstOrDefault(x => x.Id == id);
            if (prod == null)
            {

                MessageBox.Show("CLiente no encontrado.", "error",

                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("esta seguro de la informacion del cliente seleccionado?", "confirmar seleccion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                listaClientes.Remove(prod); //con remove eliminoel producto de la lista
                RefrescarGrid(); //refresca el datagridview
                LimpiarCampos(); //limpiar los controles
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Seleccione un cliente válido para editar.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //busco el producto en la lista
            var prod = listaClientes.FirstOrDefault(x => x.Id == id);
            //si lo encuentro, actualizo sus propiedades
            if (prod == null)
            {
                MessageBox.Show("cliente no encontrado.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Validaciones identicas a las del boton guardar
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del cliente es obligatorio.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
                return;
            }//valida que el precio ingresado sea un decimal
            //Actualizar los campos en memoria
            prod.Nombre = txtNombre.Text.Trim();
            prod.FechaRegistro = dtpFechaRegistro.Text.Trim();
            MessageBox.Show("Cliente actualizado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefrescarGrid();//refrescar el datagridview
            LimpiarCampos();//limpiar los controles
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
