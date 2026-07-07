using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace TI_Palm.Classes
{

    public class GPS
    {

        private static readonly HttpClient httpClient = new HttpClient();
        string stringDeConexao = "Server=SEU_SERVIDOR;Database=SEU_BANCO;User ID=SEU_USUARIO;Password=SUA_SENHA;";

        public async Task<String> GetAddressFromCoordinatesAsync(SqlConnection conexao)
        {
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexao;
            SqlConnection conexao2 = new SqlConnection();
            conexao2 = new SqlConnection(stringDeConexao);
            conexao2.Open();
            comando.CommandText = "select s.NRPEDIDOVENDAS, s.cdusuarioinclusao,gps.* from PEDIDO_GPS gps inner join SOLICITACAO_PEDIDOS s on s.NRPEDIDOVENDASTELEPROC = gps.NRPEDIDOVENDASTELEPROC where s.DTINCLUSAO >= '01/09/2025'  and (ENDERECO is null or endereco like '%, ,%') and latitude <> '0.0' order by DTREGISTRO desc";
            SqlDataReader leitorDeDados = comando.ExecuteReader();
            while (leitorDeDados.Read())
            {
                string url = $"https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat={((String)leitorDeDados["LATITUDE"]).ToString(CultureInfo.InvariantCulture)}&lon={((String)leitorDeDados["LONGITUDE"]).ToString(CultureInfo.InvariantCulture)}";

                httpClient.DefaultRequestHeaders.UserAgent.Clear();
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MeuAppDeFormulario/1.0 (seu-email@exemplo.com)");

                HttpResponseMessage response = await httpClient.GetAsync(url);

                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();

                var nominatimResult = JsonConvert.DeserializeObject<NominatimResponse>(jsonResponse);

                SqlCommand comandoAjuste = new SqlCommand();
                comandoAjuste.Connection = conexao2;
                // Mapeia os dados da resposta da API para o nosso objeto Endereco.
                var endereco = new Endereco
                {
                    Rua = nominatimResult.AddressDetails.Road ?? string.Empty,
                    Numero = nominatimResult.AddressDetails.HouseNumber ?? string.Empty,
                    // AQUI ESTÁ A LÓGICA ATUALIZADA PARA O BAIRRO
                    Bairro = nominatimResult.AddressDetails.Suburb ?? nominatimResult.AddressDetails.CityDistrict ?? string.Empty,
                    Cidade = nominatimResult.AddressDetails.City ?? nominatimResult.AddressDetails.Town ?? string.Empty,
                    CEP = nominatimResult.AddressDetails.Postcode ?? string.Empty,
                    Estado = nominatimResult.AddressDetails.State.Replace("São Paulo","SP") ?? string.Empty
                };
                string end = endereco.Rua.Replace("'", "") + "," + endereco.Numero + ", " + endereco.Bairro.Replace("'", "") + " - " + endereco.Cidade.Replace("'","") + "/" + endereco.Estado + " - " + endereco.CEP; 
                comandoAjuste.CommandText = "Update PEDIDO_GPS set Endereco = '" + end +"' where NRPEDIDOVENDASTELEPROC = '" + (String)leitorDeDados["NRPEDIDOVENDASTELEPROC"] + "' ";
                comandoAjuste.ExecuteNonQuery();

            }

            leitorDeDados.Close();


            return "OK";
        }


        public async Task<String> ArrumaVisita(SqlConnection conexao)
        {
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexao;
            SqlConnection conexao2 = new SqlConnection();
            conexao2 = new SqlConnection(stringDeConexao);
            conexao2.Open();
            comando.CommandText = "select * from REGISTRO_NAO_VENDA where (endereco like '%, ,%' or endereco like '% - ') ";
            SqlDataReader leitorDeDados = comando.ExecuteReader();
            while (leitorDeDados.Read())
            {
                string url = $"https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat={((String)leitorDeDados["LATITUDE"]).ToString(CultureInfo.InvariantCulture)}&lon={((String)leitorDeDados["LONGITUDE"]).ToString(CultureInfo.InvariantCulture)}";

                httpClient.DefaultRequestHeaders.UserAgent.Clear();
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MeuAppDeFormulario/1.0 (seu-email@exemplo.com)");

                HttpResponseMessage response = await httpClient.GetAsync(url);

                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();

                var nominatimResult = JsonConvert.DeserializeObject<NominatimResponse>(jsonResponse);

                SqlCommand comandoAjuste = new SqlCommand();
                comandoAjuste.Connection = conexao2;
                // Mapeia os dados da resposta da API para o nosso objeto Endereco.
                var endereco = new Endereco
                {
                    Rua = nominatimResult.AddressDetails.Road ?? string.Empty,
                    Numero = nominatimResult.AddressDetails.HouseNumber ?? string.Empty,
                    // AQUI ESTÁ A LÓGICA ATUALIZADA PARA O BAIRRO
                    Bairro = nominatimResult.AddressDetails.Suburb ?? nominatimResult.AddressDetails.CityDistrict ?? string.Empty,
                    Cidade = nominatimResult.AddressDetails.City ?? nominatimResult.AddressDetails.Town ?? string.Empty,
                    CEP = nominatimResult.AddressDetails.Postcode ?? string.Empty,
                    Estado = nominatimResult.AddressDetails.State.Replace("São Paulo", "SP") ?? string.Empty
                };
                string end = endereco.Rua.Replace("'", "") + "," + endereco.Numero + ", " + endereco.Bairro.Replace("'", "") + " - " + endereco.Cidade.Replace("'", "") + "/" + endereco.Estado + " - " + endereco.CEP;
                comandoAjuste.CommandText = "Update REGISTRO_NAO_VENDA set Endereco = '" + end + "' where cardcode = '" + (String)leitorDeDados["cardcode"] + "' and latitude = '"+(String)leitorDeDados["latitude"] + "' and longitude = '"+(String)leitorDeDados["longitude"] + "' ";
                comandoAjuste.ExecuteNonQuery();

            }




            return "OK";
        }

    }
    internal class NominatimResponse
    {
        // Mapeia o objeto "address" do JSON para a nossa classe AddressDetails
        [JsonProperty("address")]
        public AddressDetails AddressDetails { get; set; }
    }
    internal class AddressDetails
    {
        [JsonProperty("suburb")]
        public string Suburb { get; set; }

        [JsonProperty("city_district")]
        public string CityDistrict { get; set; }
        [JsonProperty("road")]
        public string Road { get; set; }

        [JsonProperty("house_number")]
        public string HouseNumber { get; set; }

        // O Nominatim às vezes usa "city" para cidades grandes e "town" para menores.
        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("town")]
        public string Town { get; set; }

        [JsonProperty("postcode")]
        public string Postcode { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
    }

    public class Endereco
    {
        public string Rua { get; set; }
        public string Numero { get; set; }
        public string Bairro { get; set; } // <-- Adicione esta linha
        public string Cidade { get; set; }
        public string CEP { get; set; }
        public string Estado { get; set; }
    }
}
