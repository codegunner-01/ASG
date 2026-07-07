using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyArchSec1_2024_1
{
    public partial class Form1 : Form
    {
        VectorEnt v1,v2,v3, vR;
        Archivo a1, a2;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            v1 = new VectorEnt();
            v2 = new VectorEnt();
            v3 = new VectorEnt();
            vR = new VectorEnt();
            a1 = new Archivo();
            a2 = new Archivo();
        }
        private void cargarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            v1.cargarRand(int.Parse(textBox1.Text), int.Parse(textBox2.Text), int.Parse(textBox3.Text));
            textBox4.Text = v1.descargar();
        }
        private void cargarManualToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }
        private void descargarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox5.Text = v1.descargar();
        }
        private void grabarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
            v1.GrabarV(saveFileDialog1.FileName);
        }
  
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void descargarResulToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox5.Text = a1.Descargar(openFileDialog1.FileName);
        }
        private void ejercicio1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            double v = a1.Ejer1(openFileDialog1.FileName);
            textBox6.Text = v.ToString();
        }
        private void ejercicio2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            double v = a1.Ejer2(openFileDialog1.FileName);
            textBox9.Text = v.ToString();
        }

  

        private void descargarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            textBox6.Text = v2.descargar();
        }

        private void descargarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            textBox9.Text = v3.descargar();
        }

 

        private void ejercicio3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            saveFileDialog1.ShowDialog();
            a1.Ejer3(openFileDialog1.FileName, saveFileDialog1.FileName, a2);
        }
        private void ejercicio4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();

            a1.Ejer4(openFileDialog1.FileName, v1, v2, v3, int.Parse(textBox7.Text));


        }

        private void ordenarVectorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            v1.Ord();
            textBox4.Text = v1.descargar();
            textBox5.Text = v1.descargar();
        }
        private void ejercicio5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            int dato = int.Parse(textBox8.Text);
            int pos = a1.Ejer5(openFileDialog1.FileName, dato);
            if (pos > 0)
                textBox6.Text = "Posición " + pos + " (existe)";
            else
                textBox6.Text = "Posición 0 (No existe)";
        }


        private void ejercicio1ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            int ne = a1.Ejer6(openFileDialog1.FileName);
            textBox6.Text = "Elementos diferentes: " + ne;
        }
    }
}
