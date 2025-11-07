using jescobarS5.Clases;
using Microsoft.Extensions.Logging;

namespace jescobarS5
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            // 🟢 Crear ruta de base de datos
            string dbRuta = FileAccessHelper.GetFilePath("personas.db3");

            // 🟢 Registrar el repositorio como servicio Singleton
            builder.Services.AddSingleton<PersonRepository>(s =>
                ActivatorUtilities.CreateInstance<PersonRepository>(s, dbRuta)
            );

            // 🟢 Crear la app e inyectar el repositorio
            builder
                .UseMauiApp<App>() // versión simple si el constructor de App no tiene parámetros
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
