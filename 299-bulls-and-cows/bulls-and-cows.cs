public class Solution {
    public string GetHint(string secret, string guess) {
        int bulls = 0;
        int cows = 0;
        int n = secret.Length;
        Dictionary<char, int>secretDictionary = new Dictionary<char, int>();

        for(int i = 0; i < n; i++){
            if(secret[i] == guess[i]){
                bulls++;
            }else{
                if(secretDictionary.TryGetValue(secret[i], out int secretVal)){
                    secretDictionary[secret[i]] = secretVal + 1;
                }else{
                    secretDictionary.TryAdd(secret[i], 1);
                }
            }

        }

        foreach(var kvp in secretDictionary){
            Console.WriteLine(kvp.Key + " " + kvp.Value);
        }

        for(int i = 0; i < n; i++){
            if(secret[i] != guess[i] && secretDictionary.TryGetValue(guess[i], out int secretVal) && secretVal > 0){
                cows++;
                secretDictionary[guess[i]] = secretVal - 1;
            }
        }

        return bulls + "A" + cows + "B";
    }
}