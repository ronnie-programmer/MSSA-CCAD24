int[] nums = { 0, 1, 0, 3, 12 };
Console.WriteLine("Before: " + string.Join(", ", nums));

MoveZeroes(nums);

Console.WriteLine("After:  " + string.Join(", ", nums));

static void MoveZeroes(int[] nums)
{
    int count = 0;                          // where the next non-zero goes
    for (int i = 0; i < nums.Length; i++)
    {
        if (nums[i] != 0)
        {
            int temp = nums[i];             // swap nums[i] and nums[count]
            nums[i] = nums[count];
            nums[count] = temp;
            count++;
        }
    }
}