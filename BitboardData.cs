using UnityEngine;

public class BitboardData : MonoBehaviour
{
    public static BitboardData Instance;
    
    public ulong WhitePawns, WhiteKnights, WhiteBishops, WhiteRooks, WhiteQueen, WhiteKing;
    public ulong BlackPawns, BlackKnights, BlackBishops, BlackRooks, BlackQueen, BlackKing;
    
    public ulong WhitePieces => WhitePawns | WhiteKnights | WhiteBishops | WhiteRooks | WhiteQueen | WhiteKing;
    public ulong BlackPieces => BlackPawns | BlackKnights | BlackBishops | BlackRooks | BlackQueen | BlackKing;
    public ulong AllPieces => WhitePieces | BlackPieces;
    public ulong EmptySquares => ~AllPieces;
    
    void Awake()
    {
        Instance = this;
        InitializeStartPosition();
    }
    
    public void InitializeStartPosition()
    {
        WhitePawns = 0x000000000000FF00UL; WhiteKnights = 0x0000000000000042UL;
        WhiteBishops = 0x0000000000000024UL; WhiteRooks = 0x0000000000000081UL;
        WhiteQueen = 0x0000000000000010UL; WhiteKing = 0x0000000000000008UL;
        
        BlackPawns = 0x00FF000000000000UL; BlackKnights = 0x4200000000000000UL;
        BlackBishops = 0x2400000000000000UL; BlackRooks = 0x8100000000000000UL;
        BlackQueen = 0x1000000000000000UL; BlackKing = 0x0800000000000000UL;
    }
    
    public char GetPieceAt(int square)
    {
        ulong bb = 1UL << square;
        if ((WhitePawns & bb) != 0) return 'P'; if ((WhiteKnights & bb) != 0) return 'N';
        if ((WhiteBishops & bb) != 0) return 'B'; if ((WhiteRooks & bb) != 0) return 'R';
        if ((WhiteQueen & bb) != 0) return 'Q'; if ((WhiteKing & bb) != 0) return 'K';
        if ((BlackPawns & bb) != 0) return 'p'; if ((BlackKnights & bb) != 0) return 'n';
        if ((BlackBishops & bb) != 0) return 'b'; if ((BlackRooks & bb) != 0) return 'r';
        if ((BlackQueen & bb) != 0) return 'q'; if ((BlackKing & bb) != 0) return 'k';
        return ' ';
    }
    
    public bool IsWhitePiece(int square) => ((WhitePieces >> square) & 1UL) != 0;
    public bool IsBlackPiece(int square) => ((BlackPieces >> square) & 1UL) != 0;
    
    public void RemovePieceAt(int square, char piece)
    {
        ulong mask = ~(1UL << square);
        
        switch (piece)
        {
            case 'P': WhitePawns &= mask; break;
            case 'N': WhiteKnights &= mask; break;
            case 'B': WhiteBishops &= mask; break;
            case 'R': WhiteRooks &= mask; break;
            case 'Q': WhiteQueen &= mask; break;
            case 'K': WhiteKing &= mask; break;
            case 'p': BlackPawns &= mask; break;
            case 'n': BlackKnights &= mask; break;
            case 'b': BlackBishops &= mask; break;
            case 'r': BlackRooks &= mask; break;
            case 'q': BlackQueen &= mask; break;
            case 'k': BlackKing &= mask; break;
        }
    }
    
    public void PlacePieceAt(int square, char piece)
    {
        ulong bit = 1UL << square;
        
        switch (piece)
        {
            case 'P': WhitePawns |= bit; break;
            case 'N': WhiteKnights |= bit; break;
            case 'B': WhiteBishops |= bit; break;
            case 'R': WhiteRooks |= bit; break;
            case 'Q': WhiteQueen |= bit; break;
            case 'K': WhiteKing |= bit; break;
            case 'p': BlackPawns |= bit; break;
            case 'n': BlackKnights |= bit; break;
            case 'b': BlackBishops |= bit; break;
            case 'r': BlackRooks |= bit; break;
            case 'q': BlackQueen |= bit; break;
            case 'k': BlackKing |= bit; break;
        }
    }
}
