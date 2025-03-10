\ SDMMC1 GPIO Configuration
\ PC8     ------> SDMMC1_D0
\ PC9     ------> SDMMC1_D1
\ PC10    ------> SDMMC1_D2
\ PC11    ------> SDMMC1_D3
\ PC12    ------> SDMMC1_CK
\ PD2     ------> SDMMC1_CMD

#require ../lib_registers.fs
#require sdmmc1_defs.fs
#require ../cycles.fs
#require ../dump.txt

12 bit constant CPSM_EN
: sdmmc-send-cmd ( respose-type cmd arg -- )
	SDMMC1_ARGR !
	$3F $300 or $400 or $800 or $1000 or $10000 or SDMMC1_CMDR bic!
	CPSM_EN or or SDMMC1_CMDR bis!
;

: sdmmc-init
	\ force reset of SDMMC1
	RCC_AHB3RSTR_SDMMC1RST bis!
	RCC_AHB3RSTR_SDMMC1RST bic!

	3 SDMMC1_POWER_PWRCTRL bic!

	init-cycles
	\ configure clock as PLL1 DIVQ
	$00020000 RCC _rPLLCFGR bis!
	\ enable clock
	$00010000 RCC _rAHB3ENR bis!

	\ enable ports C, D
	2 bit RCC _rAHB4ENR bis!
	3 bit RCC _rAHB4ENR bis!

	\ set up port C, D pins
	MODE_Alternate 8 PORTC set-moder
	MODE_Alternate 9 PORTC set-moder
	MODE_Alternate 10 PORTC set-moder
	MODE_Alternate 11 PORTC set-moder
	MODE_Alternate 12 PORTC set-moder
	MODE_Alternate 2 PORTD set-moder

	0 8 PORTC set-pupd
	0 9 PORTC set-pupd
	0 10 PORTC set-pupd
	0 11 PORTC set-pupd
	0 12 PORTC set-pupd
	0 2 PORTD set-pupd

	$0C 8 PORTC set-alternate
	$0C 9 PORTC set-alternate
	$0C 10 PORTC set-alternate
	$0C 11 PORTC set-alternate
	$0C 12 PORTC set-alternate
	$0C 2 PORTD set-alternate

	SPEED_VERYHIGH 8 PORTC set-opspeed
	SPEED_VERYHIGH 9 PORTC set-opspeed
	SPEED_VERYHIGH 10 PORTC set-opspeed
	SPEED_VERYHIGH 11 PORTC set-opspeed
	SPEED_VERYHIGH 12 PORTC set-opspeed
	SPEED_VERYHIGH 2 PORTD set-opspeed

	\ clear mask
	$3FF $1000 or $C000 or $10000 or $20000 or $40000 or $80000 or $300000 or SDMMC1_CLKCR_CLKDIV bic!
	\ set bits
	200000000 2 / 400000 / 				\ clkdiv to get 400KHz	where sdmmc_clk = 200MHz
	SDMMC1_CLKCR_CLKDIV bis!

	3 SDMMC1_POWER_PWRCTRL bis!
	\ wait 74 Cycles: required power up waiting time before starting the SD initialization sequence
  	2 ms
;

: sdmmc-clear-static-flags
	\ clear all static flags  [28, 21, 11:0]
	%111111111111 21 bit or 28 bit or SDMMC1_ICR !
;

: sdmmc-clear-static-cmd-flags
    \ SDMMC_FLAG_CCRCFAIL|SDMMC_FLAG_CTIMEOUT|SDMMC_FLAG_CMDREND|SDMMC_FLAG_CMDSENT|SDMMC_FLAG_BUSYD0END
	%11001001 21 bit or SDMMC1_ICR !
;

