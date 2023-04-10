using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPdfMergerServices
    {
        string MergeDocuments(string filesLocation, string firstFileName, bool isDocumentToPdf = false);
    }
}
