public class Solution {
    public string GetHint(string secret, string guess) {
        int bulls = 0;
        int cows = 0;
        int n = secret.Length;
        Dictionary<char, int>secretDictionary = new Dictionary<char, int>();
        Dictionary<char, int>guessDictionary = new Dictionary<char, int>();

        for(int i = 0; i < n; i++){
            if(secret[i] == guess[i]){
                bulls++;
            }else{
                if(secretDictionary.TryGetValue(secret[i], out int secretVal)){
                    secretDictionary[secret[i]] = secretVal + 1;
                }else{
                    secretDictionary.TryAdd(secret[i], 1);
                }

                if(guessDictionary.TryGetValue(guess[i], out int guessVal)){
                    guessDictionary[guess[i]] = guessVal + 1;
                }else{
                    guessDictionary.TryAdd(guess[i], 1);
                }
            }

        }

        foreach(var kvp in secretDictionary){
            Console.WriteLine(kvp.Key + " " + kvp.Value);
        }

        for(int i = 0; i < n; i++){
            if(secret[i] != guess[i] && secretDictionary.TryGetValue(guess[i], out int secretVal) && secretVal > 0){
                // Console.WriteLine(secretVal);
                // if(secretVal > 0){
                    cows++;
                    secretDictionary[guess[i]] = secretVal - 1;
                // }
            }
        }

        // foreach(var guessKvp in guessDictionary){
        //     if(secretDictionary.TryGetValue(guessKvp.Key, out int secretVal)){
        //         if(secretVal == guessKvp.Value && guessKvp.Value == 1){
        //             cows++;
        //         }else if(secretVal == guessKvp.Value){
        //             cows += guessKvp.Value;
        //         }else if(secretVal < guessKvp.Value){
        //             int diff = guessKvp.Value - secretVal;
        //             cows += diff;
        //         }
        //         else if(secretVal > guessKvp.Value){
        //             int diff = secretVal - guessKvp.Value;
        //             cows += diff;
        //         }
        //     }
        //     // Console.WriteLine(guessKvp.Key + " " + guessKvp.Value);
        // }

        Console.WriteLine(bulls);
        Console.WriteLine(cows);

        return bulls + "A" + cows + "B";
    }
}