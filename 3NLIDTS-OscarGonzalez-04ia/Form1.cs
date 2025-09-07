using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;           // Para trabajar con archivos
using System.Diagnostics;  // Para abrir el bloc de notas

namespace _3NLIDTS_OscarGonzalez_04ia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Cambié los eventos a Leave en vez de TextChanged
            tbNombre.Leave += validarNombre;
            tbApellido.Leave += validarApellido;
            tbEdad.Leave += validarEdad;
            tbEstatura.Leave += validarEstatura;
            tbTelefono.Leave += validarTelefono;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void validarNombre(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese un nombre válido (solo letras y espacios).",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Focus();
            }
        }

        private void validarApellido(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese un apellido válido (solo letras y espacios).",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Focus();
            }
        }

        private void validarEdad(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!Regex.IsMatch(textBox.Text, @"^[0-9]{1,2}$"))
            {
                MessageBox.Show("Ingrese una edad válida (solo números, máximo 2 dígitos).",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Focus();
            }
        }

        private void validarEstatura(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!double.TryParse(textBox.Text, out _))
            {
                MessageBox.Show("Ingrese solo números en la estatura (ejemplo: 1.75).",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Focus();
            }
        }

        private void validarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!Regex.IsMatch(textBox.Text, @"^[0-9]{10}$"))
            {
                MessageBox.Show("Ingrese un teléfono válido de 10 dígitos.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Focus();
            }
        }

        // Función auxiliar
        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            tbNombre.Clear();
            tbApellido.Clear();
            tbTelefono.Clear();
            tbEstatura.Clear();
            tbEdad.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text.Trim();
            string apellido = tbApellido.Text.Trim();
            string edad = tbEdad.Text.Trim();
            string telefono = tbTelefono.Text.Trim();
            string estatura = tbEstatura.Text.Trim();
            string genero = rbFemenino.Checked ? "Femenino" :
                            rbMasculino.Checked ? "Masculino" : "No especificado";

            // Validar que no falten datos antes de guardar
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido) ||
                string.IsNullOrEmpty(edad) || string.IsNullOrEmpty(telefono) ||
                string.IsNullOrEmpty(estatura))
            {
                MessageBox.Show("Complete todos los campos antes de guardar.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string datos = $"Nombre: {nombre}\r\nApellido: {apellido}\r\nEdad: {edad}\r\n" +
                           $"Teléfono: {telefono}\r\nEstatura: {estatura}\r\nGénero: {genero}";

            MessageBox.Show("Datos guardados en archivo de texto", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            MessageBox.Show(datos, "Datos Guardados",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            string ruta = "datos.txt";
            File.AppendAllText(ruta, datos + Environment.NewLine + "---------------------" + Environment.NewLine);
        }

        private void btnRegistros_Click(object sender, EventArgs e)
        {
            string ruta = "datos.txt";

            if (File.Exists(ruta))
            {
                Process.Start("notepad.exe", ruta);
            }
            else
            {
                MessageBox.Show("Aún no hay registros guardados.",
                                "Información",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }
    }
}
