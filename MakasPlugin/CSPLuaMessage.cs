using System.IO;
using System.Text;
using AssettoServer.Shared.Network.Packets.Outgoing;

namespace MakasPlugin;

public class CSPLuaMessage : CSPClientMessageOutgoing
{
    public string Payload { get; init; } = string.Empty;

    public CSPLuaMessage()
    {
        Type = CSPClientMessageType.LuaMessage;
    }

    protected override void ToWriter(BinaryWriter writer)
    {
        writer.WriteUTF32String(Payload);
    }
}
