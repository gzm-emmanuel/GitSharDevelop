/*
 * Creado por SharpDevelop.
 * Usuario: zamud
 * Fecha: 29/11/2025
 * Hora: 09:10 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoGit
{
	/// <summary>
	/// Description of PromediosForm.
	/// </summary>
	public partial class PromediosForm : Form
	{
		public PromediosForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnCalcularClick(object sender, EventArgs e)
		{
			 float suma = 
                float.Parse(c1.Text) + float.Parse(c2.Text) + float.Parse(c3.Text) +
                float.Parse(c4.Text) + float.Parse(c5.Text) + float.Parse(c6.Text) +
                float.Parse(c7.Text);

            float prom = suma / 7;
            txtPromedio.Text = prom.ToString();
		}
	}
}
