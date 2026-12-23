namespace AutoFlow.Domain.Utils
{
    public static class MascaraDocumento
    {
        // CPF  52998224725      -> ***.982.247-**
        // CNPJ 40254643000186   -> **.***.643/0001-**
        public static string Mascarar(string documento)
        {
            var limpo = ValidadorDocumentoCPFCNPJ.Limpardocumento(documento);
            if (string.IsNullOrEmpty(limpo)) return string.Empty;

            limpo = limpo.ToUpperInvariant();

            if (limpo.Length == 11)
                return $"***.{limpo.Substring(3, 3)}.{limpo.Substring(6, 3)}-**";

            if (limpo.Length == 14)
                return $"**.***.{limpo.Substring(5, 3)}/{limpo.Substring(8, 4)}-**";

            return "***********";   // tamanho desconhecido: não mostra nada
        }
    }
}