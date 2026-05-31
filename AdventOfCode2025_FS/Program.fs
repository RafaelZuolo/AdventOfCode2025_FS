open System
open Days
open System.IO

[<EntryPoint>]
let main (args) =
    let daysPart1ByDayNumber =
        Map
            [ "01", Day01.solvePart1
              //"02", Day02.solvePart1;
              //"03", Day03.solvePart1;
              //"04", Day04.solvePart1;
              //"05", Day05.solvePart1;
              //"06", Day06.solvePart1;
              //"07", Day07.solvePart1;
              //"08", Day08.solvePart1;
              //"09", Day09.solvePart1;
              //"10", Day10.solvePart1;
              //"11", Day11.solvePart1;
              //"12", Day12.solvePart1;
              ]

    let daysPart2ByDayNumber =
        Map
            [ "01", Day01.solvePart2
              //"02", Day02.solvePart2;
              //"03", Day03.solvePart2;
              //"04", Day04.solvePart2;
              //"05", Day05.solvePart2;
              //"06", Day06.solvePart2;
              //"07", Day07.solvePart2;
              //"08", Day08.solvePart2;
              //"09", Day09.solvePart2;
              //"10", Day10.solvePart2;
              //"11", Day11.solvePart2;
              //"12", Day12.solvePart2;
              ]

    let inputFolder = "Inputs"
    let projectPath = Directory.GetCurrentDirectory()
    let currentDay = args[0]

    let path = Path.Combine(projectPath, inputFolder, currentDay + ".txt")
    let input = File.ReadAllText(path)

    let onlyPart1 = Array.length args > 1 && args[1] = "-p1"
    let onlyPart2 = Array.length args > 1 && args[1] = "-p2"

    if (not onlyPart2) then
        daysPart1ByDayNumber["01"]input |> printfn "Day 01 part 1: %s"

    if (not onlyPart1) then
        daysPart2ByDayNumber["01"]input |> printfn "Day 01 part 2: %s"

    0
