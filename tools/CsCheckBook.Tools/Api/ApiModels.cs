using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Api;

internal sealed class ApiManifest
{
    public string Package { get; set; } = "";
    public string Version { get; set; } = "";
    public List<string> Tfms { get; set; } = [];
    public List<ApiFamily> Families { get; set; } = [];
    public List<ApiMember> Members { get; set; } = [];
}

internal sealed class ApiFamily
{
    public string Key { get; set; } = "";
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Category { get; set; } = "";
    public int Overloads { get; set; }
    public bool Obsolete { get; set; }
    public bool ObsoleteError { get; set; }
    public bool Extension { get; set; }
    public List<string> Tfms { get; set; } = [];
    public string? Summary { get; set; }
}

internal sealed class ApiMember
{
    public string Id { get; set; } = "";
    public string Family { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Signature { get; set; } = "";
    public bool Static { get; set; }
    public bool Extension { get; set; }
    public string? Receiver { get; set; }
    public ObsoleteInfo? Obsolete { get; set; }
    public string? Summary { get; set; }
    public string Category { get; set; } = "";
    public List<string> Tfms { get; set; } = [];
}

internal sealed class ObsoleteInfo
{
    public bool IsError { get; set; }
    public string? Message { get; set; }
}

internal sealed class ReleaseNotesFile
{
    public string Package { get; set; } = "";
    public string Source { get; set; } = "";
    public List<ReleaseVersion> Versions { get; set; } = [];
}

internal sealed class ReleaseVersion
{
    public string Version { get; set; } = "";
    public string? Published { get; set; }
    public List<ReleaseItem> Items { get; set; } = [];
}

internal sealed class ReleaseItem
{
    public string Id { get; set; } = "";
    public string Text { get; set; } = "";
}

internal sealed class ReleaseSuggestion
{
    public string Id { get; set; } = "";
    public string Text { get; set; } = "";
    public List<string> Families { get; set; } = [];
}
