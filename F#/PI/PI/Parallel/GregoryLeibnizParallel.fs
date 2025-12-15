module GregoryLeibnizParallel

open System.Linq

    // -------------------------------
    // Termenul pur, fără side-effects
    // -------------------------------
     let private termLeibniz (n:int64) =
        let sign = if (n &&& 1L) = 0L then 1.0M else -1.0M
        sign / (2.0M * decimal n + 1.0M)

    // -------------------------------
    // Suma pură pe un interval
    // -------------------------------
    let private sumRangeLeibnz (startN:int64) (endN:int64) =
        seq { startN .. endN }
        |> Seq.sumBy termLeibniz

    // -------------------------------
    // Varianta paralelă 100% pură
    // -------------------------------
    let calculeazaPiLeibnizParalel (numIter:int64) (tasks:int) =
        let chunk = numIter / int64 tasks

        let ranges =
            [| for i in 0 .. tasks-1 ->
                let startN = int64 i * chunk
                let endN =
                    if i = tasks-1 then numIter - 1L
                    else int64(i+1) * chunk - 1L
                (startN, endN)
            |]

        let partial =
            ranges
                .AsParallel()
                .Select(fun (a,b) -> sumRangeLeibnz a b)
                .ToArray()
                |> Array.sum

        4.0M * partial