: sdmmc-clear-static-data-flags
	\ SDMMC_FLAG_DCRCFAIL|SDMMC_FLAG_DTIMEOUT|SDMMC_FLAG_TXUNDERR|SDMMC_FLAG_RXOVERR|
	\ SDMMC_FLAG_DATAEND|SDMMC_FLAG_DHOLD|SDMMC_FLAG_DBCKEND|SDMMC_FLAG_DABORT|
	\ SDMMC_FLAG_IDMATE|SDMMC_FLAG_IDMABTC
	1 bit 3 bit or 4 bit or 5 bit or 8 bit or 9 bit or 10 bit or 11 bit or 27 bit or 28 bit or SDMMC1_ICR !
;

: sdmmc-get-cmd-resp7 ( -- flg )
	5000 		\ timeout in ms
	begin
		SDMMC1_STAR_CCRCFAIL?
		SDMMC1_STAR_CMDREND? or
		SDMMC1_STAR_CTIMEOUT? or
		SDMMC1_STAR_CPSMACT? 0= or
		if true else 1 ms 1- dup 0= then
	until
	0= if $80000000 exit then   \ timeout
	SDMMC1_STAR_CTIMEOUT? if SDMMC1_ICR_CTIMEOUTC ! $04 exit then
	SDMMC1_STAR_CCRCFAIL? if SDMMC1_ICR_CCRCFAILC ! $01 exit then
	SDMMC1_STAR_CMDREND? if SDMMC1_ICR_CMDRENDC ! then
	0
;

: sdmmc-get-cmd-resp2 ( -- flg )
	5000 		\ timeout in ms
	begin
		SDMMC1_STAR_CCRCFAIL?
		SDMMC1_STAR_CMDREND? or
		SDMMC1_STAR_CTIMEOUT? or
		SDMMC1_STAR_CPSMACT? 0= or
		if true else 1 ms 1- dup 0= then
	until
	0= if $80000000 exit then   \ timeout
	SDMMC1_STAR_CTIMEOUT? if SDMMC1_ICR_CTIMEOUTC ! $04 exit then
	SDMMC1_STAR_CCRCFAIL? if SDMMC1_ICR_CCRCFAILC ! $01 exit then
	sdmmc-clear-static-cmd-flags
	0
;

: sdmmc-get-cmd-resp3 ( -- flg )
	5000 		\ timeout in ms
	begin
		SDMMC1_STAR_CCRCFAIL?
		SDMMC1_STAR_CMDREND? or
		SDMMC1_STAR_CTIMEOUT? or
		SDMMC1_STAR_CPSMACT? 0= or
		if true else 1 ms 1- dup 0= then
	until
	0= if $80000000 exit then   \ timeout
	SDMMC1_STAR_CTIMEOUT? if SDMMC1_ICR_CTIMEOUTC ! $04 exit then
	sdmmc-clear-static-cmd-flags
	0
;


\ errors that can be returned for resp1
\ SDMMC_OCR_ADDR_OUT_OF_RANGE        $80000000
\ SDMMC_OCR_ADDR_MISALIGNED          $40000000
\ SDMMC_OCR_BLOCK_LEN_ERR            $20000000
\ SDMMC_OCR_ERASE_SEQ_ERR            $10000000
\ SDMMC_OCR_BAD_ERASE_PARAM          $08000000
\ SDMMC_OCR_WRITE_PROT_VIOLATION     $04000000
\ SDMMC_OCR_LOCK_UNLOCK_FAILED       $01000000
\ SDMMC_OCR_COM_CRC_FAILED           $00800000
\ SDMMC_OCR_ILLEGAL_CMD              $00400000
\ SDMMC_OCR_CARD_ECC_FAILED          $00200000
\ SDMMC_OCR_CC_ERROR                 $00100000
\ SDMMC_OCR_GENERAL_UNKNOWN_ERROR    $00080000
\ SDMMC_OCR_STREAM_READ_UNDERRUN     $00040000
\ SDMMC_OCR_STREAM_WRITE_OVERRUN     $00020000
\ SDMMC_OCR_CID_CSD_OVERWRITE        $00010000
\ SDMMC_OCR_WP_ERASE_SKIP            $00008000
\ SDMMC_OCR_CARD_ECC_DISABLED        $00004000
\ SDMMC_OCR_ERASE_RESET              $00002000
\ SDMMC_OCR_AKE_SEQ_ERROR            $00000008
\ SDMMC_OCR_ERRORBITS                $FDFFE008
\ cmd timeout 4
\ cmd crcfail 1
\ general timrout $80000000

