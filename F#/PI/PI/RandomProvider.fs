module RandomProvider
open System

let generateRandomPoints count seed =
    let rnd = Random(seed)
    List.init count (fun _ ->
        let x = rnd.NextDouble() * 2.0 - 1.0
        let y = rnd.NextDouble() * 2.0 - 1.0
        (x, y))
