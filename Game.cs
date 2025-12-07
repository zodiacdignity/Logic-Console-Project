public class Game
{
    private Player player;
    private Enemy enemy;
    public void Start()
    {
        player = new Player("Vintrex");
        enemy = new Enemy("Goblin", 30, 5, 2);

        BattleSystem Battle = new BattleSystem(player, enemy);
        Battle.Run();
    }
}