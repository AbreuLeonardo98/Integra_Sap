using ADODB;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using TI_Palm.Classes;
using TI_Palm.Metodos;
using static System.Windows.Forms.LinkLabel;

namespace TI_Palm
{
    public partial class Form1 : Form
    {
        string stringDeConexao = "Server=SEU_SERVIDOR;Database=SEU_BANCO;User ID=SEU_USUARIO;Password=SUA_SENHA;";
        string usuario = "";
        string userSap = "";
        string senhaSap = "";
        string cnStr = "";
        string tSQL = "";
        SAPbobsCOM.Company company = null;
        ADODB.Connection cn = new ADODB.Connection();
        ADODB.Recordset rs = new ADODB.Recordset();
        Object result;
        SqlConnection conexao;
        List<Pedido> pedidos;
        Captura captura;
        BindingSource es = new BindingSource();
        private readonly GPS _geoService = new GPS();

        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            conectar();
            captura = new Captura();
            cbxSepara.Checked = false;
            Session.Instance.Bloqueado = 0;
            Session.Instance.DeuCerto = 0;
            Session.Instance.ComErro = 0;
            lblContabiliza.Text = contabiliza();
            this.Text = "TI Recepção  - 11/06/2026";

        }

        private void conectar()
        {
            try
            {
                conexao = new SqlConnection(stringDeConexao);
                conexao.Open();
                lblConexao.Text = "SQL Server Conectado";
                try
                {
                    lblConexao.Text = lblConexao.Text + " | Conectando SAP";
                    company = new SAPbobsCOM.Company();
                    usuario = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Replace(@"SEUDOMINIO\", "");
                    cnStr = "DSN=SEU_DSN;  UID=SEU_UID_HANA; PWD=SUA_SENHA_HANA;";

                    //2. Abre a Conexao
                    cn.Open(cnStr);
                    tSQL = $@" Select ""U_UserSAP"",""U_SenhaSAP"" from NOME_BANCO_SAP.""@TAB_USUARIOS"" t where t.""U_UserWindows"" = '" + usuario + "' ";

                    cn.CommandTimeout = 360;
                    rs = cn.Execute(tSQL, out result);

                    if (rs != null)
                    {
                        userSap = rs.Fields["U_UserSAP"].Value;
                        senhaSap = rs.Fields["U_SenhaSAP"].Value;
                    }
                    else
                    {
                        MessageBox.Show("Usuario Windows não mapeado com Usuario SAP - NOME_BANCO_SAP.@TAB_USUARIOS");
                    }

                    cn.Close();

                    //------------------------------------------------------
                    //Conectando no SAP
                    //------------------------------------------------------

                    company.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;

                    company.Disconnect();
                    company.Server = "SEU_SERVIDOR_SAP:PORTA";
                    company.UseTrusted = false;
                    company.DbUserName = "SEU_DB_USER";
                    company.DbPassword = "SUA_SENHA_DB";
                    company.CompanyDB = "NOME_BANCO_SAP";
                    company.UserName = userSap;
                    company.Password = senhaSap;

                    if (company.Connect() != 0)
                    {
                        company.GetLastError(out int lErrCode, out string sErrMsg);
                        MessageBox.Show("Não foi possivel estabelecer a conexão! Por favor tentar novamente! ", "Erro");
                        lblConexao.Text = lblConexao.Text.Replace("Conectando SAP", "Erro ao Conectar: " + sErrMsg);
                    }
                    else
                    {
                        lblConexao.Text = lblConexao.Text.Replace("Conectando SAP", "Conectado : " + company.CompanyName);
                    }
                }
                catch (Exception x)
                {
                    lblConexao.Text = lblConexao.Text + " | " + x.Message;
                    throw;
                }
            }
            catch (Exception e)
            {
                lblConexao.Text = e.Message;
                throw;
            }

        }

        private void Limpar()
        {
            dgvPedidos.Columns.Clear();
            dgvPedidos.Rows.Clear();
            dgvPedidos.Columns.Add("ID", "#");
            dgvPedidos.Columns.Add("Cliente", "Cliente");
            dgvPedidos.Columns.Add("Razao", "Razao");
            dgvPedidos.Columns.Add("Cidade", "Cidade");
            dgvPedidos.Columns.Add("Pedido", "Pedido");
            dgvPedidos.Columns.Add("Inclusao", "Inclusao");
            dgvPedidos.Columns.Add("Valor", "Valor");
            dgvPedidos.Columns.Add("Setor", "Setor");
            dgvPedidos.Columns.Add("Tipo", "Tipo");
            dgvPedidos.Columns.Add("Status", "Status");

        }

        private async void btnCaptura_Click(object sender, EventArgs e)
        {
            conexao.Close();
            conexao.Open();
            pedidos = captura.Pedidos(conexao, txtSetor.Text, txtPedido.Text, false);
            populaTabela();
            pgbPedidos.Maximum = pedidos.Count;
            pgbPedidos.Value = 0;
            Session.Instance.Bloqueado = 0;
            Session.Instance.DeuCerto = 0;
            Session.Instance.ComErro = 0;
            lblContabiliza.Text = contabiliza();
            try
            {
                // 3. Chama o Serviço e Aguarda a Resposta (sem travar o Form!)
                // A palavra "await" pausa a execução DESTE MÉTODO até a tarefa ser concluída.
                string enderecoEncontrado = await _geoService.GetAddressFromCoordinatesAsync(conexao);
                enderecoEncontrado = await _geoService.ArrumaVisita(conexao);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Não foi possível obter o endereço. Detalhes do erro:\n\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

            }


        }

        private void populaTabela()
        {
            if (pedidos.Count < 1)
            {
                Limpar();
                MessageBox.Show("Não foram encontrados pedidos pendentes");
            }
            else
            {
                Limpar();


                int contador = 1;
                double valorTotal = 0;
                foreach (var Pedido in pedidos)
                {
                    dgvPedidos.Rows.Add(contador.ToString(), Pedido.Cliente, Pedido.Razao, Pedido.Cidade, Pedido.NrPedido, Pedido.Inclusao.ToString(),
                Pedido.Valor.ToString("C", CultureInfo.CurrentCulture), Pedido.Vendedor, Pedido.TpPedido, Pedido.Status);
                    contador++;
                    valorTotal = valorTotal + Pedido.Valor;
                }
                dgvPedidos.AutoResizeColumns();
                foreach (DataGridViewRow row in dgvPedidos.Rows)
                {
                    if (row.Cells[9].Value.ToString().Equals("Pedido OK"))
                    {
                        row.DefaultCellStyle.BackColor = Color.Green;
                    }
                    else if (row.Cells[9].Value.ToString().Equals("Pendente"))
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.Red;
                    }

                }
                dgvPedidos.Refresh();
                label5.Text = "Total para Importar : " + valorTotal.ToString("C", CultureInfo.CurrentCulture);

            }

        }
        private void btnImport_Click(object sender, EventArgs e)
        {
            String separa = "N";
            int contador = 0;
            if (cbxSepara.Checked)
            {
                separa = "S";
            }

            InserirSAP insere = new InserirSAP();
            foreach (var Pedido in pedidos)
            {
                List<Produto> lista = captura.produtos(conexao, Pedido);
                pedidos[contador].Status = insere.Pedido(company, Pedido, lista, separa, txtViagem.Text, txtVolume.Text, conexao);
                contador++;
                pgbPedidos.Value = contador;
                populaTabela();

            }
            insere.AjustaTipoPedido(company, conexao);
            insere.AjustaViagem(company);
            lblContabiliza.Text = contabiliza();
            SAPbobsCOM.Recordset QryF = null;
            if (btnSBO.Text.Equals("SBO LIBERADA"))
            {
                QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryF.DoQuery("update LIBERA_SBO set libera = '0'");
                btnSBO.Text = "SBO TRAVADA";
                btnSBO.BackColor = Color.White;
            }
            txtPedido.Text = "";
            txtSetor.Text = "";
            txtViagem.Text = "";
            txtVolume.Text = "";
            cbxSepara.Checked = false;
        }

