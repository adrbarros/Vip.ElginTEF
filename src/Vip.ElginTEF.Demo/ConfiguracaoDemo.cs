using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Vip.ElginTEF.Enums;

namespace Vip.ElginTEF.Demo
{
    /// <summary>
    ///     Configuração editável da Demo, salva em <c>Vip.ElginTEF.Demo.json</c> na pasta do executável.
    /// </summary>
    public class ConfiguracaoDemo
    {
        #region Propriedades

        public static string CaminhoArquivo => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Vip.ElginTEF.Demo.json");

        public string CaminhoLib { get; set; } = "E1_Tef01.dll";

        [JsonConverter(typeof(StringEnumConverter))]
        public ModeloLib ModeloLib { get; set; } = ModeloLib.StdCall;

        public string IpClientTCP { get; set; } = "127.0.0.1";
        public int PortaClientTCP { get; set; } = 60906;
        public string TextoPinpad { get; set; } = "VipERP PDV";
        public string VersaoAC { get; set; } = "1.1.600";
        public string NomeEstabelecimento { get; set; } = "VIP";
        public string Loja { get; set; } = "001";
        public string IdentificadorPontoCaptura { get; set; } = "T0004";
        public int Timeout { get; set; } = 240;

        public string UsuarioAdm { get; set; } = "lojista";

        // Gravada em texto puro no JSON: use apenas credenciais de homologação na Demo.
        public string SenhaAdm { get; set; } = "lojista1#";

        #endregion

        #region Métodos Públicos

        public static ConfiguracaoDemo Carregar()
        {
            try
            {
                if (!File.Exists(CaminhoArquivo)) return new ConfiguracaoDemo();
                return JsonConvert.DeserializeObject<ConfiguracaoDemo>(File.ReadAllText(CaminhoArquivo)) ?? new ConfiguracaoDemo();
            }
            catch
            {
                return new ConfiguracaoDemo();
            }
        }

        public void Salvar()
        {
            File.WriteAllText(CaminhoArquivo, JsonConvert.SerializeObject(this, Formatting.Indented));
        }

        public TefService CriarServico()
        {
            var tef = new TefService();

            tef.Configuracao.TextoPinpad = TextoPinpad;
            tef.Configuracao.VersaoAC = VersaoAC;
            tef.Configuracao.NomeEstabelecimento = NomeEstabelecimento;
            tef.Configuracao.Loja = Loja;
            tef.Configuracao.IdentificadorPontoCaptura = IdentificadorPontoCaptura;
            tef.Configuracao.IpClientTCP = IpClientTCP;
            tef.Configuracao.PortaClientTCP = PortaClientTCP;
            tef.ModeloLib = ModeloLib;
            tef.CaminhoLib = CaminhoLib;
            tef.Timeout = Timeout;

            try
            {
                tef.Ativar();
            }
            catch
            {
                tef.Dispose();
                throw;
            }

            return tef;
        }

        #endregion
    }
}