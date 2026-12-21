
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace LearningPlus.API.ModelBinder
{
    public class CommaSeparatedStringListModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (valueProviderResult == ValueProviderResult.None)
                return Task.CompletedTask;

            var rawValue = valueProviderResult.FirstValue;

            if (string.IsNullOrEmpty(rawValue))
                return Task.CompletedTask;

            var categories = rawValue.Split(',').ToList();

            bindingContext.Result = ModelBindingResult.Success(categories);

            return Task.CompletedTask;
        }
    }
}