        private String contabiliza()
        {
            return "Pedidos Importados : " + Session.Instance.DeuCerto.ToString() + "               Bloqueados : " + Session.Instance.Bloqueado.ToString() + "               Pedidos com erro : " + Session.Instance.ComErro.ToString() + "                     Pedidos cancelados : " + Session.Instance.Cancelado.ToString();
        }

        private void cbxSepara_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnSBO_Click(object sender, EventArgs e)
        {
            SAPbobsCOM.Recordset QryF = null;
            if (btnSBO.Text.Equals("SBO TRAVADA"))
            {
                QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryF.DoQuery("update LIBERA_SBO set libera = '-1'");
                QryF.DoQuery(" insert into LIBERA_SBO_LOG_COMPLETO values(now(),'" + usuario + "','Liberada') ");
                btnSBO.Text = "SBO LIBERADA";
                btnSBO.BackColor = Color.Red;
            }
            else
            {
                QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryF.DoQuery("update LIBERA_SBO set libera = '0'");
                QryF.DoQuery(" insert into LIBERA_SBO_LOG_COMPLETO values(now(),'" + usuario + "','Travada') ");
                btnSBO.Text = "SBO TRAVADA";
                btnSBO.BackColor = Color.White;
            }
        }


        private void btnSelecionados_Click(object sender, EventArgs e)
        {
            String separa = "N";
            int contador = 0;
            if (cbxSepara.Checked)
            {
                separa = "S";
            }

            InserirSAP insere = new InserirSAP();
            foreach (DataGridViewRow item in dgvPedidos.SelectedRows)
            {
                if (item.Index > -1)
                {
                    List<Produto> lista = captura.produtos(conexao, pedidos[item.Index]);
                    pedidos[item.Index].Status = insere.Pedido(company, pedidos[item.Index], lista, separa, txtViagem.Text, txtVolume.Text, conexao);
                    contador++;
                    pgbPedidos.Value = contador;
                    if (pedidos[item.Index].Status.Equals("Pedido OK"))
                    {
                        item.DefaultCellStyle.BackColor = Color.Green;
                    }
                    else if (pedidos[item.Index].Status.Equals("Pendente"))
                    {
                        item.DefaultCellStyle.BackColor = Color.White;
                    }
                    else
                    {
                        item.DefaultCellStyle.BackColor = Color.Red;
                    }
                }

            }
            insere.AjustaTipoPedido(company, conexao);
            insere.AjustaViagem(company);
            lblContabiliza.Text = contabiliza();
            SAPbobsCOM.Recordset QryF = null;
            if (btnSBO.Text.Equals("SBO LIBERADA"))
            {
                QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryF.DoQuery("update LIBERA_SBO set libera = '0'");
                btnSBO.Text = "SBO TRAVADA";
                btnSBO.BackColor = Color.White;
            }
            txtPedido.Text = "";
            txtSetor.Text = "";
            txtViagem.Text = "";
            txtVolume.Text = "";
            cbxSepara.Checked = false;
            populaTabela();

        }

