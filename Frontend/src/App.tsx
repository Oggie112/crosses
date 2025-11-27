import { useState, useEffect } from "react";
import { WinnerModal } from "./winnerModal";

function App() {
  function newGame(): void {
    fetch("http://localhost:5114/api", { method: "POST" })
      .then((res) => res.json())
      .then((data) => {
        setGame(data);
        console.log(data);
      });
    setWinner("");
  }

  const [game, setGame] = useState({
    board: [
      [" ", " ", " "],
      [" ", " ", " "],
      [" ", " ", " "],
    ],
    id: "",
    playerTurn: "",
    turnNumber: 0,
    winner: null,
  });

  const [winner, setWinner] = useState("");

  useEffect(() => {
    newGame();
  }, []);

  function handleMove(row: number, col: number) {
    fetch(`http://localhost:5114/api/${game.id}/move `, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ row, col, player: game.playerTurn }),
    })
      .then((res) => res.json())
      .then((data) => {
        setGame(data);
        setWinner(data.winner);
        console.log(data);
      });
  }

  return (
    <div className="container">
      <h1>Game</h1>
      <div className="board">
        {game.board.flat().map((cell, idx) => {
          const row = Math.floor(idx / 3);
          const col = idx % 3;
          return (
            <div
              key={idx}
              className="cell"
              onClick={() => handleMove(row, col)}
            >
              {cell}
            </div>
          );
        })}
      </div>
      {winner && (<WinnerModal winner={winner} onClose={newGame} />)}
    </div>
  );
}

export default App;
