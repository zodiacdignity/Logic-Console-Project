public class BattleSystem
{
    private readonly Player _player;
    private readonly Enemy _enemy;

    public BattleSystem(Player player , Enemy enemy)
    {
        _player = player;
        _enemy = enemy;
    }
    public void Run()
    {
        while(_player.HP > 0 && _enemy.HP > 0)
        {
            Console.WriteLine($"{_player.Name} HP: {_player.HP} | {_enemy.Name} HP: {_enemy.HP}");
            Console.WriteLine("1, Attack 2, Defend 3. Potion");
            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
                Attack();
            else if (choice == "2")
                Defend();

            EnemyTurn();
        }
    }
    private void Attack()
    {
        int dmg = _player.Attack;
        _enemy.HP = _player.Attack;
        Console.WriteLine($"You hit {_enemy.Name} for {dmg}!");
    }

    private void Defend()
    {
        Console.WriteLine("You defend, reducing damage next turn.");
    }

    private void EnemyTurn()
    {
        int dmg = _enemy.Attack;
        _player.HP -= dmg;
        Console.WriteLine($"{_enemy.Name} hits you for {dmg}!");
    }
}
