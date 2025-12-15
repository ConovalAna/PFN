module CommonHelper 

open MetricsPerAlgorith

let formatN (n:int64) =
    System.String.Format("{0:N0}", n)

let formatPiAdaptive (pi: decimal) =
    let s = pi.ToString("0.############################")
    sprintf "%-30s" s

let runAndPrintSequential name calc values =
    printfn $"\n--- {name} ---\n"
    printfn "terms\t\tapprox\t\t\t\tdigits\tcpu time(ms)\treal time(s)\tcpu usage \tmemory"

    values
    |> List.iter (fun N ->
        let (pi, realTime, cpuTime, cpuPercent, memKB) =
            getMetrics (fun () -> calc N)

        let digits = getCorrectDigits pi

        printfn "%-10s\t%s\t%d\t%.2f\t\t%.2f\t\t%.2f\t\t%.2f"
            (formatN N)
            (formatPiAdaptive pi)
            digits
            cpuTime
            realTime
            cpuPercent
            memKB
    )

let runAndPrintParallel name calc values workers =
    printfn $"\n--- {name} ---\n"
    printfn "terms\t\tworkers\tapprox\t\t\t\tdigits\tcpu time(ms)\treal time(s)\tcpu usage \tmemory"

    values
    |> List.iter (fun N ->
        workers
        |> List.iter (fun w ->
            let (pi, realTime, cpuTime, cpuPercent, memKB) =
                getMetrics (fun () -> calc N w)

            let digits = getCorrectDigits pi

            printfn "%-10s\t%d\t%s\t%d\t%.2f\t\t%.2f\t\t%.2f\t\t%.2f"
                (formatN N)
                w
                (formatPiAdaptive pi)
                digits
                cpuTime
                realTime
                cpuPercent
                memKB
        )
        printfn ""
    )