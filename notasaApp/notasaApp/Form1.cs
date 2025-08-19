using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace notasaApp
{
    public partial class Form1 : Form
    {
        private object txtSenha;
        private object txtNome;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
           MessageBox.Show("Obrigado por usar o Bloco de notas 2!" , 
               "AVISO" , 
               MessageBoxButtons.OK,
               MessageBoxIcon.Exclamation);
            Environment.Exit(0);
 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bem-vindo ao Bloco de Notas 2!",
       "INÍCIO",
       MessageBoxButtons.OK,
       MessageBoxIcon.Information);
            this.AcceptButton = btnEnter;
        }
        private void txtNome_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }
            btnEnter.PerformClick();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide(); 

        }
        private void btnEnter_Click(object sender, EventArgs e)
        {
            string username = (string)txtNome;
           

            if (username == "admin" )
            {
                // Pergunta para confirmar login
                DialogResult result = MessageBox.Show(
                    "Do you want to login?",
                    "Confirm Login",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Login confirmado - abre a próxima tela
                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    // Login cancelado - mantém na tela de login
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}