(provide :common)

(defun now-ms ()
  (let ((ticks (get-internal-real-time)))
    (/ ticks (/ internal-time-units-per-second 1000.0))))

(defun time-ms (fn)
  (let ((t1 (get-internal-real-time)))
    (let ((res (funcall fn)))
      (values
       res
       (/ (- (get-internal-real-time) t1)
          (/ internal-time-units-per-second 1000))))))
