namespace CsCheckBook.C04.Sut;

/// <summary>정렬 구현과 그 변형을 모은 곳입니다.</summary>
public static class Sorting
{
    /// <summary>삽입 정렬로 오름차순 정렬한 새 배열을 돌려줍니다.</summary>
    public static int[] InsertionSort(int[] input)
    {
        int[] a = [.. input];
        for (var i = 1; i < a.Length; i++)
        {
            var key = a[i];
            var j = i - 1;
            while (j >= 0 && a[j] > key)
            {
                a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
        return a;
    }
}

/// <summary>삽입 정렬의 비교, 경계, 교환을 한 군데씩 바꾼 뮤턴트입니다.</summary>
public static class SortingMutants
{
    public static IReadOnlyList<(string Name, Func<int[], int[]> Sort)> All { get; } =
    [
        ("비교 > 를 < 로(내림차순)", input => Sort(input, start: 1, descending: true, dropShift: false, lastExclusive: 0)),
        ("시작 인덱스 1을 2로", input => Sort(input, start: 2, descending: false, dropShift: false, lastExclusive: 0)),
        ("마지막 원소를 건너뜀", input => Sort(input, start: 1, descending: false, dropShift: false, lastExclusive: 1)),
        ("밀기 대신 덮어쓰기", input => Sort(input, start: 1, descending: false, dropShift: true, lastExclusive: 0)),
        ("빈 배열 반환", _ => []),
    ];

    static int[] Sort(int[] input, int start, bool descending, bool dropShift, int lastExclusive)
    {
        int[] a = [.. input];
        for (var i = start; i < a.Length - lastExclusive; i++)
        {
            var key = a[i];
            var j = i - 1;
            while (j >= 0 && (descending ? a[j] < key : a[j] > key))
            {
                if (!dropShift) a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
        return a;
    }
}
