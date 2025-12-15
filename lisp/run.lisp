(load "common.lisp")
(load "nilakantha.lisp")
(load "gregory-leibniz.lisp")
(load "monte-carlo.lisp")


(format t "~%--- NILAKANTHA ---~%")
(print-results
  (run-experiments-nilakantha
    '(100 1000 10000 100000 1000000 10000000 100000000 1000000000)
    '(1 2 4 8)))

(format t "~%--- LEIBNIZ ---~%")
(print-results-leibniz
  (run-experiments-leibniz
    '(100 1000 10000 100000 1000000 10000000 100000000 1000000000)
    '(1 2 4 8)))


(format t "~%--- MONTE CARLO ---~%")
(print-results-monte
  (run-experiments-monte
    '(100 1000 10000 100000 1000000 10000000 100000000 1000000000)
    '(1 2 4 8)))
