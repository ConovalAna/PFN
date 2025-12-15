(defun leibniz-term (n)
  (let* ((k (+ (* 2 n) 1))            
         (sign (if (evenp n) 1.0d0 -1.0d0)))
    (* sign (/ 4.0d0 k))))

(defun leibniz-seq (terms)
  (loop for i from 0 below terms
        summing (leibniz-term i)))

(defun leibniz-chunk (start end)
  (loop for i from start to end
        summing (leibniz-term i)))

(defun leibniz-parallel (terms workers)
  (let* ((chunk-size (ceiling (/ terms workers)))
         (results (make-array workers))
         (threads '()))
    (dotimes (k workers)
      (let* ((start (* k chunk-size))
             (end   (min (1- terms)
                         (+ start chunk-size -1)))
             (idx k))
        (push
         (sb-thread:make-thread
          (lambda ()
            (setf (aref results idx)
                  (leibniz-chunk start end))))
         threads)))
    (dolist (th threads)
      (sb-thread:join-thread th))
    (loop for x across results sum x)))

(defun time-ms-leibniz (fn)
  (let* ((t1 (get-internal-real-time)))
    (let ((res (funcall fn)))
      (values res
              (/ (- (get-internal-real-time) t1)
                 (/ internal-time-units-per-second 1000))))))

(defun run-single-leibniz (terms workers)
  (multiple-value-bind (approx time-ms)
      (time-ms-leibniz
       (lambda ()
         (if (= workers 1)
             (leibniz-seq terms)
             (leibniz-parallel terms workers))))
    (list :terms terms
          :workers workers
          :approx approx
          :error (abs (- pi approx))
          :time-ms time-ms)))

(defun run-experiments-leibniz (terms-list workers-list)
  (loop for terms in terms-list
        append (loop for w in workers-list
                     collect (run-single-leibniz terms w))))

(defun print-results-leibniz (results)
  (format t "~%------------------------------------------------------------~%")
  (format t " terms    workers      approx              error        time(ms)~%")
  (format t "---------------------- LEIBNIZ ----------------------------------~%")
  (dolist (r results)
    (format t " ~7d   ~7d   ~16,10f   ~10,6e   ~8,2f~%"
            (getf r :terms)
            (getf r :workers)
            (getf r :approx)
            (getf r :error)
            (getf r :time-ms)))
  (format t "------------------------------------------------------------~%"))
