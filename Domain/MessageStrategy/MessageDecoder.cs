namespace Domain.MessageStrategy;

public interface IMessageDecoder
{
    Plane DecodeMessage(Plane plane, string frame);
}

public class MessageDecoder(IEnumerable<IMessageStrategy> strategies) : IMessageDecoder
{
    private Dictionary<int, IMessageStrategy> Strategies = strategies.ToDictionary(_ => _.DownlinkFormat);

    public Plane DecodeMessage(Plane plane, string frame)
    {
        var bin = PlaneFrameDecoder.GetBin(frame);
        var downlink = PlaneFrameDecoder.ExtractValue(bin, 0, 5);

        if(!Strategies.TryGetValue(downlink, out var strat))
        {
            return plane;
        }

        strat.Interpret(plane, bin);

        return plane;
    }
}
