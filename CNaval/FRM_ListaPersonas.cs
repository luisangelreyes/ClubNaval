using System;
using System.Windows.Forms;
using BussinesLogic;
using Entities;

namespace CNaval
{
    public partial class FRM_ListaPersonas : Form
    {
        public FRM_ListaPersonas()
        {
            InitializeComponent();
        }

        private void FRM_ListaPersonas_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void CargarTabla()
        {
            try
            {
                var lista = BLLPersona.ConsultarTodas(true);
                dgvPersonas.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar personas: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FRM_AltaPersona frm = new FRM_AltaPersona();
            frm.ShowDialog();
            CargarTabla();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvPersonas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una persona de la lista.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPersona = (int)dgvPersonas.SelectedRows[0].Cells["IdPersona"].Value;
            FRM_EditarPersona frm = new FRM_EditarPersona(idPersona);
            frm.ShowDialog();
            CargarTabla();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPersonas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una persona de la lista.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Estás seguro de eliminar esta persona?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    int idPersona = (int)dgvPersonas.SelectedRows[0].Cells["IdPersona"].Value;
                    BLLPersona.Eliminar(idPersona);
                    MessageBox.Show("Persona eliminada correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarTabla();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}