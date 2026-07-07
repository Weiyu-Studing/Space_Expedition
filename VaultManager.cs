namespace Space_Expedition
{
    internal class GalacticArchive
    {

        private static readonly char[] BaseLetters =
        {
            'A','B','C','D','E','F','G','H','I','J','K','L','M',
            'N','O','P','Q','R','S','T','U','V','W','X','Y','Z'
        };

        private static readonly char[] ShiftLetters =
        {
            'H','Z','A','U','Y','E','K','G','O','T','I','R','J',
            'V','W','N','M','F','Q','S','D','B','X','L','C','P'
        };

        // Main menu
        private static void PrintOperationMenu()
        {
            Console.WriteLine("\n========= INTERSTELLAR ARCHIVE CONTROL PANEL =========");
            Console.WriteLine("[1] Import New Discovered Relic");
            Console.WriteLine("[2] Display Full Sorted Archive List");
            Console.WriteLine("[3] Locate Relic By Decoded Name");
            Console.WriteLine("[4] Write Data To Summary & Close Program");
            Console.Write("Enter the Number of Your Choise : ");
        }

    }
}