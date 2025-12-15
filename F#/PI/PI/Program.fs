open SecventilaCalculations
open NilakanthaParallel
open GregoryLeibnizParallel
open MonteCarloParallel
open CommonHelper

let values = [ 100L; 1000L; 10000L; 100000L; 1000000L; 10000000L; 100000000L; 1_000_000_000L;]
let numberOfTasksValues = [1; 2; 4; 8]

printfn "===== Sequential Computations =====\n"

runAndPrintSequential "Nilakantha" calculeazaPiNilakantha values
runAndPrintSequential "Gregory Leibniz" calculeazaPiGregoryLeibniz values
runAndPrintSequential "Monte Carlo" monteCarloPiRec values

printfn "\n===== Parallel Computations =====\n"

runAndPrintParallel "Nilakantha Parallel" calculeazaPiNilakanthaParallel values numberOfTasksValues
runAndPrintParallel "Gregory Leibniz Parallel" calculeazaPiLeibnizParalel values numberOfTasksValues
runAndPrintParallel "Monte Carlo Parallel" monteCarloPiParallel values numberOfTasksValues