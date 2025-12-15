(defun monte-carlo-point ()
  (let ((x (random 1.0d0))
        (y (random 1.0d0)))
    (if (<= (+ (* x x) (* y y)) 1.0d0) 1 0)))

(defun monte-carlo-seq (points)
  (let ((count 0))
    (dotimes (i points count)
      (incf count (monte-carlo-point)))
    (* 4.0d0 count (/ 1.0 points))))

(defun monte-carlo-chunk (start end)
  (let ((count 0))
    (dotimes (i (- end start) count)
      (incf count (monte-carlo-point)))))


(defun monte-carlo-parallel (points workers)
  (let* ((chunk-size (ceiling (/ points workers)))
         (results (make-array workers))
         (threads '()))
    (dotimes (k workers)
      (let ((start (* k chunk-size))
            (end (min points (* (+ k 1) chunk-size)))
            (idx k))
        (push
         (sb-thread:make-thread
          (lambda ()
            (setf (aref results idx) (monte-carlo-chunk start end))))
         threads)))
    (dolist (th threads)
      (sb-thread:join-thread th))
    (* 4.0d0 (loop for x across results sum x) (/ 1.0 points))))

(defun time-ms-monte (fn)
  (let ((t1 (get-internal-real-time)))
    (let ((res (funcall fn)))
      (values res
              (/ (- (get-internal-real-time) t1)
                 (/ internal-time-units-per-second 1000))))))

(defun run-single-monte (points workers)
  (multiple-value-bind (approx time-ms)
      (time-ms-monte
       (lambda ()
         (if (= workers 1)
             (monte-carlo-seq points)
             (monte-carlo-parallel points workers))))
    (list :points points
          :workers workers
          :approx approx
          :error (abs (- pi approx))
          :time-ms time-ms)))

(defun run-experiments-monte (points-list workers-list)
  (loop for points in points-list
        append (loop for w in workers-list
                     collect (run-single-monte points w))))

(defun print-results-monte (results)
  (format t "~%------------------------------------------------------------~%")
  (format t " points    workers      approx              error        time(ms)~%")
  (format t "---------------------- MONTE CARLO --------------------------~%")
  (dolist (r results)
    (format t " ~7d   ~7d   ~16,10f   ~10,6e   ~8,2f~%"
            (getf r :points)
            (getf r :workers)
            (getf r :approx)
            (getf r :error)
            (getf r :time-ms)))
  (format t "------------------------------------------------------------~%"))
