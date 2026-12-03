using ProjetoVenda.controle;
using ProjetoVenda.modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoVenda.formularios
{
    public partial class frmRelatorio : Form
    {
        public frmRelatorio()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                int mes = Convert.ToInt32(txtMes.Text);
                int ano = Convert.ToInt32(txtAno.Text);
                VendaControle vendaControle = new VendaControle();
                Relatorio relatorio = new Relatorio();
                List<Venda> lista = vendaControle.listarVendaMes( mes , ano );
                var documento = relatorio.gerarRelatorioMensal(lista);
                relatorio.salvarPdf(documento);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Período Inválido - Digite mês e ano válido", "Período inválido");
            }

        }
    }
}
