\ ST7920 RRD GLCD based LCD driver

\ RRD GLCD connections
\ EXP1: 1 - beeper, 3 - MOSI, 4 - CS, 5 - SCLK, 10 - Vcc +5v, 9 - Gnd
\       PE5 - beep, PE4 - CS, PE2 - SCLK, PE6 - MOSI, (PE5 - MISO)

\ WIP

#require gpio-simple.fs
#require spi4.fs

\ #require ST7920_font.fs

\ define pins used for CS and A0
PORTE 4 pin _GLCD_CS
PORTE 5 pin GLCD_BEEP


32  constant GCLD_PAGE_HEIGHT
128 constant GLCD_WIDTH
64  constant GLCD_HEIGHT


: glcd-pin-low 0 -rot set ;
: glcd-pin-high 1 -rot set ;
: glcd-cs _GLCD_CS glcd-pin-high 10 us ;
: glcd-ncs _GLCD_CS glcd-pin-low 10 us ;

: glcd-cmd ( b - )
	glcd-cs
	$F8 spi4-write1 drop 100 us
	dup $F0 and spi4-write1 drop 4 lshift spi4-write1 drop 100 us
	glcd-ncs
;

: glcd-data ( b - )
	glcd-cs
	$FA spi4-write1 drop 100 us
	dup $F0 and spi4-write1 drop 4 lshift spi4-write1 drop 100 us
	glcd-ncs
;

\ 16 buffer: glcd_buf
\ : glcd-buf! ( c # -- ) glcd_buf + c! ;
\ : glcd-buf@ ( # -- u ) glcd_buf + c@ ;

: glcd-graph-clear
    \ clear GDRAM
    16 0 do
   		32 0 do
	    	$80 i or glcd-cmd 		\ set y
	    	$80 j or glcd-cmd		\ set x = 0
	   	    	0 glcd-data
	   	    	0 glcd-data
        loop
    loop
;

: glcd-init ( -- )
	_GLCD_CS output
	GLCD_BEEP output
	GLCD_BEEP glcd-pin-low
	glcd-ncs
	90 ms

	$08 glcd-cmd	 	    \ display off, cursor+blink off
	10 ms
	\ text mode
 	$30 glcd-cmd
    10 ms		           	\ delay for cgram clear
 	$01 glcd-cmd
    10 ms		           	\ delay for cgram clear
 	$06 glcd-cmd
 	$0C glcd-cmd
;

: glcd-char-mode
	$30 glcd-cmd
    10 ms
;

: glcd-graphics-mode
    $34 glcd-cmd
    10 ms
    $36 glcd-cmd
    10 ms
;

: glcd-char-clear
	$01 glcd-cmd	       	\ clear CGRAM ram
	10 ms
;

\ row 0-3
: glcd-char-str ( saddr n row -- )
	case
		0 of $80 endof
		1 of $90 endof
		2 of $88 endof
		3 of $98 endof
		$80
	endcase
	glcd-cmd

	0 do
		dup i + c@ glcd-data
	loop
	drop
;

: glcd-beep
	100 0 do
		GLCD_BEEP glcd-pin-high
		10 ms
		GLCD_BEEP glcd-pin-low
	loop
;

\ : n>str s>d TUCK DABS <#  #S ROT SIGN  #> ;
\ : lcd-printn ( row col n -- nrow ncol ) n>str lcd-write-str ;

: test-glcd
	spi4-init 1000000 spi4-baud	3 spi4-mode
	glcd-init
	\ glcd-beep
	glcd-graphics-mode
  	glcd-graph-clear
	glcd-char-mode

	s" Line 1" 0 glcd-char-str
	s" Line 2" 1 glcd-char-str
	s" Line 3" 2 glcd-char-str
	s" Line 4" 3 glcd-char-str

;
