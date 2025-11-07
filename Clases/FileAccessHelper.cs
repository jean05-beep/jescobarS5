using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jescobarS5.Clases
{
    public class FileAccessHelper
    {
        public static string GetFilePath(string fileName)
        {
            // Se define la ruta base donde se encuentran los archivos
            return System.IO.Path.Combine(FileSystem.AppDataDirectory, fileName);
        }
    }
}
