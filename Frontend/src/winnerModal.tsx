export function WinnerModal({ winner, onClose }: {winner : string, onClose: () => void}) {
  return (
    <div 
      className="fixed inset-0 bg-black/60 flex justify-center items-center"
      onClick={onClose}
    >
      <div 
        className="bg-white rounded-xl p-6 shadow-xl"
        onClick={(e) => e.stopPropagation()}
      >
        <h2 className="text-2xl font-bold mb-4">
          { winner == 'X' || winner === 'O' ?
          `${winner} wins! 🎉` :
            "You're both losers! 🎉"
          }
        </h2>

        <button 
          className="px-4 py-2 bg-blue-600 text-white rounded"
          onClick={onClose}
        >
          Play Again
        </button>
      </div>
    </div>
  );
}