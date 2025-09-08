using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Nop.Core.Events;
using Nop.Core.Infrastructure;
using Nop.Web.Framework.Events;

namespace Nop.Web.Framework.Components;

/// <summary>
/// Base class for ViewComponent in nopCommerce
/// </summary>
public abstract partial class NopViewComponent : ViewComponent
{
    #region Utilites

    /// <summary>
    /// Returns a result which will render the partial view with name <paramref name="viewName"/>.
    /// </summary>
    /// <param name="viewName">The name of the partial view to render.</param>
    /// <param name="model">The model object for the view.</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the <see cref="ViewViewComponentResult"/>.
    /// </returns>
    protected virtual async Task<ViewViewComponentResult> ViewAsync<TModel>(string viewName, TModel model)
    {
        var eventPublisher = EngineContext.Current.Resolve<IEventPublisher>();
        await eventPublisher.ModelPreparedAsync(model);

        //invoke the base method
        return base.View(viewName, model);
    }

    /// <summary>
    /// Returns a result which will render the partial view
    /// </summary>
    /// <param name="model">The model object for the view.</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the <see cref="ViewViewComponentResult"/>.
    /// </returns>
    protected virtual async Task<ViewViewComponentResult> ViewAsync<TModel>(TModel model)
    {
        var eventPublisher = EngineContext.Current.Resolve<IEventPublisher>();
        await eventPublisher.ModelPreparedAsync(model);

        //invoke the base method
        return View(model);
    }

    #endregion

    #region Methods

    /// <summary>
    /// Returns a result which will render the partial view with name <paramref name="viewName"/>.
    /// </summary>
    /// <param name="viewName">The name of the partial view to render.</param>
    /// <param name="model">The model object for the view.</param>
    /// <returns>A <see cref="ViewViewComponentResult"/>.</returns>
    public new ViewViewComponentResult View<TModel>(string viewName, TModel model)
    {
        var eventPublisher = EngineContext.Current.Resolve<IEventPublisher>();
        eventPublisher.ModelPrepared(model);

        //invoke the base method
        return base.View(model);
    }

    /// <summary>
    /// Returns a result which will render the partial view
    /// </summary>
    /// <param name="model">The model object for the view.</param>
    /// <returns>A <see cref="ViewViewComponentResult"/>.</returns>
    public new ViewViewComponentResult View<TModel>(TModel model)
    {
        var eventPublisher = EngineContext.Current.Resolve<IEventPublisher>();
        eventPublisher.ModelPrepared(model);

        //invoke the base method
        return base.View(model);
    }

    #endregion
}