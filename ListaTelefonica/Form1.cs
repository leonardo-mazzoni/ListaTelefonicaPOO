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

namespace ListaTelefonica
{
    public partial class Form1 : Form
    {
        
        List<Contato> lista;
        readonly int MAX = 100; 
        int itens;

        int? idEditando = null;
        public Form1()
        {
            InitializeComponent();
            lista = new List<Contato>();
            itens = 0;
            // var bindingSource = new BindingSource();
            //bindingSource.DataSource = lista;
            //dgvLista.DataSource = bindingSource;
            //dgvLista.DataSource = new BindingList<Contato>(Lista); 
        }

        void Atualizar()
        {


            // dgvLista.Refresh();
            //dgvLista.DataSource = lista;
            //dgvLista.Refresh();
        }

        private void bttAdd_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtName.Text) || !txtTel.MaskFull)
            {
                MessageBox.Show("Insira o nome e telefone");
                return;
            }

            if (idEditando != null)
            {
                // Editar contato existente
                Contato contato = lista.FirstOrDefault(c => c.Id == idEditando.Value);
                if (contato != null)
                {
                    contato.Nome = txtName.Text;
                    contato.Telefone = txtTel.Text;
                }

                idEditando = null;
            }
            else
            {
                // Adicionar novo
                int id = lista.Count == 0 ? 1 : lista.Max(c => c.Id) + 1;

                Contato novo = new Contato
                {
                    Id = id,
                    Nome = txtName.Text,
                    Telefone = txtTel.Text
                };
                (dgvLista.DataSource as BindingList<Contato>).Add(novo);
            }

            txtName.Clear();
            txtTel.Clear();
            Atualizar();

        }   

        private void btRemover_Click(object sender, EventArgs e)
        {
            if (dgvLista.SelectedCells.Count == 0)
            {
                MessageBox.Show("Selecione alguma linha que deseja remover");
                return;
            }
            DataGridViewCell cell = dgvLista.SelectedCells[0];
            int linha = cell.RowIndex;
            string id = dgvLista.Rows[linha].Cells[0].Value.ToString();
            int _id = int.Parse(id); 
            int indice = lista.FindIndex(c => c.Id == _id); // c = cada um dos contatos | depois tem um for each if o id do contato C for igual ao _id ele pega
            DialogResult r = MessageBox.Show(
            "Deseja mesmo excluir essas informações?",
            "Confirme:",
            MessageBoxButtons.YesNo);

            if (r == DialogResult.Yes)
            {
                lista.RemoveAt(indice);
                Atualizar();

            }

        }

        private void btEditar_Click(object sender, EventArgs e)
        {
            if (dgvLista.SelectedCells.Count == 0)
            {
                MessageBox.Show("Selecione uma linha para editar");
                return;
            }

            int linha = dgvLista.SelectedCells[0].RowIndex;
            int id = Convert.ToInt32(dgvLista.Rows[linha].Cells[0].Value);
            Contato contato = lista.FirstOrDefault(c => c.Id == id);

            if (contato != null)
            {
                txtName.Text = contato.Nome;
                txtTel.Text = contato.Telefone;
                idEditando = contato.Id;
            }
        }
    }
}