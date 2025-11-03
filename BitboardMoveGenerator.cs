using UnityEngine;
using System.Collections.Generic;

public class BitboardMoveGenerator : MonoBehaviour
{
    public static BitboardMoveGenerator Instance;
    private ulong[] knightAttacks, kingAttacks, whitePawnAttacks, blackPawnAttacks, rookMasks, bishopMasks;
    
    void Awake()
    {
        Instance = this;
        InitializeAttackTables();
    }
    
    void InitializeAttackTables()
    {
        knightAttacks = new ulong[64];
        kingAttacks = new ulong[64];
        whitePawnAttacks = new ulong[64];
        blackPawnAttacks = new ulong[64];
        rookMasks = new ulong[64];
        bishopMasks = new ulong[64];

        
        for (int sq = 0; sq < 64; sq++)
        {
            knightAttacks[sq] = GenerateKnightAttacks(sq);
            kingAttacks[sq] = GenerateKingAttacks(sq);
            whitePawnAttacks[sq] = GenerateWhitePawnAttacks(sq);
            blackPawnAttacks[sq] = GenerateBlackPawnAttacks(sq);
            rookMasks[sq] = GenerateRookMask(sq);
            bishopMasks[sq] = GenerateBishopMask(sq);
        }
        Debug.Log("Bitboard attack tables initialized!");
    }
    
    ulong GenerateKnightAttacks(int sq)
    {
        ulong attacks = 0UL; int rank = sq / 8, file = sq % 8;
        int[] dr = { -2, -2, -1, -1, 1, 1, 2, 2 }, df = { -1, 1, -2, 2, -2, 2, -1, 1 };
        for (int i = 0; i < 8; i++)
        {
            int r = rank + dr[i], f = file + df[i];
            if (r >= 0 && r < 8 && f >= 0 && f < 8) attacks |= (1UL << (r * 8 + f));
        }
        return attacks;
    }
    
    ulong GenerateKingAttacks(int sq)
    {
        ulong attacks = 0UL; int rank = sq / 8, file = sq % 8;
        for (int dr = -1; dr <= 1; dr++)
            for (int df = -1; df <= 1; df++)
            {
                if (dr == 0 && df == 0) continue;
                int r = rank + dr, f = file + df;
                if (r >= 0 && r < 8 && f >= 0 && f < 8) attacks |= (1UL << (r * 8 + f));
            }
        return attacks;
    }
    
    ulong GenerateWhitePawnAttacks(int sq)
    {
        ulong attacks = 0UL; int rank = sq / 8, file = sq % 8;
        if (rank < 7)
        {
            if (file > 0) attacks |= (1UL << ((rank + 1) * 8 + (file - 1)));
            if (file < 7) attacks |= (1UL << ((rank + 1) * 8 + (file + 1)));
        }
        return attacks;
    }
    
    ulong GenerateBlackPawnAttacks(int sq)
    {
        ulong attacks = 0UL; int rank = sq / 8, file = sq % 8;
        if (rank > 0)
        {
            if (file > 0) attacks |= (1UL << ((rank - 1) * 8 + (file - 1)));
            if (file < 7) attacks |= (1UL << ((rank - 1) * 8 + (file + 1)));
        }
        return attacks;
    }
    
    ulong GenerateRookMask(int sq)
    {
        ulong attacks = 0UL; int rank = sq / 8, file = sq % 8;
        for (int r = 0; r < 8; r++) if (r != rank) attacks |= (1UL << (r * 8 + file));
        for (int f = 0; f < 8; f++) if (f != file) attacks |= (1UL << (rank * 8 + f));
        return attacks;
    }
    
    ulong GenerateBishopMask(int sq)
    {
        ulong attacks = 0UL; int rank = sq / 8, file = sq % 8;
        for (int i = 1; i < 8; i++)
        {
            if (rank + i < 8 && file + i < 8) attacks |= (1UL << ((rank + i) * 8 + (file + i)));
            if (rank + i < 8 && file - i >= 0) attacks |= (1UL << ((rank + i) * 8 + (file - i)));
            if (rank - i >= 0 && file + i < 8) attacks |= (1UL << ((rank - i) * 8 + (file + i)));
            if (rank - i >= 0 && file - i >= 0) attacks |= (1UL << ((rank - i) * 8 + (file - i)));
        }
        return attacks;
    }
    
    public ulong GetKnightMoves(int square, ulong friendlyPieces) => knightAttacks[square] & ~friendlyPieces;
    public ulong GetKingMoves(int square, ulong friendlyPieces) => kingAttacks[square] & ~friendlyPieces;
    
