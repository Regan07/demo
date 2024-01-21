//using System;
//using System.Globalization;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc.ModelBinding;
//using Microsoft.AspNetCore.Http;
//using System.Collections.Generic;
//using Microsoft.DotNet.Scaffolding.Shared.Project;
//using System.ServiceModel.Channels;
//using Microsoft.CodeAnalysis.CSharp.Syntax;
//using System.Collections;
//using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
//using System.Reflection;
//using Microsoft.Graph;
//using Avalia.Urdal.API.Helpers;
//using Newtonsoft.Json;
//using Avalia.Urdal.BLL.Models;

//public class DecimalModelBinder : IModelBinder
//{
//    public async Task BindModelAsync(ModelBindingContext bindingContext)
//    {
//        if (bindingContext == null)
//        {
//            throw new Exception("Binding Context is empty!");
//        }

//        var httpContext = bindingContext.HttpContext;
//        if (httpContext == null)
//        {
//            throw new Exception("Binding Http context is empty");
//        }

//        var modelType = bindingContext.ModelType;
//        //if(bindingContext.ModelMetadata.IsComplexType)
//        //{
//            var model = Activator.CreateInstance(modelType);
//            try
//            {
//                // Read query parameters
//                //var queryParameters = httpContext.Request.Query;

//                using (var reader = new StreamReader(httpContext.Request.Body))
//                {
//                    var json = await reader.ReadToEndAsync();

//                    if (string.IsNullOrEmpty(json))
//                    {
//                        await Task.CompletedTask.ConfigureAwait(false);
//                    }
//                    try
//                    {
//                        JsonConvert.PopulateObject(json, model);
//                    }
//                    catch (Exception ex)
//                    {
//                        bindingContext.ModelState.TryAddModelError(
//                            bindingContext.ModelName,
//                            ex.Message
//                        );
//                    }

//                    bindingContext.Result = ModelBindingResult.Success(model);
//                }
//            }
//            catch (Exception ex)
//            {
//                bindingContext.ModelState.TryAddModelError("", $"Error binding model: {ex.Message}");
//            }
//        //}
//        //else
//        //{
//        //    var propertyName = bindingContext.ModelName;
//        //    var valueProviderResult = bindingContext.ValueProvider.GetValue(propertyName);

//        //    if (valueProviderResult == ValueProviderResult.None)
//        //    {
//        //        await Task.CompletedTask.ConfigureAwait(false);
//        //    }

//        //    bindingContext.ModelState.SetModelValue(propertyName, valueProviderResult);

//        //    var stringValue = valueProviderResult.FirstValue;

//        //    if (string.IsNullOrEmpty(stringValue))
//        //    {
//        //        await Task.CompletedTask.ConfigureAwait(false);
//        //    }


//        //}
//    }

//    public Dictionary<string, string> ValidatePayload(Type modelType, Dictionary<string, object> modelValue)
//    {
//        var errors = new Dictionary<string, string>();
//        var properties = modelType.GetProperties();
//        foreach (var property in properties)
//        {
//            var propertyName = property.Name;

//            var value = modelValue.GetValueOrDefault(property.Name.ToLower());

//            if (value != null)
//            {
//                if (property.PropertyType == typeof(decimal))
//                {
//                    var propertyValue = value.ToString(); // Convert the value to string

//                    if (propertyValue.Contains(","))
//                    {
//                        errors.Add(propertyName, "Invalid decimal format");
//                    }
//                }
//                else if (property.PropertyType.IsClass)
//                {

//                    if (IsDictionary(value))
//                    {
//                        //var nestedValue = ConvertClassToDictionary(value);

//                        //var nestedErrors = ValidatePayload(property.PropertyType, nestedValue);
//                        //foreach (var error in nestedErrors)
//                        //{
//                        //    errors.Add($"{property.Name}.{error.Key}", error.Value);
//                        //}
//                    }
//                    else
//                    {
//                        //var nestedValue = ConvertClassToDictionary(value);

//                        //var nestedErrors = ValidatePayload(property.PropertyType, nestedValue);
//                        //foreach (var error in nestedErrors)
//                        //{
//                        //    errors.Add($"{property.Name}.{error.Key}", error.Value);
//                        //}
//                    }
//                }
//            }
//            //else if (property.PropertyType.IsClass) // If the property is a class and the value is null
//            //{
//            //    var nestedErrors = ValidatePayload(property.PropertyType, new Dictionary<string, object>());
//            //    foreach (var error in nestedErrors)
//            //    {
//            //        errors.Add($"{propertyName}.{error.Key}", error.Value);
//            //    }
//            //}
//        }

//        return errors;
//    }

//    public static bool IsDictionary(object obj)
//    {
//        if (obj == null)
//        {
//            return false;
//        }

//        // Check if the object implements IDictionary<TKey, TValue> interface
//        if (obj is IDictionary)
//        {
//            return true;
//        }

//        return false;
//    }

//    public static Dictionary<string, object> ConvertClassToDictionary(object obj)
//    {
//        var dictionary = new Dictionary<string, object>();

//        if (obj != null)
//        {
//            var properties = obj.GetType().GetProperties();
//            foreach (var property in properties)
//            {
//                var value = property.GetValue(obj);
//                dictionary.Add(property.Name, value);
//            }
//        }

//        return dictionary;
//    }
//}
