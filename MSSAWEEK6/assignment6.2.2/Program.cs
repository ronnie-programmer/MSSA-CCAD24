int[] nums = { 1, 2, 3, 4 };
int[] answer = ProductExceptSelf(nums);
Console.WriteLine("Input:  " + string.Join(", ", nums));
Console.WriteLine("Output: " + string.Join(", ", answer));

static int[] ProductExceptSelf(int[] nums)
{
    int n = nums.Length;
    int[] answer = new int[n];

    // Pass 1: answer[i] = product of everything to the LEFT of i
    answer[0] = 1;
    for (int i = 1; i < n; i++)
    {
        answer[i] = answer[i - 1] * nums[i - 1];
    }

    // Pass 2: multiply in the product of everything to the RIGHT of i
    int right = 1;
    for (int i = n - 1; i >= 0; i--)
    {
        answer[i] = answer[i] * right;
        right = right * nums[i];
    }

    return answer;
}