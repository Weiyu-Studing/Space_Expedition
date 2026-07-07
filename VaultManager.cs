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

        public static void StartArchiveSystem()
        {
            int totalRelicCount;
            Relic[] archiveStorage = LoadArchiveData("galactic_vault.txt", out totalRelicCount);
            

            bool systemLoopActive = true;
            while (systemLoopActive)
            {
                PrintOperationMenu();
                string userSelect = Console.ReadLine()?.Trim() ?? "";

                switch (userSelect)
                {
                    case "1":
                        
                        break;
                    case "2":
                        
                        break;
                    case "3":
                        
                        break;
                    case "4":
                        
                        Console.WriteLine("All relic records saved successfully.");
                        systemLoopActive = false;
                        break;
                    default:
                        Console.WriteLine("Wrong input, only numbers 1 to 4 are acceptable.");
                        break;
                }
            }
        }

        // Read the archive file and return the stored array and the number of valid items.
        // galactic_vault.txt path is: Space_Expedition\bin\Debug\net8.0\galactic_vault.txt
        private static Relic[] LoadArchiveData(string targetPath, out int recordCount)
        {
            recordCount = 0;
            try
            {
                if (!File.Exists(targetPath))
                {
                    Console.WriteLine($"Warning: File {targetPath} cannot be found in directory.");
                    return new Relic[0];
                }

                string[] allTextRows = File.ReadAllLines(targetPath);
                Relic[] tempDataPool = new Relic[allTextRows.Length];

                for (int lineIdx = 0; lineIdx < allTextRows.Length; lineIdx++)
                {
                    string singleRow = allTextRows[lineIdx].Trim();
                    if (string.IsNullOrWhiteSpace(singleRow))
                        continue;

                    string[] splitFields = singleRow.Split(new char[] { ',' }, 5, StringSplitOptions.None);
                    if (splitFields.Length < 5)
                    {
                        Console.WriteLine($"Skip line {lineIdx + 1}: insufficient data columns");
                        continue;
                    }

                    Relic newRelic = new Relic();
                    newRelic.RawEncode = splitFields[0].Trim();
                    newRelic.OriginWorld = splitFields[1].Trim();
                    newRelic.FoundCycle = splitFields[2].Trim();
                    newRelic.StorageZone = splitFields[3].Trim();
                    newRelic.FeatureInfo = splitFields[4].Trim();

                    tempDataPool[recordCount] = newRelic;
                    recordCount++;
                }
                return tempDataPool;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("File read failed: permission denied");
            }
            catch (IOException ioErr)
            {
                Console.WriteLine($"File IO error: {ioErr.Message}");
            }
            catch (Exception err)
            {
                Console.WriteLine($"Data parse error: {err.Message}");
            }
            return new Relic[0];
        }

    }
}