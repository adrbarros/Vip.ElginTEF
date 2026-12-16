using System;

namespace Vip.ElginTEF.Events;

public class ExibirQrCodePixEventArgs : EventArgs
{
    #region Propriedades

    public byte[] QrCode { get; set; }

    #endregion

    #region Construtor

    public ExibirQrCodePixEventArgs(byte[] qrCode)
    {
        QrCode = qrCode;
    }

    #endregion

    #region Métodos Estáticos

    public static ExibirQrCodePixEventArgs Map(string resultado)
    {
        // Formato oficial: QRCODE;[hex];[base64]. Mensagem fora do formato resulta em QrCode nulo
        var retorno = resultado?.Split(';');
        var qrCode = retorno?.Length > 1 ? retorno[1] : null;

        return new ExibirQrCodePixEventArgs(StringToByteArray(qrCode));
    }

    private static byte[] StringToByteArray(string hex)
    {
        if (string.IsNullOrEmpty(hex) || hex.Length % 2 != 0) return null;

        try
        {
            var bytes = new byte[hex.Length / 2];
            for (var i = 0; i < hex.Length; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);

            return bytes;
        }
        catch (Exception ex) when (ex is FormatException || ex is ArgumentException || ex is OverflowException)
        {
            return null;
        }
    }

    #endregion
}