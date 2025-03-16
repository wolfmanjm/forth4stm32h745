: del ( -- ) \ Remove the latest definition in RAM.
	(latest) @ addrinram?
	if
		(latest) @ (dp) !
		(latest) @ @ (latest) !
	then
;

\ this works
: MARKER ( -- )
    compiletoram? not if token 2drop ." Must be compile to RAM" exit then
    HERE
    (LATEST) @
    CREATE , ,
    DOES>
        DUP @ (LATEST) !
        CELL+ @ (dp) !
;
