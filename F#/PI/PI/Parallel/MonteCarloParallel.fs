module MonteCarloParallel

open System
open System.Linq

    // ---------------------------
    //  Verificare dacă punctul e în cerc
    // ---------------------------
    let private inCircle (x:float, y:float) =
        x*x + y*y <= 1.0

         // ---------------------------------------------------------
    // Funcție pură pentru a genera un "Random" local determinist
    // ---------------------------------------------------------
    let private mkRandom (seed:int) =
        let rnd = Random(seed)
        fun () -> rnd.NextDouble()

    // ---------------------------
    // Un punct generat în mod pur
    // ---------------------------
    let private randomPoint (rand:unit -> float) =
        let x = rand() * 2.0 - 1.0
        let y = rand() * 2.0 - 1.0
        (x,y)

    // ------------------------------------------------------
    // Suma de puncte într-un interval 
    // ------------------------------------------------------
    let private countInside (seed:int) (count:int64) =
        let rnd = mkRandom seed
        seq {1L..count}
        |> Seq.map (fun _ -> randomPoint rnd)
        |> Seq.filter inCircle
        |> Seq.length

    // ------------------------------------------------------
    // Varianta paralelă: pură, deterministă, fără mutable
    // ------------------------------------------------------
    let monteCarloPiParallel (numPoints:int64) (tasks:int) =
        let chunk = numPoints / int64 tasks

        // intervalele de lucru
        let ranges =
            [| for i in 0..tasks-1 ->
                let c =
                    if i = tasks-1 then
                        numPoints - chunk * int64 (tasks-1)
                    else chunk
                (i, c) // seed = i
            |]

        // paralelizare pură
        let insideCount =
            ranges
                .AsParallel()
                .Select(fun (seed, count) ->
                    countInside seed count
                )
                .ToArray()
                |> Array.sum

        4.0M * decimal insideCount / decimal numPoints
