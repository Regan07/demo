using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL
{
    public static class DBOperationTypeEnum
    {
        public const char INSERT = 'I';
        public const char UPDATE = 'U';//U will cover for both insert and update
        public const char DELETE = 'D';
    }
}