: sdmmc-get-cmd-resp1 ( cmd -- flg )
	5000 		\ timeout in ms
	begin
		SDMMC1_STAR_CCRCFAIL?
		SDMMC1_STAR_CMDREND? or
		SDMMC1_STAR_CTIMEOUT? or
		SDMMC1_STAR_BUSYD0END? or
		SDMMC1_STAR_CPSMACT? 0= or
		if true else 1 ms 1- dup 0= then
	until
	0= if drop $80000000 exit then   \ timeout
	SDMMC1_STAR_CTIMEOUT? if drop SDMMC1_ICR_CTIMEOUTC ! $04 exit then
	SDMMC1_STAR_CCRCFAIL? if drop SDMMC1_ICR_CCRCFAILC ! $01 exit then
	sdmmc-clear-static-cmd-flags
	SDMMC1_RESPCMDR_RESPCMD? <> if $02 exit then
	SDMMC1_RESP1R_CARDSTATUS1? $FDFFE008 and   \ and with error bits
;

: sdmmc-get-cmd-resp6 ( cmd -- rca )
	5000 		\ timeout in ms
	begin
		SDMMC1_STAR_CCRCFAIL?
		SDMMC1_STAR_CMDREND? or
		SDMMC1_STAR_CTIMEOUT? or
		SDMMC1_STAR_CPSMACT? 0= or
		if true else 1 ms 1- dup 0= then
	until
	0= if drop $80000000 exit then   \ timeout
	SDMMC1_STAR_CTIMEOUT? if drop SDMMC1_ICR_CTIMEOUTC ! $80000004 exit then
	SDMMC1_STAR_CCRCFAIL? if drop SDMMC1_ICR_CCRCFAILC ! $80000001 exit then
	SDMMC1_RESPCMDR_RESPCMD? <> if $80000001 exit then
	sdmmc-clear-static-cmd-flags
	SDMMC1_RESP1R_CARDSTATUS1? dup $00002000 $00004000 or $00008000 or and if ." resp6 error: " hex. $80000000 exit then
	16 rshift
;

0 constant CMD_GO_IDLE
2 constant CMD_2
3 constant CMD_3
7 constant CMD_7
8 constant CMD_8
9 constant CMD_9
13 constant CMD_13
16 constant CMD_16
17 constant CMD_17
18 constant CMD_18
41 constant CMD_41
55 constant CMD_55

$000 constant RESPONSE_NO
$100 constant RESPONSE_SHORT
$300 constant RESPONSE_LONG

0 variable v2_card
0 variable high_capacity_card
0 variable rca
0 variable cid0
0 variable cid1
0 variable cid2
0 variable cid3
0 variable csd0
0 variable csd1
0 variable csd2
0 variable csd3

\ cmd go idle state
: sdmmc-go-idle
	5000    \ timeout in ms
  	RESPONSE_NO CMD_GO_IDLE 0 sdmmc-send-cmd
	begin
		SDMMC1_STAR_CMDSENT? if true else 1 ms 1- dup 0= then
	until
	0= if $80000000 exit then   \ timeout
	sdmmc-clear-static-cmd-flags
	0
;

