using System;
using System.Windows.Forms;
using BussinesLogic;

namespace CNaval
{
    public partial class FRM_ListaSalidas : Form
    {
        public FRM_ListaSalidas()
        {
            InitializeComponent();
        }

        private void FRM_ListaSalidas_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void CargarTabla()
        {
            try
            {
                var lista = BLLSalida.ConsultarPorEstado("EN_PROCESO");
                dgvSalidas.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar salidas: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            FRM_AltaSalida frm = new FRM_AltaSalida();
            frm.ShowDialog();
            CargarTabla();
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (dgvSalidas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una salida de la lista.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Confirmas que esta salida ha finalizado?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    int idSalida = (int)dgvSalidas.SelectedRows[0].Cells["IdSalida"].Value;
                    BLLSalida.Finalizar(idSalida);
                    MessageBox.Show("Salida finalizada correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarTabla();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al finalizar: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvSalidas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una salida de la lista.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Estás seguro de eliminar esta salida?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    int idSalida = (int)dgvSalidas.SelectedRows[0].Cells["IdSalida"].Value;

                    BLLSalida.Eliminar(idSalida);

                    MessageBox.Show("Salida eliminada correctamente.",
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