//using System;
//using Microsoft.AspNetCore.Http;
//using System.IO;
//using Microsoft.AspNetCore.Mvc.ModelBinding;
//using Avalia.Urdal.API.Configurations;
//using Microsoft.AspNetCore.Mvc;
//using System.ServiceModel.Channels;
//using System.Linq;

//public class DecimalModelBinderProvider : IModelBinderProvider
//{
//    public IModelBinder? GetBinder(ModelBinderProviderContext context)
//    {
//        if (context == null)
//        {
//            throw new ArgumentNullException(nameof(context));
//        }


//        if (context.Metadata.IsComplexType)
//        {
//            return new DecimalModelBinder();
//        }
//        else
//        {
//            return new NorwegianDecimalModelBinder();
//        }
//    }
//}
