using System;

namespace Vista
{
    public class SplitResult
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string SourceType { get; set; }
        public string RfcClienteProveedor { get; set; }
        public string NombreClienteProveedor { get; set; }
        public string Cfdi { get; set; }
        public DateTime? FechaTransaccion { get; set; }

        public override string ToString()
        {
            return FileName;
        }
    }
}
