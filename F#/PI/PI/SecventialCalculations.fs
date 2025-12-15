module SecventilaCalculations

open RandomProvider
open System
open System.Numerics

// ─────────────────────────────────────────────
//  Nilakantha
// ─────────────────────────────────────────────
let calculeazaPiNilakantha (numIteratii: int64) =
    let rec loop (n: int64) semn acc =
        if n > numIteratii then
            acc
        else
            let nDec = decimal n
            let term = semn * 4.0M / (nDec * (nDec + 1.0M) * (nDec + 2.0M))
            loop (n + 2L) (-semn) (acc + term)

    3.0M + loop 2L 1.0M 0.0M

// ─────────────────────────────────────────────
//  Gregory-Leibniz
// ─────────────────────────────────────────────
let calculeazaPiGregoryLeibniz (numIteratii: int64) =
    let rec loop (n: int64) semn aprox =
        if n > numIteratii then
            aprox
        else
            let term = semn * 4.0M / decimal n
            loop (n + 2L) (-semn) (aprox + term)

    loop 1L 1.0M 0.0M


// ─────────────────────────────────────────────
//  Funcție utilitară – in-circle
// ─────────────────────────────────────────────
let inCircle (x: float) (y: float) : bool =
    x * x + y * y <= 1.0


// ─────────────────────────────────────────────
//  Monte Carlo Pure (lista de puncte)
// ─────────────────────────────────────────────
let monteCarloPure (points: (float * float) list) =
    let inside =
        points
        |> List.filter (fun (x, y) -> inCircle x y)
        |> List.length

    4.0M * decimal inside / decimal points.Length


let monteCarloPiPure (numberOfPoints: int64) =
    // generateRandomPoints Acceptă doar int → limită la int
    // Dacă vrei cu adevărat int64 aici trebuie făcut generator propriu.
    let safeN = 
        if numberOfPoints > int64 Int32.MaxValue then 
            Int32.MaxValue 
        else 
            int numberOfPoints

    let points = generateRandomPoints safeN 12345
    monteCarloPure points


// ─────────────────────────────────────────────
//  Monte Carlo Recursiv
// ─────────────────────────────────────────────
let monteCarloPiRec (numPoints: int64) =
    let rand = Random()

    let rec loop (current: int64) (inside: int64) =
        if current >= numPoints then
            4.0M * decimal inside / decimal numPoints
        else
            let x = rand.NextDouble() * 2.0 - 1.0
            let y = rand.NextDouble() * 2.0 - 1.0
            let inside' = if inCircle x y then inside + 1L else inside
            loop (current + 1L) inside'

    loop 0L 0L
