namespace Tellurian.Trains.Planning.Components.Services;

internal static class TrainSelectionServiceExtensions
{
    extension(IServiceCollection services)
    {
        // One user's selection, so Scoped like the other user-state services (see AddPlanningComponents).
        internal IServiceCollection AddTrainSelection() =>
            services.AddScoped<ITrainSelectionService, TrainSelectionService>();
    }
}
