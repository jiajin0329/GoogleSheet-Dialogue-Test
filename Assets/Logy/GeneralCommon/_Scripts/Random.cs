namespace Logy.UnityCommonV01
{
    public static class Random
    {
        public static int GetRandomSign()
        {
            // Random.Range(0, 2) 會返回 0 或 1（不包含上界 2）
            // 公式： 2 * (0 或 1) - 1
            // 如果返回 0: 2 * 0 - 1 = -1
            // 如果返回 1: 2 * 1 - 1 = 1

            int sign = 2 * UnityEngine.Random.Range(0, 2) - 1;
            return sign;
        }
    }
}