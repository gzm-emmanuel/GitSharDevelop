/*
 * Creado por SharpDevelop.
 * Usuario: zamud
 * Fecha: 29/11/2025
 * Hora: 07:55 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace ProyectoGit
{
	partial class AleatoriosForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.lstOriginal = new System.Windows.Forms.ListBox();
			this.lstOrdenado = new System.Windows.Forms.ListBox();
			this.btnGenerar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lstOriginal
			// 
			this.lstOriginal.FormattingEnabled = true;
			this.lstOriginal.Location = new System.Drawing.Point(12, 12);
			this.lstOriginal.Name = "lstOriginal";
			this.lstOriginal.Size = new System.Drawing.Size(268, 95);
			this.lstOriginal.TabIndex = 0;
			// 
			// lstOrdenado
			// 
			this.lstOrdenado.FormattingEnabled = true;
			this.lstOrdenado.Location = new System.Drawing.Point(12, 114);
			this.lstOrdenado.Name = "lstOrdenado";
			this.lstOrdenado.Size = new System.Drawing.Size(268, 95);
			this.lstOrdenado.TabIndex = 1;
			// 
			// btnGenerar
			// 
			this.btnGenerar.Location = new System.Drawing.Point(316, 97);
			this.btnGenerar.Name = "btnGenerar";
			this.btnGenerar.Size = new System.Drawing.Size(75, 23);
			this.btnGenerar.TabIndex = 2;
			this.btnGenerar.Text = "Ordenar";
			this.btnGenerar.UseVisualStyleBackColor = true;
			this.btnGenerar.Click += new System.EventHandler(this.BtnGenerarClick);
			// 
			// AleatoriosForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(450, 261);
			this.Controls.Add(this.btnGenerar);
			this.Controls.Add(this.lstOrdenado);
			this.Controls.Add(this.lstOriginal);
			this.Name = "AleatoriosForm";
			this.Text = "AleatoriosForm";
			this.ResumeLayout(false);
		}
		private System.Windows.Forms.Button btnGenerar;
		private System.Windows.Forms.ListBox lstOrdenado;
		private System.Windows.Forms.ListBox lstOriginal;
	}
}
