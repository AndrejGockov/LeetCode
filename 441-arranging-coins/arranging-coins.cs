public class Solution {
    public int ArrangeCoins(int n) {
        int ans = 0;
        int cnt = 1;

        while(n > 0){
            n -= cnt;
            cnt++;
            ans++;
        }

        if(n < 0)
            ans--;

        return ans;
    }
}