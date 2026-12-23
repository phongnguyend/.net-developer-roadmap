string[][] batches = [["A1", ""], ["B1", "B2"], ["C1", "C2"]];

batchLoop:
foreach (var batch in batches)
{
    foreach (var label in batch)
    {
        if (string.IsNullOrWhiteSpace(label))
        {
            Console.WriteLine("Skipping a batch with a missing label.");
            continue batchLoop;
        }

        if (label == "B2")
        {
            Console.WriteLine("Found B2. Stopping the search.");
            break batchLoop;
        }
    }

    Console.WriteLine("No match in this batch.");
}
