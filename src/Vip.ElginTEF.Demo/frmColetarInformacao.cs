using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Vip.ElginTEF.Enums;
using Vip.ElginTEF.Events;

namespace Vip.ElginTEF.Demo
{
    /// <summary>
    ///     Diálogo único de coleta do TEF: lista de opções quando <see cref="ReceberInformacaoEventArgs.SeEsperaOpcoes" />,
    ///     caixa de texto caso contrário. Enter confirma (na caixa de texto, também vazia: devolve ""); Esc ou fechar devolve
    ///     null (a lib cancela a coleta).
    /// </summary>
    public partial class frmColetarInformacao : Form
    {
        #region Propriedades

        private readonly ReceberInformacaoEventArgs _informacao;
        private string _resposta;

        #endregion

        #region Construtores

        public frmColetarInformacao()
        {
            InitializeComponent();
        }

        private frmColetarInformacao(ReceberInformacaoEventArgs e) : this()
        {
            _informacao = e;
            lblMensagemUsuario.Text = e.MensagemUsuario.IsNullOrEmpty() ? "Informe o dado solicitado pelo TEF" : e.MensagemUsuario.TrimVip();

            if (e.SeEsperaOpcoes)
            {
                txtInformacao.Visible = false;
                ltbOpcoes.Items.AddRange(e.Opcoes.Cast<object>().ToArray());
                ltbOpcoes.SelectedIndex = 0;
                lblDica.Text = "Escolha uma opção e pressione Enter. Esc cancela.";
                ActiveControl = ltbOpcoes;
            }
            else
            {
                ltbOpcoes.Visible = false;
                lblDica.Text = ObterDica(e.TipoInformacao) + "Enter confirma, Esc cancela.";
                ClientSize = new Size(ClientSize.Width, 240);
                ActiveControl = txtInformacao;
            }
        }

        #endregion

        #region Eventos

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            // Lista exige uma opção; texto vazio é resposta válida (ex.: ID do terminal na ativação)
            var valor = _informacao.SeEsperaOpcoes ? ltbOpcoes.SelectedItem?.ToString().TrimVip() : txtInformacao.Text.TrimVip() ?? "";
            if (_informacao.SeEsperaOpcoes && valor.IsNullOrEmpty()) return;

            _resposta = valor;
            DialogResult = DialogResult.OK;
        }

        private void ltbOpcoes_DoubleClick(object sender, EventArgs e)
        {
            btnConfirmar.PerformClick();
        }

        private void txtInformacao_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            switch (_informacao?.TipoInformacao)
            {
                case TipoInformacao.Numerico:
                    e.Handled = !char.IsDigit(e.KeyChar);
                    break;
                case TipoInformacao.DataHora:
                    e.Handled = !char.IsDigit(e.KeyChar) && e.KeyChar != '/';
                    break;
            }
        }

        #endregion

        #region Métodos

        public static string Coletar(IWin32Window dono, ReceberInformacaoEventArgs e)
        {
            using (var form = new frmColetarInformacao(e))
            {
                form.ShowDialog(dono);
                return form._resposta;
            }
        }

        private static string ObterDica(TipoInformacao tipo)
        {
            switch (tipo)
            {
                case TipoInformacao.DataHora:     return "Formato: dd/MM/aaaa. ";
                case TipoInformacao.Numerico:     return "Somente dígitos. ";
                case TipoInformacao.Alfabetico:   return "Somente texto. ";
                case TipoInformacao.Alfanumerico: return "Letras e números. ";
                default:                          return "";
            }
        }

        #endregion
    }
}