: sdmmc-setup-v2-card ( -- errflg )
	\ SEND CMD55 APP_CMD with RCA as 0
	RESPONSE_SHORT CMD_55 0 sdmmc-send-cmd
	CMD_55 sdmmc-get-cmd-resp1 dup if ." CMD55 #1 error response: " hex. true exit else drop then

	$FFFF
	begin
		\ SEND CMD55 APP_CMD with RCA as 0
		RESPONSE_SHORT CMD_55 0 sdmmc-send-cmd
		CMD_55 sdmmc-get-cmd-resp1 dup if ." CMD55 #2 error response: " hex. true exit else drop then

		\ SEND CMD41 APP_CMD with args VOLTAGE_WINDOW_SD, HIGH_CAPACITY, 1_8V_CAPACITY
		RESPONSE_SHORT CMD_41 $80100000 $40000000 or $01000000 or sdmmc-send-cmd
		sdmmc-get-cmd-resp3 dup if ." CMD41 error response: " hex. true exit else drop then
		SDMMC1_RESP1R_CARDSTATUS1? 31 rshift 1 =   \ is voltage ok
		swap 1- swap over 0= or
	until
	0= if ." Invalid voltage range" true exit then

	SDMMC1_RESP1R_CARDSTATUS1? $40000000 and if ." High capacity card" cr true high_capacity_card ! then
	false
;

: sdmmc-init-card ( -- errflg )
	SDMMC1_POWER @ %11 and %11 <> if ." power not on" true exit then

	RESPONSE_LONG CMD_2 0 sdmmc-send-cmd
	sdmmc-get-cmd-resp2 dup if ." CMD2 error response: " hex. true exit else drop then
	\ Get Card identification number data
	SDMMC1_RESP1R_CARDSTATUS1? cid0 ! SDMMC1_RESP2R_CARDSTATUS2? cid1 !	SDMMC1_RESP3R_CARDSTATUS3? cid2 ! SDMMC1_RESP4R_CARDSTATUS4? cid3 !
	\ ." CID: " cid0 @ hex. cid1 @ hex. cid2 @ hex. cid3 @ hex. cr

	RESPONSE_SHORT CMD_3 0 sdmmc-send-cmd
	CMD_3 sdmmc-get-cmd-resp6 dup $80000000 and if ." CMD3 init card error: " hex. true exit then
	rca !
	\ ." RCA:" rca @ hex. cr

	RESPONSE_LONG CMD_9 rca @ 16 lshift sdmmc-send-cmd
	sdmmc-get-cmd-resp2 dup if ." CMD9 error response: " hex. true exit else drop then
	\ Get Card specific data
	SDMMC1_RESP1R_CARDSTATUS1? csd0 ! SDMMC1_RESP2R_CARDSTATUS2? csd1 !	SDMMC1_RESP3R_CARDSTATUS3? csd2 ! SDMMC1_RESP4R_CARDSTATUS4? csd3 !
	\ ." CSD: " csd0 @ hex. csd1 @ hex. csd2 @ hex. csd3 @ hex. cr

	\ select the card
	RESPONSE_SHORT CMD_7 rca @ 16 lshift sdmmc-send-cmd
	CMD_7 sdmmc-get-cmd-resp1 dup if ." CMD7 error response: " hex. true exit else drop then
	false
;

$01 constant SD_CARD_READY           \ Card state is ready
$02 constant SD_CARD_IDENTIFICATION  \ Card is in identification state
$03 constant SD_CARD_STANDBY         \ Card is in standby state
$04 constant SD_CARD_TRANSFER        \ Card is in transfer state
$05 constant SD_CARD_SENDING         \ Card is sending an operation
$06 constant SD_CARD_RECEIVING       \ Card is receiving operation information
$07 constant SD_CARD_PROGRAMMING     \ Card is in programming state
$08 constant SD_CARD_DISCONNECTED    \ Card is disconnected
$FF constant SD_CARD_ERROR           \ Card response Error
: sdmmc-get-cardstate ( -- state )
	RESPONSE_SHORT CMD_13 rca @ 16 lshift sdmmc-send-cmd
	CMD_13 sdmmc-get-cmd-resp1 dup if ." CMD13 error response: " hex. true exit else drop then
	SDMMC1_RESP1R_CARDSTATUS1? 9 rshift $0F and
