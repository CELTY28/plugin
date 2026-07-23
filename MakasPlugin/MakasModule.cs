using AssettoServer.Server.Plugin;
using Autofac;

namespace MakasPlugin;

public class MakasModule : AssettoServerModule<MakasConfiguration>
{
    protected override void Load(ContainerBuilder builder)
    {
        // Plugin ana servisini ve repository'yi kaydet
        builder.RegisterType<MakasService>().AsSelf().SingleInstance();
    }
}
