module NilakanthaParallel

open System.Linq

    // -------------------------------
    // Functie pură pentru un singur termen
    // -------------------------------
    let private term (n:int64) : decimal =
        let nDec = decimal n
        let sign = if (n/2L - 1L) % 2L = 0 then 1.0M else -1.0M
        sign * 4.0M / (nDec * (nDec + 1.0M) * (nDec + 2.0M))


    // -------------------------------
    // Functie pură: calculează o sumă pe un interval
    // -------------------------------
    let private sumRange (startN:int64) (endN:int64) =
        seq { startN .. 2L .. endN }
        |> Seq.map term
        |> Seq.sum


    // -------------------------------
    // Funcție paralelă, dar pură
    // NU folosește mutabilitate
    // -------------------------------
    let calculeazaPiNilakanthaParallel (numIter:int64) (tasks:int) =
        let chunk = numIter / int64 tasks

        let ranges =
            [ for i in 0 .. tasks-1 ->
                let a = int64 i * chunk * 2L + 2L
                let b =
                    if i = tasks - 1 then numIter * 2L
                    else int64 (i+1) * chunk * 2L
                (a, b)
            ]

        // Paralelizare FUNCTIONALA cu PLINQ (fără mutabilitate)
        let partialSums =
            ranges.AsParallel().Select(fun (a,b) -> sumRange a b).ToArray()
            |> Array.sum

        3.0M + partialSums
