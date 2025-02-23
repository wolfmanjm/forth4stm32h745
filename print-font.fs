: 2d-array ( #x #y -- )
  2dup * cells s" buffer: (array) (array)" evaluate
  <builds , ( addr ) swap , ( #x ) , ( #y )
  does> ( x y -- addr )
  >r ( x y R: addr-to-structure )
  ( check bounds yourself )
  r@ cell+ @ ( #x ) * + cells
  r> @ ( offset addr ) +
;

8 8 2d-array fa

: clear-2darray
	8 0 do 8 0 do 0 j i fa ! loop loop
;

: print-font ( char -- )
	clear-2darray
	255 and 6 *
	5x7FONT +
	5 0 do
		dup i + c@
		8 0 do
			dup
			1 i lshift and
			j i fa !
		loop
		drop
	loop
	drop

	cr
	8 0 do
		6 0 do
			i j fa @ if ." *" else space then
		loop
		cr
	loop
;

: print-fonts
	$80 $00 do
		i print-font
	loop
;
