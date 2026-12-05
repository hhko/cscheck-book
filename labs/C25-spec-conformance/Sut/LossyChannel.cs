namespace CsCheckBook.C25.Sut;

/// <summary>보낸 메시지를 가끔 잃는 채널입니다. 잃을지는 shouldDrop이 정하고, 주지 않으면 네 번에 한 번꼴로 무작위로 잃습니다.</summary>
public sealed class LossyChannel(Func<bool>? shouldDrop = null)
{
    readonly Func<bool> drop = shouldDrop ?? (() => Random.Shared.Next(4) == 0);
    readonly List<int> delivered = [];

    public bool Send(int message)
    {
        if (drop()) return false;
        delivered.Add(message);
        return true;
    }

    public int[] Delivered => [.. delivered];
}