;

: sdmmc-wait-ready ( -- errflg )
	$00100000 0 do
		sdmmc-get-cardstate SD_CARD_TRANSFER = if unloop false exit then
	loop
	." wait ready timed out: " sdmmc-get-cardstate hex.
	true
;

: sdmmc-start
	sdmmc-go-idle if ." failed first go idle" exit then
	\ CMD8
	RESPONSE_SHORT CMD_8 $1AA sdmmc-send-cmd
	sdmmc-get-cmd-resp7
	if
		false v2_card !
		sdmmc-go-idle if ." failed second go idle" exit then
	else
		true v2_card !
	then

	v2_card @ if
		sdmmc-setup-v2-card if ." V2 setup failed" exit then
		." V2 card" cr
		sdmmc-init-card if ." Init card failed" exit then
	else
		." V1 card" cr
	then

	\ print out some info about this card
	." Device size Mbytes: "
	high_capacity_card @ if
		csd1 @ $0000003F and 16 lshift csd2 @ $FFFF0000 and 16 rshift or
	else
		csd1 @ $000003FF and 2 lshift csd2 @ $C0000000 and 30 rshift or
	then
	1+ 512 * 1024 / u.
	cr

	\ set blocksize 512
	RESPONSE_SHORT CMD_16 512 sdmmc-send-cmd
	CMD_16 sdmmc-get-cmd-resp1 dup if ." Set Block size error response: " hex. exit else drop then

	\ check card state
	sdmmc-wait-ready if ." card is not ready" then
;

: sdmmc-multiblockread ( blkaddr -- errflg )
	." WARNING multiblock not implemented yet"
	RESPONSE_SHORT CMD_18 rot sdmmc-send-cmd
	CMD_18 sdmmc-get-cmd-resp1 dup if ." CMD18 error response: " hex. true exit else drop then
	false
;

: sdmmc-singleblockread ( blkaddr -- errflg )
	RESPONSE_SHORT CMD_17 rot sdmmc-send-cmd
	CMD_17 sdmmc-get-cmd-resp1 dup if ." CMD17 error response: " hex. true exit else drop then
	false
;

: sdmmc-cmd-stoptransfer ." multiblock not implemented yet" ( TODO ) ;

