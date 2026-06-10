using System;
using System.Windows.Forms;
using BussinesLogic;
using Entities;

namespace CNaval
{
    public partial class FRM_AltaSalida : Form
    {
        public FRM_AltaSalida()
        {
            InitializeComponent();
        }

        private void FRM_AltaSalida_Load(object sender, EventArgs e)
        {
            CargarBarcos();
            CargarCapitanes();
        }

        private void CargarBarcos()
        {
            try
            {
                var barcos = BLLBarco.ConsultarTodos(true);
                cmbBarco.DataSource = barcos;
                cmbBarco.DisplayMember = "Nombre";
                cmbBarco.ValueMember = "IdBarco";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar barcos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCapitanes()
        {
            try
            {
                var capitanes = BLLPersona.ConsultarPorCargo(1, true);
                cmbCapitan.DataSource = capitanes;
                cmbCapitan.DisplayMember = "Nombre";
                cmbCapitan.ValueMember = "IdPersona";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar capitanes: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDestino.Text))
                {
                    MessageBox.Show("Escribe un destino.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbBarco.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un barco.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbCapitan.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un capitán.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                VOSalida salida = new VOSalida(
                    dtpFecha.Value,
                    txtDestino.Text.Trim(),
                    "EN_PROCESO",
                    (int)cmbBarco.SelectedValue,
                    (int)cmbCapitan.SelectedValue
                );

                BLLSalida.Insertar(salida);

                MessageBox.Show("Salida registrada correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}