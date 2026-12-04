using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mandar_info_a_Display
{
    public partial class Form1 : Form
    {
        private readonly PictureBox[] _imagenesDigitos;
        private int _digitoActual = 0;
        public Form1()
        {
            InitializeComponent();

            _imagenesDigitos = new PictureBox[]
            {
                pic0, pic1, pic2, pic3, pic4,
                pic5, pic6, pic7, pic8, pic9
            };

            MostrarDigitoEnForm(_digitoActual);
        }

        private void EnviarDigitoAutomatico(int numero)
        {
            if (serialPort1.IsOpen)
            {
                try
                {
                    serialPort1.Write(numero.ToString());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al enviar por serial: " + ex.Message);
                }
            }
        }

        private void MostrarDigitoEnForm(int numero)
        {
            if (numero < 0) numero = 9;
            if (numero > 9) numero = 0;
            _digitoActual = numero;

            foreach (PictureBox pic in _imagenesDigitos)
            {
                pic.Visible = false;
            }

            _imagenesDigitos[_digitoActual].Visible = true;
            EnviarDigitoAutomatico(_digitoActual);
        }

        private void pic2_Click(object sender, EventArgs e)
        {

        }

        private void pic7_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Close();
            }
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                {
                    serialPort1.Write("X");
                    serialPort1.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desconectar: " + ex.Message);
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!serialPort1.IsOpen)
                {
                    // serialPort1.PortName = "COM3"; // Cambia al COM de tu Arduino si hace falta
                    serialPort1.BaudRate = 9600;
                    serialPort1.Open();
                }

                EnviarDigitoAutomatico(_digitoActual);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            MostrarDigitoEnForm(_digitoActual - 1);
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            MostrarDigitoEnForm(_digitoActual + 1);
        }
    }
}