\ : sdmmc-read-blocks ( bufaddr blk# nblks -- errflg )
\ 	0 SDMMC1_DCTRL !
\ 	high_capacity_card @ not if swap 512 * swap then
\ 	\ setup DPSM
\ 	$FFFFFFFF SDMMC1_DTIMER !
\ 	dup 512 * >r r@ SDMMC1_DLENR !
\ 	$FFFF SDMMC1_DCTRL bic!
\ 	%1001 SDMMC1_DCTRL_DBLOCKSIZE bis! \ 512byte block length
\ 	SDMMC1_DCTRL_DTDIR bis!
\ 	%11 SDMMC1_DCTRL_DTMODE bic!
\ 	SDMMC1_DCTRL_DTEN bic!
\ 	SDMMC1_CMDR_CMDTRANS bis!
\ 	1 > if sdmmc-multiblockread else sdmmc-singleblockread then
\ 	if rdrop drop sdmmc-clear-static-flags true exit then
\ 	r@  		\ -- buffer dataremaining
\ 	swap 	 	\ -- dataremaining buffer
\ 				\ read data into supplied buffer
\ 	begin
\ 		SDMMC1_STAR_RXOVERR? SDMMC1_STAR_DCRCFAIL? or
\ 		SDMMC1_STAR_DTIMEOUT? or SDMMC1_STAR_DATAEND? or
\ 		not
\ 	while											\ -- dataremaining buffer
\ 		over 32 >= SDMMC1_STAR_RXFIFOHF? and if
\ 			32 0 do 								\ read the data from the fifo
\ 				SDMMC1_FIFOR @   					\ -- dataremaining buffer data
\ 				dup           $FF and 2 pick i + c!
\ 				dup 8  rshift $FF and 2 pick i + 1 + c!
\ 				dup 16 rshift $FF and 2 pick i + 2 + c!
\ 				    24 rshift $FF and   over i + 3 + c!
\ 			4 +loop
\ 			32 + swap 32 - swap
\ 		then
\ 	repeat
\ 	2drop

\ 	SDMMC1_CMDR_CMDTRANS bic!

\ 	\ Send stop transmission command in case of multiblock read
\ 	r> 512 > SDMMC1_STAR_DATAEND? and if sdmmc-cmd-stoptransfer then

\ 	\ check for errors
\ 	SDMMC1_STAR_RXOVERR? SDMMC1_STAR_DCRCFAIL? or SDMMC1_STAR_DTIMEOUT? or
\ 	if
\		." errors detected: " SDMMC1_STAR @ hex.
\ 		sdmmc-clear-static-flags
\ 		true
\ 		exit
\ 	then
\	sdmmc-clear-static-data-flags
\	sdmmc-wait-ready if ." card is not ready after read" true exit then
\ 	false
\ ;

512 16 + buffer: tsdbuf
\ get a 16 byte aligned buffer, only needed for dumps to be nice
tsdbuf 16 + $0F not and constant sdbuf

\ read a single block into the sdbuf
: sdmmc-read-block ( blk# -- errflg )
	0 SDMMC1_DCTRL !
	high_capacity_card @ not if 512 * then
	\ setup DPSM
	$FFFFFFFF SDMMC1_DTIMER !
	512 SDMMC1_DLENR !
	\ $FFFF SDMMC1_DCTRL bic!
	%1001 SDMMC1_DCTRL_DBLOCKSIZE bis! \ 512byte block length
	SDMMC1_DCTRL_DTDIR bis!
	\ %11 SDMMC1_DCTRL_DTMODE bic!
	\ SDMMC1_DCTRL_DTEN bic!
	SDMMC1_CMDR_CMDTRANS bis!
	sdmmc-singleblockread if sdmmc-clear-static-flags true exit then

	\ read data into sdbuf
	512 sdbuf										\ -- dataremaining buffer
	begin
		SDMMC1_STAR_RXOVERR? SDMMC1_STAR_DCRCFAIL? or
		SDMMC1_STAR_DTIMEOUT? or SDMMC1_STAR_DATAEND? or
		not
	while											\ -- dataremaining buffer
		over 32 >= SDMMC1_STAR_RXFIFOHF? and if
			32 0 do 								\ read the data from the fifo
				SDMMC1_FIFOR @   					\ -- dataremaining buffer data32
				dup           $FF and 2 pick i + c!
				dup 8  rshift $FF and 2 pick i + 1 + c!
				dup 16 rshift $FF and 2 pick i + 2 + c!
				    24 rshift $FF and   over i + 3 + c!
			4 +loop
			32 + swap 32 - swap  					\ -- dataremaining-32 buffer+32
		then
		\ TODO check for timeout and sdmmc-clear-static-flags

	repeat
	2drop

	SDMMC1_CMDR_CMDTRANS bic!

	\ check for errors
	SDMMC1_STAR_RXOVERR? SDMMC1_STAR_DCRCFAIL? or SDMMC1_STAR_DTIMEOUT? or
	if ." errors detected: " SDMMC1_STAR @ hex. sdmmc-clear-static-flags true exit then
	sdmmc-clear-static-data-flags

	sdmmc-wait-ready if ." card is not ready after read" true exit then
	false
;

\ compatibility with fat32
: sd-read sdmmc-read-block ;
: sd-init sdmmc-init ;
: sd-config sdmmc-start ;
: sd-buf sdbuf ;

: sdbuf. 0= if sdbuf 511 cr dump else cr ." Error" then ;
: test-read1 ( blk# -- ) sdmmc-read-block sdbuf. ;
: test-sdmmc sdmmc-init sdmmc-start ;
