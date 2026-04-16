using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace ejemplo2_6439059
{
    public partial class Form1 : Form
    {
        string password;
        public Form1()
        {
            InitializeComponent();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario = textBox1.Text; //capturamos los valores de usuario y contraseña
            string contra = textBox2.Text;
            string url = "C:\\Users\\analu\\OneDrive\\Escritorio\\Practica 10\\ejemplo2_6439059\\POO" + usuario + ".txt";
            if (File.Exists(url)) //verifica si existe
            {
                password = File.ReadAllText(url); //lee el texto almacenado dentro del archivo
                if (contra.Equals(password)) //verifica si contraseña es igual al archivo
                {
                    MessageBox.Show("¡Ingreso exitoso, bienvenido!"); //login exitoso
                }
                else
                {
                    MessageBox.Show("¡Contraseña incorrecta!  ");//login fallido
                }
            }
            else
            {
                MessageBox.Show("¡Usuario incorrecto! "); //usuario incorrecto
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            string usuario = textBox1.Text;
            string contra = textBox2.Text;

            string url = "C:\\Users\\analu\\OneDrive\\Escritorio\\Practica 10\\ejemplo2_6439059\\POO" + usuario + ".txt";
            if (File.Exists(url)) //verifica que el archive exista
            {
                MessageBox.Show("ERROR. ¡Usuario ya existe!"); //usuario registrado
                textBox1.Clear(); //limpiamos todos los textbox
                textBox2.Clear();
            }
            else
            {

                File.WriteAllText(url, contra); /*Crea un Nuevo archivo con ese nombre y guarda
                dentro del archivo el valor del segundo parámetro*/
                MessageBox.Show("Usuario Registrado con éxito");
                textBox1.Clear();
                textBox2.Clear();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

