namespace AdventOfCode2024.Days.Day09;

public class Day09 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        /*
        var input = Input.ToCharArray();


        List<int> unpackedData = new List<int>();
        bool isFreeSpace = false;
        int fileId = 0;

        foreach (char i in input)
        {
            int length = int.Parse(i.ToString());
            for (int j = 0; j < length; j++)
            {
                if (isFreeSpace)
                {
                    unpackedData.Add(-1);
                }
                else
                {
                    unpackedData.Add(fileId);
                }
            }

            isFreeSpace = !isFreeSpace;
            if (!isFreeSpace)
            {
                fileId++;
            }
        }

        int firstFreeSpace = 0;
        for (int i = unpackedData.Count - 1; i >= 0; i--)
        {
            if (unpackedData[i] != -1)
            {
                firstFreeSpace = unpackedData.IndexOf(-1, firstFreeSpace);
                if (firstFreeSpace == -1) // Done compacting
                {
                    break;
                }

                unpackedData[firstFreeSpace] = unpackedData[i];
                unpackedData.RemoveAt(i);
            }
        }

        long checksum = 0;
        for (int i = 0; i < unpackedData.Count; i++)
        {
            checksum += unpackedData[i] * i;
        }
        */

        var input = Input.ToCharArray();

        List<File> files = new List<File>();
        bool isFreeSpace = false;
        int fileId = 0;

        foreach (char i in input)
        {
            int length = int.Parse(i.ToString());
            var file = new File
            {
                Id = isFreeSpace ? -1 : fileId,
                Length = length
            };

            isFreeSpace = !isFreeSpace;
            if (!isFreeSpace)
            {
                fileId++;
            }

            files.Add(file);
        }

        // loop forward over files
        for (int i = 0; i < files.Count; i++)
        {
            if (files[i].Id != -1)
            {
                continue;
            }

            // loop backwards over files
            for (int j = files.Count - 1; j > i; j--)
            {
                if (files[j].Id == -1)
                {
                    continue;
                }

                // File fits, so it sits
                if (files[j].Length <= files[i].Length)
                {
                    int lengthLeftOver = files[i].Length - files[j].Length;

                    files[i] = files[j];

                    // Make into empty space
                    files[j] = new File { Id = -1, Length = files[j].Length };

                    if (lengthLeftOver > 0)
                    {
                        files.Insert(i + 1, new File { Id = -1, Length = lengthLeftOver });
                    }

                    break;
                }
                else // file too big, split it up
                {
                    files[i] = new File { Id = files[j].Id, Length = files[i].Length };

                    int lengthLeftOver = files[j].Length - files[i].Length;
                    files[j] = new File { Id = files[j].Id, Length = lengthLeftOver };
                    break;
                }
            }
        }

        int index = 0;
        long checksum = 0;
        foreach (File f in files)
        {
            if (f.Id == -1)
            {
                index += f.Length;
            }
            else
            {
                for (int j = 0; j < f.Length; j++)
                {
                    checksum += index * f.Id;
                    index++;
                }
            }
        }

        return checksum.ToString();
        // NOT 6220979591433
        //     6242766523059
    }

    /// <inheritdoc />
    public override string Part2()
    {
        var input = Input.ToCharArray();

        //List<int> unpackedData = new List<int>();
        List<File> files = new List<File>();
        bool isFreeSpace = false;
        int fileId = 0;

        foreach (char i in input)
        {
            int length = int.Parse(i.ToString());
            var file = new File
            {
                Id = isFreeSpace ? -1 : fileId,
                Length = length
            };

            isFreeSpace = !isFreeSpace;
            if (!isFreeSpace)
            {
                fileId++;
            }

            files.Add(file);
        }

        // loop forward over files
        for (int i = 0; i < files.Count; i++)
        {
            if (files[i].Id != -1)
            {
                continue;
            }

            // loop backwards over files
            for (int j = files.Count - 1; j > i; j--)
            {
                if (files[j].Id == -1)
                {
                    continue;
                }

                if (files[j].Length <= files[i].Length)
                {
                    int lengthLeftOver = files[i].Length - files[j].Length;

                    files[i] = files[j];

                    // Make into empty space
                    files[j] = new File { Id = -1, Length = files[j].Length };

                    if (lengthLeftOver > 0)
                    {
                        files.Insert(i + 1, new File { Id = -1, Length = lengthLeftOver });
                    }

                    break;
                }
            }
        }

        int index = 0;
        long checksum = 0;
        foreach (File f in files)
        {
            if (f.Id == -1)
            {
                index += f.Length;
            }
            else
            {
                for (int j = 0; j < f.Length; j++)
                {
                    checksum += index * f.Id;
                    index++;
                }
            }
        }

        return checksum.ToString();
    }

    private record struct File
    {
        public int Id { get; init; }

        public int Length { get; init; }
    }
}
