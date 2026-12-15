public class Solution {
    public IList<string> PrintVertically(string s) {
        string[] words = s.Split(" ");
        int n = words.Length;
        
        string longestWord = words[0];
        int longestWordCount = words[0].Length;

        // Gets the longest word
        for(int i = 1; i < n; i++){
            if(words[i].Length > longestWordCount){
                longestWord = words[i];
                longestWordCount = words[i].Length;
            }
        }

        char[,] wordMatrix = new char[n, longestWordCount];
        int m = 0;

        for(int i = 0; i < n; i++){
            string word = words[i];
            m = word.Length;

            for(int j = 0; j < m; j++){
                wordMatrix[i, j] = word[j];
            }
        }

        IList<string>ans = new List<string>(n);

        // For printing matrix only
        for(int i = 0; i < longestWordCount; i++){
            for(int j = 0; j < n; j++){
                Console.Write(wordMatrix[j, i]);
            }
            Console.WriteLine();
        }

        for(int i = 0; i < longestWordCount; i++){
            string word = "";

            for(int j = 0; j < n; j++){
                if(wordMatrix[j, i] == '\0' || wordMatrix[j, i] == ' '){
                    word += " ";
                    continue;
                }

                word += wordMatrix[j, i];
            }
            
            ans.Add(word.TrimEnd());
        }
        
        return ans;
    }
}