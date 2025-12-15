module Metrics 

open System
open System.Diagnostics

let time ( methodName: string, action: unit -> 'a ) =
    let proc = Process.GetCurrentProcess()
    let cpuStart = proc.TotalProcessorTime

    let sw = Stopwatch.StartNew()
    let memMBs = GC.GetTotalMemory(false) //proc.WorkingSet64 

    let result = action()
    sw.Stop()

    let cpuEnd = proc.TotalProcessorTime

    let realTime = sw.Elapsed.TotalSeconds
    let cpuTime = (cpuEnd - cpuStart).TotalSeconds
    let cpuPercent = cpuTime / (realTime) * 100.0
    let memUsedBytes =GC.GetTotalMemory(false) - memMBs// proc.WorkingSet64 - memMBs
    let memKB = float memUsedBytes / 1024.0

    printfn "%-20s : Pi = %M" methodName result
    printfn "Real time: %.4f s" realTime
    printfn "CPU time:  %.4f s" cpuTime
    printfn "CPU used:  %.2f%%" cpuPercent
    printfn "Memory:    %.3f KB \n" memKB
