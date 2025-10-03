c#                                                                                                                                                                                                                        using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions; //Para expresiones regulares
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 3OLIDTS_AngelGarcia_05_CSharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //Agregar controladores de eventos TextChanged a los campos
            tbNombres.TextChanged += ValidarNombre;
            tbApellidos.TextChanged += ValidarApellidos;
            tbEstatura.TextChanged += ValidarEstatura;
            tbEdad.TextChanged += ValidarEdad;
            tbTelefono.Leave += ValidarTelefono;
        }

        private void ValidarNombre(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese valores correctos para el nombre", "Error Nombre", MessageBoxButtons.OK,
               MessageBoxIcon.Error);
                textbox.Clear();
            }
        }
        private bool EsTextoValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[A-Za-z\s]+$");
        }

        private void ValidarApellidos(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese valores correctos para los apellidos", "Error Nombre", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                textBox.Clear();
            }

        }

        private bool EstaturaValida(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out resultado);
            //return false
        }

        private bool EdadValida(string valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
            //return false
        }

        private void ValidarEstatura(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EstaturaValida(textBox.Text))
            {
                MessageBox.Show("Ingrese un valor valido para la estatura", "Error estatura", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error);
                //textBox.Clear();
            }
        }

        private void ValidarEdad(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EdadValida(textBox.Text))
            {
                MessageBox.Show("Ingrese un valor entero valido para la edad", "Error edad", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error);
                //textBox.Clear();
            }
        }

        private void ValidarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (textBox.Text.Length == 10 && EsEnteroValido10Digitos(textBox.Text))
            {
                textBox.BackColor = Color.Green;
            }
            else
            {
                textBox.BackColor = Color.Red;
                MessageBox.Show("Ingrese un numero de telefono valido de 10 digitos", "Error telefono", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                //textBox.Clear();
            }
        }

        private bool EsEnteroValido10Digitos(string valor)
        {
            //long resultado;
            //return long.TryParse(valor, out resultado) && valor.Length == 10;
            return valor.Length == 10 && valor.All(char.IsDigit) &&
                long.TryParse(valor, out _);
            //string formato = @"^\d{10}$";
            //return Regex.IsMatch(valor, formato);
        }

        private bool EsEnteroValido(string valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
            //return false;
        }

        private bool EsDecimalValido(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out resultado);
            //return false;
        }





        private void label5_Click(object sender, EventArgs e)
        {

        }

    // Agrega estos métodos en la clase Form1

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        tbNombres.Text = "";
        tbApellidos.Text = "";
        tbTelefono.Text = "";
        tbEdad.Text = "";
        tbEstatura.Text = "";
        rbMasculino.Checked = false;
        rbFemenino.Checked = false;
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        string nombres = tbNombres.Text;
        string apellidos = tbApellidos.Text;
        string telefono = tbTelefono.Text;
        string edad = tbEdad.Text;
        string estatura = tbEstatura.Text;
        string genero = rbMasculino.Checked ? "Hombre" : rbFemenino.Checked ? "Mujer" : "";

        MessageBox.Show($"Nombres: {nombres}\nApellidos: {apellidos}\nTeléfono: {telefono}\nEdad: {edad}\nEstatura: {estatura}\nGénero: {genero}", "Datos guardados");
    }
    }
}