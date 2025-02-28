#require gpio-simple.fs
#require spi1.fs
\ #require dump.txt
\ #require cycles.fs

\ https://chatgpt.com/share/67be1b89-9fb4-8013-bf8a-6698badca003

\ SD_CS	-   PA4
\ SD_CLK - 	PA5
\ SD_DO -	PA6
\ SD_DIN - 	PB5

PORTA 4 pin SD_CS

: sd-sel   ( -- ) 0 SD_CS set ;
: sd-unsel ( -- ) 1 SD_CS set ;

: sd-init
	SD_CS output
	sd-unsel
	spi-init
	\ 200000 spi-baud
;

: >SD ( c -- ) spi-write1 if ." >sd failed" then ;
: SD> ( -- c ) spi-read1 if ." sd> failed" then ;

512 16 + buffer: sdbuf
\ get a 16 byte aligned buffer
sdbuf 16 + $0F not and constant sd-buf

$40 constant CMD0      \ GO_IDLE_STATE
$48 constant CMD8      \ SEND_IF_COND
$77 constant CMD55     \ APP_CMD (used before ACMD commands)
$69 constant CMD41     \ SD_SEND_OP_COND (ACMD41)
$7A constant CMD58     \ READ_OCR
$50 constant CMD16     \ SET_BLOCKLEN
$51 constant CMD17     \ READ BLOCK
$58 constant CMD24     \ WRITE BLOCK

$FF constant DUMMY_BYTE


: sd-cmd ( cmd arg -- n )
	sd-sel
	swap
	>SD							\ CMD
	dup 24 rshift $ff and >SD   \ arg
	dup 16 rshift $ff and >SD
	dup 8 rshift $ff and >SD
	$ff and >SD
	$95 >SD						\ CRC

	100 0 do
		SD> dup $80 and 0= if
			sd-unsel
			$FF >SD
			unloop
			exit
		else
			drop 10 ms
		then
	loop
	sd-unsel
	$FF >SD
	-1
;

: BLOCK2ADDR ( block -- block ) 9 lshift ;

\ read 512 bytes of data into sd-buf from blk, returns 0 if ok -1 if error
: sd-read ( blk -- f )
	BLOCK2ADDR
	CMD17 swap sd-cmd
	0= if
		sd-sel
		begin sd> $fe = until	\ Waiting for the block to start
		512 0 do sd> sd-buf i + c! loop
	else
		sd-unsel
		." read cmd failed"
		$FF >sd
		-1
		exit
	then
	sd> sd> 2drop  \ checksum
	sd-unsel
	$FF >sd
	0
;

\ write 512 bytes of data that is in sd-buf at blk, returns 0 if ok -1 if error
: sd-write ( blk -- f )
	BLOCK2ADDR
	CMD24 swap sd-cmd
	0= if
		sd-sel
		$FE >sd
		512 0 do sd-buf i + c@ >sd loop
	else
		sd-unsel
		." write cmd failed"
		$FF >sd
		-1
		exit
	then
	$FF >sd	$FF >sd \ checksum
	\ check response
	sd> $1F and $05 <> if sd-unsel $FF >sd -1 exit then
	\ wait for write to finish
	begin sd> until
	sd-unsel
	$FF >sd
	0
;

: initialise-card-v2
	4 0 do sd> loop
	$AA <> if ." 3.3v not supported" 2drop drop exit then
	$01 <> if ." 3.3v not supported" 2drop exit then
	2drop
	." 3.3v supported"
;

: initialise-card-v1
    100 0 do
    	CMD55 0 sd-cmd drop
    	CMD41 0 sd-cmd
    	0= if leave then
    	i 99 = if cr ." Timeout waiting for v1.x card" else 10 ms then
    loop
    ." ready"
;

: sd-config
	sd-init
	5 ms

	10 0 do $ff >SD loop
	5 ms

	10 0 do
		CMD0 0 sd-cmd
		1 = if 1 leave then
		i 9 = if 0 then
	loop

 	1 <> if ." failed - not idle" exit then
	cr ." idle" cr

	300 ms
	CMD8 $000001AA sd-cmd
	case
		%001 of ." V2 " initialise-card-v2 endof
		%101 of ." V1 " initialise-card-v1 endof
		." not an sdcard: " . exit
	endcase
	cr

    \ Set block length to 512 (CMD16)
    CMD16 512 sd-cmd 0<> if ." failed to set block length" else ." block length set to 512" then

	cr ." SD config ok"
;

: sd-buf. 0= if sd-buf 511 cr dump else cr ." Error" then ;
: test-sd2 sd-read sd-buf. ;

\ pseudo random
7 variable seed
: random    ( -- x )  \ return a 32-bit random number x
    seed @
    dup 13 lshift xor
    dup 17 rshift xor
    dup 5  lshift xor
    dup seed !
;

: setseed   ( x -- )  \ seed the RNG with x
    dup 0= or         \ map 0 to -1
    seed !
;

: test-sdwrrd
	sd-config
	cr
	7 setseed
	512 0 do random sd-buf i + c! loop 				\ fill with random data
	1024 sd-write if ." error writing" exit then 	\ write to 512K address
	sd-buf 512 0 fill \ fill with zerojust in case
	1024 sd-read if ." error reading" exit then
	\ now check
	7 setseed
	512 0 do
		random $FF and
		sd-buf i + c@
		<> if ." Data did not match at: " i . unloop exit then
	loop
	." write and read passed" cr
;
