public class Solution {
    public int[][] Merge(int[][] intervals) {
        int n = intervals.Length;

        if(n == 0 || n == 1)
            return intervals;

        intervals.Sort((a, b) => a[0].CompareTo(b[0]));
        
        List<int[]> list = new List<int[]>();

        for(int i = 0; i < n; i++){
            if(list.Count == 0){
                list.Add(intervals[i]);
                i++;
            }

            if(list.Last()[1] >= intervals[i][0]){
                if(list.Last()[1] < intervals[i][1]){
                    list.Last()[1] = intervals[i][1];
                }
            }else{
                list.Add(intervals[i]);
            }
        }

        int m = list.Count;
        int[][] ans = new int[m][];

        for(int i = 0; i < m; i++){
            ans[i] = list[i];
        }

        return ans;
    }
}