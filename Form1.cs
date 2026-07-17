using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlNotas
{
    
    public partial class Form1 : Form
    {
        double materia1;
        double materia2;
        double materia3;
        double materia4;
        Promedio ObjNuevoCalculo = new Promedio();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LimpiarControles();
        }

        private void LimpiarControles()
        {
            txtalumno.Clear();
            txtmateria1.Clear();
            txtmateria2.Clear();
            txtmateria3.Clear();
            txtmateria4.Clear();
            txtalumno.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ValidarCampos();
            ObjNuevoCalculo._Materia1 = materia1;
            ObjNuevoCalculo._Materia2 = materia2;
            ObjNuevoCalculo._Materia3 = materia3;
            ObjNuevoCalculo._Materia4 = materia4;
            lblpromedio.Text = ObjNuevoCalculo.ClaculaPromedio().ToString();
            lblnotabaja.Text = ObjNuevoCalculo.CalculaNotaBaja().ToString();
            lblcondicion.Text = ObjNuevoCalculo.Condicion();
        }

        private void ValidarCampos()
        {
            //Validaremos nombre del alumno 
            #region Validar Controles
            //Validacion de control nombre de alumno
            if (txtalumno.Text == string.Empty) 
            {
                errorProvider1.SetError(txtalumno, "El campo Nombre Alumno no debe ir vacio");
                return;
            }
            //Validacion solo permitir texto
            if (Information.IsNumeric(txtalumno.Text))
            {
                errorProvider1.SetError(txtalumno, "El campo Nombre Alumno no admite caracteres numericos");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            // Validacion Materia 1
            if (txtmateria1.Text == string.Empty)
            {
                errorProvider1.SetError(txtmateria1, "El campo Materia 1 no debe ir vacio");
                return;
            }
            //Validacion solo permitir numero
            if (!Information.IsNumeric(txtmateria1.Text))
            {
                errorProvider1.SetError(txtmateria1, "El campo Materia 1 solo admite caracteres numericos");
                return;
            }
            materia1 = double.Parse(txtmateria1.Text);
            if (materia1 > 10)
            {
                errorProvider1.SetError(txtmateria1, "El valor de Materia 1 no puede ser mayor a 10");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }
            // Validacion Materia 2
            if (txtmateria2.Text == string.Empty)
            {
                errorProvider1.SetError(txtmateria2, "El campo Materia 2 no debe ir vacio");
                return;
            }
            //Validacion solo permitir numero
            if (!Information.IsNumeric(txtmateria2.Text))
            {
                errorProvider1.SetError(txtmateria2, "El campo Materia 2 solo admite caracteres numericos");
                return;
            }
            materia2 = double.Parse(txtmateria2.Text);
            if (materia2 > 10)
            {
                errorProvider1.SetError(txtmateria2, "El valor de Materia 2 no puede ser mayor a 10");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }
            // Validacion Materia 3
            if (txtmateria3.Text == string.Empty)
            {
                errorProvider1.SetError(txtmateria3, "El campo Materia 3 no debe ir vacio");
                return;
            }
            //Validacion solo permitir numero
            if (!Information.IsNumeric(txtmateria3.Text))
            {
                errorProvider1.SetError(txtmateria3, "El campo Materia 3 solo admite caracteres numericos");
                return;
            }
            materia3 = double.Parse(txtmateria3.Text);
            if (materia3 > 10)
            {
                errorProvider1.SetError(txtmateria3, "El valor de Materia 3 no puede ser mayor a 10");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }
            // Validacion Materia 4
            if (txtmateria4.Text == string.Empty)
            {
                errorProvider1.SetError(txtmateria4, "El campo Materia 4 no debe ir vacio");
                return;
            }
            //Validacion solo permitir numero
            if (!Information.IsNumeric(txtmateria4.Text))
            {
                errorProvider1.SetError(txtmateria4, "El campo Materia 4 solo admite caracteres numericos");
                return;
            }
            materia4 = double.Parse(txtmateria4.Text);
            if (materia4 > 10)
            {
                errorProvider1.SetError(txtmateria4, "El valor de Materia 4 no puede ser mayor a 10");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }
            #endregion
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LimpiarControles();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show ("Deseas salir del sistema","Exit",MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {
                LimpiarControles ();
            } 
        }
    }
}
