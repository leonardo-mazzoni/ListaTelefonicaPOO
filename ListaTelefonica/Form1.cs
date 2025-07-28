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
        
        public Form1()
        {
            InitializeComponent();
            lista = new List<Contato>();
            itens = 0;
        }

        void Atualizar()
        {
            dgvLista.Rows.Clear();
            for (int i = 0; i < lista.Count; i++)
            {
                DataGridViewRow linha = new DataGridViewRow();
                linha.CreateCells(dgvLista);
                linha.Cells[0].Value = lista[i].Id;
                linha.Cells[1].Value = lista[i].Nome;
                linha.Cells[2].Value = lista[i].Telefone;
                dgvLista.Rows.Add(linha);
            }
        }


        private void bttAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Length == 0 || txtTel.Text.Length == 0)
            {
                MessageBox.Show("Digite o nome e o telefone!");
                return;
            }

            int id;
            if (lista.Count == 0)
                id = 0;
            else
                id = lista.Max(c => c.Id);

            Contato novo = new Contato(); 
            novo.Id = id + 1;
            novo.Nome = txtName.Text; 
            novo.Telefone = txtTel.Text; 
            int i = itens;
            lista.Add(novo);
            Atualizar();

        }

        private void dgvLista_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btRemover_Click(object sender, EventArgs e)
        {   
            if ( dgvLista.SelectedCells.Count == 0 )
            {
                MessageBox.Show("Selecione alguma linha que deseja remover");
                return;
            }     
            DataGridViewCell cell =  dgvLista.SelectedCells[0];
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
    }
}