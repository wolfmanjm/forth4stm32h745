
\ A 32 bit cycle counter available on most M3/M4/M7 targets

$E0001000 constant DWT_CONTROL
$E0001004 constant DWT_CYCCNT
$E0001FB0 constant DWT_LAR
$E000EDFC constant SCB_DEMCR

\ presume 400MHz on M7
400 variable cycles_per_us
: init-cycles ( -- )

  $C5ACCE55 DWT_LAR !     \ Unlock
  $01000000 SCB_DEMCR !   \ Enable Data Watchpoint and Trace (DWT) module
          0 DWT_CYCCNT !  \ Reset the counter
          1 DWT_CONTROL ! \ Enable the counter

  \ if we are on an m4 then it is 200MHz, however is-m4 may not be defined on a H750 etc
  s" is-m4" find drop 0<> if is-m4 else 0 then
  if 200 cycles_per_us ! then
;

: cycles ( -- u ) DWT_CYCCNT @ ;

\ with 400MHz one cycle is 2.5ns 400 cycles is 1us
\ with 200MHz one cycle is 5ns 200 cycles is 1us
: delay-cycles ( cycles -- )
  cycles ( cycles start )
  begin
    pause
    2dup ( cycles start cycles start )
    cycles ( cycles start cycles start current )
    swap - ( cycles start cycles elapsed )
    u<=
  until
  2drop
;

: ms ( msdelay -- ) 1000 * cycles_per_us @ * delay-cycles ;
: us ( usdelay -- ) cycles_per_us @ * delay-cycles ;
