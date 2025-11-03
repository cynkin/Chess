using UnityEngine;
using System.Collections.Generic;

public class BitboardBoardManager : MonoBehaviour
{
    public static BitboardBoardManager Instance;
    private int selectedSquare = -1;
    private bool isWhiteTurn = true;
    private List<int> currentValidMoves = new List<int>();

    void Awake() { Instance = this; }

    public void OnSquareClicked(int index)
    {
        if (!ValidateManagers()) return;

        HighlightManager.Instance.ClearAll();

        // Deselect if clicking same square
        if (index == selectedSquare)
        {
            selectedSquare = -1;
            currentValidMoves.Clear();
            return;
        }

        // Execute move if valid destination
        if (selectedSquare != -1 && currentValidMoves.Contains(index))
        {
            ExecuteMove(selectedSquare, index);
            return;
        }

        // Select new piece
        char piece = BitboardData.Instance.GetPieceAt(index);
        if (piece == ' ')
        {
            selectedSquare = -1;
            currentValidMoves.Clear();
            return;
        }

        bool isPieceWhite = char.IsUpper(piece);
        if (isPieceWhite != isWhiteTurn)
        {
            selectedSquare = -1;
            Debug.Log($"Wrong turn! Current: {(isWhiteTurn ? "White" : "Black")}");
            return;
        }

        selectedSquare = index;
        
        // Generate pseudo-legal moves
        ulong movesBitboard = BitboardMoveGenerator.Instance.GenerateMovesForSquare(index, isPieceWhite);
        List<int> pseudoMoves = BitboardMoveGenerator.Instance.BitboardToSquares(movesBitboard);
        
        // Filter to only legal moves (no check)
        currentValidMoves = FilterLegalMoves(index, pseudoMoves, isPieceWhite);

        HighlightManager.Instance.HighlightSelected(index);
        HighlightManager.Instance.ShowDots(currentValidMoves, index);

        Debug.Log($"{piece} at {index}: {currentValidMoves.Count} legal moves");
    }

    private List<int> FilterLegalMoves(int fromSquare, List<int> moves, bool isWhite)
    {
        List<int> legalMoves = new List<int>();
        BitboardData board = BitboardData.Instance;

        foreach (int toSquare in moves)
        {
            // Make move temporarily
            char movingPiece = board.GetPieceAt(fromSquare);
            char capturedPiece = board.GetPieceAt(toSquare);
            
            board.RemovePieceAt(fromSquare, movingPiece);
            if (capturedPiece != ' ')
                board.RemovePieceAt(toSquare, capturedPiece);
            board.PlacePieceAt(toSquare, movingPiece);

            // Check if king is safe
            bool kingInCheck = IsKingInCheck(isWhite);

            // Undo move
            board.RemovePieceAt(toSquare, movingPiece);
            board.PlacePieceAt(fromSquare, movingPiece);
            if (capturedPiece != ' ')
                board.PlacePieceAt(toSquare, capturedPiece);

            if (!kingInCheck)
                legalMoves.Add(toSquare);
        }

        return legalMoves;
    }

    private bool IsKingInCheck(bool isWhite)
    {
        BitboardData board = BitboardData.Instance;
        
        // Find king position
        ulong kingBitboard = isWhite ? board.WhiteKing : board.BlackKing;
        if (kingBitboard == 0) return false;
        
        int kingSquare = BitboardUtility.BitScanForward(kingBitboard);

        // Check if any opponent piece attacks king
        for (int i = 0; i < 64; i++)
        {
            char piece = board.GetPieceAt(i);
            if (piece == ' ') continue;
            
            bool pieceIsWhite = char.IsUpper(piece);
            if (pieceIsWhite == isWhite) continue; // Same color
            
            ulong attacks = BitboardMoveGenerator.Instance.GenerateMovesForSquare(i, pieceIsWhite);
            if ((attacks & kingBitboard) != 0)
                return true;
        }
        
        return false;
    }

    private void ExecuteMove(int fromSquare, int toSquare)
    {
        BitboardData board = BitboardData.Instance;
        char movingPiece = board.GetPieceAt(fromSquare);
        char capturedPiece = board.GetPieceAt(toSquare);

        board.RemovePieceAt(fromSquare, movingPiece);
        if (capturedPiece != ' ')
            board.RemovePieceAt(toSquare, capturedPiece);

        // Handle pawn promotion
        if ((movingPiece == 'P' && toSquare >= 56) || (movingPiece == 'p' && toSquare <= 7))
        {
            char promotedPiece = char.IsUpper(movingPiece) ? 'Q' : 'q';
            board.PlacePieceAt(toSquare, promotedPiece);
            Debug.Log($"Pawn promoted to {promotedPiece}");
        }
        else
        {
            board.PlacePieceAt(toSquare, movingPiece);
        }

        if (BitboardPieceManager.Instance != null)
            BitboardPieceManager.Instance.UpdatePiecesFromBitboards();

        selectedSquare = -1;
        currentValidMoves.Clear();
        isWhiteTurn = !isWhiteTurn;
        
        Debug.Log($"Move: {movingPiece} {fromSquare}→{toSquare}. Turn: {(isWhiteTurn ? "White" : "Black")}");
    }

    private bool ValidateManagers()
    {
        if (BitboardData.Instance == null || BitboardMoveGenerator.Instance == null)
        {
            Debug.LogError("Bitboard systems not initialized!");
            return false;
        }
        if (HighlightManager.Instance == null || !HighlightManager.Instance.IsInitialized())
        {
            Debug.LogError("HighlightManager not ready!");
            return false;
        }
        return true;
    }

    public bool IsWhiteTurn() => isWhiteTurn;
}
