//using System;
//using System.Collections.Generic;
//using System.Data.Entity.Infrastructure.Interception;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DigitoolService.Lib.DAL
//{
//    public class Ef6CommandInterceptor : IDbCommandInterceptor
//    {
//        public void NonQueryExecuting(System.Data.Common.DbCommand command, DbCommandInterceptionContext<int> interceptionContext)
//        {
//            LogCommand(command);
//        }

//        public void NonQueryExecuted(System.Data.Common.DbCommand command, DbCommandInterceptionContext<int> interceptionContext)
//        {
//        }

//        public void ReaderExecuting(System.Data.Common.DbCommand command, DbCommandInterceptionContext<System.Data.Common.DbDataReader> interceptionContext)
//        {
//            LogCommand(command);
//        }

//        public void ReaderExecuted(System.Data.Common.DbCommand command, DbCommandInterceptionContext<System.Data.Common.DbDataReader> interceptionContext)
//        {
//        }

//        public void ScalarExecuting(System.Data.Common.DbCommand command, DbCommandInterceptionContext<object> interceptionContext)
//        {
//            LogCommand(command);
//        }

//        public void ScalarExecuted(System.Data.Common.DbCommand command, DbCommandInterceptionContext<object> interceptionContext)
//        {
//        }

//        private void LogCommand(System.Data.Common.DbCommand command)
//        {
//            // Log the SQL command here
//            Console.WriteLine($"SQL:{command.Connection.Database} :  {command.CommandText}");
//            Log.Info($"SQL:{command.Connection.Database} : {command.CommandText} ");
//            foreach (System.Data.Common.DbParameter parameter in command.Parameters)
//            {
//                Console.WriteLine($"Parameter: {parameter.ParameterName} = {parameter.Value}");
//                Log.Info($"Parameter: {parameter.ParameterName} = {parameter.Value}");
//            }
//        }
//    }
//}
