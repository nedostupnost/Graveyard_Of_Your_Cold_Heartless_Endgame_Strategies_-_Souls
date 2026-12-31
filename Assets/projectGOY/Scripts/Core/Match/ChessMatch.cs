using System;
using System.Collections.Generic;
using System.Data;

namespace Chess.Core
{
    public sealed class ChessMatch
    {
        private readonly Board _board;
        private readonly List<Move> _moveHistory = new List<Move>(64);

        public IBoardView BoardView => _board;
        public PieceColor SideToMove { get; private set; }
        public MatchStatus Status { get; private set; }
        public IReadOnlyList<Move> MoveHistory => _moveHistory;

        private static Board CreateEmptyOrDefaultBoard()
        {
            var board = new Board();

            board.SetPiece(new Square(0, 0), new Piece(PieceType.Rook, PieceColor.White));
            board.SetPiece(new Square(1, 0), new Piece(PieceType.Knight, PieceColor.White));
            board.SetPiece(new Square(2, 0), new Piece(PieceType.Bishop, PieceColor.White));
            board.SetPiece(new Square(3, 0), new Piece(PieceType.Queen, PieceColor.White));
            board.SetPiece(new Square(4, 0), new Piece(PieceType.King, PieceColor.White));
            board.SetPiece(new Square(5, 0), new Piece(PieceType.Bishop, PieceColor.White));
            board.SetPiece(new Square(6, 0), new Piece(PieceType.Knight, PieceColor.White));
            board.SetPiece(new Square(7, 0), new Piece(PieceType.Rook, PieceColor.White));
            for (int f = 0; f < Board.Size; f++)
            {
                board.SetPiece(new Square(f, 1), new Piece(PieceType.Pawn, PieceColor.White));
            }

            board.SetPiece(new Square(0, 7), new Piece(PieceType.Rook, PieceColor.Black));
            board.SetPiece(new Square(1, 7), new Piece(PieceType.Knight, PieceColor.Black));
            board.SetPiece(new Square(2, 7), new Piece(PieceType.Bishop, PieceColor.Black));
            board.SetPiece(new Square(3, 7), new Piece(PieceType.Queen, PieceColor.Black));
            board.SetPiece(new Square(4, 7), new Piece(PieceType.King, PieceColor.Black));
            board.SetPiece(new Square(5, 7), new Piece(PieceType.Bishop, PieceColor.Black));
            board.SetPiece(new Square(6, 7), new Piece(PieceType.Knight, PieceColor.Black));
            board.SetPiece(new Square(7, 7), new Piece(PieceType.Rook, PieceColor.Black));
            for (int f = 0; f < Board.Size; f++)
            {
                board.SetPiece(new Square(f, 6), new Piece(PieceType.Pawn, PieceColor.Black));
            }

            return board;
        }

        private void UpdateStatus()
        {
            bool inCheck = AttackDetector.IsInCheck(_board, SideToMove);
            bool hasMoves = LegalMoveGenerator.GenerateMovesForColor(_board, SideToMove).Count > 0;

            if (inCheck && !hasMoves)
            {
                Status = MatchStatus.Checkmate;
            }
            else if (!inCheck && !hasMoves)
            {
                Status = MatchStatus.Stalemate;
            }
            else if (inCheck)
            {
                Status = MatchStatus.Check;
            }
            else
            {
                Status = MatchStatus.InProgress;
            }
        }

        public ChessMatch(Board initialBoard = null, PieceColor startingSide = PieceColor.White)
        {
            _board = initialBoard is null ? CreateEmptyOrDefaultBoard() : initialBoard.Clone();
            SideToMove = startingSide;
            UpdateStatus();
        }

        public List<Move> GetLegalMoves(Square origin)
        {
            if (!_board.Contains(origin))
            {
                throw new ArgumentOutOfRangeException(nameof(origin),
                $"Square {origin} is outside the board bounds");
            }

            Piece? piece = _board.GetPiece(origin);
            if (!piece.HasValue || piece.Value.Color != SideToMove)
            {
                return new List<Move>(0);
            }

            return LegalMoveGenerator.GenerateMoves(_board, origin);
        }

        public bool TryMakeMove(Move move)
        {
            if (Status == MatchStatus.Checkmate || Status == MatchStatus.Stalemate)
            {
                return false;
            }

            if (!_board.Contains(move.From) || !_board.Contains(move.To))
            {
                return false;
            }

            Piece? movingPiece = _board.GetPiece(move.From);
            if (!movingPiece.HasValue || movingPiece.Value.Color != SideToMove)
            {
                return false;
            }

            List<Move> legalMoves = LegalMoveGenerator.GenerateMoves(_board, move.From);
            if (!legalMoves.Contains(move))
            {
                return false;
            }

            _board.MovePiece(move.From, move.To);

            if (move.IsPromotion && move.Promotion.HasValue)
            {
                _board.SetPiece(move.To, new Piece(move.Promotion.Value, SideToMove));
            }

            _moveHistory.Add(move);
            SideToMove = SideToMove.Opposite();
            UpdateStatus();

            return true;
        }
    }
}