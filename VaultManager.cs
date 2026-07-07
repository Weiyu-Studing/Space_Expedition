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
            SortRelicCollection(archiveStorage, totalRelicCount);

            bool systemLoopActive = true;
            while (systemLoopActive)
            {
                PrintOperationMenu();
                string userSelect = Console.ReadLine()?.Trim() ?? "";

                switch (userSelect)
                {
                    case "1":
                        ImportSingleRelic(ref archiveStorage, ref totalRelicCount);
                        break;
                    case "2":
                        ShowAllStoredRelics(archiveStorage, totalRelicCount);
                        break;
                    case "3":
                        SearchRelicByClearName(archiveStorage, totalRelicCount);
                        break;
                    case "4":
                        ExportArchiveData("expedition_summary.txt", archiveStorage, totalRelicCount);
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
                    newRelic.ClearName = ResolveFullEncodedString(newRelic.RawEncode);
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

        // Recursively parse the complete encoded string
        private static string ResolveFullEncodedString(string encodedText)
        {
            string finalText = "";
            string[] charBlocks = encodedText.Split('|');

            foreach (string block in charBlocks)
            {
                string cleanBlock = block.Trim();
                if (cleanBlock.Length < 2)
                    continue;

                char baseChar = cleanBlock[0];
                bool parseSuccess = int.TryParse(cleanBlock.Substring(1), out int depth);
                if (!parseSuccess)
                    continue;

                finalText += DecodeSingleLayerChar(baseChar, depth);
            }
            return finalText;
        }

        // Recursivedecoding main logic
        private static char DecodeSingleLayerChar(char inputChar, int currentDepth)
        {
            // Mirroring the letters: A<->Z
            if (currentDepth == 1)
            {
                int charPos = Array.IndexOf(BaseLetters, inputChar);
                return BaseLetters[25 - charPos];
            }

            int basePosition = Array.IndexOf(BaseLetters, inputChar);
            char shiftedChar = ShiftLetters[basePosition];
            return DecodeSingleLayerChar(shiftedChar, currentDepth - 1);
        }

        // Insertion sort: Sort the artifact array in ascending order according to the decoded names.
        private static void SortRelicCollection(Relic[] relicList, int totalAmount)
        {
            for (int i = 1; i < totalAmount; i++)
            {
                Relic tempItem = relicList[i];
                int compareIndex = i - 1;

                while (compareIndex >= 0 && string.Compare(relicList[compareIndex].ClearName, tempItem.ClearName) > 0)
                {
                    relicList[compareIndex + 1] = relicList[compareIndex];
                    compareIndex--;
                }
                relicList[compareIndex + 1] = tempItem;
            }
        }

        // Binary search: if a match is found in the decoded name, return the index; otherwise, return -1.
        private static int BinaryLocateRelic(Relic[] relicList, int totalAmount, string targetName)
        {
            int leftBound = 0;
            int rightBound = totalAmount - 1;

            while (leftBound <= rightBound)
            {
                int midPoint = (leftBound + rightBound) / 2;
                int compareResult = string.Compare(relicList[midPoint].ClearName, targetName);

                if (compareResult == 0)
                    return midPoint;
                else if (compareResult < 0)
                    leftBound = midPoint + 1;
                else
                    rightBound = midPoint - 1;
            }
            return -1;
        }

        // Insert new artifacts in an orderly manner and manually expand the array.
        private static void InsertRelicInOrder(ref Relic[] relicList, ref int totalAmount, Relic newFoundRelic)
        {
            Relic[] expandedStorage = new Relic[relicList.Length + 1];
            int insertIndex = 0;

            while (insertIndex < totalAmount && string.Compare(relicList[insertIndex].ClearName, newFoundRelic.ClearName) < 0)
            {
                expandedStorage[insertIndex] = relicList[insertIndex];
                insertIndex++;
            }

            expandedStorage[insertIndex] = newFoundRelic;
            for (int j = insertIndex; j < totalAmount; j++)
            {
                expandedStorage[j + 1] = relicList[j];
            }

            relicList = expandedStorage;
            totalAmount++;
        }

        // Function 1: Read external cultural relic files and import them into the treasure vault.
        // All testing files in path: Space_Expedition\bin\Debug\net8.0
        private static void ImportSingleRelic(ref Relic[] archive, ref int count)
        {
            Console.Write("Enter the full relic file name (example: New_Place.txt): ");
            string fileInput = Console.ReadLine()?.Trim() ?? "";

            if (!File.Exists(fileInput))
            {
                Console.WriteLine("Error: Target relic file does not exist in folder.");
                return;
            }

            try
            {
                int tempRecordCount;
                Relic[] singleFileData = LoadArchiveData(fileInput, out tempRecordCount);
                Relic targetNewRelic = singleFileData[0];

                if (BinaryLocateRelic(archive, count, targetNewRelic.ClearName) == -1)
                {
                    InsertRelicInOrder(ref archive, ref count, targetNewRelic);
                    Console.WriteLine("New relic successfully imported into archive!\n");
                    ShowAllStoredRelics(archive, count);
                }
                else
                {
                    Console.WriteLine("This relic already exists in archive, skip import.\n");
                }
            }
            catch (Exception err)
            {
                Console.WriteLine($"Failed to load relic file data: {err.Message}");
            }
        }

        // Function 2: Print the complete inventory list
        private static void ShowAllStoredRelics(Relic[] archive, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("No relic data stored in the galactic archive.");
                return;
            }

            Console.WriteLine("\n======== FULL GALACTIC RELIC LIST ========");
            for (int i = 0; i < count; i++)
            {
                Relic item = archive[i];
                Console.WriteLine($"Index {i + 1}");
                Console.WriteLine($"Decoded Name: {item.ClearName}");
                Console.WriteLine($"Home Planet: {item.OriginWorld}");
                Console.WriteLine($"Discovery Cycle: {item.FoundCycle}");
                Console.WriteLine($"Storage Sector: {item.StorageZone}");
                Console.WriteLine($"Description: {item.FeatureInfo}\n");
            }
            Console.WriteLine($"Total Relics Stored: {count}\n");
        }

        // Function 3: Binary Search for Antiques
        private static void SearchRelicByClearName(Relic[] archive, int count)
        {
            Console.Write("Input decoded relic name you want to find: ");
            string searchKeyword = Console.ReadLine()?.Trim() ?? "";
            int matchedIndex = BinaryLocateRelic(archive, count, searchKeyword);

            if (matchedIndex != -1)
            {
                Relic matchedRelic = archive[matchedIndex];
                Console.WriteLine("\n==== MATCHED RELIC DETAILS ====");
                Console.WriteLine($"Decoded Name: {matchedRelic.ClearName}");
                Console.WriteLine($"Original Encoded String: {matchedRelic.RawEncode}");
                Console.WriteLine($"Origin Planet: {matchedRelic.OriginWorld}");
                Console.WriteLine($"Discovery Cycle: {matchedRelic.FoundCycle}");
                Console.WriteLine($"Storage Location: {matchedRelic.StorageZone}");
                Console.WriteLine($"Relic Feature: {matchedRelic.FeatureInfo}\n");
            }
            else
            {
                Console.WriteLine("No matching relic found in archive.\n");
            }
        }

        // Function 4: Save all data to a summary file
        private static void ExportArchiveData(string savePath, Relic[] archive, int count)
        {
            try
            {
                string[] exportTextRows = new string[count];
                for (int i = 0; i < count; i++)
                {
                    Relic item = archive[i];
                    exportTextRows[i] = $"{item.RawEncode}, {item.OriginWorld}, {item.FoundCycle}, {item.StorageZone}, {item.FeatureInfo}";
                }
                File.WriteAllLines(savePath, exportTextRows);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Save failed: no write permission for target file.");
            }
            catch (IOException saveErr)
            {
                Console.WriteLine($"File save error: {saveErr.Message}");
            }

        }
    }
}