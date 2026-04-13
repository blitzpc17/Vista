using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Vista;

namespace Vista
{
    public class XmlSplitterService
    {
        private readonly XNamespace covol = "https://repositorio.cloudb.sat.gob.mx/Covol/xml/Mensuales";
        private readonly XNamespace exp = "Complemento_Expendio";

        public List<SplitResult> GenerateFiles(
            string xmlPath,
            string outputFolder,
            string sourceType,
            IProgress<int> progress = null)
        {
            XDocument doc = XDocument.Load(xmlPath);
            var items = GetSourceItems(doc, sourceType);

            List<SplitResult> results = new List<SplitResult>();
            int total = items.Count;

            for (int i = 0; i < total; i++)
            {
                XElement item = items[i];

                XDocument newDoc = CreateChildDocument(doc, item, sourceType);

                string fileName = BuildFileName(doc, item, sourceType, i + 1);
                string filePath = Path.Combine(outputFolder, fileName);

                newDoc.Save(filePath);

                results.Add(new SplitResult
                {
                    FilePath = filePath,
                    FileName = fileName,
                    SourceType = sourceType,
                    Cfdi = GetValue(item, "CFDI"),
                    FechaTransaccion = ParseDate(GetValue(item, "FechaYHoraTransaccion"))
                });

                progress?.Report((i + 1) * 100 / total);
            }

            return results;
        }

        public List<XElement> GetSourceItems(XDocument doc, string sourceType)
        {
            if (sourceType == "ENTREGAS")
                return doc.Descendants(covol + "ENTREGAS")
                          .Descendants(exp + "NACIONAL").ToList();

            if (sourceType == "RECEPCIONES")
                return doc.Descendants(covol + "RECEPCIONES")
                          .Descendants(exp + "NACIONAL").ToList();

            throw new Exception("Tipo no válido");
        }

        private XDocument CreateChildDocument(XDocument originalDoc, XElement item, string sourceType)
        {
            XElement root = originalDoc.Root;

            XElement newRoot = new XElement(root.Name,
                root.Elements()
                    .Where(e => e.Name.LocalName != "PRODUCTO")
                    .Select(e => new XElement(e))
            );

            XElement producto = root.Element(covol + "PRODUCTO");

            XElement nuevoProducto = new XElement(producto.Name,
                producto.Elements()
                        .Where(e => e.Name.LocalName != "REPORTEDEVOLUMENMENSUAL")
                        .Select(e => new XElement(e))
            );

            XElement nuevoReporte = new XElement(covol + "REPORTEDEVOLUMENMENSUAL");

            XElement nuevaSeccion = new XElement(
                sourceType == "ENTREGAS" ? covol + "ENTREGAS" : covol + "RECEPCIONES",
                new XElement(covol + "Complemento",
                    new XElement(covol + "Complemento_Expendio",
                        new XElement(item)
                    )
                )
            );

            nuevoReporte.Add(nuevaSeccion);
            nuevoProducto.Add(nuevoReporte);
            newRoot.Add(nuevoProducto);

            return new XDocument(newRoot);
        }

        private string BuildFileName(XDocument doc, XElement item, string sourceType, int index)
        {
            string rfc = GetRootValue(doc, "RfcContribuyente");
            string proveedor = GetRootValue(doc, "RfcProveedor");
            string instalacion = GetRootValue(doc, "ClaveInstalacion");

            string cfdi = GetValue(item, "CFDI");
            if (string.IsNullOrEmpty(cfdi))
                cfdi = "ITEM_" + index.ToString("0000");

            string fecha = GetDate(item);

            return $"{cfdi}_{rfc}_{proveedor}_{fecha}_{instalacion}_{sourceType}.xml";
        }

        private string GetRootValue(XDocument doc, string name)
        {
            return doc.Root.Elements()
                .FirstOrDefault(x => x.Name.LocalName == name)?.Value ?? "NA";
        }

        private string GetValue(XElement item, string name)
        {
            return item.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == name)?.Value;
        }

        private string GetDate(XElement item)
        {
            var val = GetValue(item, "FechaYHoraTransaccion");
            if (DateTime.TryParse(val, out DateTime dt))
                return dt.ToString("yyyy-MM-dd");

            return "0000-00-00";
        }

        private DateTime? ParseDate(string val)
        {
            if (DateTime.TryParse(val, out DateTime dt))
                return dt;

            return null;
        }
    }
}