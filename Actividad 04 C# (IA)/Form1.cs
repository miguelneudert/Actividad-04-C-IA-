using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_04_C___IA_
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtApellido.Text == "" ||
               txtEdad.Text == "" || txtEstatura.Text == "" ||
               txtTelefono.Text == "")
            {
                MessageBox.Show("Por favor llena todos los campos",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string genero = "";

            if (rbHombre.Checked)
                genero = "Hombre";
            else if (rbMujer.Checked)
                genero = "Mujer";
            else
            {
                MessageBox.Show("Selecciona un género",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string datos =
                "Nombre: " + txtNombre.Text + Environment.NewLine +
                "Apellido: " + txtApellido.Text + Environment.NewLine +
                "Edad: " + txtEdad.Text + Environment.NewLine +
                "Estatura: " + txtEstatura.Text + Environment.NewLine +
                "Teléfono: " + txtTelefono.Text + Environment.NewLine +
                "Género: " + genero + Environment.NewLine +
                "---------------------------------------";

            // Ruta dinámica al escritorio (MEJOR que poner ruta fija)
            string rutaArchivo = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "RegistrosFormulario.txt");

            // Guardar archivo
            using (StreamWriter escritor = new StreamWriter(rutaArchivo, true))
            {
                escritor.WriteLine(datos);
            }

            MessageBox.Show("Datos guardados correctamente",
                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCampos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEdad.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();
            rbHombre.Checked = false;
            rbMujer.Checked = false;
        }
    }
}
