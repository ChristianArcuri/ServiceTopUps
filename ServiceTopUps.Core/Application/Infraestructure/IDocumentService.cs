using ServiceTopUps.Core.Application.Common;

namespace ServiceTopUps.Core.Application.Infraestructure
{
    public interface IDocumentService
    {
        string GetHtmlTemplate(string fileName);
        string GetHtmlTemplateFileName(string modelName);
        string UpdateTemplate<T>(string htmlTemplate, T receipt, string delimeter = AppConstants.HtmlVariableDelimeter);
    }
}

