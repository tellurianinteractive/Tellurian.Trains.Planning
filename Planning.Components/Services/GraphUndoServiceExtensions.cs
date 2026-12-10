namespace Tellurian.Trains.Planning.Components.Services;

internal static class GraphUndoServiceExtensions
{
    extension(IServiceCollection services)
    {
        // One user's history, so Scoped like the other user-state services (see AddPlanningComponents).
        internal IServiceCollection AddGraphUndo() =>
            services.AddScoped<IGraphUndoService, GraphUndoService>();
    }
}
