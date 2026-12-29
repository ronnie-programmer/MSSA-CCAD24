int[] bed1 = { 1, 0, 0, 0, 1 };
Console.WriteLine($"[1,0,0,0,1], n=1: {CanPlaceFlowers(bed1, 1)}");

int[] bed2 = { 1, 0, 0, 0, 1 };
Console.WriteLine($"[1,0,0,0,1], n=2: {CanPlaceFlowers(bed2, 2)}");

static bool CanPlaceFlowers(int[] bed, int n)
{
    int count = 0;
    for (int i = 0; i < bed.Length; i++)
    {
        bool leftEmpty  = (i == 0) || bed[i - 1] == 0;
        bool rightEmpty = (i == bed.Length - 1) || bed[i + 1] == 0;

        if (bed[i] == 0 && leftEmpty && rightEmpty)
        {
            bed[i] = 1;
            count++;
        }
    }
    return count >= n;
}