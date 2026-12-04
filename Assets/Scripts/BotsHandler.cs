using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// [DefaultExecutionOrder(-99)]
public class BotsHandler : MonoBehaviour // ts a circular dep lololol (cant be bothered to recode)
{
    public static BotsHandler instance {get; private set;}

    [SerializeField]
    private TilemapHandler tileMap_Handler;
    private List<Bot> bots;

    private bool initialized = false;

    public void Init(Dictionary<Player_Identifier, Vector3Int> spawnPos)
    {
        if (initialized) return;
        bots = new List<Bot>();
    
        foreach (KeyValuePair<Player_Identifier, Vector3Int> entry in spawnPos)
        {
            if (entry.Key == Player_Identifier.Player1) continue;
            Bot newBot = new Bot(entry.Value, entry.Key);
            bots.Add(newBot);
        }
        tileMap_Handler = gameObject.GetComponent<TilemapHandler>();
        initialized = true;
    }

    void Awake()
    {
        instance = this;
    }

    public void botsTurn()
    {
        if (bots == null || tileMap_Handler == null) return;

        foreach (Bot bot in bots)
        {
            List<Vector3Int> availableCells = new List<Vector3Int>();

            foreach (Vector3Int ownedCell in bot.ownedTiles)
            {
                Vector3Int[] directions =
                {
                    Vector3Int.up,
                    Vector3Int.down,
                    Vector3Int.left,
                    Vector3Int.right
                };

                foreach (Vector3Int direction in directions)
                {
                    Vector3Int targetCell = ownedCell + direction;

                    if (!availableCells.Contains(targetCell) &&
                        tileMap_Handler.canBotClaim(targetCell, bot.identifer)) // marked for needed modification (donezo)
                    {
                        availableCells.Add(targetCell);
                    }
                }
            }

            if (availableCells.Count == 0) continue;

            Vector3Int chosenCell = availableCells[Random.Range(0, availableCells.Count)];

            if (tileMap_Handler.claimBotTile(chosenCell, bot.identifer)) // marked for needed modification
            {
                bot.ownedTiles.Add(chosenCell);
            }
        } 
    }

    public void ReclaimBotTile(Vector3Int cell, Player_Identifier id)
    {
        if (bots == null) return;

        foreach (Bot tester in bots)
        {
            if (tester.identifer == id)
            {
                tester.ownedTiles.Remove(cell);
            }
        }
    }

    public bool isBotAlive(Player_Identifier id)
    {
        bool isalive = false;

        foreach (Bot botter in bots)
        {
            if (botter.identifer == id)
            {
                isalive = true;
                break;
            }
        }

        return isalive;
    }
    
    public static float getBotCostMultiplierByCell(Vector3Int cell)
    {
        Bot botinquestion = getBotByCell(cell);

        if (botinquestion == null)
        {
            return -1f;
        }

        return botinquestion.captureCostMultiplier;
    }

    public static void setIsBotDamagedByCell(Vector3Int cell)
    {
        Bot thebot = getBotByCell(cell);

        if (thebot == null) return;

        thebot.isDamaged = true;
        thebot.captureCostMultiplier = 0.5f;
    }

    public static bool isBotPos(Vector3Int cell)
    {
        if (instance.bots == null) return false;
        foreach (Bot bot in instance.bots)
        {
            if (bot.BotPos == cell) return true;
        }
        return false;
    }

    public static void deleteBot(Vector3Int cell)
    {
        Bot bottodelete = getBotByCell(cell);
        instance.tileMap_Handler.deleteCharacterTile(cell);
        instance.bots.Remove(bottodelete);
    }

    private static Bot getBotByCell(Vector3Int cell)
    {
        foreach (Bot bot in instance.bots)
        {
            if (bot.BotPos == cell)
            return bot;
        }

        return null;
    }

    public static float getBotCaptureCostMultiplierByCell(Vector3Int cell)
    {
        Bot botincell = getBotByCell(cell);

        if (botincell == null) return -1;

        return botincell.captureCostMultiplier;
    }

    // public static bool isBotInCell(Vector3Int cell)
    // {
    //     Bot botincell = getBotByCell(cell);

    //     if (botincell == null) return false;

    //     return true;
    // }

    public static void setBotIsDamagedByCell(Vector3Int cell, float newCaptureCostMultiplier)
    {
        Bot botincell = getBotByCell(cell);

        if (botincell == null) return;

        botincell.isDamaged = true;
        botincell.captureCostMultiplier = newCaptureCostMultiplier;
    }

    private class Bot
    {
        private Vector3Int _BotPos;
        public Vector3Int BotPos => _BotPos;
        private List<Vector3Int> _ownedTiles;
        public List<Vector3Int> ownedTiles => _ownedTiles;
        private Player_Identifier _identifer;
        public Player_Identifier identifer => _identifer;
        public float captureCostMultiplier = 1;
        public bool isDamaged = false;
        public bool hasActedToDamage = false;

        public Bot(Vector3Int SpawnPos, Player_Identifier Botidentifier)
        {
            _BotPos = SpawnPos;
            _ownedTiles = new List<Vector3Int>()
            {
                SpawnPos
            };
            _identifer = Botidentifier;
        }

        public void ChangeBotPos(Vector3Int newPos)
        {
            _BotPos = newPos;
        }
    }

}
