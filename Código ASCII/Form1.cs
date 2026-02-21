using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Código_ASCII
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            //Declaramos vvariables
            int[] cadenaTexto = new int[50];
            string cadenaTexto2 = txtCifrar.Text;
            if (cadenaTexto.Length < cadenaTexto2.Length)
            {
                //verificamos que la cadena no sea mayor al array
                MessageBox.Show("La cadena de texto es demasiado larga, por favor ingrese una cadena de texto con menos de 50 caracteres.");
            }
            else
            {
                for (int i = 0; i < cadenaTexto2.Length; i++)
                {
                    cadenaTexto[i] = Convert.ToInt32(cadenaTexto2[i]);
                }
                for (int i = 0; i < cadenaTexto2.Length; i++)
                {
                    listBoxASCII.Items.Add(cadenaTexto[i]);

                }
                //Cifrado de la cadena de texto
                Console.WriteLine("\nLa cadena de texto cifrada es: ");

                for (int i = 0; i < cadenaTexto2.Length; i++)
                {
                    listBoxASCIICifrado.Items.Add(cadenaTexto[i]+3);

                }
            }

        }
    



    }
}
