using System.Globalization;

namespace CsCheckBook.C13.Sut;

/// <summary>설정 파일처럼 문화권과 무관한 형식("1234.5")으로 저장된 금액을 읽습니다.</summary>
public static class CultureParser
{
    public static decimal Parse(string text) => decimal.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
}

/// <summary>현재 문화권으로 읽습니다. de-DE에서는 "."이 천 단위 구분자라 "0.5"를 5로 읽습니다.</summary>
public static class CultureParserBug1
{
    public static decimal Parse(string text) => decimal.Parse(text, NumberStyles.Number, CultureInfo.CurrentCulture);
}
