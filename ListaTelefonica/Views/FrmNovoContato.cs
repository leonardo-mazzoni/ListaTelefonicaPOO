using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ListaTelefonica.Models;
using ListaTelefonica.Presenters;

namespace ListaTelefonica.Views
{
    public partial class FrmNovoContato : Form
    {
        private ContatoPresenter presenter; 

        public FrmNovoContato(ContatoPresenter presenter)
        {
            InitializeComponent();
            this.presenter = presenter; 
        }



        private void btSalvar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string telefone = txtTelefone.Text.Trim();
            if(nome.Length == 0)
            {
                MessageBox.Show("Preencha os campos corretamente." , 
                    "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            presenter.AdicionarContato(new Contato()
            {
                Nome = nome,
                Telefone = telefone
            });
            this.Close();
            
            
        }
    }
}
