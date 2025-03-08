64000000 constant HSI_VALUE  \ 64MHz
4000000 constant CSI_VALUE   \ 4MHz
25000000 constant HSE_VALUE  \ 25Mhz xtal

7 3 lshift constant RCC_CFGR_SWS

$58024400  	   constant RCC_BASE
RCC_BASE $00 + constant RCC_CR
RCC_BASE $10 + constant RCC_CFGR
RCC_BASE $18 + constant RCC_D1CFGR
RCC_BASE $1C + constant RCC_D2CFGR
RCC_BASE $20 + constant RCC_D3CFGR
RCC_BASE $28 + constant RCC_PLLCKSELR
RCC_BASE $2C + constant RCC_PLLCFGR
RCC_BASE $30 + constant RCC_PLL1DIVR
RCC_BASE $54 + constant RCC_D2CCIP2R
RCC_BASE $E0 + constant RCC_AHB4ENR
RCC_BASE $E8 + constant RCC_APB1ENR
RCC_BASE $F0 + constant RCC_APB2ENR

0 variable rcc_pllm
0 variable rcc_plln
0 variable rcc_pllp
0 variable rcc_pllq
0 variable rcc_pllsrc
0 variable rcc_pll1vco
: get-pll
	RCC_PLLCKSELR @ %11 and dup rcc_pllsrc !		\ pllsource
	RCC_PLLCKSELR @ %111111 4 lshift and 4 rshift   \ pllm
	dup rcc_pllm !
	swap case
		%10 of HSE_VALUE endof
		%00 of HSI_VALUE endof
		%01 of CSI_VALUE endof
	endcase

	swap / RCC_PLL1DIVR @ $1FF and 1+						\ PLLN pllvco
	dup rcc_plln !
	*

	dup rcc_pll1vco ! 										\ store vco

	RCC_PLL1DIVR @ %1111111 9 lshift and 9 rshift 1+  		\ pllp
	dup rcc_pllp !
	/
;

: get-pllq
	RCC_PLL1DIVR @ $007F0000 and 16 rshift 1+ dup rcc_pllq !	 \ pllq
	rcc_pll1vco @ swap /
;

: pll.
	cr ." PLL Freq: " get-pll .
	cr ." PLL src: "
	rcc_pllsrc @ case
		%10 of ." HSE: " HSE_VALUE . endof
		%00 of ." HSI: " HSI_VALUE . endof
		%01 of ." CSI: " CSI_VALUE . endof
	endcase
	cr ." PLLM: " rcc_pllm @ .
	cr ." PLLN: " rcc_plln @ .
	cr ." PLLP: " rcc_pllp @ .
	cr ." PLLQ: " get-pllq drop  rcc_pllq @ .
;

: get-clk-src RCC_CFGR @ RCC_CFGR_SWS and 3 rshift ;

\ 000: HSI used as system clock (hsi_ck) (default after reset)
\ 001: CSI used as system clock (csi_ck)
\ 010: HSE used as system clock (hse_ck)
\ 011: PLL1 used as system clock (pll1_p_ck)

: get_system_core_clock
	get-clk-src
	case
		%000 of HSI_VALUE endof
		%001 of CSI_VALUE endof
		%010 of HSE_VALUE endof
		%011 of get-pll endof
	endcase
;