        private void populaTabelaProdutos(int index)
        {
            if (pedidos.Count > 0)
            {
                LimparProdutos();
                int contador = 1;
                InserirSAP insere = new InserirSAP();

                List<Produto> lista = captura.produtos(conexao, pedidos[index]);
                foreach (Produto produto in lista)
                {
                    double total = produto.PrecoUnitario * produto.Quantidade;
                    dgvProd.Rows.Add(contador.ToString(), produto.Material, produto.Descricao, produto.Quantidade.ToString(), produto.PrecoUnitario.ToString("C", CultureInfo.CurrentCulture), total.ToString("C", CultureInfo.CurrentCulture), produto.itemvenda);
                    contador++;
                }
                foreach (DataGridViewRow row in dgvProd.Rows)
                {
                    if (row.Cells.Count > 0)
                    {
                        if (row.Cells[6].Value.ToString().Equals("N"))
                        {
                            row.DefaultCellStyle.BackColor = Color.Red;
                        }
                    }


                }
                dgvProd.AutoResizeColumns();
                dgvProd.Refresh();
            }

        }



        private void LimparProdutos()
        {
            dgvProd.Columns.Clear();
            dgvProd.Rows.Clear();
            dgvProd.Columns.Add("ID", "#");
            dgvProd.Columns.Add("Codigo", "Codigo");
            dgvProd.Columns.Add("Descricao", "Descricao");
            dgvProd.Columns.Add("Quantidade", "Quantidade");
            dgvProd.Columns.Add("Valor", "Valor");
            dgvProd.Columns.Add("Total", "Total");
            dgvProd.Columns.Add("ItemVenda", "Item Venda");
        }

        private void dgvPedidos_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void dgvPedidos_SelectionChanged(object sender, EventArgs e)
        {
            populaTabelaProdutos(dgvPedidos.CurrentCell.RowIndex);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            InserirSAP inserirSAP = new InserirSAP();
            SqlCommand comandoAjuste = new SqlCommand();
            comandoAjuste.Connection = conexao;
            comandoAjuste.CommandText = "select  CODIGO_CLIENTE from TABELA_ALTERACAO_CLIENTES where PROCESSADO = 'N'  and (DATA_INCLUSAO > getdate() - 2) and SEQUENCIA > 10000  AND NOME_FANTASIA IN ('LOJA_01','LOJA_02')";
            SqlDataReader leitorDeDados = comandoAjuste.ExecuteReader();
            List<String> lista = new List<String>();
            while (leitorDeDados.Read())
            {
                lista.Add((String)leitorDeDados["CODIGO_CLIENTE"]);
            }
            leitorDeDados.Close();
            for (int i = 0; i < lista.Count; i++)
            {

                String teste = inserirSAP.CadastraCli(company, lista[i], conexao, 999);
                if (teste.Equals("(1) PREENCHA TODOS OS CAMPOS DE ENDEREÇO"))
                {
                    MessageBox.Show(lista[i]);
                }

            }


        }

        private async void btnListaPedPre_Click(object sender, EventArgs e)
        {
            conexao.Close();
            conexao.Open();
            pedidos = captura.Pedidos(conexao, txtSetor.Text, txtPedido.Text, true);
            populaTabela();
            pgbPedidos.Maximum = pedidos.Count;
            pgbPedidos.Value = 0;
            Session.Instance.Bloqueado = 0;
            Session.Instance.DeuCerto = 0;
            Session.Instance.ComErro = 0;
            lblContabiliza.Text = contabiliza();
            try
            {
                // 3. Chama o Serviço e Aguarda a Resposta (sem travar o Form!)
                // A palavra "await" pausa a execução DESTE MÉTODO até a tarefa ser concluída.
                string enderecoEncontrado = await _geoService.GetAddressFromCoordinatesAsync(conexao);
                enderecoEncontrado = await _geoService.ArrumaVisita(conexao);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Não foi possível obter o endereço. Detalhes do erro:\n\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

            }
        }
    }
}
