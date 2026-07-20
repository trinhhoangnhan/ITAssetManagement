using System;
using System.Collections.Generic;

namespace ITAssetManagement.DTO
{
    public sealed class CatalogImportResult
    {
        public int Inserted { get; set; }
        public int Updated { get; set; }
        public int Failed { get; set; }
        public List<string> Errors { get; } = new List<string>();
        public int Total => Inserted + Updated + Failed;
    }
}
