using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProyectoPOS_1CA_A.CapaNegocio;
using ProyectoPOS_1CA_A.CapaDatos;
using ProyectoPOS_1CA_A.CapaEntidades;

namespace ProyectoPOS_1CA_A.CapaEntidades
{
    

    public partial class frmClientes2 : Form
    {
        int clienteId = 0;
        ClienteBLL bll = new ClienteBLL();
        public frmClientes2()
        {
            InitializeComponent();
        }

        private void frmClientes2_Load(object sender, EventArgs e)
        {
            CargarDatos();
            Limpiar();

        }

        public void CargarDatos()
        {
            dgvClientes.DataSource = bll.Listar();
        
        }


        public void Limpiar()
        {
            txtNombre.Clear();
            txtDui.Clear(); ;
            txtNombreTelefono.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();

            clienteId = 0;
        
        
        
        }

        private void txtGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente2 c = new Cliente2
                {
                    Id = clienteId,
                    Nombre = txtNombre.Text,
                    Dui = txtDui.Text,
                    Telefono = txtTelefono.Text,
                    correo = txtCorreo.Text,
                    Estado = chkActivo.Checked,

                };

                int id = bll.Guardar(c);
                MessageBox.Show("Cliente guardado con exito", "notificacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                Limpiar();







            }
            catch (Exception ex)
            {

                MessageBox.Show("error al guardar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                clienteId = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["Id"].Value);
                txtNombre.Text = Convert.ToString(dgvClientes.Rows[e.RowIndex].Cells["NombreCompleto"].Value);
                txtDui.Text = Convert.ToString(dgvClientes.Rows[e.RowIndex].Cells["dui"].Value);
                txtCorreo.Text = Convert.ToString(dgvClientes.Rows[e.RowIndex].Cells["correo"].Value);
                txtTelefono.Text = Convert.ToString(dgvClientes.Rows[e.RowIndex].Cells["Telefono"].Value);
                chkActivo.Checked = Convert.ToBoolean(dgvClientes.Rows[e.RowIndex].Cells["Estado"].Value);

            }
        }

        private void txtEliminar_Click(object sender, EventArgs e)
        {
            if (clienteId == 0)
            {
                MessageBox.Show("seleccioene un cliente para eliminar.", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            
            }
            if (MessageBox.Show("Seleccone un cliente pra eliminar", "confirmancion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { 
                bll.Eliminar(clienteId);
                CargarDatos();
                Limpiar();
            
            }
        }

        private void txtNombreTelefono_TextChanged(object sender, EventArgs e)
        {
            dgvClientes.DataSource = bll.Buscar(txtNombreTelefono.Text);
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvClientes_CancelRowEdit(object sender, QuestionEventArgs e)
        {

        }

        private void txtVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
