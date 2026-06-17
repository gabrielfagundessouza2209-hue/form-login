using System;
using System.Drawing;
using System.Windows.Forms;

namespace tela_de_login_3
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        void Button1Click(object sender, EventArgs e)
        {
            string usuario;
            string senha;

            usuario = textboxusuario.Text;
            senha = textboxsenha.Text;

            if (usuario == "admin" && senha == "1234")
            {
                MessageBox.Show(
                    "Bem vindo!",
                    "Login realizado com sucesso",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Information
                );

                textboxusuario.Clear();
                textboxsenha.Clear();
            }
            else
            {
                MessageBox.Show(
                    "Usuário ou senha inválidos!",
                    "Erro de login",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Error
                );

                textboxusuario.Clear();
                textboxsenha.Clear();
            }
        }
    }
}