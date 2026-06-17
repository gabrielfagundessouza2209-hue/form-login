/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 15/06/2026
 * Time: 09:59
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace tela_de_login_3
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label txt_1;
		private System.Windows.Forms.Label txt_2;
		private System.Windows.Forms.Label txtx_3;
		private System.Windows.Forms.TextBox textboxusuario;
		private System.Windows.Forms.Button login;
		private System.Windows.Forms.TextBox textboxsenha;
		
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
			this.txt_1 = new System.Windows.Forms.Label();
			this.txt_2 = new System.Windows.Forms.Label();
			this.txtx_3 = new System.Windows.Forms.Label();
			this.textboxusuario = new System.Windows.Forms.TextBox();
			this.textboxsenha = new System.Windows.Forms.TextBox();
			this.login = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// txt_1
			// 
			this.txt_1.Location = new System.Drawing.Point(398, 55);
			this.txt_1.Name = "txt_1";
			this.txt_1.Size = new System.Drawing.Size(65, 19);
			this.txt_1.TabIndex = 0;
			this.txt_1.Text = "tela de login";
			// 
			// txt_2
			// 
			this.txt_2.Location = new System.Drawing.Point(400, 151);
			this.txt_2.Name = "txt_2";
			this.txt_2.Size = new System.Drawing.Size(74, 23);
			this.txt_2.TabIndex = 1;
			this.txt_2.Text = "usuario";
			// 
			// txtx_3
			// 
			this.txtx_3.Location = new System.Drawing.Point(400, 196);
			this.txtx_3.Name = "txtx_3";
			this.txtx_3.Size = new System.Drawing.Size(74, 23);
			this.txtx_3.TabIndex = 2;
			this.txtx_3.Text = "senha";
			// 
			// textboxusuario
			// 
			this.textboxusuario.Location = new System.Drawing.Point(480, 151);
			this.textboxusuario.Name = "textboxusuario";
			this.textboxusuario.Size = new System.Drawing.Size(100, 20);
			this.textboxusuario.TabIndex = 3;
			// 
			// textboxsenha
			// 
			this.textboxsenha.Location = new System.Drawing.Point(480, 199);
			this.textboxsenha.Name = "textboxsenha";
			this.textboxsenha.PasswordChar = '*';
			this.textboxsenha.Size = new System.Drawing.Size(100, 20);
			this.textboxsenha.TabIndex = 4;
			// 
			// login
			// 
			this.login.Location = new System.Drawing.Point(398, 352);
			this.login.Name = "login";
			this.login.Size = new System.Drawing.Size(75, 23);
			this.login.TabIndex = 5;
			this.login.Text = "login";
			this.login.UseVisualStyleBackColor = true;
			this.login.Click += new System.EventHandler(this.Button1Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(900, 438);
			this.Controls.Add(this.login);
			this.Controls.Add(this.textboxsenha);
			this.Controls.Add(this.textboxusuario);
			this.Controls.Add(this.txtx_3);
			this.Controls.Add(this.txt_2);
			this.Controls.Add(this.txt_1);
			this.Name = "MainForm";
			this.Text = "tela de login 3";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
