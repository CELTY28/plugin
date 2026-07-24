using AssettoServer.Server.Plugin;
using Autofac;
using Serilog;

namespace MakasPlugin;

public class MakasModule : AssettoServerModule<MakasConfiguration>
{
    protected override void Load(ContainerBuilder builder)
    {
        // Eğer plugin config'te Enabled = false ise plugin yüklenmesin
        if (!Configuration.Enabled)
        {
            Log.Information("MakasPlugin is disabled in config; skipping registration.");
            return;
        }

        // Plugin ana servisini ve repository'yi kaydet
        builder.RegisterType<MakasService>().AsSelf().SingleInstance();

        // Komut modülü ve controllerlar ContainerBuilder tarafından AssettoServer tarafından
        // otomatik olarak keşfedilebiliyor. Buraya gerekli kayıtları ekleyebilirsiniz.
    }
}
