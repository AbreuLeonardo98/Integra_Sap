using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;
using TI_Palm.Classes;

namespace TI_Palm.Metodos
{
    internal class InserirSAP
    {
        public String Pedido(Company company, Pedido pedido, List<Produto> produtos, String separacao, String ViagemFixa, String volumeFixo, SqlConnection conexao)
        {
            string teste = "";
            try
            {
                string Cardcode = CadastraCli(company, pedido.Cliente, conexao, pedido.SlpCode);
                SAPbobsCOM.Recordset QryF;
                SAPbobsCOM.Recordset QryF2;
                QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryF.DoQuery("SELECT count(\"DocEntry\") as QT FROM ORDR t WHERE \"U_NrPedidoPalm\" = '" + pedido.NrPedido + "' and \"CANCELED\" = 'N'");
                if (QryF.Fields.Item("QT").Value > 0)
                {
                    SqlCommand comando = new SqlCommand();
                    comando.Connection = conexao;
                    comando.CommandText = "update SOLICITACAO_PEDIDOS set aoprocessado = 'S' where nrpedidovendasteleproc = '" + pedido.NrPedido + "'";
                    comando.ExecuteNonQuery();
                    comando.CommandText = "update SOLICITACAO_ITENS set aoprocessado = 'S' where nrpedidovendasteleproc = '" + pedido.NrPedido + "'";
                    comando.ExecuteNonQuery();
                    teste = "Ja esta no Sistema";
                }
                else
                {
                    SAPbobsCOM.Documents tbPedidos = null;
                    tbPedidos = tbPedidos = (SAPbobsCOM.Documents)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oOrders);
                    tbPedidos = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oOrders);
                    tbPedidos.CardCode = Cardcode;
                    tbPedidos.DocDate = pedido.Inclusao;
                    if (DateTime.Now.Hour > 6)
                    {
                        tbPedidos.TaxDate = DateTime.Now;
                        tbPedidos.UserFields.Fields.Item("U_HoraIncl").Value = DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();
                    }
                    else
                    {
                        tbPedidos.TaxDate = DateTime.Now.AddDays(-1);
                        tbPedidos.UserFields.Fields.Item("U_HoraIncl").Value = "23:59";
                    }

                    if (!pedido.Obs.Equals(""))
                    {
                        tbPedidos.NumAtCard = pedido.Obs;
                        tbPedidos.Comments = pedido.Obs;
                    }
                    tbPedidos.UserFields.Fields.Item("U_BloqSep").Value = separacao;
                    tbPedidos.UserFields.Fields.Item("U_NrPedidoPalm").Value = pedido.NrPedido;
                    tbPedidos.UserFields.Fields.Item("U_TipoPedido").Value = pedido.TpPedido;
                    tbPedidos.UserFields.Fields.Item("U_HoraInicio").Value = pedido.HrInicio;
                    tbPedidos.UserFields.Fields.Item("U_HoraFim").Value = pedido.HrTermino;
                    tbPedidos.PaymentGroupCode = int.Parse(pedido.PlanoPag);
                    tbPedidos.DocDueDate = DateTime.Now.AddDays(2);
                    QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    QryF.DoQuery("SELECT CAST(COALESCE(MAX(CAST(REPLACE(\"U_NumeroPedido\", '/' || CAST(WEEK(NOW()) AS varchar(2)) || CAST(RIGHT(YEAR(NOW())    , 2) AS nvarchar), '') AS integer)), 0) +     1 AS nvarchar) || '/' || CAST(WEEK(NOW()) AS varchar(2)) || CAST(RIGHT(YEAR(NOW()), 2) AS nvarchar) AS \"U_NumeroPedido\" FROM ORDR WHERE \"U_NumeroPedido\" LIKE '%/' || CAST(WEEK(NOW()) AS varchar(2)) || CAST(RIGHT(YEAR(NOW()), 2) AS nvarchar)");
                    tbPedidos.UserFields.Fields.Item("U_NumeroPedido").Value = QryF.Fields.Item("U_NumeroPedido").Value;
                    string Viagem = "";
                    if (ViagemFixa.Equals(""))
                    {
                        QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        QryF.DoQuery("SELECT Coalesce(\"U_RotaCNPJ\",'0') AS U_RotaCNPJ from OCRD where \"CardCode\" = '" + Cardcode + "'");
                        string viagemCNPJ = Convert.ToString(QryF.Fields.Item("U_RotaCNPJ").Value);
                        if (viagemCNPJ.Equals("0") || viagemCNPJ.Equals(""))
                        {
                            QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                            QryF.DoQuery("SELECT case when RotaCNPJ = '9999' then MAX(x.\"rota\") else max(RotaCNPJ) end Rota \r\nFROM (\r\n\tSELECT \r\n        \tCASE WHEN \"GroupCode\" = 999 AND \"U_Retira\" = 'S' THEN '2' \r\n                      WHEN c0.\"CardCode\" = '999999' then '2'\r\n            ELSE r.\"Code\" \r\n       \t\tEND AS \"rota\" ,\r\n       \t\t COALESCE(c0.\"U_RotaCNPJ\",9999) RotaCNPJ\r\n    FROM CRD1 C \r\n        INNER JOIN OCRD c0 ON c0.\"CardCode\" = c.\"CardCode\" \r\n        INNER JOIN \"@TAB_CIDADES\" Ci ON C.\"City\" = Ci.\"Name\" \r\n        INNER JOIN \"@TAB_ROTAS\" r ON ci.\"U_Viagem\" = r.\"Code\" \r\n   WHERE  c.\"CardCode\" = '" + Cardcode + "' AND C.\"City\" <> 'CIDADE_PADRAO' \r\n   \r\n    UNION \r\n   \r\n    SELECT \r\n        CASE \r\n            WHEN \"GroupCode\" = 999 AND \"U_Retira\" = 'S' THEN '2' \r\n            WHEN c0.\"CardCode\" = '999999' then '2'\r\n            ELSE r.\"Code\" \r\n        END AS \"rota\" ,\r\n       \tCOALESCE(c0.\"U_RotaCNPJ\",9999) RotaCNPJ\r\n    FROM CRD1 C \r\n        INNER JOIN OCRD c0 ON c0.\"CardCode\" = c.\"CardCode\" \r\n        INNER JOIN \"@TAB_CIDADES\" Ci ON C.\"City\" = Ci.\"Name\" \r\n        INNER JOIN \"@TAB_CIDADES_CEP\" CC ON CC.\"U_Cidade\" = CI.\"Code\" AND\r\n             C.\"ZipCode\" BETWEEN CC.\"Code\" AND CC.\"U_CEPFim\" AND cc.\"U_Viagem\" IS NOT NULL \r\n        INNER JOIN \"@TAB_ROTAS\" r ON cC.\"U_Viagem\" = r.\"Code\" \r\n   WHERE  c.\"CardCode\" = '" + Cardcode + "' AND C.\"City\" = 'CIDADE_PADRAO'\r\n    \r\n    )x group by RotaCNPJ");
                            Viagem = Convert.ToString(QryF.Fields.Item("Rota").Value);


                        }
                        else
                        {
                            Viagem = Convert.ToString(QryF.Fields.Item("U_RotaCNPJ").Value);
                        }

                    }
                    else
                    {
                        Viagem = ViagemFixa;
                    }
                    QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    QryF.DoQuery("SELECT r.\"U_Priori\" \r\nFROM \"@TAB_ROTAS\" r \r\nWHERE r.\"Code\" = " + Viagem);
                    tbPedidos.UserFields.Fields.Item("U_Viagem").Value = Viagem;
                    tbPedidos.UserFields.Fields.Item("U_Prioridade").Value = Convert.ToString(QryF.Fields.Item("U_Priori").Value);
                    QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    QryF.DoQuery("SELECT r.\"U_Pista\" \r\nFROM \"@TAB_ROTAS\" r \r\nWHERE r.\"Code\" = " + Viagem);
                    tbPedidos.UserFields.Fields.Item("U_PISTA").Value = Convert.ToString(QryF.Fields.Item("U_Pista").Value);
                    QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    QryF.DoQuery("SELECT CASE COALESCE(" + tbPedidos.UserFields.Fields.Item("U_PISTA").Value + ", '0') \r\n        WHEN '0' THEN '' \r\n        WHEN '1' THEN 'A' \r\n        WHEN '2' THEN 'B' \r\n        WHEN '3' THEN 'C' \r\n        WHEN '4' THEN 'D' \r\n        WHEN '5' THEN 'E' \r\n        WHEN '6' THEN 'F' \r\n        WHEN '7' THEN 'G' \r\n        WHEN '8' THEN 'H' \r\n        WHEN '9' THEN 'I' \r\n        WHEN '10' THEN 'J' \r\n        WHEN '11' THEN 'K' \r\n        WHEN '12' THEN 'L' \r\n        WHEN '13' THEN 'M' \r\n        WHEN '14' THEN 'N' \r\nWHEN '15' THEN 'O'\r\n WHEN '16' THEN 'P'   END\r\n as U_Pista FROM DUMMY");
                    tbPedidos.UserFields.Fields.Item("U_PistaN").Value = Convert.ToString(QryF.Fields.Item("U_Pista").Value);
                    QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    QryF.DoQuery("SELECT CASE WHEN C.\"GroupCode\" in ('998','999') then 1 else 0 end AS \"Final\" FROM NOME_BANCO_SAP.\"OCRD\" C \r\nWHERE c.\"CardCode\" = '" + Cardcode + "'");
                    tbPedidos.UserFields.Fields.Item("U_LA_indFinalNFe").Value = Convert.ToString(QryF.Fields.Item("Final").Value);
                    tbPedidos.SalesPersonCode = pedido.SlpCode;
                    tbPedidos.TaxExtension.Incoterms = "0";
                    tbPedidos.TaxExtension.PackDescription = "CX";
                    if (Cardcode.Equals("CLI001"))
                    {
                        tbPedidos.TaxExtension.Carrier = "";
                    }
                    else
                    {
                        tbPedidos.TaxExtension.Carrier = "TRANS_PADRAO";
                    }
                    if (!volumeFixo.Equals(""))
                    {
                        tbPedidos.TaxExtension.PackQuantity = int.Parse(volumeFixo);
                    }

                    foreach (Produto produto in produtos)
                    {
                        QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        QryF.DoQuery("SELECT count(*) QT FROM \"@TAB_PACOTES\" t WHERE \"U_DTTermino\" > NOW() AND \"Code\" = '" + produto.Material + "'");

                        if (QryF.Fields.Item("QT").Value < 1)
                        {
                            double quantidade = VerificaQuantidade(company, produto.Material, produto.Quantidade, pedido.SlpCode, pedido.Cliente, produto.PrecoUnitario, pedido.NrPedido);

                            if (quantidade > 0)
                            {
                                tbPedidos.Lines.ItemCode = produto.Material;
                                tbPedidos.Lines.Quantity = quantidade;
                                tbPedidos.Lines.Price = produto.PrecoTabela;
                                tbPedidos.Lines.PriceAfterVAT = produto.PrecoTabela;
                                tbPedidos.Lines.DiscountPercent = produto.Desconto;
                                tbPedidos.Lines.UnitPrice = produto.PrecoTabela;
                                tbPedidos.Lines.LineTotal = produto.PrecoUnitario * quantidade;
                                if (pedido.Tipo.Equals("3"))
                                {
                                    tbPedidos.Lines.Usage = "12";
                                }
                                else if (pedido.Tipo.Equals("4"))
                                {
                                    tbPedidos.Lines.Usage = "20";
                                    tbPedidos.Lines.TaxCode = "1949R004";
                                }
                                else
                                {
                                    tbPedidos.Lines.Usage = "15";
                                }
                                tbPedidos.Lines.CostingCode = "EntRVen";

                                QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                                QryF2.DoQuery("select top 1  BaseST * " + produto.Quantidade + " AS BASEST," +
                                    " ValorST * " + produto.Quantidade + " AS VALORST ," +
                                    " vICMSSub  * " + produto.Quantidade + " AS ICMS , " +
                                    " max(pst) AS PST" +
                                    " from (" +
                                    " SELECT \"U_pST\" pST," +
                                    " round(\"TaxSum\" / (\"NumPerMsr\" * \"Quantity\"),2) AS ValorST,  " +
                                    " round(\"BaseSum\" / (\"NumPerMsr\" * \"Quantity\"),2) AS BaseST,  " +
                                    " round(\"U_vICMSSub\" / \"Quantity\",2) AS vICMSSub, 1 SEQ " +
                                    " FROM PCH1 I " +
                                    " INNER JOIN PCH4 IM  ON I.\"DocEntry\" = IM.\"DocEntry\" AND I.\"LineNum\" = IM.\"LineNum\" AND IM.\"staType\" = 13 AND \"TaxSum\" > 0 " +
                                    " WHERE (I.\"CFOPCode\" like '14%' or I.\"CFOPCode\" like '24%')" +
                                    " AND I.\"DocEntry\" = (SELECT MAX(\"DocEntry\") FROM PCH1  WHERE \"ItemCode\" = '" + produto.Material + "') " +
                                    " AND I.\"LineNum\" = ( SELECT max(\"LineNum\")  FROM PCH1  WHERE \"ItemCode\" = '" + produto.Material + "'  " +
                                    " AND \"DocEntry\" IN (SELECT MAX(\"DocEntry\") FROM PCH1   WHERE \"ItemCode\" = '" + produto.Material + "')) " +
                                    " union all" +
                                    " SELECT \"U_pST\" pST," +
                                    " round(\"U_STRet\" / \"Quantity\",2) AS ValorST,  " +
                                    " round(\"U_BaseSTRet\" / \"Quantity\",2) AS BaseST, " +
                                    " round(\"U_vICMSSub\" / \"Quantity\",2) AS vICMSSub, 1 SEQ " +
                                    " FROM PCH1 I  WHERE (I.\"CFOPCode\" like '14%' or I.\"CFOPCode\" like '24%')" +
                                    " AND I.\"DocEntry\" = (SELECT MAX(\"DocEntry\") FROM PCH1  WHERE \"ItemCode\" = '" + produto.Material + "') " +
                                    " AND I.\"LineNum\" = ( SELECT max(\"LineNum\")  FROM PCH1   WHERE \"ItemCode\" = '" + produto.Material + "' " +
                                    " AND \"DocEntry\" IN (SELECT MAX(\"DocEntry\")  FROM PCH1  WHERE \"ItemCode\" = '" + produto.Material + "' )) " +
                                    " union all" +
                                    " SELECT \"U_pST\" pST," +
                                    " round(\"U_STRet\" / \"Quantity\",2) AS ValorST,  " +
                                    " round(\"U_BaseSTRet\" / \"Quantity\",2) AS BaseST, " +
                                    " round(\"U_vICMSSub\" / \"Quantity\",2) AS vICMSSub, 2 SEQ " +
                                    " FROM PDN1 I  WHERE (I.\"CFOPCode\" like '14%' or I.\"CFOPCode\" like '24%' or I.\"CFOPCode\" like '19%')" +
                                    " AND I.\"DocEntry\" = (SELECT MAX(\"DocEntry\") FROM PDN1  WHERE \"ItemCode\" = '" + produto.Material + "') " +
                                    " AND I.\"LineNum\" = ( SELECT max(\"LineNum\")  FROM PDN1   WHERE \"ItemCode\" = '" + produto.Material + "' " +
                                    " AND \"DocEntry\" IN (SELECT MAX(\"DocEntry\")  FROM PDN1  WHERE \"ItemCode\" = '" + produto.Material + "' )) " +
                                    ")x GROUP BY x.BASEST, x.VALORST, x.vICMSSub, x.SEQ ORDER BY SEQ");
                                tbPedidos.Lines.UserFields.Fields.Item("U_BaseSTRet").Value = QryF2.Fields.Item("BASEST").Value;
                                tbPedidos.Lines.UserFields.Fields.Item("U_STRet").Value = QryF2.Fields.Item("VALORST").Value;
                                tbPedidos.Lines.UserFields.Fields.Item("U_vICMSSub").Value = QryF2.Fields.Item("ICMS").Value;
                                tbPedidos.Lines.UserFields.Fields.Item("U_pST").Value = QryF2.Fields.Item("PST").Value;
                                QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                                QryF2.DoQuery("select \"PurFactor1\" from oitm where \"ItemCode\" = '" + produto.Material + "'");
                                double teste2 = (double)QryF2.Fields.Item("PurFactor1").Value;
                                tbPedidos.Lines.UserFields.Fields.Item("U_QtCaixa").Value = teste2;



                                tbPedidos.Lines.Add();
                            }
                        }
                        else
                        {
                            QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                            QryF.DoQuery("SELECT * FROM \"@TAB_PACOTES_ITENS\" t WHERE \"Code\" = '" + produto.Material + "'");

                            while (!QryF.EoF)
                            {
                                double quantidadeItem = produto.Quantidade * QryF.Fields.Item("U_Quantity").Value;
                                double quantidade = VerificaQuantidade(company, QryF.Fields.Item("U_ItemCode").Value, quantidadeItem, pedido.SlpCode, pedido.Cliente, QryF.Fields.Item("U_Price").Value, pedido.NrPedido);

                                if (quantidade > 0)
                                {

                                    if (QryF.Fields.Item("U_Price").Value < 0.01)
                                    {
                                        SqlCommand comando = new SqlCommand();
                                        comando.Connection = conexao;
                                        comando.CommandText = "select dbo.FN_CALCULA_PRECO_ITEM('" + QryF.Fields.Item("U_ItemCode").Value + "','TABELA_PADRAO',(select canal from OCRD where cardcode=  '" + pedido.Cliente + "')) AS valor";


                                        SqlDataReader leitorDeDados = comando.ExecuteReader();
                                        leitorDeDados.Read();


                                        tbPedidos.Lines.ItemCode = QryF.Fields.Item("U_ItemCode").Value;
                                        tbPedidos.Lines.Quantity = quantidade;
                                        tbPedidos.Lines.Price = (double)leitorDeDados["valor"];
                                        tbPedidos.Lines.PriceAfterVAT = (double)leitorDeDados["valor"];
                                        tbPedidos.Lines.DiscountPercent = produto.Desconto;
                                        tbPedidos.Lines.UnitPrice = (double)leitorDeDados["valor"];

                                        leitorDeDados.Close();

                                    }
                                    else
                                    {
                                        tbPedidos.Lines.ItemCode = QryF.Fields.Item("U_ItemCode").Value;
                                        tbPedidos.Lines.Quantity = quantidade;
                                        tbPedidos.Lines.Price = QryF.Fields.Item("U_Price").Value;
                                        tbPedidos.Lines.PriceAfterVAT = QryF.Fields.Item("U_Price").Value;
                                        tbPedidos.Lines.DiscountPercent = produto.Desconto;
                                        tbPedidos.Lines.UnitPrice = QryF.Fields.Item("U_Price").Value;
                                    }

                                    if (pedido.Tipo.Equals("3"))
                                    {
                                        tbPedidos.Lines.Usage = "12";
                                    }
                                    else if (pedido.Tipo.Equals("4"))
                                    {
                                        tbPedidos.Lines.Usage = "20";
                                        tbPedidos.Lines.TaxCode = "SIMP REM";
                                    }
                                    else
                                    {
                                        tbPedidos.Lines.Usage = "15";
                                    }
                                    tbPedidos.Lines.CostingCode = "EntRVen";
                                    QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                                    QryF2.DoQuery("select top 1  BaseST * " + quantidade + " AS BASEST," +
                                        " ValorST * " + quantidade + " AS VALORST ," +
                                        " vICMSSub  * " + quantidade + " AS ICMS , " +
                                        " max(pst) AS PST" +
                                        " from (" +
                                        " SELECT \"U_pST\" pST," +
                                        " round(\"TaxSum\" / (\"NumPerMsr\" * \"Quantity\"),2) AS ValorST,  " +
                                        " round(\"BaseSum\" / (\"NumPerMsr\" * \"Quantity\"),2) AS BaseST,  " +
                                        " round(\"U_vICMSSub\" / \"Quantity\",2) AS vICMSSub, 1 SEQ " +
                                        " FROM PCH1 I " +
                                        " INNER JOIN PCH4 IM  ON I.\"DocEntry\" = IM.\"DocEntry\" AND I.\"LineNum\" = IM.\"LineNum\" AND IM.\"staType\" = 13 AND \"TaxSum\" > 0 " +
                                        " WHERE (I.\"CFOPCode\" like '14%' or I.\"CFOPCode\" like '24%')" +
                                        " AND I.\"DocEntry\" = (SELECT MAX(\"DocEntry\") FROM PCH1  WHERE \"ItemCode\" = '" + QryF.Fields.Item("U_ItemCode").Value + "') " +
                                        " AND I.\"LineNum\" = ( SELECT max(\"LineNum\")  FROM PCH1  WHERE \"ItemCode\" = '" + QryF.Fields.Item("U_ItemCode").Value + "'  " +
                                        " AND \"DocEntry\" IN (SELECT MAX(\"DocEntry\") FROM PCH1   WHERE \"ItemCode\" = '" + QryF.Fields.Item("U_ItemCode").Value + "')) " +
                                        " union all" +
                                        " SELECT \"U_pST\" pST," +
                                        " round(\"U_STRet\" / \"Quantity\",2) AS ValorST,  " +
                                        " round(\"U_BaseSTRet\" / \"Quantity\",2) AS BaseST, " +
                                        " round(\"U_vICMSSub\" / \"Quantity\",2) AS vICMSSub, 1 SEQ " +
                                        " FROM PCH1 I  WHERE (I.\"CFOPCode\" like '14%' or I.\"CFOPCode\" like '24%')" +
                                        " AND I.\"DocEntry\" = (SELECT MAX(\"DocEntry\") FROM PCH1  WHERE \"ItemCode\" = '" + QryF.Fields.Item("U_ItemCode").Value + "') " +
                                        " AND I.\"LineNum\" = ( SELECT max(\"LineNum\")  FROM PCH1   WHERE \"ItemCode\" = '" + QryF.Fields.Item("U_ItemCode").Value + "' " +
                                        " AND \"DocEntry\" IN (SELECT MAX(\"DocEntry\")  FROM PCH1  WHERE \"ItemCode\" = '" + QryF.Fields.Item("U_ItemCode").Value + "' )) " +
                                        " union all" +
                                        " SELECT \"U_pST\" pST," +
                                        " round(\"U_STRet\" / \"Quantity\",2) AS ValorST,  " +
                                        " round(\"U_BaseSTRet\" / \"Quantity\",2) AS BaseST, " +
                                        " round(\"U_vICMSSub\" / \"Quantity\",2) AS vICMSSub, 2 SEQ " +
                                        " FROM PDN1 I  WHERE (I.\"CFOPCode\" like '14%' or I.\"CFOPCode\" like '24%' or I.\"CFOPCode\" like '19%')" +
                                        " AND I.\"DocEntry\" = (SELECT MAX(\"DocEntry\") FROM PDN1  WHERE \"ItemCode\" = '" + QryF.Fields.Item("U_ItemCode").Value + "') " +
                                        " AND I.\"LineNum\" = ( SELECT max(\"LineNum\")  FROM PDN1   WHERE \"ItemCode\" = '" + QryF.Fields.Item("U_ItemCode").Value + "' " +
                                        " AND \"DocEntry\" IN (SELECT MAX(\"DocEntry\")  FROM PDN1  WHERE \"ItemCode\" = '" + QryF.Fields.Item("U_ItemCode").Value + "' )) " +
                                        ")x GROUP BY x.BASEST, x.VALORST, x.vICMSSub, x.SEQ ORDER BY SEQ");
                                    tbPedidos.Lines.UserFields.Fields.Item("U_BaseSTRet").Value = QryF2.Fields.Item("BASEST").Value;
                                    tbPedidos.Lines.UserFields.Fields.Item("U_STRet").Value = QryF2.Fields.Item("VALORST").Value;
                                    tbPedidos.Lines.UserFields.Fields.Item("U_vICMSSub").Value = QryF2.Fields.Item("ICMS").Value;
                                    tbPedidos.Lines.UserFields.Fields.Item("U_pST").Value = QryF2.Fields.Item("PST").Value;
                                    tbPedidos.Lines.UserFields.Fields.Item("U_Pacote").Value = produto.Material;
                                    tbPedidos.Lines.UserFields.Fields.Item("U_PacLineId").Value = Convert.ToString(QryF.Fields.Item("LineId").Value);
                                    QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                                    QryF2.DoQuery("select \"PurFactor1\" from oitm where \"ItemCode\" = '" + QryF.Fields.Item("U_ItemCode").Value + "'");
                                    tbPedidos.Lines.UserFields.Fields.Item("U_QtCaixa").Value = produto.Quantidade / QryF2.Fields.Item("PurFactor1").Value;


                                    tbPedidos.Lines.Add();
                                }
                                QryF.MoveNext();
                            }
                        }
                        Console.WriteLine(produto.Material);



                    }
                    int res;
                    if (!volumeFixo.Equals(""))
                    {
                        QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        QryF.DoQuery("update TABELA_LIBERACAO set libera = '-1'");
                        res = tbPedidos.Add();
                        QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        QryF.DoQuery("update TABELA_LIBERACAO set libera = '0'");
                    }
                    else
                    {
                        res = tbPedidos.Add();
                    }

                    if (res == 0)
                    {
                        if (company.InTransaction)
                        {
                            company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                        }
                        Session.Instance.DeuCerto++;
                        QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        QryF.DoQuery("SELECT \"DocEntry\" FROM ORDR t WHERE \"U_NumeroPedido\" = '" + tbPedidos.UserFields.Fields.Item("U_NumeroPedido").Value + "'");
                        tbPedidos.GetByKey(QryF.Fields.Item("DocEntry").Value);
                        QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        QryF.DoQuery("SELECT \"Code\" ,REPLACE(\"U_Select\",':DOCNUM','" + tbPedidos.DocNum + "') as U_Select, \"U_Tipo\" FROM \"@TAB_BLOQUEIO_VENDAS\" t WHERE \"U_Ativo\" = 1");
                        int contador = 1;
                        int Finan = 0;
                        int Comer = 0;
                        while (!QryF.EoF)
                        {
                            Console.Write(QryF.Fields.Item("Code").Value);
                            QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                            string SQL = QryF.Fields.Item("U_Select").Value;
                            Console.WriteLine(SQL);
                            QryF2.DoQuery(SQL);
                            if ((int)QryF2.Fields.Item("QTD").Value > 0)
                            {
                                if (QryF.Fields.Item("U_Tipo").Value == "F")
                                {
                                    Finan++;
                                }
                                else
                                {
                                    Comer++;
                                }

                                QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                                QryF2.DoQuery("Insert into TABELA_BLOQUEIO_PEDIDOS values ((select max(\"Codigo\")+1 FROM TABELA_BLOQUEIO_PEDIDOS)," + tbPedidos.DocEntry + "," + QryF.Fields.Item("Code").Value + ")");
                            }
                            contador++;
                            QryF.MoveNext();
                        }
                        if (Finan > 0)
                        {
                            tbPedidos.UserFields.Fields.Item("U_LibFinanceiro").Value = 0;
                            tbPedidos.Update();
                        }
                        if (Comer > 0)
                        {
                            tbPedidos.UserFields.Fields.Item("U_LibComercial").Value = 0;
                            tbPedidos.Update();
                        }
                        if (pedido.BloqComercial.Equals("BLOQ COMERCIAL"))
                        {

                            tbPedidos.UserFields.Fields.Item("U_LibComercial").Value = 0;
                            tbPedidos.Update();
                        }
                        if (Finan > 0 || Comer > 0 || pedido.BloqComercial.Equals("BLOQ COMERCIAL"))
                        {
                            Session.Instance.Bloqueado++;
                        }

                        SqlCommand comando = new SqlCommand();
                        comando.Connection = conexao;
                        comando.CommandText = "update SOLICITACAO_PEDIDOS set aoprocessado = 'S' where nrpedidovendasteleproc = '" + pedido.NrPedido + "'";
                        comando.ExecuteNonQuery();
                        comando.CommandText = "update SOLICITACAO_ITENS set aoprocessado = 'S' where nrpedidovendasteleproc = '" + pedido.NrPedido + "'";
                        comando.ExecuteNonQuery();
                        comando.CommandText = "update TABELA_ITENS_PROGRAMADOS set situacao = 'FE' where situacao = 'AB' and cardcode = '" + pedido.Cliente + "' and slpcode = '" + pedido.SlpCode + "' ";
                        comando.ExecuteNonQuery();
                        teste = "Pedido OK";

                    }
                    else
                    {
                        if (company.GetLastErrorDescription().Contains("Document total value must be zero"))
                        {
                            teste = "Pedido cancelado por falta de estoque";
                            SqlCommand comando = new SqlCommand();
                            comando.Connection = conexao;
                            comando.CommandText = "update SOLICITACAO_PEDIDOS set aoprocessado = 'C' where nrpedidovendasteleproc = '" + pedido.NrPedido + "'";
                            comando.ExecuteNonQuery();
                            comando.CommandText = "update SOLICITACAO_ITENS set aoprocessado = 'C' where nrpedidovendasteleproc = '" + pedido.NrPedido + "'";
                            comando.ExecuteNonQuery();
                            Session.Instance.Cancelado++;
                        }
                        else if (company.GetLastErrorDescription().Contains("Value too long in property 'CardCode' of 'Document'"))
                        {
                            teste = Cardcode;
                        }
                        else
                        {
                            Session.Instance.ComErro++;
                            if (company.GetLastErrorDescription().Contains("ORDR.CardCode"))
                            {
                                teste = "CNPJ Não cadastrado";
                            }
                            else
                            {
                                teste = company.GetLastErrorDescription(); //@scope_identity
                            }
                        }


                    }
                }
            }
            catch (Exception e)
            {
                teste = "Pedido com erro, verificar com TI : " + e.Message;
            }


