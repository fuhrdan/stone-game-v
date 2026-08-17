//*****************************************************************************
//** 1563. Stone Game V                                             leetcode **
//*****************************************************************************

int stoneGameV(int* stoneValue, int stoneValueSize)
{
    int n = stoneValueSize;

    if (n <= 1)
    {
        return 0;
    }

    long long prefix[501];

    prefix[0] = 0;

    for (int i = 0; i < n; i++)
    {
        prefix[i + 1] = prefix[i] + stoneValue[i];
    }

    int dp[500][500] = {0};

    for (int length = 2; length <= n; length++)
    {
        for (int left = 0; left + length <= n; left++)
        {
            int right = left + length - 1;
            int best = 0;

            for (int split = left; split < right; split++)
            {
                long long leftSum =
                    prefix[split + 1] - prefix[left];

                long long rightSum =
                    prefix[right + 1] - prefix[split + 1];

                int score;

                if (leftSum < rightSum)
                {
                    score = (int)leftSum + dp[left][split];

                    if (score > best)
                    {
                        best = score;
                    }
                }
                else if (rightSum < leftSum)
                {
                    score = (int)rightSum + dp[split + 1][right];

                    if (score > best)
                    {
                        best = score;
                    }
                }
                else
                {
                    int keepLeft =
                        (int)leftSum + dp[left][split];

                    int keepRight =
                        (int)rightSum + dp[split + 1][right];

                    score = keepLeft > keepRight ?
                            keepLeft : keepRight;

                    if (score > best)
                    {
                        best = score;
                    }
                }
            }

            dp[left][right] = best;
        }
    }

    return dp[0][n - 1];
}
