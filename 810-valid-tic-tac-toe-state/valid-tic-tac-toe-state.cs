public class Solution {
    public bool winsHorizontally(char[,] board, char type){
        for(int i = 0; i < 3; i++){
            if(board[i, 0] == type 
            && board[i, 1] == type 
            && board[i, 2] == type)
                return true;
        }
        return false;
    }

    public bool winsVertically(char[,] board, char type){
        for(int i = 0; i < 3; i++){
            if(board[0, i] == type 
            && board[1, i] == type 
            && board[2, i] == type)
                return true;
        }
        return false;
    }

    public bool winsDiagonally(char[,] board, char type){
        if(board[0, 0] == type && board[1, 1] == type && board[2, 2] == type)
            return true;
        
        if(board[0, 2] == type && board[1, 1] == type && board[2, 0] == type)
            return true;
        
        return false;
    }

    public bool ValidTicTacToe(string[] board) {
        char[,] board2D = new char[3, 3];
        bool containsO = false;
        bool containsX = false;
        int Xcount = 0;
        int Ocount = 0;
        
        for(int i = 0; i < 3; i++){
            String row = board[i];
            board2D[i, 0] = row[0];
            board2D[i, 1] = row[1];
            board2D[i, 2] = row[2];

            if(row[0] == 'O' || row[1] == 'O' || row[2] == 'O')
                containsO = true;
            
            if(row[0] == 'X' || row[1] == 'X' || row[2] == 'X')
                containsX = true;

            if(row[0] == 'X')
                Xcount++;
            if(row[1] == 'X')
                Xcount++;
            if(row[2] == 'X')
                Xcount++;
            if(row[0] == 'O')
                Ocount++;
            if(row[1] == 'O')
                Ocount++;
            if(row[2] == 'O')
                Ocount++;
        }

        // If O is played before X
        if(containsO && !containsX)
            return false;
        
        int moveDifference = Math.Abs(Xcount - Ocount);
        bool Xwins = winsHorizontally(board2D, 'X') || winsVertically(board2D, 'X') || winsDiagonally(board2D, 'X');
        bool Owins = winsHorizontally(board2D, 'O') || winsVertically(board2D, 'O') || winsDiagonally(board2D, 'O');

        Console.WriteLine(moveDifference);

        // Both can't win
        if(Xwins && Owins)
            return false;
        
        // If X wins there must be exactly 1 move difference cause X starts first
        if(Xwins && moveDifference != 1)
            return false;
        
        // If O wins there must be exactly 0 move difference
        if(Owins && moveDifference != 0)
            return false;

        // If one player wins then no one can make any more moves
        if(moveDifference != 0 && moveDifference != 1)
            return false;
        
        // If neither wins O can't have more moves than X
        if(Ocount > Xcount)
            return false;

        return true;
    }
}