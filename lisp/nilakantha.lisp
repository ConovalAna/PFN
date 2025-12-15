(defun nilakantha-term (n)
  (let* ((a (* 2 n))
         (b (+ a 1))
         (c (+ a 2))
         (base (/ 4.0d0 (* a b c)))
         (sign (if (oddp n) 1.0d0 -1.0d0)))
    (* sign base)))

(defun nilakantha-seq (terms)
  (+ 3.0d0
     (loop for i from 1 to terms
           summing (nilakantha-term i))))

(defun chunk-sum (start end)
  (loop for i from start to end
        summing (nilakantha-term i)))

(defun nilakantha-parallel (terms workers)
  (let* ((chunk-size (ceiling (/ terms workers)))
         (results (make-array workers))
         (threads '()))
    (dotimes (k workers)
      (let* ((start (+ 1 (* k chunk-size)))
             (end (min terms (+ start chunk-size -1)))
             (idx k))
        (push
         (sb-thread:make-thread
          (lambda ()
            (setf (aref results idx)
                  (chunk-sum start end))))
         threads)))
    (dolist (th threads)
      (sb-thread:join-thread th))
    (+ 3.0d0
       (loop for x across results sum x))))

(defun time-ms (fn)
  (let* ((t1 (get-internal-real-time)))
    (let ((res (funcall fn)))
      (values res
              (/ (- (get-internal-real-time) t1)
                 (/ internal-time-units-per-second 1000))))))

(defun run-single (terms workers)
  (multiple-value-bind (approx time-ms)
      (time-ms
       (lambda ()
         (if (= workers 1)
             (nilakantha-seq terms)
             (nilakantha-parallel terms workers))))
    (list :terms terms
          :workers workers
          :approx approx
          :error (abs (- pi approx))
          :time-ms time-ms)))


(defun run-experiments-nilakantha (terms-list workers-list)
  (loop for terms in terms-list
        append (loop for w in workers-list
                     collect (run-single terms w))))


(defun print-results (results)
  (format t "~%------------------------------------------------------------~%")
  (format t " terms    workers      approx              error        time(ms)~%")
  (format t "------------------------------------------------------------~%")
  (dolist (r results)
    (format t " ~7d   ~7d   ~16,10f   ~10,6e   ~8,2f~%"
            (getf r :terms)
            (getf r :workers)
            (getf r :approx)
            (getf r :error)
            (getf r :time-ms)))
  (format t "------------------------------------------------------------~%"))
