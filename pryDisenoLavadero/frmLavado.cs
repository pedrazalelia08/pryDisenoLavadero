using System.ComponentModel.Design;
using System.Drawing.Text;

namespace pryDisenoLavadero
{
    public partial class frmLavados : Form


    {
        const decimal LAVADO_EXTERIOR = 8000m;
        const decimal LAVADO_COMPLETO = 14000m;
        const decimal LAVADO_CON_ENCERADO = 20000m;
        const decimal ADICIONAL_CLIENTE_FRECUENTE = 5;


        


        public frmLavados()
        {
            InitializeComponent();
        }




        private void frmLavados_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lbldescuentoclientefrecuente_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtPatente_TextChanged(object sender, EventArgs e)
        {
            if (txtPatente.Text.Length > 6 || txtPatente.Text.Length > 7)
            {
                {
                    MessageBox.Show("La patente debe tener 6 o 7 digitos", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPatente.Focus();
                    

                }
            }
        }
        private void txtPatente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;

            }
        }    

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            decimal precio;

            switch (btnCalcular.Text)
            {
                 case "Lavado exterior":
                    precio = LAVADO_EXTERIOR;
                    break;
                 case "Lavado completo":
                    precio = LAVADO_COMPLETO;
                    break;
                case "Lavado con encerado":
                    precio = LAVADO_CON_ENCERADO;
                    break;
                 default: precio = 0; break;



            }

            int porcentaje;
            if (precio >= 3)
            { 
             porcentaje = 10;
            
            }
            else if (precio >= 2)
            {

                porcentaje = 15;
            }
            else
            {
             porcentaje = 0;
            }
            if (chkClienteFrecuente.Checked)
            {

                porcentaje += 5;

            }
        }

        private void cmbServicio_SelectedIndexChanged(object sender, EventArgs e)
        {
           if (cmbServicio.SelectedIndex != -1)
            {
                MessageBox.Show("Selecciona un servicio","Erro de validacion",MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbServicio.Focus();
                

            }    





        }




        }

    }
