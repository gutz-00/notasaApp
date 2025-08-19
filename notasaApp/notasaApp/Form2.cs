using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace notasaApp
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(Form2 form2)
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            

                this.Hide();              // Esconde o Form2
                Form1 form1 = new Form1(); // Cria um novo Form1
                form1.Show();              // Mostra o Form1
                this.Close();              // Fecha o Form2
            
            }
private void button1_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Login realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        

        private void label1_Click(object sender, EventArgs e)
        {

        }

       
        

        

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
           
            string senha = mtbPassword.Text.Trim();

            
            string senhaValida = "1234";

            if ( string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Por favor, preencha a senha.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if   (senha == senhaValida)
            {
                MessageBox.Show("Login realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("senha incorreta.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            string nome = mtbName.Text.Trim();


            string nomeValido = "admin";


            if (string.IsNullOrEmpty(nome))
            {
                MessageBox.Show("Por favor, preencha o nome.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nome == nomeValido)
            {
                MessageBox.Show("Login realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else { }

            MessageBox.Show("Nome incorreto.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Cadastro realizado com sucesso!", "Sign Up", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    }

