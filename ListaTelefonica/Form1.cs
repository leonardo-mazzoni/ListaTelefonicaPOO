using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListaTelefonica
{
    public partial class Form1 : Form
    {
        string[][] lista;
        readonly int MAX = 100;
        string idEdit = string.Empty;

        public Form1()
        {
            InitializeComponent();
            lista = new string[MAX][];
        }

        int Length(string[][] vet) //verifica quantos valores de fato tem ali dentro 
        {
            int qtd = 0;
            for (int i = 0; i < lista.Length; i++)
            {
                if (vet[i] != null)
                    qtd++;
            }
            return qtd;
        }

        void Atualizar()
        {
           
            dgvLista.Rows.Clear();
            for (int i = 0; i < Length(lista); i++)
            {
                DataGridViewRow linha = new DataGridViewRow();
                linha.CreateCells(dgvLista);
                for (int j = 0; j < lista[i].Length; j++)
                {
                    linha.Cells[j].Value = lista[i][j];
                }
                dgvLista.Rows.Add(linha);
            }
        }

        private void bttAdd_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtName.Text) || !txtTel.MaskFull)
            {
                MessageBox.Show("Insira o nome e telefone");
                return;
            }

            if (Length(lista) == MAX)
            {
                MessageBox.Show("Lista cheia!");
                return;
            }

            if (!string.IsNullOrEmpty(idEdit))
            {
                for (int i = 0; i < Length(lista); i++)
                {
                    if (lista[i][0] == idEdit)
                    {
                        lista[i][1] = txtName.Text;
                        lista[i][2] = txtTel.Text;

                        break;
                    }
                }
            }

            else
            {
                int id = Length(lista) == 0 ? 1 : int.Parse(lista[Length(lista) - 1][0]) + 1;
                lista[Length(lista)] = new string[] { id.ToString(), txtName.Text, txtTel.Text };

            }
            Atualizar();
            txtName.Clear();
            txtTel.Clear();
            idEdit = string.Empty;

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
            int indice;
            for (indice = 0; indice < Length(lista) && lista[indice][0] != id; indice++) ; //percorre a estrutura enquanto o indice for menor e enq nao achar o id correto 


            DialogResult r = MessageBox.Show(
            "Deseja mesmo excluir essas informações?",
            "Confirme:",
            MessageBoxButtons.YesNo);

            if (r == DialogResult.Yes)
            {
                for (int i = indice; i < Length(lista) - 1; i++)
                {
                    lista[i] = lista[i + 1];
                }
                lista[Length(lista) - 1] = null;
                Atualizar();

            }
        }

        private void dgvLista_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dgvLista.Rows[e.RowIndex];

            txtName.Text = row.Cells[1].Value.ToString();
            txtTel.Text = row.Cells[2].Value.ToString();

            idEdit = row.Cells[0].Value.ToString();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}