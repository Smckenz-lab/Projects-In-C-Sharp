using System.ComponentModel.Design;
using System.Security.Cryptography.X509Certificates;

namespace S.McKenzie_Finalexam
{
    internal class Program
    {
        // Movement is set up to be, how you can move within each room. Moving down = take you out of room.
        public static Movement[] MovementArray =
   {
            new Movement(1,2,3,-1),//This is the entrance
            new Movement(-1,2,3,4),//This is the Caf.
            new Movement(1,2,3,4),//This is the Auditurium
            new Movement(-1,2,3,4),//This is the D hallway
            new Movement(1,2,3,-1),//This is the Gym
            new Movement(-1,2,3,4),//This is the Gym closet
            new Movement(1,2,3,4),//This is Outside
            new Movement(-1,2,3,4),// This is U hallway
            new Movement(-1,-2,3,4), //This is Bathroom
            new Movement(1,2,3,4), //This is the Library
            new Movement(-1,2,3,4), //This is the art room
            new Movement(-1,2,3,4), // This is the comp. room
            new Movement(1,2,3,4), //This is class.1
            new Movement(1,2,3,4), //This is class.2
            new Movement(1,2,3,4), //This is the music room

        };

        public static int playerpos = 0;
        public static string input = "";

        static void Main(string[] args)
        {
            string talk = "yes";
            string name = "";
            bool alive =true;
            string input = "";

          

            Console.WriteLine("Welcome to MY BIZZAR ROMANCE!");
            Console.WriteLine("I know the title looks cute and all but...");
            Console.WriteLine("DON'T LET IT FOOL YOU!");
            Console.WriteLine("THIS GAME IS WILL DRIVE YOU INSANE!");
            Console.WriteLine("It is NOT FOR THE WEAK AND UNWORTHY!");
            Console.WriteLine("But if you think your heart is up for the task then...so be it.");
            Console.WriteLine("What is your name, love?");
            input= Console.ReadLine();

            if (name == "");
            {
                Console.WriteLine("Great! Now go off! And follow your heart on this ultimate LOVE JOURNY!");
                Console.WriteLine("Win the love life you seek!");
                Console.WriteLine("You have now spawned inside of highschool! You are in the Entrance! The big glass doors to the school are behind you and infront of you is a short hallway.");
                Console.WriteLine("To your rigth is the cafeteria and the Auditurium. The Gym is on your left.");
                Console.WriteLine("To move: type up,down,left, or right!");
                Console.WriteLine("Choose an option");
            }

            while(input != "Quit")
            {
                Console.WriteLine("You are in" +playerpos);
                Playermoves();
            }
            Console.WriteLine("Choose an option");

            



            while (input != "7")
            {
                Console.WriteLine("1.Talk about crush");
                Console.WriteLine("2.Travel");
                Console.WriteLine("3.I need a little help getting close to my crush");
                Console.WriteLine("4.Give gifts to my crush");
                Console.WriteLine("5.Battle for crushes affection!");
                Console.WriteLine("6.exit menu");
                Console.WriteLine("7. close game");

                input = Console.ReadLine();

                if (input == "1")
                {
                    Console.WriteLine("Your crush is amazing, super handsom, and cool! They are the love and light of your life!");
                    Console.WriteLine("No one in the world is better than them! They're super smart and good at math! You can always find them in classroom 1!");
                    Console.WriteLine("But thats not all! Because when they aren't buys kissing other people...I mean studying...");
                    Console.WriteLine("You can also find them painting away in the Art room or serenading someone else...I mean...");
                    Console.WriteLine("...playing the piano in the Music room!");
                    Console.WriteLine("Travel to the second floor to meet your crush! (Why does the player like them again?)");
                }
                else if (input == "2")
                {
                    Console.WriteLine("Sure! You are now in the entrance, where would you like to go?");
                    Console.WriteLine("DOWNSTARS:");
                    Console.WriteLine("Entrance");
                    Console.WriteLine("Cafeteria");
                    Console.WriteLine("Auditurium");
                    Console.WriteLine("Downstairs hallway");
                    Console.WriteLine("Gym");
                    Console.WriteLine("Gym closet");
                    Console.WriteLine("Outside");
                    Console.WriteLine("UPSTAIRS:");
                    Console.WriteLine("Upstairs hallway");
                    Console.WriteLine("Bathroom");
                    Console.WriteLine("library");
                    Console.WriteLine("Art room");
                    Console.WriteLine("Computer room");
                    Console.WriteLine("Classroom 1");
                    Console.WriteLine("Classroom 2");
                    Console.WriteLine("Music room");

                    input = Console.ReadLine();
                }
                else if (input == "3")
                {
                    Console.WriteLine("You can find love letters and flowers all around school to help fuel your crushes love for you!");
                    Console.WriteLine("You can also find potions to help you take down your enemies in the battle of love!");
                    Console.WriteLine("As well as candy to help fuel  your health and strenght!");
                    Console.WriteLine("Try talking to your crushes super hot and kind bestfriend for help as well!");
                    Console.WriteLine("You can usually find them in the Gym, Computer room, or the Library!");
                }
                else if (input == "5")
                {
                    Console.WriteLine("Don't let them steal your crush away!");
                    Console.WriteLine("Use A to block attacks and D to fire attacks!");
                    Console.WriteLine("OH! Looks like they're attacking!");

                    input = Console.ReadLine();
                }

                if (input == "A") 
                { 
                Console.WriteLine("You blocked their attack! HA! WATCH OUT!");
                    Console.WriteLine("Another attack!");
                    input = Console.ReadLine();
                    Console.WriteLine("You stopped it! Great! What now?!");
                    input = Console.ReadLine();
                }
                else if (input =="D") 
                { 
                  Console.WriteLine("What attack would you like?");
                }
                else if (input == "6")
                {
                    Console.WriteLine("Closing menu...");
                }
                else if (input == "7")
                {
                 Console.WriteLine("Don't give up on true love...exiting game");
                }

                static void Playermoves();
                {
                    Console.WriteLine("To move, type up,down,left, or right!");
                    input = Console.ReadLine().ToUpper();
                }
                if (input == "up")
                {
                    if (MovementArray[playerpos].up >= 0)
                    {
                        playerpos = MovementArray[playerpos].up;
                    }
                    else
                    {
                        Console.WriteLine("You can't go that way.");
                    }

                }
                else if (input == "down")
                {
                    if (input == "down")
                    {
                        if (MovementArray[playerpos].down >= 0)
                        {
                            playerpos = MovementArray[playerpos].down;
                        }
                        else
                        {
                            Console.WriteLine("You can't go that way.");
                        }
                    }

                }
                else if (input == "left")
                {
                    if (MovementArray[playerpos].left >= 0)
                    {
                        playerpos = MovementArray[playerpos].left;
                    }
                    else
                    {
                        Console.WriteLine("You can't go that way.");
                    }
                }
                else if (input == "right")
                {
                    if (input == "right")
                    {
                        if (MovementArray[playerpos].right >= 0)
                        {
                            playerpos = MovementArray[playerpos].right;
                        }
                        else
                        {
                            Console.WriteLine("You can't go that way.");
                        }
                    }

                }



                if (input == "Entrance")
                {
                    Console.WriteLine("You are now in the Entrance. The big glass doors to the school are behind you and infront of you is a short hallway.");
                    Console.WriteLine("Seems like there is some notes and flowers. Walk up to find them!");
                }
                else if (input == "Cafeteria")
                {
                    Console.WriteLine("You are now in the Cafeteria. There are three lunch tables to your left, big windows in front of you, and the lunch line is to your right.");
                    Console.WriteLine("Looks like there are some note and candies in this area!");
                    Console.WriteLine("Walk up and to the left to find them!");
                }
                else if (input == "Auditurium")
                {
                    Console.WriteLine("You are now in the Auditurium! There are rows of seats to your right and left with a huge stage in the front of the room.");
                    Console.WriteLine("Mhmm, some candy is nearby, travel up and to the right to claim it!");
                }
                else if (input == "Downstairs hallway")
                {
                    Console.WriteLine("You are now in the Downstairs hallway! The Entrance is behind you, the Cafeteria and Auditurium are to your left.");
                    Console.WriteLine("The Gym is to your right.");
                    Console.WriteLine("i think there's some candy at the end of the hall!");
                }
                else if (input == "Gym")
                {
                    Console.WriteLine("You are now in the Gym!basketball hoops are at the top and bottom of the gym. A small closet is in the top left.");
                    Console.WriteLine("Looks like our crushes bestfriend is in here practicing volleyball! Look at him go! He's super cool and awesome!");
                    Console.WriteLine("Maybe you could talk to him for some help!");
                }
                else if (input =="Gym closet") 
                { 
                Console.WriteLine("There's not much here...but it seems like a good makeout spot, hehe! There's a few peices of equipment here and there.");
                    Console.WriteLine("Ooo! Looks like there's a note here to your right!");
                }
                else if (input =="Outside")
                {
                    Console.WriteLine("You are now Outside! The day isn't done, so I'm afraid you can't go home just yet!");
                    Console.WriteLine("The sun is great though! A small bench is to your left. And there's some potions and flowers to your left!");
                    Console.WriteLine("Uh oh! Looks like your crushes horrable situationship is here! You have to take them down to ensure your love!");
                }
                else if(input == "Upstairs hallway")
                {
                    Console.WriteLine("You are now in the Upstairs hallway!");
                    Console.WriteLine("OMG! Who is that creep hiding behind that plant?! Wait...that  looks like your crushes stalker!");
                    Console.WriteLine("You can fight them right here to defend your crushes honor!");
                    Console.WriteLine("Or try taveling around and see what you can find!");
                }
                else if (input == "Bathroom")
                {
                    Console.WriteLine("You are now in the Bathroom! White stalls are on your right and matching sinks are to your left.");
                    Console.WriteLine("Oooo! There's a potion here but...");
                    Console.WriteLine("Your crushes crazy ex-partner is blocking the path to get to it!");
                    Console.WriteLine("Do you see it? It's behind them and to the right! What to do? ");
                    Console.WriteLine("Be careful, they're a pretty strong foe, but if you think you can take them...LET THEM HAVE IT!");
                }
                else if (input == "library")
                {
                    Console.WriteLine("You are now in the Library! Rows of books are on your right and left side with a few tables on either side.");
                    Console.WriteLine("Aww! Your crushes hot best friend fell asleep while reading. How cute and charming!");
                    Console.WriteLine("Maybe you could talk to him for some help!");
                    Console.WriteLine("There also seems to be some flowers here to the left! Those will help fuel your crushes love for you!");
                }
                else if (input == "Art room")
                {
                    Console.WriteLine("you are now in the Art room! Easel's are set up in a circle around the room, all facing a bowl of fruit.");
                    Console.WriteLine("OMG! You're crush is here! Look at him painting! So beautiful and so dreamy!");
                    Console.WriteLine("Could he be painting a picure of you or...oh...it looks like he's painting a picture of his ex...");
                    Console.WriteLine("...um...I'm sure it's not what you think! You should go talk to him!");
                }
                else if (input == "Computer room")
                {
                    Console.WriteLine("You are now in the Computer room! Long desk of computers are on your right and left.");
                    Console.WriteLine("Oh boy! Your crushes best friend is here! Looks like he's helping a student study!");
                    Console.WriteLine("He's always been so kind and sweet to others! Such a wonderful person!");
                    Console.WriteLine("Maybe you could talk to him for some help!");
                    Console.WriteLine("Oh and there's a potion behind you! Collect it ti help you in the battle of love!");
                }
                else if (input == "Classroom 1")
                {
                    Console.WriteLine("You are now in Classroom 1! Tan desk are alined in neat rows to your left. A whiteboard for teaching is on your right.There are a few notebooks here and there.");
                    Console.WriteLine("EEK! Who was that girl that your crush was just kissing?! She ran out of the room so quickly!");
                    Console.WriteLine("Perhaps too quickly...maybe it was a imagination! It's quite hot today,the heat must be making you see things!");
                    Console.WriteLine("..um...I'm sure it's not what you think! You should go talk to him!");
                    Console.WriteLine("There's a note here! It's the first love letter you've ever written! It's on your desk to the left!");
                }
                else if (input =="Classroom 2")
                {
                    Console.WriteLine("You are now in Classroom 2! Tan desk are alined in neat rows to your left. A whiteboard for teaching is on your right.There are a few notebooks here and there.");
                    Console.WriteLine("Potion detected! It's on your right!Collect potions to help you in the battle of LOVE!");
                }
                else if(input =="Music room")
                {
                    Console.WriteLine("You are now in the Music room! All string instruments are lined up neatly in the back of the room. Wind instruments are on your left.");
                    Console.WriteLine("And a beautiful grand piano is in the center of the room. Sheet music is stack up on a table to your right.");
                    Console.WriteLine("OH MY GOSH! Looks like your crush is serenading his situationship!");
                    Console.WriteLine("No it can't be...(His situationship walks passed you, giving you a dubious smirk.)");
                    Console.WriteLine("..um...I'm sure it's not what you think! You should go talk to him!");
                    Console.WriteLine("There's some flowers here! Collect them and give them to your crush to help win their heart!");
                }
            }
        }   
        
    }
}
