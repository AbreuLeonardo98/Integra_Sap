using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TI_Palm.Classes;

namespace TI_Palm
{
    internal class Captura
    {
        public List<Pedido> Pedidos(SqlConnection conexao, string Setor, string Pedido, bool prevenda) 
        {
            Session.Instance.Valor = 0;
            string filtro = "";
            string filtroPre = "";
            if (!Setor.Equals(""))
            {
                filtro = filtro + "AND p.U_Setor = '" + Setor + "'";
            }
            if (!Pedido.Equals(""))
            {
                filtro = filtro + "AND s.NRPEDIDOVENDASTELEPROC like '%" + Pedido + "%'";
            }
            if (prevenda)
            {
                filtroPre = "and s.NRPEDIDOVENDASTELEPROC in (select z.NRPEDIDOVENDASTELEPROC from SOLICITACAO_ITENS z where CDMATERIAL in (select t.Code from \"@TAB_PACOTES\" t where t.Name like '%PRE VENDA%' AND U_DTTERMINO > GETDATE()))";
            }
            else
            {
                filtroPre = "and s.NRPEDIDOVENDASTELEPROC not in (select z.NRPEDIDOVENDASTELEPROC from SOLICITACAO_ITENS z where CDMATERIAL in (select t.Code from \"@TAB_PACOTES\" t where t.Name like '%PRE VENDA%' AND U_DTTERMINO > GETDATE()))";
            }
            List<Pedido> pedidos = new List<Pedido>();
            SqlCommand comandoAjuste = new SqlCommand();
            comandoAjuste.Connection = conexao;
            comandoAjuste.CommandText = "EXEC PR_AJUSTA_MINIMO_PEDIDO";
            comandoAjuste.ExecuteNonQuery();
            comandoAjuste.CommandText = "EXEC PR_BLOQUEIA_CLIENTE_PACOTE";
            comandoAjuste.ExecuteNonQuery();
            SqlCommand comando = new SqlCommand();


            comando.Connection = conexao; 
            comando.CommandText = "select s.CDCLIENTE, c.CardName, c.City, s.NRPEDIDOVENDASTELEPROC, " +
                " s.DTINCLUSAOTELEPROC, sum(qtpedida * vlunitario) valor, coalesce(HRTERMINO,format( s.DTINCLUSAOTELEPROC, 'HH:mm')) HRTERMINO , coalesce(HRINICIO,format( s.DTINCLUSAOTELEPROC, 'HH:mm'))  HRINICIO," +
                " u_setor + ' - '+ SlpName vendedor, case when s.CDFORMAPAGAMENTO = 'Cartao' then '103' else s.CDPLANOPAGAMENTO end CDPLANOPAGAMENTO,  CDTIPOPEDIDOVENDAS," +
                " Coalesce(TXOBSERVACAO,'') TXOBSERVACAO, p.SlpCode, dbo.FN_OBTER_TIPO_PEDIDO(s.NRPEDIDOVENDASTELEPROC) TpPedido, Coalesce(TXMENSAGEMLOGISTICA,'') TXMENSAGEMLOGISTICA  " +
                " from SOLICITACAO_PEDIDOS s " +
                " inner join SOLICITACAO_ITENS m on m.NRPEDIDOVENDASTELEPROC = s.NRPEDIDOVENDASTELEPROC " +
                " inner join OCRD c on c.CardCode = s.CDCLIENTE " +
                " inner join OSLP p on p.U_NrRepr = s.NRREPRESENTANTE " +
                " where s.aoprocessado = 'N' and s.NRPEDIDOVENDASTELEPROC not like '093%' " +
                filtro +
                filtroPre +
                " group by  s.CDCLIENTE,HRTERMINO, HRINICIO, c.CardName,p.Slpcode, c.City, s.NRPEDIDOVENDASTELEPROC,s.CDFORMAPAGAMENTO, s.DTINCLUSAOTELEPROC, U_SETOR, SlpName, s.CDPLANOPAGAMENTO,  CDTIPOPEDIDOVENDAS, TXOBSERVACAO,TXMENSAGEMLOGISTICA " +
                " Union All " +
                "select s.CDCLIENTE, c.RAZAO_SOCIAL CardName, c.CIDADE City, s.NRPEDIDOVENDASTELEPROC, " +
                " s.DTINCLUSAOTELEPROC, sum(qtpedida * vlunitario) valor,coalesce(HRTERMINO,format( s.DTINCLUSAOTELEPROC, 'HH:mm')) HRTERMINO , coalesce(HRINICIO,format( s.DTINCLUSAOTELEPROC, 'HH:mm'))  HRINICIO," +
                " u_setor + ' - '+ SlpName vendedor, case when s.CDFORMAPAGAMENTO = 'Cartao' then '103' else s.CDPLANOPAGAMENTO end CDPLANOPAGAMENTO,  CDTIPOPEDIDOVENDAS," +
                " Coalesce(TXOBSERVACAO,'') TXOBSERVACAO, p.SlpCode , dbo.FN_OBTER_TIPO_PEDIDO(s.NRPEDIDOVENDASTELEPROC) TpPedido, Coalesce(TXMENSAGEMLOGISTICA,'') TXMENSAGEMLOGISTICA " +
                " from SOLICITACAO_PEDIDOS s " +
                " inner join SOLICITACAO_ITENS m on m.NRPEDIDOVENDASTELEPROC = s.NRPEDIDOVENDASTELEPROC " +
                " inner join TABELA_ALTERACAO_CLIENTES c on c.CNPJ = s.CDCLIENTE " +
                " inner join OSLP p on p.U_NrRepr = s.NRREPRESENTANTE " +
                " where s.aoprocessado = 'N' " +
                filtro +
                filtroPre +
                " group by  s.CDCLIENTE,HRTERMINO, HRINICIO,p.Slpcode, c.RAZAO_SOCIAL, c.CIDADE, s.NRPEDIDOVENDASTELEPROC,s.CDFORMAPAGAMENTO, s.DTINCLUSAOTELEPROC, U_SETOR, SlpName, s.CDPLANOPAGAMENTO,  CDTIPOPEDIDOVENDAS, TXOBSERVACAO,TXMENSAGEMLOGISTICA " +
                " Union All " +
                "select s.CDCLIENTE, c.CardName, c.City, s.NRPEDIDOVENDASTELEPROC, " +
                " s.DTINCLUSAOTELEPROC, sum(qtpedida * vlunitario) valor, coalesce(HRTERMINO,format( s.DTINCLUSAOTELEPROC, 'HH:mm')) HRTERMINO , coalesce(HRINICIO,format( s.DTINCLUSAOTELEPROC, 'HH:mm'))  HRINICIO," +
                " u_setor + ' - '+ SlpName vendedor, case when s.CDFORMAPAGAMENTO = 'Cartao' then '103' else s.CDPLANOPAGAMENTO end CDPLANOPAGAMENTO,  CDTIPOPEDIDOVENDAS," +
                " Coalesce(TXOBSERVACAO,'') TXOBSERVACAO, p.SlpCode, dbo.FN_OBTER_TIPO_PEDIDO(s.NRPEDIDOVENDASTELEPROC) TpPedido, Coalesce(TXMENSAGEMLOGISTICA,'') TXMENSAGEMLOGISTICA  " +
                " from SOLICITACAO_PEDIDOS s " +
                " inner join SOLICITACAO_ITENS m on m.NRPEDIDOVENDASTELEPROC = s.NRPEDIDOVENDASTELEPROC " +
                " inner join OCRD c on c.CardCode = s.CDCLIENTE " +
                " inner join OSLP p on p.U_NrRepr = s.NRREPRESENTANTE " +
                " where s.aoprocessado = 'N' and s.CDCLIENTE not in (select cardcode from CLIENTES_INTEGRACAO_SITE) and s.NRPEDIDOVENDASTELEPROC like '093%' " +
                filtro +
                filtroPre +
                " group by  s.CDCLIENTE,HRTERMINO, HRINICIO, c.CardName,p.Slpcode, c.City, s.NRPEDIDOVENDASTELEPROC,s.CDFORMAPAGAMENTO, s.DTINCLUSAOTELEPROC, U_SETOR, SlpName, s.CDPLANOPAGAMENTO,  CDTIPOPEDIDOVENDAS, TXOBSERVACAO,TXMENSAGEMLOGISTICA " +
                " Union All " +
                " select s.CDCLIENTE, c.CardName, c.City, s.NRPEDIDOVENDASTELEPROC, " +
                " s.DTINCLUSAOTELEPROC, sum(qtpedida * vlunitario) valor, coalesce(HRTERMINO,format( s.DTINCLUSAOTELEPROC, 'HH:mm')) HRTERMINO , coalesce(HRINICIO,format( s.DTINCLUSAOTELEPROC, 'HH:mm'))  HRINICIO," +
                " '74 - SITE' vendedor, case when s.CDFORMAPAGAMENTO = 'Cartao' then '103' else s.CDPLANOPAGAMENTO end CDPLANOPAGAMENTO,  CDTIPOPEDIDOVENDAS," +
                " Coalesce(TXOBSERVACAO,'') TXOBSERVACAO, 43 SlpCode , dbo.FN_OBTER_TIPO_PEDIDO(s.NRPEDIDOVENDASTELEPROC) TpPedido, Coalesce(TXMENSAGEMLOGISTICA,'') TXMENSAGEMLOGISTICA " +
                " from SOLICITACAO_PEDIDOS s " +
                " inner join SOLICITACAO_ITENS m on m.NRPEDIDOVENDASTELEPROC = s.NRPEDIDOVENDASTELEPROC " +
                " inner join OCRD c on c.CardCode = s.CDCLIENTE " +
                " inner join OSLP p on p.U_NrRepr = s.NRREPRESENTANTE " +
                " where s.aoprocessado = 'N'   and s.CDCLIENTE in (select cardcode from CLIENTES_INTEGRACAO_SITE) and s.NRPEDIDOVENDASTELEPROC like '093%'  " +
                filtro +
                filtroPre +
                " group by  s.CDCLIENTE,HRTERMINO, HRINICIO,p.Slpcode, c.CardName, c.city, s.NRPEDIDOVENDASTELEPROC,s.CDFORMAPAGAMENTO, s.DTINCLUSAOTELEPROC, U_SETOR, SlpName, s.CDPLANOPAGAMENTO,  CDTIPOPEDIDOVENDAS, TXOBSERVACAO,TXMENSAGEMLOGISTICA " +
                " order by s.DTINCLUSAOTELEPROC ";
            SqlDataReader leitorDeDados = comando.ExecuteReader();
            while (leitorDeDados.Read())
            {
                Pedido pedido = new Pedido();
                pedido.Cliente = (String)leitorDeDados["CDCLIENTE"];
                pedido.Razao = (String)leitorDeDados["CardName"];
                pedido.Cidade = (String)leitorDeDados["City"];
                pedido.NrPedido = (String)leitorDeDados["NRPEDIDOVENDASTELEPROC"];
                Console.WriteLine((String)leitorDeDados["NRPEDIDOVENDASTELEPROC"]);
                pedido.Inclusao = (DateTime)leitorDeDados["DTINCLUSAOTELEPROC"];
                pedido.Valor = (double)leitorDeDados["valor"];
                pedido.Vendedor = (String)leitorDeDados["vendedor"];
                pedido.PlanoPag = (String)leitorDeDados["CDPLANOPAGAMENTO"];
                pedido.Tipo = (String)leitorDeDados["CDTIPOPEDIDOVENDAS"];
                pedido.Obs = (String)leitorDeDados["TXOBSERVACAO"];
                pedido.Status = "Pendente";
                pedido.SlpCode = (int)leitorDeDados["SlpCode"];
                pedido.TpPedido = (string)leitorDeDados["TpPedido"];
                pedido.HrInicio = (string)leitorDeDados["HRINICIO"];
                pedido.HrTermino = (string)leitorDeDados["HRTERMINO"];
                pedido.BloqComercial = (string)leitorDeDados["TXMENSAGEMLOGISTICA"];
                Session.Instance.Valor = Session.Instance.Valor + (double)leitorDeDados["valor"];
                pedidos.Add(pedido);
            }
            leitorDeDados.Close();

            return pedidos;
        }


