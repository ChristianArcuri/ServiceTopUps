using System;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.Infraestructure;
using System.Reflection;
using System.Reflection.Metadata;

namespace ServiceTopUps.Infrastructure
{
    public class DocumentService : IDocumentService
    {
        public DocumentService() { }

        public string GetHtmlTemplate(string fileName)
        {
            var templatesDirectory = Path.Combine(AppContext.BaseDirectory, AppConstants.HtmlTemplatesPath);

            var filePath = Path.Combine(templatesDirectory, fileName);

            if (File.Exists(filePath))
            {
                var serializedFile = File.ReadAllText(filePath);

                return serializedFile;
            }

            return string.Empty;
        }

        public string UpdateTemplate<T>(string htmlTemplate, T receipt, string delimeter = AppConstants.HtmlVariableDelimeter)
        {
            var className = receipt.GetType();

            foreach (PropertyInfo property in className.GetProperties())
            {
                var value = property.GetValue(receipt);

                if (value != null)
                    htmlTemplate = htmlTemplate.Replace($"{delimeter}{property.Name}{delimeter}", value.ToString());

                else
                    htmlTemplate = htmlTemplate.Replace($"{delimeter}{property.Name}{delimeter}", string.Empty);
            }

            return htmlTemplate.Replace(Environment.NewLine, string.Empty).Replace("\"", "'");
        }

        public string GetHtmlTemplateFileName(string modelName) => $"{modelName}.html";
    }
}