            return teste;
        }

        public double VerificaQuantidade(Company company, string Material, double quantidade, int slpcode, string cliente, double valor, string pedido)
        {

            SAPbobsCOM.Recordset QryF = null;
            SAPbobsCOM.Recordset QryF2 = null;
            SAPbobsCOM.Recordset QryFCli = null;
            SAPbobsCOM.Recordset QryFCliS = null;
            SAPbobsCOM.Recordset QryFSave = null;


            QryFCli = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            QryFCli.DoQuery("select Count(*) qt from OCRD where \"CardCode\" = '" + cliente + "' and UPPER(\"U_RedeNome\") in ('REDE_A','REDE_B') ");

            if (QryFCli.Fields.Item("qt").Value > 0)
            {
                QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                //COMENTADO 01/06/2026 TRATAMENTO ADICIONAL PARA DEPOSITO 01 ABAIXO   QryF.DoQuery("select case when coalesce(sum(\"OnHand\" - \"IsCommited\"),0) < 0 then 0 else coalesce(sum(\"OnHand\" - \"IsCommited\"),0) end Disponivel from NOME_BANCO_SAP.OITW W Where W.\"ItemCode\" = '" + Material + "' and w.\"WhsCode\" not in ('04','13') and  coalesce(\"U_Validade\",now()) > ADD_MONTHS(now(), 12) ");
                QryF.DoQuery("select case when coalesce(sum(\"OnHand\" - \"IsCommited\"),0) < 0 then 0 else coalesce(sum(\"OnHand\" - \"IsCommited\"),0) end Disponivel from NOME_BANCO_SAP.OITW W Where W.\"ItemCode\" = '" + Material + "' and w.\"WhsCode\" not in ('04','13') AND (W.\"WhsCode\" = '01' OR COALESCE(W.\"U_Validade\", NOW()) > ADD_MONTHS(NOW(), 12)) ");
            }
            else
            {
                QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryF.DoQuery("select case when coalesce(sum(\"OnHand\" - \"IsCommited\"),0) < 0 then 0 else coalesce(sum(\"OnHand\" - \"IsCommited\"),0) end Disponivel from NOME_BANCO_SAP.OITW W Where W.\"ItemCode\" = '" + Material + "' and w.\"WhsCode\" not in ('04','13')");
            }

            double teste = QryF.Fields.Item("Disponivel").Value;
            double EstoqueDisponivel = QryF.Fields.Item("Disponivel").Value;

            if (EstoqueDisponivel < 0)
            {
                EstoqueDisponivel = 0;
            }


            if (EstoqueDisponivel < quantidade)
            {
                QryFCliS = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryFCliS.DoQuery("select Count(*) qt from AJUSTE_MULTIPLO_CLIENTE where \"CardCode\" = '" + cliente + "' and \"ItemCode\" = '" + Material + "' ");
                if (QryFCliS.Fields.Item("qt").Value > 0)
                {
                    QryFSave = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    QryFSave.DoQuery("select \"Multiplo\" from AJUSTE_MULTIPLO_CLIENTE where \"CardCode\" = '" + cliente + "' and \"ItemCode\" = '" + Material + "' ");
                    double mult = QryFSave.Fields.Item("Multiplo").Value;
                    double resto = teste % mult;

                    QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    Console.WriteLine("insert into \"LOG_QUEBRA_ESTOQUE\" values ((SELECT max(\"Codigo\") +1  FROM \"LOG_QUEBRA_ESTOQUE\"),0," + slpcode + "," +
                        "'" + cliente + "','" + Material + "'," + (quantidade - (EstoqueDisponivel - resto)) + ",NOW()," + valor.ToString().Replace(",", ".") + ",'" + pedido + "')");
                    QryF2.DoQuery("insert into \"LOG_QUEBRA_ESTOQUE\" values ((SELECT max(\"Codigo\") +1  FROM \"LOG_QUEBRA_ESTOQUE\"),0," + slpcode + "," +
                        "'" + cliente + "','" + Material + "'," + (quantidade - (EstoqueDisponivel - resto)) + ",NOW()," + valor.ToString().Replace(",", ".") + ",'" + pedido + "')");

                    quantidade = teste - resto;


                }
                else
                {
                    QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    Console.WriteLine("insert into \"LOG_QUEBRA_ESTOQUE\" values ((SELECT max(\"Codigo\") +1  FROM \"LOG_QUEBRA_ESTOQUE\"),0," + slpcode + "," +
                        "'" + cliente + "','" + Material + "'," + (quantidade - EstoqueDisponivel) + ",NOW()," + valor.ToString().Replace(",", ".") + ",'" + pedido + "')");
                    QryF2.DoQuery("insert into \"LOG_QUEBRA_ESTOQUE\" values ((SELECT max(\"Codigo\") +1  FROM \"LOG_QUEBRA_ESTOQUE\"),0," + slpcode + "," +
                        "'" + cliente + "','" + Material + "'," + (quantidade - EstoqueDisponivel) + ",NOW()," + valor.ToString().Replace(",", ".") + ",'" + pedido + "')");
                    quantidade = EstoqueDisponivel;
                }




            }
            SAPbobsCOM.Recordset QryF3 = null;
            SAPbobsCOM.Recordset QryF4 = null;
            QryF3 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            QryF3.DoQuery("SELECT \"SellItem\"  FROM  oitm w where W.\"ItemCode\" = '" + Material + "'");
            if (QryF3.Fields.Item("SellItem").Value.Equals("N"))
            {
                QryF4 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                Console.WriteLine("insert into \"LOG_QUEBRA_ESTOQUE\" values ((SELECT max(\"Codigo\") +1  FROM \"LOG_QUEBRA_ESTOQUE\"),0," + slpcode + "," +
                    "'" + cliente + "','" + Material + "'," + quantidade + ",NOW()," + valor.ToString().Replace(",", ".") + ",'" + pedido + "')");
                QryF4.DoQuery("insert into \"LOG_QUEBRA_ESTOQUE\" values ((SELECT max(\"Codigo\") +1  FROM \"LOG_QUEBRA_ESTOQUE\"),0," + slpcode + "," +
                    "'" + cliente + "','" + Material + "'," + quantidade + ",NOW()," + valor.ToString().Replace(",", ".") + ",'" + pedido + "')");
                quantidade = 0;
            }
            return quantidade;
        }

        public string CadastraCli(Company company, string Cliente, SqlConnection conexao, int slpcode)
        {
            int ContribuinteICMS;
            string retorno = "";
            SAPbobsCOM.Recordset QryF;
            QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            QryF.DoQuery($@"select count(""CardCode"") CardCode from NOME_BANCO_SAP.OCRD WHERE ""CardCode"" = '" + Cliente + "'");
            QryF.MoveFirst();



            if (QryF.Fields.Item("CardCode").Value < 1)
            {
                SAPbobsCOM.BusinessPartners bp = (SAPbobsCOM.BusinessPartners)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oBusinessPartners);
                SqlCommand comando = new SqlCommand();
                comando.Connection = conexao;
                comando.CommandText = "select top 1 *,(select top 1 Name from TABELA_CIDADES where REPLACE(coalesce(dbo.FN_RemoveAcentos(Nome),Name),'''','')  = replace(dbo.FN_RemoveAcentos(Cidade),'''','') ) Cidade from TABELA_ALTERACAO_CLIENTES where CNPJ = '" + Cliente + "' order by SEQUENCIA desc";
                SqlDataReader leitorDeDados = comando.ExecuteReader();
                while (leitorDeDados.Read())
                {
                    string Cidade = leitorDeDados["Cidade"].ToString();
                    bp.Series = 58;
                    bp.GroupCode = 100;
                    bp.FiscalTaxID.TaxId0 = Convert.ToUInt64(leitorDeDados["CNPJ"].ToString()).ToString(@"00\.000\.000\/0000\-00");

                    if (leitorDeDados["IE"].ToString().Equals(""))
                    {
                        bp.FiscalTaxID.TaxId1 = "Isento";
                        ContribuinteICMS = 2;
                    }
                    else
                    {
                        bp.FiscalTaxID.TaxId1 = Convert.ToUInt64(leitorDeDados["IE"].ToString()).ToString(@"000\.000\.000");
                        ContribuinteICMS = 1;
                    }
                    ContribuinteICMS = 1;
                    bp.UserFields.Fields.Item("U_Situacao").Value = "010";
                    bp.UserFields.Fields.Item("U_Classifi").Value = "C";
                    bp.UserFields.Fields.Item("U_Canal").Value = (String)leitorDeDados["CANAL"];
                    bp.CardName = (String)leitorDeDados["RAZAO_SOCIAL"];     //Razao Social	
                    bp.CardForeignName = (String)leitorDeDados["NOME_FANTASIA"];      //Fantasia	
                    bp.SalesPersonCode = slpcode;
                    bp.PayTermsGrpCode = 64;      //Plano Pagamento	28 dias
                    bp.MaxCommitment = 300;
                    bp.CreditLimit = 300; // Cliente novo recebe limite de 300
                    bp.Phone1 = (String)leitorDeDados["TELEFONE"];
                    bp.Phone2 = Convert.ToString(leitorDeDados["DDD"]);
                    bp.EmailAddress = (String)leitorDeDados["EMAIL"];
                    bp.Website = (String)leitorDeDados["EMAIL"];
                    bp.BPPaymentMethods.PaymentMethodCode = "BOLETO_PADRAO"; //Metodo de pagamento
                    bp.BPPaymentMethods.Add();

                    bp.CardType = SAPbobsCOM.BoCardTypes.cCustomer; //Tipo Cliente
                    bp.Valid = SAPbobsCOM.BoYesNoEnum.tYES;




                    QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    QryF.DoQuery("SELECT \"U_AbsIdMunicipio\"  FROM \"@TAB_CIDADES\" WHERE \"Name\" = '" + Cidade + "'");





                    bp.Addresses.AddressType = SAPbobsCOM.BoAddressType.bo_BillTo;
                    bp.Addresses.AddressName = "COBRANCA"; //Primeiro Endereco	8
                    bp.Addresses.Street = (String)leitorDeDados["RUA"];      //Primeiro Endereco
                    bp.Addresses.StreetNo = leitorDeDados["NUMERO"].ToString();         //Numero Logradouro Primeiro Endereco
                    bp.Addresses.Block = (String)leitorDeDados["BAIRRO"];       //Bairro Primeiro Endereco
                    bp.Addresses.City = Cidade;        //Cidade Primeiro Endereco
                    bp.Addresses.County = Convert.ToString(QryF.Fields.Item("U_AbsIdMunicipio").Value);      //Cidade Primeiro Endereco
                    bp.Addresses.ZipCode = (String)leitorDeDados["CEP"]; //CEP
                    bp.Addresses.TypeOfAddress = (String)leitorDeDados["TIPO_LOGRADOURO"];
                    bp.Addresses.Country = "BR";//Tipo Logradouro Primeiro Endereco	30
                    bp.Addresses.State = "SP";
                    bp.Addresses.UserFields.Fields.Item("U_SKILL_IE").Value = (String)leitorDeDados["IE"];
                    bp.Addresses.UserFields.Fields.Item("U_SKILL_indIEDest").Value = "1";
                    bp.Addresses.Add();

                    bp.Addresses.AddressType = SAPbobsCOM.BoAddressType.bo_ShipTo;
                    bp.Addresses.AddressName = "CORRESPONDENCIA"; //Primeiro Endereco	8
                    bp.Addresses.Street = (String)leitorDeDados["RUA"];      //Primeiro Endereco
                    bp.Addresses.StreetNo = leitorDeDados["NUMERO"].ToString();         //Numero Logradouro Primeiro Endereco
                    bp.Addresses.Block = (String)leitorDeDados["BAIRRO"];       //Bairro Primeiro Endereco
                    bp.Addresses.City = Cidade;        //Cidade Primeiro Endereco
                    bp.Addresses.County = Convert.ToString(QryF.Fields.Item("U_AbsIdMunicipio").Value);      //Cidade Primeiro Endereco
                    bp.Addresses.ZipCode = (String)leitorDeDados["CEP"]; //CEP
                    bp.Addresses.TypeOfAddress = (String)leitorDeDados["TIPO_LOGRADOURO"];
                    bp.Addresses.Country = "BR";//Tipo Logradouro Primeiro Endereco	30
                    bp.Addresses.State = "SP";
                    bp.Addresses.UserFields.Fields.Item("U_SKILL_IE").Value = (String)leitorDeDados["IE"];
                    bp.Addresses.UserFields.Fields.Item("U_SKILL_indIEDest").Value = "1";
                    bp.Addresses.Add();
                    if (bp.Add() != 0)
                    {
                        retorno = company.GetLastErrorDescription();
                        if (retorno.Contains("This CNPJ already exists"))
                        {
                            QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                            QryF.DoQuery($@"select min(c7.""CardCode"") CardCode from NOME_BANCO_SAP.CRD7 C7 where replace(replace(replace(c7.""TaxId0"",'/',''),'.',''),'-','') =  '" + Cliente + "'");
                            retorno = QryF.Fields.Item("CardCode").Value.ToString();
                            Console.WriteLine($@"select min(c7.""CardCode"") CardCode from NOME_BANCO_SAP.CRD7 C7 where replace(replace(replace(c7.""TaxId0"",'/',''),'.',''),'-','') =  '" + Cliente + "'");
                        }
                    }
                    else
                    {
                        if (company.InTransaction)
                            company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                        QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        QryF.DoQuery($@"select max(c7.""CardCode"") CardCode from NOME_BANCO_SAP.CRD7 C7 where replace(replace(replace(c7.""TaxId0"",'/',''),'.',''),'-','') =  '" + Cliente + "'");
                        retorno = QryF.Fields.Item("CardCode").Value.ToString();
                    }


                }
                leitorDeDados.Close();


            }
            else
            {
                retorno = Cliente;
            }



            return retorno;

        }

        public void AjustaTipoPedido(Company company, SqlConnection conexao)
        {

            SAPbobsCOM.Recordset QryF = null;
            QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            QryF.DoQuery("SELECT r.\"DocEntry\" , r.\"U_NrPedidoPalm\" \r\nFROM ordr r\r\nWHERE r.canceled = 'N'\r\nAND r.\"U_NrPedidoPalm\" IS NOT NULL \r\nAND r.\"U_TipoPedido\"  IS NULL AND r.\"DocDate\"  >= ADD_DAYS(to_date(now()),-15)\r\nORDER BY \"DocEntry\" DESC ");
            while (!QryF.EoF)
            {
                SqlCommand comando = new SqlCommand();
                comando.Connection = conexao;
                comando.CommandText = "select dbo.FN_OBTER_TIPO_PEDIDO('" + Convert.ToString(QryF.Fields.Item("U_NrPedidoPalm").Value) + "') tipo";
                SqlDataReader leitorDeDados = comando.ExecuteReader();
                while (leitorDeDados.Read())
                {
                    SAPbobsCOM.Documents tbPedidos = null;
                    tbPedidos = tbPedidos = (SAPbobsCOM.Documents)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oOrders);
                    tbPedidos = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oOrders);
                    tbPedidos.GetByKey(QryF.Fields.Item("DocEntry").Value);
                    tbPedidos.UserFields.Fields.Item("U_TipoPedido").Value = (String)leitorDeDados["tipo"];
                    tbPedidos.Update();
                }
                leitorDeDados.Close();

                QryF.MoveNext();
            }

        }

        public void AjustaViagem(Company company)
        {

            SAPbobsCOM.Recordset QryF = null;
            SAPbobsCOM.Recordset QryF2 = null;
            QryF = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            QryF.DoQuery("SELECT r.\"DocEntry\" , r.\"U_NrPedidoPalm\" \r\nFROM ordr r\r\nWHERE r.canceled = 'N' AND r.\"U_Viagem\"  IS NULL AND r.\"DocDate\"  >= ADD_DAYS(to_date(now()),-15)\r\nORDER BY \"DocEntry\" DESC ");
            while (!QryF.EoF)
            {
                string Viagem = "";
                SAPbobsCOM.Documents tbPedidos = null;
                tbPedidos = tbPedidos = (SAPbobsCOM.Documents)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oOrders);
                tbPedidos = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oOrders);
                tbPedidos.GetByKey(QryF.Fields.Item("DocEntry").Value);
                QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryF2.DoQuery("SELECT Coalesce(\"U_RotaCNPJ\",'0') AS U_RotaCNPJ from OCRD where \"CardCode\" = '" + tbPedidos.CardCode + "'");
                string viagemCNPJ = Convert.ToString(QryF2.Fields.Item("U_RotaCNPJ").Value);
                if (viagemCNPJ.Equals("0") || viagemCNPJ.Equals(""))
                {
                    QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    QryF2.DoQuery("SELECT case when RotaCNPJ = '9999' then MAX(x.\"rota\") else max(RotaCNPJ) end Rota \r\nFROM (\r\n\tSELECT \r\n        \tCASE WHEN \"GroupCode\" = 999 AND \"U_Retira\" = 'S' THEN '2' \r\n                      WHEN c0.\"CardCode\" = '999999' then '2'\r\n            ELSE r.\"Code\" \r\n       \t\tEND AS \"rota\" ,\r\n       \t\t COALESCE(c0.\"U_RotaCNPJ\",9999) RotaCNPJ\r\n    FROM CRD1 C \r\n        INNER JOIN OCRD c0 ON c0.\"CardCode\" = c.\"CardCode\" \r\n        INNER JOIN \"@TAB_CIDADES\" Ci ON C.\"City\" = Ci.\"Name\" \r\n        INNER JOIN \"@TAB_ROTAS\" r ON ci.\"U_Viagem\" = r.\"Code\" \r\n   WHERE  c.\"CardCode\" = '" + tbPedidos.CardCode + "' AND C.\"City\" <> 'CIDADE_PADRAO' \r\n   \r\n    UNION \r\n   \r\n    SELECT \r\n        CASE \r\n            WHEN \"GroupCode\" = 999 AND \"U_Retira\" = 'S' THEN '2' \r\n            WHEN c0.\"CardCode\" = '999999' then '2'\r\n            ELSE r.\"Code\" \r\n        END AS \"rota\" ,\r\n       \tCOALESCE(c0.\"U_RotaCNPJ\",9999) RotaCNPJ\r\n    FROM CRD1 C \r\n        INNER JOIN OCRD c0 ON c0.\"CardCode\" = c.\"CardCode\" \r\n        INNER JOIN \"@TAB_CIDADES\" Ci ON C.\"City\" = Ci.\"Name\" \r\n        INNER JOIN \"@TAB_CIDADES_CEP\" CC ON CC.\"U_Cidade\" = CI.\"Code\" AND\r\n             C.\"ZipCode\" BETWEEN CC.\"Code\" AND CC.\"U_CEPFim\" AND cc.\"U_Viagem\" IS NOT NULL \r\n        INNER JOIN \"@TAB_ROTAS\" r ON cC.\"U_Viagem\" = r.\"Code\" \r\n   WHERE  c.\"CardCode\" = '" + tbPedidos.CardCode + "' AND C.\"City\" = 'CIDADE_PADRAO'\r\n    \r\n    )x group by RotaCNPJ");
                    Viagem = Convert.ToString(QryF2.Fields.Item("Rota").Value);


                }
                else
                {
                    Viagem = Convert.ToString(QryF2.Fields.Item("U_RotaCNPJ").Value);
                }

                QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryF2.DoQuery("SELECT r.\"U_Priori\" \r\nFROM \"@TAB_ROTAS\" r \r\nWHERE r.\"Code\" = " + Viagem);
                tbPedidos.UserFields.Fields.Item("U_Viagem").Value = Viagem;
                tbPedidos.UserFields.Fields.Item("U_Prioridade").Value = Convert.ToString(QryF2.Fields.Item("U_Priori").Value);
                QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryF2.DoQuery("SELECT r.\"U_Pista\" \r\nFROM \"@TAB_ROTAS\" r \r\nWHERE r.\"Code\" = " + Viagem);
                tbPedidos.UserFields.Fields.Item("U_PISTA").Value = Convert.ToString(QryF2.Fields.Item("U_Pista").Value);
                QryF2 = company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                QryF2.DoQuery("SELECT CASE COALESCE(" + tbPedidos.UserFields.Fields.Item("U_PISTA").Value + ", '0') \r\n        WHEN '0' THEN '' \r\n        WHEN '1' THEN 'A' \r\n        WHEN '2' THEN 'B' \r\n        WHEN '3' THEN 'C' \r\n        WHEN '4' THEN 'D' \r\n        WHEN '5' THEN 'E' \r\n        WHEN '6' THEN 'F' \r\n        WHEN '7' THEN 'G' \r\n        WHEN '8' THEN 'H' \r\n        WHEN '9' THEN 'I' \r\n        WHEN '10' THEN 'J' \r\n        WHEN '11' THEN 'K' \r\n        WHEN '12' THEN 'L' \r\n        WHEN '13' THEN 'M' \r\n        WHEN '14' THEN 'N' \r\nWHEN '15' THEN 'O'\r\n    END\r\n as U_Pista FROM DUMMY");
                tbPedidos.UserFields.Fields.Item("U_PistaN").Value = Convert.ToString(QryF2.Fields.Item("U_Pista").Value);


                tbPedidos.Update();


                QryF.MoveNext();
            }

        }



    }

}
