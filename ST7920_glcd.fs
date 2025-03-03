\ ST7920 RRD GLCD based LCD driver

\ RRD GLCD connections
\ EXP1: 1 - beeper, 3 - MOSI, 4 - CS, 5 - SCLK, 10 - Vcc +5v, 9 - Gnd
\       PE5 - beep, PE4 - CS, PE2 - SCLK, PE6 - MOSI, (PE5 - MISO)

\ WIP

#require gpio-simple.fs
#require spi4.fs

#require ST7920_font.fs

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
	$F8 spi4-write1 drop 10 us
	dup $F0 and spi4-write1 drop 4 lshift spi4-write1 drop 10 us
	glcd-ncs
;

: glcd-data ( b - )
	glcd-cs
	$FA spi4-write1 drop 10 us
	dup $F0 and spi4-write1 drop 4 lshift spi4-write1 drop 10 us
	glcd-ncs
;

: glcd-init ( -- )
	spi4-init 1000000 spi4-baud	3 spi4-mode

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

\ frame buffer holds the entire graphics screen
GLCD_WIDTH GLCD_HEIGHT * 8 / constant GLCD_FRAMEBUF_SIZE
GLCD_FRAMEBUF_SIZE buffer: glcd_framebuf
: glcd-framebuf! ( c # -- ) glcd_framebuf + c! ;
: glcd-framebuf@ ( # -- c ) glcd_framebuf + c@ ;

: glcd-clear-framebuf glcd_framebuf GLCD_FRAMEBUF_SIZE 0 fill ;

\ the following code is based on this algorithm...
\ void RrdGlcd::renderChar(uint8_t *fb, char c, int ox, int oy) {
\     if(fb == NULL) return;
\     // using the specific font data where x is in one byte and y is in consecutive bytes
\     // the x bits are left aligned and right padded
\     int i= c*8; // character offset in font array
\     int o= ox%8; // where in fb byte does it go
\     int a= oy*16 + ox/8; // start address in frame buffer
\     int mask= ~0xF8 >> o; // mask off top bits
\     int mask2= ~0xF8 << (8-o); // mask off bottom bits
\     for(int y=0;y<8;y++) {
\         int b= font5x8[i+y]; // get font byte
\         fb[a] &= mask; // clear top bits for font
\         fb[a] |= (b>>o); // or in the fonts 1 bits
\         if(o >= 4) { // it spans two fb bytes
\             fb[a+1] &= mask2; // clear bottom bits for font
\             fb[a+1] |= (b<<(8-o)); // or in the fonts 1 bits
\         }
\         a+=16; // next line
\     }
\ }

: set-font-top-bits ( fontbyte fbaddr o -- )
	$F8 not over rshift  	\ mask off top bits ~$F8>>o -- fontbyte fbaddr o mask
	2 pick c@ and 			\ clear top bits for font 	-- fontbyte fbaddr o fb[a]masked
	3 roll rot rshift or	\ 							-- fbaddr fb[a]masked|b>>o
	swap c!					\ fb[a] = fb[a]masked|b>>o
;
: set-font-bottom-bits ( fontbyte fbaddr o -- )
	swap 1+ swap					\ -- fontbyte fbaddr+1 o
	$F8 not over 8 swap - lshift  	\ mask off bottom bits  ~0xF8 << (8-o) -- fontbyte fbaddr+1 o mask
	2 pick c@ and 					\ clear top bits for font 	-- fontbyte fbaddr+1 o fb[a+1]masked
	3 roll rot 8 swap - lshift or	\ 							-- fbaddr+1 fb[a+1]masked|b<<(8-o)
	swap c!							\ fb[a+1] = fb[a+1]masked|b<<(8-o)
;

: glcd-render-char ( c ox oy -- )
	over 8 mod 				\ c ox oy o
	-rot 16 * swap 8 / + 	\ c o a
	rot get-font			\ o a fontaddr
	swap glcd_framebuf + 	\ o fontaddr fbaddr
	swap 					\ o fbaddr fontaddr
	8 0 do
		dup i + c@ rot 2dup			\ -- o fontaddr fontbyte fbaddr fontbyte fbaddr
		5 pick 						\ -- o fontaddr fontbyte fbaddr fontbyte fbaddr o
		set-font-top-bits  			\ -- o fontaddr fontbyte fbaddr

		3 pick 4 >= if 					\ it spans two fb bytes
			2dup						\ -- o fontaddr fontbyte fbaddr fontbyte fbaddr
			5 pick set-font-bottom-bits \ -- o fontaddr fontbyte fbaddr
		then
		16 + 							\ fbaddr += 16 for next line
		-rot drop 						\ o fbaddr fontaddr
	loop
	2drop drop
;

: glcd-graph-char ( c row col -- )
	6 * 				\ x
	dup 6 + GLCD_WIDTH > if 2drop drop exit then \ skip if wraps the line
	swap 8 *  			\ c x y
	glcd-render-char
;

: glcd-graph-str ( saddr n row col -- )
	3 roll 3 roll 						\ -- row col saddr n
	0 do   								\ -- row col saddr
		dup i + c@ 						\ -- row col saddr c
		3 pick 3 pick glcd-graph-char
		swap 1+ swap 					\ increment the col
	loop
	2drop drop
;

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

: glcd-display
	\ update GDRAM from framebuffer
	glcd_framebuf
    2 0 do
   		GCLD_PAGE_HEIGHT 0 do
	    	$80 i or glcd-cmd 						\ set y
	    	j 0= if $80 else $88 then glcd-cmd
	   	    GLCD_WIDTH 8 / 0 do dup c@ glcd-data 1+ loop
        loop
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

: test-graphics
	glcd-init
	\ glcd-beep
	glcd-graphics-mode
  	glcd-graph-clear
  	glcd-clear-framebuf
	s" Line 1" 0 0 glcd-graph-str
	s" Line 2" 1 0 glcd-graph-str
	s" Line 3" 2 0 glcd-graph-str
	s" Line 4 12345678901234" 3 0 glcd-graph-str
	s" Line 5" 4 0 glcd-graph-str
	s" Line 6" 5 0 glcd-graph-str
	s" Line 7" 6 0 glcd-graph-str
	s" Line 8" 7 0 glcd-graph-str
	glcd-display
;

\ -------------------------------------------------------------
\  Bresenham line
\ -------------------------------------------------------------

: glcd-putpixel ( x y -- )
							\ get byte offset to set
	over 8 / 				\ -- x y xo
	swap 					\ -- x xo y
	16 * + 					\ -- x bo
	swap 					\ -- bo x
							\ generate mask of bit to set in that byte
	$07 and 				\ bottom 3 bits of x (x mod 8)
	7 swap - 1 swap lshift 		\ -- bo mask
	swap glcd_framebuf + dup c@ \ -- mask addr b
	rot or swap c!
;

0 variable line-x1   0 variable line-y1
0 variable line-sx   0 variable line-sy
0 variable line-dx   0 variable line-dy
0 variable line-err

: line ( x0 y0 x1 y1 -- )

  line-y1 ! line-x1 !

  over line-x1 @ -   dup 0< if 1 else -1 then line-sx !   abs        line-dx !
  dup  line-y1 @ -   dup 0< if 1 else -1 then line-sy !   abs negate line-dy !
  line-dx @ line-dy @ + line-err !

  begin
    2dup glcd-putpixel
    2dup line-x1 @ line-y1 @ d<>
  while
    line-err @ 2* >r
    r@ line-dy @ > if line-dy @ line-err +! swap line-sx @ + swap then
    r> line-dx @ < if line-dx @ line-err +!      line-sy @ +      then
  repeat
  2drop
;

: test-line
	glcd-init
	glcd-graphics-mode
  	glcd-clear-framebuf
 	0 0 127 63 line
 	127 0 0 63 line
	glcd-display
;
