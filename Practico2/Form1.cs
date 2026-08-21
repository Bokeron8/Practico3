using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practico2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void limpiarTB()
        {
            TNombre.Clear();
            TApellido.Clear();
            TDni.Clear();
            TTelefono.Clear();

        }

        private void verificarNumero(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void validarApellido(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void validarNombre(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void validarTelefono(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void guardarDatos(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TDni.Text) ||
            string.IsNullOrWhiteSpace(TNombre.Text) ||
            string.IsNullOrWhiteSpace(TApellido.Text)||
            string.IsNullOrWhiteSpace(TTelefono.Text))
            {
                MessageBox.Show("Debe Completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            LModificar.Text = TNombre.Text + " " + TApellido.Text;

            DialogResult ask;

            ask = MessageBox.Show(
                "Seguro que desea insertar un nuevo Cliente?", // mensaje
                "Confirmar Inserción",                        // título
                MessageBoxButtons.YesNo,                      // botones
                MessageBoxIcon.Question,                      // ícono
                MessageBoxDefaultButton.Button1              // foco en Sí (primer botón)
            );

            if (ask == DialogResult.Yes)
            {
                string nombreCliente = TApellido.Text + " " + TNombre.Text;

                LModificar.Text = "Cliente insertado";

                //Mensaje de información con el nombre del cliente
                MessageBox.Show(
                    "El Cliente: " + nombreCliente + " se insertó correctamente",
                    "Guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void eliminarCliente(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TDni.Text) ||
            string.IsNullOrWhiteSpace(TNombre.Text) ||
            string.IsNullOrWhiteSpace(TApellido.Text)||
            string.IsNullOrWhiteSpace(TTelefono.Text))
            {
                MessageBox.Show("Debe Completar todos los campos para eliminar a alguien", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            String nombre = TNombre.Text;
            String apeliido = TApellido.Text;
            
            DialogResult ask;

            ask = MessageBox.Show(
                "Esta a punto de eliminar el cliente:" + nombre + " " + apeliido, // mensaje
                "Confirmar Eliminacion",                        // título
                MessageBoxButtons.YesNo,                      // botones
                MessageBoxIcon.Warning,                      // ícono
                MessageBoxDefaultButton.Button2              // foco en No (Segundo botón)
            );

            if (ask == DialogResult.Yes)
            {
                limpiarTB();
                LModificar.Text = "Cliente Eliminado";

                MessageBox.Show("El cliente " + nombre + " " + apeliido + " se elimino correctamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
        }

        private void btnClickSalir(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RBGeneroCheck(object sender, EventArgs e)
        {
            if (RBVaron.Checked)
            {
                PBGenero.Image = Properties.Resources.VaronC;
            }else if (RBMujer.Checked)
            {
                PBGenero.Image = Properties.Resources.MujerC;
            }
        }

    }
}
