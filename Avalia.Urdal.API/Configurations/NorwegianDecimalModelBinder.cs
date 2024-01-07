//using Avalia.Urdal.DTO.Annotations;
//using Microsoft.AspNetCore.Mvc.ModelBinding;
//using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
//using Microsoft.VisualStudio.Web.CodeGeneration.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Avalia.Urdal.API.Configurations
//{

//    public class NorwegianDecimalModelBinder : IModelBinder
//    {
//        public Task BindModelAsync(ModelBindingContext bindingContext)
//        {
//            var propertyName = bindingContext.ModelName;
//            var valueProviderResult = bindingContext.ValueProvider.GetValue(propertyName);

//            //if (valueProviderResult == ValueProviderResult.None)
//            //{
//            //    return Task.CompletedTask;
//            //}

//            bindingContext.ModelState.SetModelValue(propertyName, valueProviderResult);

//            var stringValue = valueProviderResult.FirstValue;

//            //if (string.IsNullOrEmpty(stringValue))
//            //{
//            //    return Task.CompletedTask;
//            //}

//            //// Replace comma with dot before parsing
//            //stringValue = stringValue.Replace(',', '.');

//            //if (decimal.TryParse(stringValue, out var result))
//            //{
//            //    bindingContext.Result = ModelBindingResult.Success(result);
//            //}
//            //else
//            if(!string.IsNullOrEmpty(stringValue) && bindingContext.ModelMetadata.ModelType == typeof(decimal))
//            {
//                if (stringValue.Contains(","))
//                {
//                    bindingContext.ModelState.TryAddModelError(
//                        propertyName,
//                        "Invalid Norwegian decimal format."
//                    );
//                }
//            }

//            bindingContext.Result = ModelBindingResult.Success(stringValue);
//            return Task.CompletedTask;
//        }
//    }


//    //public class NorwegianDecimalModelBinder : IModelBinder
//    //{
//    //    public Task BindModelAsync(ModelBindingContext bindingContext)
//    //    {
//    //        if (bindingContext.ModelMetadata.IsComplexType)
//    //        {
//    //            // If the model is a complex type, bind its properties
//    //            BindComplexTypeProperties(bindingContext);
//    //        }
//    //        else
//    //        {
//    //            // If the model is not a complex type, bind the model itself
//    //            BindSimpleType(bindingContext);
//    //        }

//    //        return Task.CompletedTask;
//    //    }

//    //    private void BindComplexTypeProperties(ModelBindingContext bindingContext)
//    //    {
//    //        var properties = bindingContext.ModelMetadata.Properties;

//    //        foreach (var property in properties)
//    //        {
//    //            var propertyName = property.PropertyName;

//    //            // Create a ModelBindingContext for the property
//    //            var propertyBindingContext = DefaultModelBindingContext.CreateBindingContext(
//    //                bindingContext.ActionContext,
//    //                bindingContext.ValueProvider,
//    //                property,
//    //                null,
//    //                propertyName
//    //            );

//    //            // Recursively bind the property
//    //            BindModelAsync(propertyBindingContext).Wait();

//    //            // Set the property value in the model
//    //            bindingContext.Model.GetType().GetProperty(propertyName)?.SetValue(
//    //                bindingContext.Model,
//    //                propertyBindingContext.Result.Model
//    //            );
//    //        }
//    //    }

//    //    private void BindSimpleType(ModelBindingContext bindingContext)
//    //    {
//    //        var propertyName = bindingContext.ModelName;

//    //        var valueProviderResult = bindingContext.ValueProvider.GetValue(propertyName);

//    //        if (valueProviderResult == ValueProviderResult.None)
//    //        {
//    //            return;
//    //        }

//    //        bindingContext.ModelState.SetModelValue(propertyName, valueProviderResult);

//    //        var stringValue = valueProviderResult.FirstValue;

//    //        if (string.IsNullOrEmpty(stringValue))
//    //        {
//    //            return;
//    //        }

//    //        // Replace comma with dot before parsing
//    //        stringValue = stringValue.Replace(',', '.');

//    //        if (decimal.TryParse(stringValue, out var result))
//    //        {
//    //            bindingContext.Result = ModelBindingResult.Success(result);
//    //        }
//    //        else
//    //        {
//    //            bindingContext.ModelState.TryAddModelError(
//    //                propertyName,
//    //                "Invalid Norwegian decimal format."
//    //            );
//    //        }
//    //    }
//    //}



