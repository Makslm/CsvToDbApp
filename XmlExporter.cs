using System;
using System.Linq;
using System.Xml;

namespace CsvToDbApp
{
    public class XmlExporter
    {
        private readonly BatchProcessor _batchProcessor = new BatchProcessor();

        public int Export(IQueryable<Person> query, string filePath)
        {
            int totalExported = 0;
            int currentId = 1;

            using (var writer = XmlWriter.Create(filePath, new XmlWriterSettings { Indent = true }))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("TestProgram");

                _batchProcessor.Process(query, batch =>
                {
                    foreach (var p in batch)
                    {
                        writer.WriteStartElement("Record");
                        writer.WriteAttributeString("id", currentId.ToString());

                        writer.WriteElementString("Date", p.Date.ToString("dd.MM.yyyy"));
                        writer.WriteElementString("FirstName", p.FirstName);
                        writer.WriteElementString("LastName", p.LastName);
                        writer.WriteElementString("SurName", p.SurName);
                        writer.WriteElementString("City", p.City);
                        writer.WriteElementString("Country", p.Country);

                        writer.WriteEndElement();
                        currentId++;
                        totalExported++;
                    }
                });

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }

            return totalExported;
        }
    }
}