        public List<Produto> produtos(SqlConnection conexao, Pedido pedido)
        {
            List<Produto> produtos = new List<Produto>();
            SqlCommand comando = new SqlCommand();
            conexao.Close();   
            conexao.Open();
            comando.Connection = conexao;
            comando.CommandText = "select CDMATERIAL, QTPEDIDA,Coalesce(VLPRECOTABELA,VLUNITARIO) VLPRECOTABELA, VLUNITARIO,coalesce(PEDESCONTO,0) PEDESCONTO,coalesce(ItemName,'') NOME, coalesce(sellitem,'Y') sellitem " +
                "from SOLICITACAO_ITENS " +
                "left join OITM on itemcode = CDMATERIAL " +
                "where NRPEDIDOVENDASTELEPROC = '" + pedido.NrPedido + "' " +
                "union all " +
                "  selecT s.itemcode cdmaterial, qtd qtpedida,(select price from ITM1 m1 where m1.itemcode = s.itemcode and  pricelist = (select listnum from OCTG where groupnum = '" + pedido.PlanoPag + "')) VLPRECOTABELA, " +
                " valor vluniario," +
                " coalesce((1 - (valor/(select price from ITM1 m1 where m1.itemcode = s.itemcode and  pricelist = (select listnum from OCTG where groupnum = '" + pedido.PlanoPag + "')))) * 100,0) PEDESCONTO, coalesce(ItemName,'') NOME, coalesce(sellitem,'Y') sellitem " +
                " from SCA_ITENS_PROGRAMADOS s " +
                " left join OITM m on m.itemcode = s.itemcode " +
                " where situacao = 'AB' and s.cardcode = '" + pedido.Cliente + "' and slpcode = '" + pedido.SlpCode + "' ";

            SqlDataReader leitorDeDados = comando.ExecuteReader();
            while (leitorDeDados.Read())
            {
                Produto produto = new Produto();
                Console.WriteLine(pedido.NrPedido);
                produto.Material = (String)leitorDeDados["CDMATERIAL"];
                produto.Quantidade = (double)leitorDeDados["QTPEDIDA"];
                produto.PrecoTabela = (double)leitorDeDados["VLPRECOTABELA"];
                produto.PrecoUnitario = (double)leitorDeDados["VLUNITARIO"];
                produto.Desconto = (double)leitorDeDados["PEDESCONTO"];
                produto.Descricao = (String)leitorDeDados["NOME"];
                produto.itemvenda = (String)leitorDeDados["sellitem"];

                produtos.Add(produto);
            }
            leitorDeDados.Close();


            return produtos;
        }

    }
}
