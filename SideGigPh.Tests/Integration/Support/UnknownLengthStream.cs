namespace SideGigPh.Tests.Integration.Support;

/// <summary>A body whose length HttpClient can't know, so it goes without a Content-Length.</summary>
public sealed class UnknownLengthStream(byte[] bytes) : MemoryStream(bytes)
{
    public override bool CanSeek => false;
}
