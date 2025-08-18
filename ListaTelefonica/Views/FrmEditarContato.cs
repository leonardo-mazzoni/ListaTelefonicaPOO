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
    public partial class FrmEditarContato : Form
    {
        private ContatoPresenter presenter;
        private Contato edicao; 
        public FrmEditarContato(ContatoPresenter presenter, Contato edicao)
        {
            InitializeComponent();
            this.presenter = presenter;
            this.edicao = edicao;

            txtNome.Text = edicao.Nome;
            txtTelefone.Text = edicao.Telefone;
        }
     

        private void btSalvar_Click_1(object sender, EventArgs e)
        {
            if (txtNome.Text.Trim().Length == 0)
            {
                MessageBox.Show("Preencha os campos corretamente.", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            edicao.Nome = txtNome.Text.Trim();
            edicao.Telefone = txtTelefone.Text;
            presenter.EditarContato(edicao);
            this.Close(); 
        }
    }
}
