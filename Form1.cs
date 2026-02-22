using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace NombreApp
{
    public partial class FrmNombres : Form
    {
        public FrmNombres()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddName_Click(object sender, EventArgs e)
        {
            // Validar que no esté vacío
            if (txtName.Text == "")
            {
                MessageBox.Show("Escribe un nombre primero");
            }
            else
            {
                // Agregar nombre al ListBox
                lstNames.Items.Add(txtName.Text);

                // Limpiar el TextBox
                txtName.Clear();

                // Poner el cursor otra vez
                txtName.Focus();
            }
        }
    }
}
