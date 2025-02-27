\  convert a filename string into fat directory format (8.3 format)
\ : pr ( identifier -- identifier print stack ) . .s cr ;

\ support
: blank ( c-addr u -- ) bl fill ;
: cmove ( c-from c-to u -- ) 0 do over i + c@ over i + c! loop 2drop ;

\ find a char in a string
: find-char ( char addr len -- offset | -1 )
    0 do
	    over over i + c@ = if  	\ compare the character at position i
		      2drop i  			\ return the index (offset)
		      unloop
		      exit
	    then
  	loop
  	2drop -1  \ return -1 if character not found
;

\ pads a string with spaces to fit length n in dst
: space-pad ( addr u dst n -- )
    swap >r 			\ store dst 						-- addr u n
    over -  			\									-- addr u n-u
    -rot dup -rot		\ 									-- n-u u addr u
    r@ swap cmove      	\ copy string to destination buffer -- n-u u
    r> + swap blank		\ fill remaining space with spaces
;

: fat-name ( addr u dst -- )
    >r
    2dup [char] . -rot find-char dup
    0< if
    	drop 	\ use entire length as not found
    else
    	nip 	\ use offset as new length
    then
    			\ -- addr newu
    r> 11 space-pad
;

\ extract and pad the 3-character extension into dst
: fat-ext ( addr u dst -- )
    >r
    2dup [char] . -rot find-char dup
    0< if
        rdrop 2drop drop exit     \ no extension, empty string we are done
    then
    1+				\ -- srcaddr u offset+1
	rot over + -rot \ -- srcaddr+offset+1 u offset+1
	-  				\ -- srcaddr+offset+1 u-offset+1
    r> 8 + 			\ -- srcaddr+offset+1 u-offset+1 dst+8
    3 space-pad
;

\ convert a filename into fat directory format, storing results in dst
: fat-filename ( addr u dst -- )
    >r 		            \ store dst
    2dup r@ fat-name  	\ process name
    r> fat-ext 			\ process ext
;

\ 12 buffer: temp-buffer \ buffer for the formatted filename
\ : test-fat-filename
\ cr
\ 	s" hello.txt" 2dup type ."  -> " temp-buffer fat-filename ." :" temp-buffer 11 type ." :" cr
\ 	s" hello" 2dup type ."  -> " temp-buffer fat-filename ." :" temp-buffer 11 type ." :" cr
\ 	s" hello.t" 2dup type ."  -> " temp-buffer fat-filename ." :" temp-buffer 11 type ." :" cr
\ 	s" hello   txt" 2dup type ."  -> " temp-buffer fat-filename ." :" temp-buffer 11 type ." :" cr
\ ;
