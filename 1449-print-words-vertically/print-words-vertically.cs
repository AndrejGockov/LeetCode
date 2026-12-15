public class Solution {
    public IList<string> PrintVertically(string s) {
        string[] words = s.Split(" ");
        int n = words.Length;
        int longestWordCount = words[0].Length;

        // Gets the longest word
        for(int i = 1; i < n; i++){
            if(words[i].Length > longestWordCount){
                longestWordCount = words[i].Length;
            }
        }

        // Create and populate word matrix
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

        // Add the words to the list
        // Populates the word strings going down vertically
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