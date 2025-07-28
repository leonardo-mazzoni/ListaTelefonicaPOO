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
        string[,] lista;
        int itens; 
        public Form1()
        {
            InitializeComponent();
            lista = new string[100, 2];
            itens = 0;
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
            int height = itens;
            int width = lista.GetLength(1);
            dgvLista.Rows.Clear();
            for (int i = 0; i < height; i++)
            {
                DataGridViewRow linha = new DataGridViewRow();
                linha.CreateCells(dgvLista);

                for (int j = 0; j < width; j++)
                {
                    linha.Cells[j].Value = lista[i, j];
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

            if ( itens >= 100)
            {
                MessageBox.Show("Lista Cheia");
                return;
            
            }
            int i = itens;
            lista[i, 0] = txtName.Text; 
            lista[i, 1] = txtTel.Text;
            itens++;
            txtTel.Text = string.Empty;
            txtName.Text = string.Empty;
            Atualizar();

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

            DialogResult r = MessageBox.Show(
            "Deseja mesmo excluir essas informações?",
            "Confirme:",
            MessageBoxButtons.YesNo);

            if (r == DialogResult.Yes)
            {
                for (int i = linha; i < itens - 1; i++)
                {
                    lista[i, 0] = lista[i + 1, 0];
                    lista[i, 1] = lista[i + 1, 1];
                }
                itens--;
                Atualizar();
            }
              
            // problema aqui
            // Remove a linha da DataGridView
            //dgvLista.Rows.RemoveAt(linha);
            // myList.RemoveAt(linha);  // Atualize sua fonte de dados se necessário

        }
    }
}