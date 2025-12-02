/*
 * Creado por SharpDevelop.
 * Usuario: zamud
 * Fecha: 29/11/2025
 * Hora: 07:53 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace ProyectoGit
{
	partial class MenuForm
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
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.datosAlumnosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
			this.promedioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.aleatoriosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.datosAlumnosToolStripMenuItem,
									this.toolStripMenuItem1,
									this.promedioToolStripMenuItem,
									this.aleatoriosToolStripMenuItem,
									this.salirToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(379, 24);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// datosAlumnosToolStripMenuItem
			// 
			this.datosAlumnosToolStripMenuItem.Name = "datosAlumnosToolStripMenuItem";
			this.datosAlumnosToolStripMenuItem.Size = new System.Drawing.Size(93, 20);
			this.datosAlumnosToolStripMenuItem.Text = "Datos alumno";
			this.datosAlumnosToolStripMenuItem.Click += new System.EventHandler(this.DatosAlumnosToolStripMenuItemClick);
			// 
			// toolStripMenuItem1
			// 
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new System.Drawing.Size(19, 20);
			this.toolStripMenuItem1.Text = "&";
			// 
			// promedioToolStripMenuItem
			// 
			this.promedioToolStripMenuItem.Name = "promedioToolStripMenuItem";
			this.promedioToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
			this.promedioToolStripMenuItem.Text = "Promedio";
			this.promedioToolStripMenuItem.Click += new System.EventHandler(this.PromedioToolStripMenuItemClick);
			// 
			// aleatoriosToolStripMenuItem
			// 
			this.aleatoriosToolStripMenuItem.Name = "aleatoriosToolStripMenuItem";
			this.aleatoriosToolStripMenuItem.Size = new System.Drawing.Size(72, 20);
			this.aleatoriosToolStripMenuItem.Text = "Aleatorios";
			this.aleatoriosToolStripMenuItem.Click += new System.EventHandler(this.AleatoriosToolStripMenuItemClick);
			// 
			// salirToolStripMenuItem
			// 
			this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
			this.salirToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
			this.salirToolStripMenuItem.Text = "&Salir";
			this.salirToolStripMenuItem.Click += new System.EventHandler(this.SalirToolStripMenuItemClick);
			// 
			// MenuForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(379, 261);
			this.Controls.Add(this.menuStrip1);
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "MenuForm";
			this.Text = "MenuForm";
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem aleatoriosToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem promedioToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
		private System.Windows.Forms.ToolStripMenuItem datosAlumnosToolStripMenuItem;
		private System.Windows.Forms.MenuStrip menuStrip1;
	}
}
