namespace PowerGridApp.Filters
{

    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;

    //it execute before controller action and do model validation 
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Console.WriteLine("This is from ValidateModelAttribute - Filter - performing model object validation");
            if (!context.ModelState.IsValid)
            {
                // Return the same view with validation errors
                var controller = context.Controller as Controller;
                if (controller != null)
                {
                    
                    context.Result = controller.View(context.ActionArguments.Values.FirstOrDefault());
                }
                else
                {
                    context.Result = new BadRequestObjectResult(context.ModelState);
                }
            }
        }
    }

}
