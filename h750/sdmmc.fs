\ SDMMC1 GPIO Configuration
\ PC8     ------> SDMMC1_D0
\ PC9     ------> SDMMC1_D1
\ PC10    ------> SDMMC1_D2
\ PC11    ------> SDMMC1_D3
\ PC12    ------> SDMMC1_CK
\ PD2     ------> SDMMC1_CMD

#require sdmmc1_defs.fs
#require ../lib_registers.fs
#require ../cycles.fs

12 bit constant CPSM_EN
: sdmmc-send-cmd ( respose-type cmd arg -- )
	SDMMC1_ARGR !
	$3F $300 or $400 or $800 or $1000 or $10000 or SDMMC1_CMDR bic!
	CPSM_EN or or SDMMC1_CMDR bis!
;

: sdmmc-init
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
	\ clear all static flags
	0 bit 2 bit or 6 bit or 7 bit or 21 bit or SDMMC1_ICR !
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
	sdmmc-clear-static-flags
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
	sdmmc-clear-static-flags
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
	sdmmc-clear-static-flags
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
	sdmmc-clear-static-flags
	SDMMC1_RESP1R_CARDSTATUS1? dup $00002000 $00004000 or $00008000 or and if ." resp6 error: " hex. $80000000 exit then
	16 rshift
;

0 constant CMD_GO_IDLE
2 constant CMD_2
3 constant CMD_3
7 constant CMD_7
8 constant CMD_8
9 constant CMD_9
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
	sdmmc-clear-static-flags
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

: sdmmc-read-blocks ( bufaddr blkaddr nblks -- errflg )
	0 SDMMC1_DCTRL !
	high_capacity_card @ not if swap 512 * swap then
	\ setup DPSM
	$FFFFFFFF SDMMC1_DTIMER !
	dup 512 * >r r@ SDMMC1_DLENR !
	$FFFF SDMMC1_DCTRL bic!
	%1001 SDMMC1_DCTRL_DBLOCKSIZE bis! \ 512byte block length
	SDMMC1_DCTRL_DTDIR bis!
	%11 SDMMC1_DCTRL_DTMODE bic!
	SDMMC1_DCTRL_DTEN bic!
	SDMMC1_CMDR_CMDTRANS bis!
	1 > if sdmmc-multiblockread else sdmmc-singleblockread then
	if rdrop drop true exit then
	r@  		\ -- buffer dataremaining
	swap 	 	\ -- dataremaining buffer
				\ read data into supplied buffer
	begin
		SDMMC1_STAR_RXOVERR? SDMMC1_STAR_DCRCFAIL? or
		SDMMC1_STAR_DTIMEOUT? or SDMMC1_STAR_DATAEND? or
		not
	while											\ -- dataremaining buffer
		over 32 >= SDMMC1_STAR_RXFIFOHF? and if
			32 0 do 								\ read the data from the fifo
				SDMMC1_FIFOR @   					\ -- dataremaining buffer data
				dup           $FF and 2 pick i + c!
				dup 8  rshift $FF and 2 pick i + 1 + c!
				dup 16 rshift $FF and 2 pick i + 2 + c!
				    24 rshift $FF and   over i + 3 + c!
			4 +loop
			32 + swap 32 - swap
		then
	repeat
	2drop

	SDMMC1_CMDR_CMDTRANS bic!

	\ Send stop transmission command in case of multiblock read
	r> 512 > SDMMC1_STAR_DATAEND? and if sdmmc-cmd-stoptransfer then

	\ check for errors
	SDMMC1_STAR_RXOVERR? SDMMC1_STAR_DCRCFAIL? or SDMMC1_STAR_DTIMEOUT? or
	if
		sdmmc-clear-static-flags
		true
		exit
	then

	false
;

512 32 + buffer: tbuf
tbuf 16 + $0F not and constant buf

: test-read
	sdmmc-init
	sdmmc-start
	buf 0 1 sdmmc-read-blocks if ." read failed" then
;