//    //public class NorwegianDecimalModelBinder : IModelBinder
//    //{
//    //    public Task BindModelAsync(ModelBindingContext bindingContext)
//    //    {
//    //        var isComplexType = bindingContext.ModelMetadata.IsComplexType;
//    //        if(isComplexType)
//    //        {
//    //           // var test = 
//    //            var properties = bindingContext.ModelMetadata.Properties;
//    //            //var decimalTypeProperties = properties.Where(x => x.GetType() == typeof(decimal));
//    //            foreach( var property in properties)
//    //            {
//    //                var propertyValueResult = bindingContext.ValueProvider.GetValue(property.PropertyName);
//    //            }
//    //        }

//    //        var propertyName = bindingContext.ModelName;

//    //        var valueProviderResult = bindingContext.ValueProvider.GetValue(propertyName);

//    //        if (valueProviderResult == ValueProviderResult.None)
//    //        {
//    //            return Task.CompletedTask;
//    //        }

//    //        bindingContext.ModelState.SetModelValue(propertyName, valueProviderResult);

//    //        var stringValue = valueProviderResult.FirstValue;

//    //        if (string.IsNullOrEmpty(stringValue))
//    //        {
//    //            return Task.CompletedTask;
//    //        }

//    //        // Replace comma with dot before parsing
//    //        stringValue = stringValue.Replace(',', '.');

//    //        if (decimal.TryParse(stringValue, out var result))
//    //        {
//    //            bindingContext.Result = ModelBindingResult.Success(result);
//    //        }
//    //        else
//    //        {
//    //            bindingContext.ModelState.TryAddModelError(
//    //                propertyName,
//    //                "Invalid Norwegian decimal format."
//    //            );
//    //        }

//    //        return Task.CompletedTask;
//    //    }
//    //}

//    public class NorwegianDecimalModelBinderProvider : IModelBinderProvider
//    {
//        public IModelBinder? GetBinder(ModelBinderProviderContext context)
//        {
//            //if (context.Metadata.IsComplexType)
//           // {
//                return new NorwegianDecimalModelBinder();
//           // }

//            return null;
//        }

//        //if (context.Metadata.IsComplexType)
//        //{
//        //    var propertyBinders = context.Metadata.Properties
//        //        .Where(p => p.ModelType == typeof(decimal) && HasNorwegianDecimalAttribute(p))
//        //        .Select(p => new KeyValuePair<ModelMetadata, IModelBinder>(p, new BinderTypeModelBinder(typeof(NorwegianDecimalModelBinder))))
//        //        .ToList();

//        //    if (propertyBinders.Any())
//        //    {
//        //        return new NorwegianDecimalModelBinderWrapper(propertyBinders);
//        //    }
//        //}

//    }
//    //    private bool HasNorwegianDecimalAttribute(ModelMetadata propertyMetadata)
//    //    {
//    //        var containerType = propertyMetadata.ContainerType;

//    //        if (containerType != null)
//    //        {
//    //            var propertyInfo = containerType.GetProperty(propertyMetadata.PropertyName);
//    //            return propertyInfo?.GetCustomAttributes(typeof(NorwegianDecimalAttribute), inherit: true).Any() ?? false;
//    //        }

//    //        return false;
//    //    }

//    //    private class NorwegianDecimalModelBinderWrapper : IModelBinder
//    //    {
//    //        private readonly List<KeyValuePair<ModelMetadata, IModelBinder>> _propertyBinders;

//    //        public NorwegianDecimalModelBinderWrapper(List<KeyValuePair<ModelMetadata, IModelBinder>> propertyBinders)
//    //        {
//    //            _propertyBinders = propertyBinders;
//    //        }

//    //        public async Task BindModelAsync(ModelBindingContext bindingContext)
//    //        {
//    //            foreach (var propertyBinder in _propertyBinders)
//    //            {
//    //                var propertyMetadata = propertyBinder.Key;
//    //                var innerContext = DefaultModelBindingContext.CreateBindingContext(
//    //                    bindingContext.ActionContext,
//    //                    bindingContext.ValueProvider,
//    //                    propertyMetadata,
//    //                    bindingInfo: null,
//    //                    bindingContext.ModelName
//    //                );

//    //                await propertyBinder.Value.BindModelAsync(innerContext);

//    //                bindingContext.Result = innerContext.Result;
//    //            }
//    //        }
//    //    }
//    //}

//}
