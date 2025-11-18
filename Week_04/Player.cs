
namespace Week_04
{
    internal class Player
    {
        
        public string playerName;
        public int level;
        public int health;

        // Default constructor to print a message
        public Player()
        {
            Console.WriteLine(" Default constructor has been called");
        }

        // Parameterized constructor: sets all instance fields
        public Player(string playerName, int level, int health)
        {
            this.playerName = playerName;
            this.level = level;
            this.health = health;
        }
    }
}
