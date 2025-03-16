\ gpio-simple.fs

#require lib_registers.fs

: setbit 1 swap lshift ;  \ Calculates the value for bit 0 (LSB) to bit 31 (MSB)

\ create a pin definition ( port pin -- addr ; -- pin port)
: pin <builds , , does> dup @ swap 1 cells + @ ;
\ eg PORTA 0 pin button1
\ eg PORTC 13 pin led1

\ set pin to output
: output ( pin port -- )
    MODE_OUTPUT -rot set-moder \ takes mode pin port
;

\ set output pin to opendrain
: opendrain ( pin port -- )
	>R %1 over lshift r@ _pOTYPER bic! 	\ clear ..
	%1 swap lshift R> _pOTYPER bis!		\ .. set opendrain
;

\ set pin to input
: input ( pin port -- )
    MODE_INPUT -rot set-moder \ takes mode pin port
;

\ set input pin to pull up
: pu ( pin port -- )
	>R 2* %11 over lshift r@ _pPUPDR bic! 	\ clear ..
	%01 swap lshift R> _pPUPDR bis!			\ .. set pullup
;

\ set input pin to pull down
: pd ( pinmsk port -- )
	>R 2* %11 over lshift r@ _pPUPDR bic! 	\ clear ..
	%10 swap lshift R> _pPUPDR bis!			\ .. set pulldown
;

\ set given pin to value
: set ( value pin port -- )
	\ _pODR
	\ swap bit swap
	\ rot         \ move value to tos
	\ 0= if bic! else bis! then
	\ BSRR version is atomic and does not need a read modify write cycle
	_pBSRR swap bit swap rot
	0= if swap 16 lshift swap then
	!
;

\ is given pin set
: set? ( pin port -- ? )
	_pIDR swap bit swap bit@
;

\ define builtin pins
\ PORTE 3 pin led
\ PORTC 13 pin switch1

\ : bsp-init
\ 	PORTE enable-port
\ 	PORTC enable-port
\ 	led output
\ 	switch1 input
\ ;

\ #require cycles.fs

\ 0 variable cnt
\ : gpio-test
\ 	init-cycles
\ 	bsp-init
\ 	begin
\ 		$04 cnt bit@ led set

\ 		200 ms

\ 		1 cnt +!

\ 		switch1 set? if ." button pressed" exit then
\ 		key?
\ 	until
\ ;
