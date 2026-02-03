using Microsoft.AspNetCore.Components.Forms;

namespace AltaGas_developer_test.Application.Common
{
    public sealed class FileValidation
    {
        public bool CsvFile(IBrowserFile file, out string errorMessage)
        {
            // TODO: Validate if the file is a CSV
            errorMessage = string.Empty;
            return true;
        }
    }
}
