module MetricsPerAlgorith

open System
open System.Diagnostics

let getMetrics (action: unit -> 'a) =
    let proc = Process.GetCurrentProcess()
    let cpuStart = proc.TotalProcessorTime

    let sw = Stopwatch.StartNew()
    let memMBs = GC.GetTotalMemory(false)

    let result = action()
    sw.Stop()

    let cpuEnd = proc.TotalProcessorTime

    let realTime = sw.Elapsed.TotalSeconds
    let cpuTime = (cpuEnd - cpuStart).TotalSeconds
    let cpuPercent = cpuTime / (realTime) * 100.0
    let memUsedBytes = GC.GetTotalMemory(false) - memMBs
    let memKB = float memUsedBytes / 1024.0

    (result, realTime, cpuTime, cpuPercent, memKB)

let getCorrectDigits (pi: decimal) =
    let piActual = "3.141592653589793238462643383279"
    let piString = string pi
    let mutable correctDigits = 0
    
    let mutable i = 0
    while i < min (piString.Length - 2) (piActual.Length - 2) do
        if piString.[i] = piActual.[i] then
            correctDigits <- correctDigits + 1
        else
            i <- piString.Length
        i <- i + 1

    max  0 (correctDigits - 2)