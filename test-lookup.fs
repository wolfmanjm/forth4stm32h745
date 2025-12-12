\ test-lookup.fs

\ add a string to an array of strings
\ array is count/string pairs count is first so we can walk over the array to search for a string
: add-string ( array cstr n -- array )
    2 pick over swap            \                           -- array cstr n n ptr
    >r r@ !                     \ store n in array          -- array cstr n
    r> cell+ swap >r r@         \                           -- array cstr ptr+4 n
    move                        \ copy string into array    -- array
    r> + cell+                  \ new end of array
    dup 0 swap !                \ store a 0 in last place
;
: pr. ( identifier -- identifier print stack ) . .s cr ;

\ find string in array and return index, -1 if not found
: lookup ( array caddr n -- n )
    rot             \ -- caddr n array
    0 >r            \ index count
    begin
        dup @ dup 0= if rdrop 2drop 2drop -1 exit then  \ -- caddr n array n
        swap cell+ swap 2over 2over                     \ -- caddr n array+4 n caddr n array+4 n
        compare if 2drop 2drop r> exit then             \ if found return the index -- caddr n array+4 n
        +                                               \ -- caddr n array+n
        r> 1+ >r                                        \ increment index count
    again
;

: populate ( array -- )
    cr
    >r
    r@ hex.
    r@
    s" string1" add-string
    s" string2" add-string
    s" string3" add-string
    s" string4" add-string
    \ -- end of array
    dup r> - ." size of array: " .
    hex. cr
;

: walk ( array -- )
    \ walk array and print the strings, terminated by zero size
    begin
        dup @ dup 0= if 2drop exit then     \ get size of following string
        over cell+ over type cr
        cell+ +
    again
;

\ #require marker.fs
: MARKER ( -- )
    compiletoram? not if token 2drop ." Must be compile to RAM" exit then
    HERE
    (LATEST) @
    CREATE , ,
    DOES>
        DUP @ (LATEST) !
        CELL+ @ (dp) !
;

\ this test create a buffer when called then afterwards it reclaims the buffer memory
: t ( name to lookup )
    \ create a marker before the array so we can reclaim it
    s" marker TEMPPT" evaluate
    \ allocate a 1k array
    1024 s" buffer: (tmparray) (tmparray)" evaluate
    \ populate the array
    dup populate
    dup walk        \ walk the array and print out the contents
    \ lookup the following token in the array and return the index
    token lookup ." index: " .
    \ recovers memory used by the array
    s" TEMPPT" evaluate
;