    public ulong GetPawnMoves(int square, bool isWhite, ulong friendlyPieces, ulong enemyPieces)
    {
        ulong moves = 0UL; int rank = square / 8;
        if (isWhite)
        {
            int target = square + 8;
            if (target < 64 && ((friendlyPieces | enemyPieces) & (1UL << target)) == 0)
            {
                moves |= (1UL << target);
                if (rank == 1)
                {
                    int doubleTarget = square + 16;
                    if (((friendlyPieces | enemyPieces) & (1UL << doubleTarget)) == 0)
                        moves |= (1UL << doubleTarget);
                }
            }
            moves |= whitePawnAttacks[square] & enemyPieces;
        }
        else
        {
            int target = square - 8;
            if (target >= 0 && ((friendlyPieces | enemyPieces) & (1UL << target)) == 0)
            {
                moves |= (1UL << target);
                if (rank == 6)
                {
                    int doubleTarget = square - 16;
                    if (((friendlyPieces | enemyPieces) & (1UL << doubleTarget)) == 0)
                        moves |= (1UL << doubleTarget);
                }
            }
            moves |= blackPawnAttacks[square] & enemyPieces;
        }
        return moves;
    }
    
    public ulong GetRookMoves(int square, ulong allPieces, ulong friendlyPieces)
    {
        ulong moves = 0UL; int rank = square / 8, file = square % 8;
        for (int r = rank + 1; r < 8; r++)
        {
            int target = r * 8 + file; moves |= (1UL << target);
            if ((allPieces & (1UL << target)) != 0) break;
        }
        for (int r = rank - 1; r >= 0; r--)
        {
            int target = r * 8 + file; moves |= (1UL << target);
            if ((allPieces & (1UL << target)) != 0) break;
        }
        for (int f = file + 1; f < 8; f++)
        {
            int target = rank * 8 + f; moves |= (1UL << target);
            if ((allPieces & (1UL << target)) != 0) break;
        }
        for (int f = file - 1; f >= 0; f--)
        {
            int target = rank * 8 + f; moves |= (1UL << target);
            if ((allPieces & (1UL << target)) != 0) break;
        }
        return moves & ~friendlyPieces;
    }
    
    public ulong GetBishopMoves(int square, ulong allPieces, ulong friendlyPieces)
    {
        ulong moves = 0UL; int rank = square / 8, file = square % 8;
        for (int i = 1; rank + i < 8 && file + i < 8; i++)
        {
            int target = (rank + i) * 8 + (file + i); moves |= (1UL << target);
            if ((allPieces & (1UL << target)) != 0) break;
        }
        for (int i = 1; rank + i < 8 && file - i >= 0; i++)
        {
            int target = (rank + i) * 8 + (file - i); moves |= (1UL << target);
            if ((allPieces & (1UL << target)) != 0) break;
        }
        for (int i = 1; rank - i >= 0 && file + i < 8; i++)
        {
            int target = (rank - i) * 8 + (file + i); moves |= (1UL << target);
            if ((allPieces & (1UL << target)) != 0) break;
        }
        for (int i = 1; rank - i >= 0 && file - i >= 0; i++)
        {
            int target = (rank - i) * 8 + (file - i); moves |= (1UL << target);
            if ((allPieces & (1UL << target)) != 0) break;
        }
        return moves & ~friendlyPieces;
    }
    
    public ulong GetQueenMoves(int square, ulong allPieces, ulong friendlyPieces) =>
        GetRookMoves(square, allPieces, friendlyPieces) | GetBishopMoves(square, allPieces, friendlyPieces);
    
    public ulong GenerateMovesForSquare(int square, bool isWhite)
    {
        if (BitboardData.Instance == null) return 0UL;
        BitboardData board = BitboardData.Instance;
        char piece = board.GetPieceAt(square);
        if (piece == ' ') return 0UL;
        
        ulong friendlyPieces = isWhite ? board.WhitePieces : board.BlackPieces;
        ulong enemyPieces = isWhite ? board.BlackPieces : board.WhitePieces;
        ulong allPieces = board.AllPieces;
        
        switch (char.ToUpper(piece))
        {
            case 'P': return GetPawnMoves(square, isWhite, friendlyPieces, enemyPieces);
            case 'N': return GetKnightMoves(square, friendlyPieces);
            case 'B': return GetBishopMoves(square, allPieces, friendlyPieces);
            case 'R': return GetRookMoves(square, allPieces, friendlyPieces);
            case 'Q': return GetQueenMoves(square, allPieces, friendlyPieces);
            case 'K': return GetKingMoves(square, friendlyPieces);
            default: return 0UL;
        }
    }
    
    public List<int> BitboardToSquares(ulong bb)
    {
        List<int> squares = new List<int>();
        while (bb != 0) squares.Add(BitboardUtility.PopLSB(ref bb));
        return squares;
    }
}
