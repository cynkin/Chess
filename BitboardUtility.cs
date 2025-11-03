using UnityEngine;
using System;
using System.Runtime.CompilerServices;

public static class BitboardUtility
{
    private static readonly int[] DeBruijnTable = {
        0, 1, 48, 2, 57, 49, 28, 3,
        61, 58, 50, 42, 38, 29, 17, 4,
        62, 55, 59, 36, 53, 51, 43, 22,
        45, 39, 33, 30, 24, 18, 12, 5,
        63, 47, 56, 27, 60, 41, 37, 16,
        54, 35, 52, 21, 44, 32, 23, 11,
        46, 26, 40, 15, 34, 20, 31, 10,
        25, 14, 19, 9, 13, 8, 7, 6
    };
    
    private const ulong DeBruijnMagic = 0x03f79d71b4cb0a89UL;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int BitScanForward(ulong bb)
    {
        if (bb == 0) return -1;
        return DeBruijnTable[((bb & (ulong)-(long)bb) * DeBruijnMagic) >> 58];
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int PopLSB(ref ulong bb)
    {
        int index = BitScanForward(bb);
        bb &= bb - 1;
        return index;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int PopCount(ulong bb)
    {
        int count = 0;
        while (bb != 0) { bb &= bb - 1; count++; }
        return count;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool GetBit(ulong bb, int square) => (bb & (1UL << square)) != 0;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong SetBit(ulong bb, int square) => bb | (1UL << square);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong ClearBit(ulong bb, int square) => bb & ~(1UL << square);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong ToggleBit(ulong bb, int square) => bb ^ (1UL << square);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong SquareBB(int square) => 1UL << square;
    
    public static void PrintBitboard(ulong bb)
    {
        string result = "\n";
        for (int rank = 7; rank >= 0; rank--)
        {
            result += (rank + 1) + " |";
            for (int file = 0; file < 8; file++)
            {
                int square = rank * 8 + file;
                result += GetBit(bb, square) ? " X" : " .";
            }
            result += "\n";
        }
        result += "  +----------------\n    a b c d e f g h\n";
        Debug.Log(result);
    }
}
