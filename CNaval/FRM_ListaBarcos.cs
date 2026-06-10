using System;
using System.Windows.Forms;
using BussinesLogic;

namespace CNaval
{
    public partial class FRM_ListaBarcos : Form
    {
        public FRM_ListaBarcos()
        {
            InitializeComponent();
        }

        private void FRM_ListaBarcos_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void CargarTabla()
        {
            try
            {
                var lista = BLLBarco.ConsultarTodos(true);
                dgvBarcos.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar barcos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FRM_AltaBarco frm = new FRM_AltaBarco();
            frm.ShowDialog();
            CargarTabla();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvBarcos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un barco de la lista.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idBarco = (int)dgvBarcos.SelectedRows[0].Cells["IdBarco"].Value;
            FRM_EditarBarco frm = new FRM_EditarBarco(idBarco);
            frm.ShowDialog();
            CargarTabla();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvBarcos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un barco de la lista.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Estás seguro de eliminar este barco?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    int idBarco = (int)dgvBarcos.SelectedRows[0].Cells["IdBarco"].Value;
                    BLLBarco.Eliminar(idBarco);
                    MessageBox.Show("Barco eliminado correctamente.",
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