using System;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

// [DefaultExecutionOrder(-99)]
public class BotsHandler : MonoBehaviour // ts a circular dep lololol (cant be bothered to recode)
{
    public static BotsHandler instance {get; private set;}

    [SerializeField]
    private TilemapHandler tileMap_Handler;
    private List<Bot> bots;

    [SerializeField]
    private static BotChance defaultChanceSet = new BotChance(8, 8, 8);

    private bool initialized = false;

    [SerializeField]
    private bool canBotMove = true;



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
        if (!canBotMove) return;
        if (bots == null || tileMap_Handler == null) return;

        foreach (Bot bot in bots)
        {
            List<Vector3Int> availableCells = new List<Vector3Int>();

            //organized
            List<Vector3Int> onAdjPlayer = new List<Vector3Int>();
            List<Vector3Int> onBot = new List<Vector3Int>();
            List<Vector3Int> otherCells = new List<Vector3Int>();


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

            Vector3Int playerPos = instance.tileMap_Handler.Player1Pos;
            Vector3Int botPos = bot.BotPos;
            
            bool isTargetPlayerAvaliable = false;

            foreach (Vector3Int cell in availableCells)
            {
                if (cell == playerPos)
                {
                    isTargetPlayerAvaliable = true;
                    continue;
                }
                bool nearPlayer = Mathf.Abs(cell.x - playerPos.x) <= 1 && Mathf.Abs(cell.y - playerPos.y) <= 1;
            
                bool nearBot = Mathf.Abs(cell.x - botPos.x) <= 1 && Mathf.Abs(cell.y - botPos.y) <= 1;
            
                if (nearPlayer) onAdjPlayer.Add(cell);
                else if (nearBot) onBot.Add(cell);
                else otherCells.Add(cell);
            }

            if (isTargetPlayerAvaliable && UnityEngine.Random.Range(0, defaultChanceSet.TargetPlayer_TakeChance_denom) == 0)
            {
                bool s = tileMap_Handler.claimBotTile(playerPos, bot.identifer);
                if (s) 
                {
                    bot.ownedTiles.Add(playerPos);
                    continue;
                };
            }

            if (onAdjPlayer.Count > 0 && UnityEngine.Random.Range(0, defaultChanceSet.TargetPlayerAdjacentTile_TakeChance_denom) == 0)
            {
                Vector3Int cellToTake = onAdjPlayer[UnityEngine.Random.Range(0, onAdjPlayer.Count)];
                bool s = tileMap_Handler.claimBotTile(cellToTake, bot.identifer);
                if (s) 
                {
                    bot.ownedTiles.Add(cellToTake);
                    continue;
                };
            }

            if (onBot.Count > 0 && UnityEngine.Random.Range(0, defaultChanceSet.BotAdjacentDefence_TakeChance_denom) == 0)
            {
                Vector3Int cellToTake = onBot[UnityEngine.Random.Range(0, onBot.Count)];
                bool s = tileMap_Handler.claimBotTile(cellToTake, bot.identifer);
                if (s) 
                {
                    bot.ownedTiles.Add(cellToTake);
                    continue;
                };
            }
            
            if (otherCells.Count > 0) {
                Vector3Int cellToTake =otherCells[UnityEngine.Random.Range(0, otherCells.Count)];
                bool s = tileMap_Handler.claimBotTile(cellToTake, bot.identifer);
                if (s) 
                {
                    bot.ownedTiles.Add(cellToTake);
                    continue;
                };
            }


            Vector3Int chosenCell = availableCells[UnityEngine.Random.Range(0, availableCells.Count)];

            if (tileMap_Handler.claimBotTile(chosenCell, bot.identifer)) // marked for needed modification (was also done)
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

        if (instance.bots.Count == 0)
        {
            instance.handleWinScreen();
        }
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

    [Serializable]
    public struct BotChance
    {
        public int TargetPlayer_TakeChance_denom;
        public int TargetPlayerAdjacentTile_TakeChance_denom;
        public int BotAdjacentDefence_TakeChance_denom;

        public BotChance(int playerTake, int playerAdjTake, int defTake)
        {
            TargetPlayer_TakeChance_denom = playerTake;
            TargetPlayerAdjacentTile_TakeChance_denom = playerAdjTake;
            BotAdjacentDefence_TakeChance_denom = defTake;
        }
    } 






    



    [SerializeField]
    private GameObject _winScreen;
    [SerializeField]
    private GameObject _wintext_you;
    [SerializeField]
    private GameObject _wintext_win;
    [SerializeField]
    private Image _win_bg;
    [SerializeField]
    private GameObject _winrestart;

    [SerializeField]
    private Vector3 _wintext_youFinalPos;
    [SerializeField]
    private Vector3 _wintext_winFinalPos;
    [SerializeField]
    private Vector3 _winrestart_finalpos;

    private bool _hasWon = false;
    public bool hasWon => _hasWon;


    public void handleWinScreen()
    {
        _hasWon = true;

        _wintext_you.transform.localPosition = new Vector3(-1, -50, 0);
        _wintext_win.transform.localPosition = new Vector3(1, -50, 0);
        _winrestart.transform.localPosition = new Vector3(0, -50, 0);

        float timeTotarget = 1.5f;

        Color bgColor = _win_bg.color;
        bgColor.a = 0f;
        _win_bg.color = bgColor;

        _winScreen.SetActive(true);

        DTweenLib.NewTween(
            1f,
            2f,
            () => _win_bg.color.a,
            v =>
            {
                Color cur = _win_bg.color;
                cur.a = v;
                _win_bg.color = cur;
            },
            DTweenLib.Tweentype.EXPONENTIAL
        );

        DTweenLib.NewTween(
            _wintext_youFinalPos,
            timeTotarget,
            () => _wintext_you.transform.localPosition,
            v => _wintext_you.transform.localPosition = v,
            DTweenLib.Tweentype.EXPONENTIAL
        );


        DTweenLib.NewTween(
            _wintext_winFinalPos,
            timeTotarget,
            () => _wintext_win.transform.localPosition,
            v => _wintext_win.transform.localPosition = v,
            DTweenLib.Tweentype.EXPONENTIAL
        );

        DTweenLib.NewTween(
            _winrestart_finalpos,
            timeTotarget,
            () => _winrestart.transform.localPosition,
            v => _winrestart.transform.localPosition = v,
            DTweenLib.Tweentype.EXPONENTIAL
        );

        Scheduler.current.ExecuteLater(Bop, 2f);
    }

    
    private void Bop()
    {
        BopinObject(_wintext_you, _wintext_youFinalPos, 2f);
        BopinObject(_wintext_win, _wintext_winFinalPos, 2f);
        BopinObject(_winrestart, _winrestart_finalpos, 2f);

        Scheduler.current.ExecuteLater(Bop, 0.8f);
    }

    private void BopinObject(GameObject obj, Vector3 originalPos, float amount)
    {
        Vector3 bopPos = originalPos + new Vector3(0f, amount, 0f);

        DTweenLib.NewTween(
            bopPos,
            0.4f,
            () => obj.transform.localPosition,
            v => obj.transform.localPosition = v,
            DTweenLib.Tweentype.EXPONENTIAL
        );

        Scheduler.current.ExecuteLater(() =>
        {
            DTweenLib.NewTween(
                originalPos,
                0.4f,
                () => obj.transform.localPosition,
                v => obj.transform.localPosition = v,
                DTweenLib.Tweentype.EXPONENTIAL
            );
        }, 0.4f);
    }

}


