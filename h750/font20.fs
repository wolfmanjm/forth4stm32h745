\ Emulate c, which is not available in hardware on some chips.
\ 0 variable c,collection
\ : ec, ( c -- )
\     c,collection @ ?dup
\     if $FF and swap 8 lshift or h,
\         0 c,collection !
\     else
\         $100 or c,collection !
\     then
\ ;
\ : ecalign ( -- ) c,collection @ if 0 ec, then ;

create FONT20
    14 ec, 20 ec,

    \ @0 ' ' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @40 '!' (14 pixels wide)
    $00 ec, $00 ec,
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $02 ec, $00 ec, \       #
    $02 ec, $00 ec, \       #
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @80 '"' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $1C ec, $E0 ec, \    ###  ###
    $1C ec, $E0 ec, \    ###  ###
    $1C ec, $E0 ec, \    ###  ###
    $08 ec, $40 ec, \     #    #
    $08 ec, $40 ec, \     #    #
    $08 ec, $40 ec, \     #    #
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @120 '#' (14 pixels wide)
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $C0 ec, \     ##  ##
    $3F ec, $F0 ec, \   ##########
    $3F ec, $F0 ec, \   ##########
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $C0 ec, \     ##  ##
    $3F ec, $F0 ec, \   ##########
    $3F ec, $F0 ec, \   ##########
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $C0 ec, \     ##  ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @160 '$' (14 pixels wide)
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $07 ec, $E0 ec, \      ######
    $0F ec, $E0 ec, \     #######
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $00 ec, \    ##
    $1F ec, $00 ec, \    #####
    $0F ec, $C0 ec, \     ######
    $00 ec, $E0 ec, \         ###
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $1F ec, $C0 ec, \    #######
    $1F ec, $80 ec, \    ######
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @200 '%' (14 pixels wide)
    $00 ec, $00 ec,
    $1C ec, $00 ec, \    ###
    $22 ec, $00 ec, \   #   #
    $22 ec, $00 ec, \   #   #
    $22 ec, $00 ec, \   #   #
    $1C ec, $60 ec, \    ###   ##
    $01 ec, $E0 ec, \        ####
    $0F ec, $80 ec, \     #####
    $3C ec, $00 ec, \   ####
    $31 ec, $C0 ec, \   ##   ###
    $02 ec, $20 ec, \       #   #
    $02 ec, $20 ec, \       #   #
    $02 ec, $20 ec, \       #   #
    $01 ec, $C0 ec, \        ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @240 '&' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $03 ec, $E0 ec, \       #####
    $0F ec, $E0 ec, \     #######
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $06 ec, $00 ec, \      ##
    $0F ec, $30 ec, \     ####  ##
    $1F ec, $F0 ec, \    #########
    $19 ec, $E0 ec, \    ##  ####
    $18 ec, $C0 ec, \    ##   ##
    $1F ec, $F0 ec, \    #########
    $07 ec, $B0 ec, \      #### ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @280 ''' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $03 ec, $80 ec, \       ###
    $03 ec, $80 ec, \       ###
    $03 ec, $80 ec, \       ###
    $01 ec, $00 ec, \        #
    $01 ec, $00 ec, \        #
    $01 ec, $00 ec, \        #
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @320 '(' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $01 ec, $80 ec, \        ##
    $01 ec, $80 ec, \        ##
    $01 ec, $80 ec, \        ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $01 ec, $80 ec, \        ##
    $01 ec, $80 ec, \        ##
    $01 ec, $80 ec, \        ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @360 ')' (14 pixels wide)
    $00 ec, $00 ec,
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @400 '*' (14 pixels wide)
    $00 ec, $00 ec,
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $1B ec, $60 ec, \    ## ## ##
    $1F ec, $E0 ec, \    ########
    $07 ec, $80 ec, \      ####
    $07 ec, $80 ec, \      ####
    $0F ec, $C0 ec, \     ######
    $0C ec, $C0 ec, \     ##  ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @440 '+' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $3F ec, $F0 ec, \   ##########
    $3F ec, $F0 ec, \   ##########
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @480 ' ec,' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $03 ec, $80 ec, \       ###
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $04 ec, $00 ec, \      #
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @520 '-' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3F ec, $E0 ec, \   #########
    $3F ec, $E0 ec, \   #########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @560 '.' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $03 ec, $80 ec, \       ###
    $03 ec, $80 ec, \       ###
    $03 ec, $80 ec, \       ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @600 '/' (14 pixels wide)
    $00 ec, $60 ec, \          ##
    $00 ec, $60 ec, \          ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $01 ec, $80 ec, \        ##
    $01 ec, $80 ec, \        ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $18 ec, $00 ec, \    ##
    $18 ec, $00 ec, \    ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @640 '0' (14 pixels wide)
    $00 ec, $00 ec,
    $0F ec, $80 ec, \     #####
    $1F ec, $C0 ec, \    #######
    $18 ec, $C0 ec, \    ##   ##
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $18 ec, $C0 ec, \    ##   ##
    $1F ec, $C0 ec, \    #######
    $0F ec, $80 ec, \     #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @680 '1' (14 pixels wide)
    $00 ec, $00 ec,
    $03 ec, $00 ec, \       ##
    $1F ec, $00 ec, \    #####
    $1F ec, $00 ec, \    #####
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @720 '2' (14 pixels wide)
    $00 ec, $00 ec,
    $0F ec, $80 ec, \     #####
    $1F ec, $C0 ec, \    #######
    $38 ec, $E0 ec, \   ###   ###
    $30 ec, $60 ec, \   ##     ##
    $00 ec, $60 ec, \          ##
    $00 ec, $C0 ec, \         ##
    $01 ec, $80 ec, \        ##
    $03 ec, $00 ec, \       ##
    $06 ec, $00 ec, \      ##
    $0C ec, $00 ec, \     ##
    $18 ec, $00 ec, \    ##
    $3F ec, $E0 ec, \   #########
    $3F ec, $E0 ec, \   #########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @760 '3' (14 pixels wide)
    $00 ec, $00 ec,
    $0F ec, $80 ec, \     #####
    $3F ec, $C0 ec, \   ########
    $30 ec, $E0 ec, \   ##    ###
    $00 ec, $60 ec, \          ##
    $00 ec, $E0 ec, \         ###
    $07 ec, $C0 ec, \      #####
    $07 ec, $C0 ec, \      #####
    $00 ec, $E0 ec, \         ###
    $00 ec, $60 ec, \          ##
    $00 ec, $60 ec, \          ##
    $60 ec, $E0 ec, \  ##     ###
    $7F ec, $C0 ec, \  #########
    $3F ec, $80 ec, \   #######
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @800 '4' (14 pixels wide)
    $00 ec, $00 ec,
    $01 ec, $C0 ec, \        ###
    $03 ec, $C0 ec, \       ####
    $03 ec, $C0 ec, \       ####
    $06 ec, $C0 ec, \      ## ##
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $C0 ec, \     ##  ##
    $18 ec, $C0 ec, \    ##   ##
    $30 ec, $C0 ec, \   ##    ##
    $3F ec, $E0 ec, \   #########
    $3F ec, $E0 ec, \   #########
    $00 ec, $C0 ec, \         ##
    $03 ec, $E0 ec, \       #####
    $03 ec, $E0 ec, \       #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @840 '5' (14 pixels wide)
    $00 ec, $00 ec,
    $1F ec, $C0 ec, \    #######
    $1F ec, $C0 ec, \    #######
    $18 ec, $00 ec, \    ##
    $18 ec, $00 ec, \    ##
    $1F ec, $80 ec, \    ######
    $1F ec, $C0 ec, \    #######
    $18 ec, $E0 ec, \    ##   ###
    $00 ec, $60 ec, \          ##
    $00 ec, $60 ec, \          ##
    $00 ec, $60 ec, \          ##
    $30 ec, $E0 ec, \   ##    ###
    $3F ec, $C0 ec, \   ########
    $1F ec, $80 ec, \    ######
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @880 '6' (14 pixels wide)
    $00 ec, $00 ec,
    $03 ec, $E0 ec, \       #####
    $0F ec, $E0 ec, \     #######
    $1E ec, $00 ec, \    ####
    $18 ec, $00 ec, \    ##
    $38 ec, $00 ec, \   ###
    $37 ec, $80 ec, \   ## ####
    $3F ec, $C0 ec, \   ########
    $38 ec, $E0 ec, \   ###   ###
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $18 ec, $E0 ec, \    ##   ###
    $1F ec, $C0 ec, \    #######
    $07 ec, $80 ec, \      ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @920 '7' (14 pixels wide)
    $00 ec, $00 ec,
    $3F ec, $E0 ec, \   #########
    $3F ec, $E0 ec, \   #########
    $30 ec, $60 ec, \   ##     ##
    $00 ec, $60 ec, \          ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $01 ec, $80 ec, \        ##
    $01 ec, $80 ec, \        ##
    $01 ec, $80 ec, \        ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @960 '8' (14 pixels wide)
    $00 ec, $00 ec,
    $0F ec, $80 ec, \     #####
    $1F ec, $C0 ec, \    #######
    $38 ec, $E0 ec, \   ###   ###
    $30 ec, $60 ec, \   ##     ##
    $38 ec, $E0 ec, \   ###   ###
    $1F ec, $C0 ec, \    #######
    $1F ec, $C0 ec, \    #######
    $38 ec, $E0 ec, \   ###   ###
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $38 ec, $E0 ec, \   ###   ###
    $1F ec, $C0 ec, \    #######
    $0F ec, $80 ec, \     #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1000 '9' (14 pixels wide)
    $00 ec, $00 ec,
    $0F ec, $00 ec, \     ####
    $1F ec, $C0 ec, \    #######
    $38 ec, $C0 ec, \   ###   ##
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $38 ec, $E0 ec, \   ###   ###
    $1F ec, $E0 ec, \    ########
    $0F ec, $60 ec, \     #### ##
    $00 ec, $E0 ec, \         ###
    $00 ec, $C0 ec, \         ##
    $03 ec, $C0 ec, \       ####
    $3F ec, $80 ec, \   #######
    $3E ec, $00 ec, \   #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1040 ':' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $03 ec, $80 ec, \       ###
    $03 ec, $80 ec, \       ###
    $03 ec, $80 ec, \       ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $03 ec, $80 ec, \       ###
    $03 ec, $80 ec, \       ###
    $03 ec, $80 ec, \       ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1080 ';' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $01 ec, $C0 ec, \        ###
    $01 ec, $C0 ec, \        ###
    $01 ec, $C0 ec, \        ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $03 ec, $80 ec, \       ###
    $03 ec, $00 ec, \       ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $04 ec, $00 ec, \      #
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1120 '<' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $30 ec, \           ##
    $00 ec, $F0 ec, \         ####
    $03 ec, $C0 ec, \       ####
    $07 ec, $00 ec, \      ###
    $1C ec, $00 ec, \    ###
    $78 ec, $00 ec, \  ####
    $1C ec, $00 ec, \    ###
    $07 ec, $00 ec, \      ###
    $03 ec, $C0 ec, \       ####
    $00 ec, $F0 ec, \         ####
    $00 ec, $30 ec, \           ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1160 '=' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $7F ec, $F0 ec, \  ###########
    $7F ec, $F0 ec, \  ###########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $7F ec, $F0 ec, \  ###########
    $7F ec, $F0 ec, \  ###########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1200 '>' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $30 ec, $00 ec, \   ##
    $3C ec, $00 ec, \   ####
    $0F ec, $00 ec, \     ####
    $03 ec, $80 ec, \       ###
    $00 ec, $E0 ec, \         ###
    $00 ec, $78 ec, \          ####
    $00 ec, $E0 ec, \         ###
    $03 ec, $80 ec, \       ###
    $0F ec, $00 ec, \     ####
    $3C ec, $00 ec, \   ####
    $30 ec, $00 ec, \   ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1240 '?' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $0F ec, $80 ec, \     #####
    $1F ec, $C0 ec, \    #######
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $00 ec, $60 ec, \          ##
    $01 ec, $C0 ec, \        ###
    $03 ec, $80 ec, \       ###
    $03 ec, $00 ec, \       ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1280 '@' (14 pixels wide)
    $00 ec, $00 ec,
    $03 ec, $80 ec, \       ###
    $0C ec, $80 ec, \     ##  #
    $08 ec, $40 ec, \     #    #
    $10 ec, $40 ec, \    #     #
    $10 ec, $40 ec, \    #     #
    $11 ec, $C0 ec, \    #   ###
    $12 ec, $40 ec, \    #  #  #
    $12 ec, $40 ec, \    #  #  #
    $12 ec, $40 ec, \    #  #  #
    $11 ec, $C0 ec, \    #   ###
    $10 ec, $00 ec, \    #
    $08 ec, $00 ec, \     #
    $08 ec, $40 ec, \     #    #
    $07 ec, $80 ec, \      ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1320 'A' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $1F ec, $80 ec, \    ######
    $1F ec, $80 ec, \    ######
    $03 ec, $80 ec, \       ###
    $06 ec, $C0 ec, \      ## ##
    $06 ec, $C0 ec, \      ## ##
    $0C ec, $C0 ec, \     ##  ##
    $0C ec, $60 ec, \     ##   ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $30 ec, $30 ec, \   ##      ##
    $78 ec, $78 ec, \  ####    ####
    $78 ec, $78 ec, \  ####    ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1360 'B' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3F ec, $80 ec, \   #######
    $3F ec, $C0 ec, \   ########
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $E0 ec, \    ##   ###
    $1F ec, $C0 ec, \    #######
    $1F ec, $E0 ec, \    ########
    $18 ec, $70 ec, \    ##    ###
    $18 ec, $30 ec, \    ##     ##
    $18 ec, $30 ec, \    ##     ##
    $3F ec, $F0 ec, \   ##########
    $3F ec, $E0 ec, \   #########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1400 'C' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $B0 ec, \      #### ##
    $0F ec, $F0 ec, \     ########
    $1C ec, $70 ec, \    ###   ###
    $38 ec, $30 ec, \   ###     ##
    $30 ec, $00 ec, \   ##
    $30 ec, $00 ec, \   ##
    $30 ec, $00 ec, \   ##
    $30 ec, $00 ec, \   ##
    $38 ec, $30 ec, \   ###     ##
    $1C ec, $70 ec, \    ###   ###
    $0F ec, $E0 ec, \     #######
    $07 ec, $C0 ec, \      #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1440 'D' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $7F ec, $80 ec, \  ########
    $7F ec, $C0 ec, \  #########
    $30 ec, $E0 ec, \   ##    ###
    $30 ec, $70 ec, \   ##     ###
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $70 ec, \   ##     ###
    $30 ec, $E0 ec, \   ##    ###
    $7F ec, $C0 ec, \  #########
    $7F ec, $80 ec, \  ########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1480 'E' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3F ec, $F0 ec, \   ##########
    $3F ec, $F0 ec, \   ##########
    $18 ec, $30 ec, \    ##     ##
    $18 ec, $30 ec, \    ##     ##
    $19 ec, $80 ec, \    ##  ##
    $1F ec, $80 ec, \    ######
    $1F ec, $80 ec, \    ######
    $19 ec, $80 ec, \    ##  ##
    $18 ec, $30 ec, \    ##     ##
    $18 ec, $30 ec, \    ##     ##
    $3F ec, $F0 ec, \   ##########
    $3F ec, $F0 ec, \   ##########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1520 'F' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3F ec, $F0 ec, \   ##########
    $3F ec, $F0 ec, \   ##########
    $18 ec, $30 ec, \    ##     ##
    $18 ec, $30 ec, \    ##     ##
    $19 ec, $80 ec, \    ##  ##
    $1F ec, $80 ec, \    ######
    $1F ec, $80 ec, \    ######
    $19 ec, $80 ec, \    ##  ##
    $18 ec, $00 ec, \    ##
    $18 ec, $00 ec, \    ##
    $3F ec, $00 ec, \   ######
    $3F ec, $00 ec, \   ######
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1560 'G' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $B0 ec, \      #### ##
    $1F ec, $F0 ec, \    #########
    $18 ec, $70 ec, \    ##    ###
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $00 ec, \   ##
    $30 ec, $00 ec, \   ##
    $31 ec, $F8 ec, \   ##   ######
    $31 ec, $F8 ec, \   ##   ######
    $30 ec, $30 ec, \   ##      ##
    $18 ec, $30 ec, \    ##     ##
    $1F ec, $F0 ec, \    #########
    $07 ec, $C0 ec, \      #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1600 'H' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3C ec, $F0 ec, \   ####  ####
    $3C ec, $F0 ec, \   ####  ####
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $3C ec, $F0 ec, \   ####  ####
    $3C ec, $F0 ec, \   ####  ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1640 'I' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1680 'J' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $03 ec, $F8 ec, \       #######
    $03 ec, $F8 ec, \       #######
    $00 ec, $60 ec, \          ##
    $00 ec, $60 ec, \          ##
    $00 ec, $60 ec, \          ##
    $00 ec, $60 ec, \          ##
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $E0 ec, \   ##    ###
    $3F ec, $C0 ec, \   ########
    $0F ec, $80 ec, \     #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1720 'K' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3E ec, $F8 ec, \   ##### #####
    $3E ec, $F8 ec, \   ##### #####
    $18 ec, $E0 ec, \    ##   ###
    $19 ec, $80 ec, \    ##  ##
    $1B ec, $00 ec, \    ## ##
    $1F ec, $00 ec, \    #####
    $1D ec, $80 ec, \    ### ##
    $18 ec, $C0 ec, \    ##   ##
    $18 ec, $C0 ec, \    ##   ##
    $18 ec, $60 ec, \    ##    ##
    $3E ec, $78 ec, \   #####  ####
    $3E ec, $38 ec, \   #####   ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1760 'L' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3F ec, $00 ec, \   ######
    $3F ec, $00 ec, \   ######
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $30 ec, \     ##    ##
    $0C ec, $30 ec, \     ##    ##
    $0C ec, $30 ec, \     ##    ##
    $3F ec, $F0 ec, \   ##########
    $3F ec, $F0 ec, \   ##########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1800 'M' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $78 ec, $78 ec, \  ####    ####
    $78 ec, $78 ec, \  ####    ####
    $38 ec, $70 ec, \   ###    ###
    $3C ec, $F0 ec, \   ####  ####
    $34 ec, $B0 ec, \   ## #  # ##
    $37 ec, $B0 ec, \   ## #### ##
    $37 ec, $B0 ec, \   ## #### ##
    $33 ec, $30 ec, \   ##  ##  ##
    $33 ec, $30 ec, \   ##  ##  ##
    $30 ec, $30 ec, \   ##      ##
    $7C ec, $F8 ec, \  #####  #####
    $7C ec, $F8 ec, \  #####  #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1840 'N' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $39 ec, $F0 ec, \   ###  #####
    $3D ec, $F0 ec, \   #### #####
    $1C ec, $60 ec, \    ###   ##
    $1E ec, $60 ec, \    ####  ##
    $1E ec, $60 ec, \    ####  ##
    $1B ec, $60 ec, \    ## ## ##
    $1B ec, $60 ec, \    ## ## ##
    $19 ec, $E0 ec, \    ##  ####
    $19 ec, $E0 ec, \    ##  ####
    $18 ec, $E0 ec, \    ##   ###
    $3E ec, $E0 ec, \   ##### ###
    $3E ec, $60 ec, \   #####  ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1880 'O' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $80 ec, \      ####
    $0F ec, $C0 ec, \     ######
    $1C ec, $E0 ec, \    ###  ###
    $38 ec, $70 ec, \   ###    ###
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $38 ec, $70 ec, \   ###    ###
    $1C ec, $E0 ec, \    ###  ###
    $0F ec, $C0 ec, \     ######
    $07 ec, $80 ec, \      ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1920 'P' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3F ec, $C0 ec, \   ########
    $3F ec, $E0 ec, \   #########
    $18 ec, $70 ec, \    ##    ###
    $18 ec, $30 ec, \    ##     ##
    $18 ec, $30 ec, \    ##     ##
    $18 ec, $70 ec, \    ##    ###
    $1F ec, $E0 ec, \    ########
    $1F ec, $C0 ec, \    #######
    $18 ec, $00 ec, \    ##
    $18 ec, $00 ec, \    ##
    $3F ec, $00 ec, \   ######
    $3F ec, $00 ec, \   ######
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @1960 'Q' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $80 ec, \      ####
    $0F ec, $C0 ec, \     ######
    $1C ec, $E0 ec, \    ###  ###
    $38 ec, $70 ec, \   ###    ###
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $38 ec, $70 ec, \   ###    ###
    $1C ec, $E0 ec, \    ###  ###
    $0F ec, $C0 ec, \     ######
    $07 ec, $80 ec, \      ####
    $07 ec, $B0 ec, \      #### ##
    $0F ec, $F0 ec, \     ########
    $0C ec, $E0 ec, \     ##  ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2000 'R' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3F ec, $C0 ec, \   ########
    $3F ec, $E0 ec, \   #########
    $18 ec, $70 ec, \    ##    ###
    $18 ec, $30 ec, \    ##     ##
    $18 ec, $70 ec, \    ##    ###
    $1F ec, $E0 ec, \    ########
    $1F ec, $C0 ec, \    #######
    $18 ec, $E0 ec, \    ##   ###
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $70 ec, \    ##    ###
    $3E ec, $38 ec, \   #####   ###
    $3E ec, $18 ec, \   #####    ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2040 'S' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $0F ec, $B0 ec, \     ##### ##
    $1F ec, $F0 ec, \    #########
    $38 ec, $70 ec, \   ###    ###
    $30 ec, $30 ec, \   ##      ##
    $38 ec, $00 ec, \   ###
    $1F ec, $80 ec, \    ######
    $07 ec, $E0 ec, \      ######
    $00 ec, $70 ec, \          ###
    $30 ec, $30 ec, \   ##      ##
    $38 ec, $70 ec, \   ###    ###
    $3F ec, $E0 ec, \   #########
    $37 ec, $C0 ec, \   ## #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2080 'T' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3F ec, $F0 ec, \   ##########
    $3F ec, $F0 ec, \   ##########
    $33 ec, $30 ec, \   ##  ##  ##
    $33 ec, $30 ec, \   ##  ##  ##
    $33 ec, $30 ec, \   ##  ##  ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $0F ec, $C0 ec, \     ######
    $0F ec, $C0 ec, \     ######
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2120 'U' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3C ec, $F0 ec, \   ####  ####
    $3C ec, $F0 ec, \   ####  ####
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $1C ec, $E0 ec, \    ###  ###
    $0F ec, $C0 ec, \     ######
    $07 ec, $80 ec, \      ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2160 'V' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $78 ec, $F0 ec, \  ####   ####
    $78 ec, $F0 ec, \  ####   ####
    $30 ec, $60 ec, \   ##     ##
    $30 ec, $60 ec, \   ##     ##
    $18 ec, $C0 ec, \    ##   ##
    $18 ec, $C0 ec, \    ##   ##
    $0D ec, $80 ec, \     ## ##
    $0D ec, $80 ec, \     ## ##
    $0D ec, $80 ec, \     ## ##
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2200 'W' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $7C ec, $7C ec, \  #####   #####
    $7C ec, $7C ec, \  #####   #####
    $30 ec, $18 ec, \   ##       ##
    $33 ec, $98 ec, \   ##  ###  ##
    $33 ec, $98 ec, \   ##  ###  ##
    $33 ec, $98 ec, \   ##  ###  ##
    $36 ec, $D8 ec, \   ## ## ## ##
    $16 ec, $D0 ec, \    # ## ## #
    $1C ec, $70 ec, \    ###   ###
    $1C ec, $70 ec, \    ###   ###
    $1C ec, $70 ec, \    ###   ###
    $18 ec, $30 ec, \    ##     ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2240 'X' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $78 ec, $F0 ec, \  ####   ####
    $78 ec, $F0 ec, \  ####   ####
    $30 ec, $60 ec, \   ##     ##
    $18 ec, $C0 ec, \    ##   ##
    $0D ec, $80 ec, \     ## ##
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $0D ec, $80 ec, \     ## ##
    $18 ec, $C0 ec, \    ##   ##
    $30 ec, $60 ec, \   ##     ##
    $78 ec, $F0 ec, \  ####   ####
    $78 ec, $F0 ec, \  ####   ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2280 'Y' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3C ec, $F0 ec, \   ####  ####
    $3C ec, $F0 ec, \   ####  ####
    $18 ec, $60 ec, \    ##    ##
    $0C ec, $C0 ec, \     ##  ##
    $07 ec, $80 ec, \      ####
    $07 ec, $80 ec, \      ####
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $0F ec, $C0 ec, \     ######
    $0F ec, $C0 ec, \     ######
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2320 'Z' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $C0 ec, \    ##   ##
    $01 ec, $80 ec, \        ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $06 ec, $00 ec, \      ##
    $0C ec, $60 ec, \     ##   ##
    $18 ec, $60 ec, \    ##    ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2360 '[' (14 pixels wide)
    $00 ec, $00 ec,
    $03 ec, $C0 ec, \       ####
    $03 ec, $C0 ec, \       ####
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $C0 ec, \       ####
    $03 ec, $C0 ec, \       ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2400 '\' (14 pixels wide)
    $18 ec, $00 ec, \    ##
    $18 ec, $00 ec, \    ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $01 ec, $80 ec, \        ##
    $01 ec, $80 ec, \        ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $60 ec, \          ##
    $00 ec, $60 ec, \          ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2440 ']' (14 pixels wide)
    $00 ec, $00 ec,
    $0F ec, $00 ec, \     ####
    $0F ec, $00 ec, \     ####
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $0F ec, $00 ec, \     ####
    $0F ec, $00 ec, \     ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2480 '^' (14 pixels wide)
    $00 ec, $00 ec,
    $02 ec, $00 ec, \       #
    $07 ec, $00 ec, \      ###
    $0D ec, $80 ec, \     ## ##
    $18 ec, $C0 ec, \    ##   ##
    $30 ec, $60 ec, \   ##     ##
    $20 ec, $20 ec, \   #       #
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2520 '_' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $FF ec, $FC ec, \ ##############
    $FF ec, $FC ec, \ ##############

    \ @2560 '`' (14 pixels wide)
    $00 ec, $00 ec,
    $04 ec, $00 ec, \      #
    $03 ec, $00 ec, \       ##
    $00 ec, $80 ec, \         #
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2600 'a' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $0F ec, $C0 ec, \     ######
    $1F ec, $E0 ec, \    ########
    $00 ec, $60 ec, \          ##
    $0F ec, $E0 ec, \     #######
    $1F ec, $E0 ec, \    ########
    $38 ec, $60 ec, \   ###    ##
    $30 ec, $E0 ec, \   ##    ###
    $3F ec, $F0 ec, \   ##########
    $1F ec, $70 ec, \    ##### ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2640 'b' (14 pixels wide)
    $00 ec, $00 ec,
    $70 ec, $00 ec, \  ###
    $70 ec, $00 ec, \  ###
    $30 ec, $00 ec, \   ##
    $30 ec, $00 ec, \   ##
    $37 ec, $80 ec, \   ## ####
    $3F ec, $E0 ec, \   #########
    $38 ec, $60 ec, \   ###    ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $38 ec, $60 ec, \   ###    ##
    $7F ec, $E0 ec, \  ##########
    $77 ec, $80 ec, \  ### ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2680 'c' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $B0 ec, \      #### ##
    $1F ec, $F0 ec, \    #########
    $18 ec, $30 ec, \    ##     ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $00 ec, \   ##
    $30 ec, $00 ec, \   ##
    $38 ec, $30 ec, \   ###     ##
    $1F ec, $F0 ec, \    #########
    $0F ec, $C0 ec, \     ######
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2720 'd' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $70 ec, \          ###
    $00 ec, $70 ec, \          ###
    $00 ec, $30 ec, \           ##
    $00 ec, $30 ec, \           ##
    $07 ec, $B0 ec, \      #### ##
    $1F ec, $F0 ec, \    #########
    $18 ec, $70 ec, \    ##    ###
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $38 ec, $70 ec, \   ###    ###
    $1F ec, $F8 ec, \    ##########
    $07 ec, $B8 ec, \      #### ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2760 'e' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $80 ec, \      ####
    $1F ec, $E0 ec, \    ########
    $18 ec, $60 ec, \    ##    ##
    $3F ec, $F0 ec, \   ##########
    $3F ec, $F0 ec, \   ##########
    $30 ec, $00 ec, \   ##
    $18 ec, $30 ec, \    ##     ##
    $1F ec, $F0 ec, \    #########
    $07 ec, $C0 ec, \      #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2800 'f' (14 pixels wide)
    $00 ec, $00 ec,
    $03 ec, $F0 ec, \       ######
    $07 ec, $F0 ec, \      #######
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2840 'g' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $B8 ec, \      #### ###
    $1F ec, $F8 ec, \    ##########
    $18 ec, $70 ec, \    ##    ###
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $18 ec, $70 ec, \    ##    ###
    $1F ec, $F0 ec, \    #########
    $07 ec, $B0 ec, \      #### ##
    $00 ec, $30 ec, \           ##
    $00 ec, $70 ec, \          ###
    $0F ec, $E0 ec, \     #######
    $0F ec, $C0 ec, \     ######
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2880 'h' (14 pixels wide)
    $00 ec, $00 ec,
    $38 ec, $00 ec, \   ###
    $38 ec, $00 ec, \   ###
    $18 ec, $00 ec, \    ##
    $18 ec, $00 ec, \    ##
    $1B ec, $C0 ec, \    ## ####
    $1F ec, $E0 ec, \    ########
    $1C ec, $60 ec, \    ###   ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $3C ec, $F0 ec, \   ####  ####
    $3C ec, $F0 ec, \   ####  ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2920 'i' (14 pixels wide)
    $00 ec, $00 ec,
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $1F ec, $00 ec, \    #####
    $1F ec, $00 ec, \    #####
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @2960 'j' (14 pixels wide)
    $00 ec, $00 ec,
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $1F ec, $C0 ec, \    #######
    $1F ec, $C0 ec, \    #######
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $00 ec, $C0 ec, \         ##
    $01 ec, $C0 ec, \        ###
    $3F ec, $80 ec, \   #######
    $3F ec, $00 ec, \   ######
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3000 'k' (14 pixels wide)
    $00 ec, $00 ec,
    $38 ec, $00 ec, \   ###
    $38 ec, $00 ec, \   ###
    $18 ec, $00 ec, \    ##
    $18 ec, $00 ec, \    ##
    $1B ec, $E0 ec, \    ## #####
    $1B ec, $E0 ec, \    ## #####
    $1B ec, $00 ec, \    ## ##
    $1E ec, $00 ec, \    ####
    $1E ec, $00 ec, \    ####
    $1B ec, $00 ec, \    ## ##
    $19 ec, $80 ec, \    ##  ##
    $39 ec, $F0 ec, \   ###  #####
    $39 ec, $F0 ec, \   ###  #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3040 'l' (14 pixels wide)
    $00 ec, $00 ec,
    $1F ec, $00 ec, \    #####
    $1F ec, $00 ec, \    #####
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3080 'm' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $7E ec, $E0 ec, \  ###### ###
    $7F ec, $F0 ec, \  ###########
    $33 ec, $30 ec, \   ##  ##  ##
    $33 ec, $30 ec, \   ##  ##  ##
    $33 ec, $30 ec, \   ##  ##  ##
    $33 ec, $30 ec, \   ##  ##  ##
    $33 ec, $30 ec, \   ##  ##  ##
    $7B ec, $B8 ec, \  #### ### ###
    $7B ec, $B8 ec, \  #### ### ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3120 'n' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3B ec, $C0 ec, \   ### ####
    $3F ec, $E0 ec, \   #########
    $1C ec, $60 ec, \    ###   ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $3C ec, $F0 ec, \   ####  ####
    $3C ec, $F0 ec, \   ####  ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3160 'o' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $80 ec, \      ####
    $1F ec, $E0 ec, \    ########
    $18 ec, $60 ec, \    ##    ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $18 ec, $60 ec, \    ##    ##
    $1F ec, $E0 ec, \    ########
    $07 ec, $80 ec, \      ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3200 'p' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $77 ec, $80 ec, \  ### ####
    $7F ec, $E0 ec, \  ##########
    $38 ec, $60 ec, \   ###    ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $38 ec, $60 ec, \   ###    ##
    $3F ec, $E0 ec, \   #########
    $37 ec, $80 ec, \   ## ####
    $30 ec, $00 ec, \   ##
    $30 ec, $00 ec, \   ##
    $7C ec, $00 ec, \  #####
    $7C ec, $00 ec, \  #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3240 'q' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $B8 ec, \      #### ###
    $1F ec, $F8 ec, \    ##########
    $18 ec, $70 ec, \    ##    ###
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $30 ec, $30 ec, \   ##      ##
    $18 ec, $70 ec, \    ##    ###
    $1F ec, $F0 ec, \    #########
    $07 ec, $B0 ec, \      #### ##
    $00 ec, $30 ec, \           ##
    $00 ec, $30 ec, \           ##
    $00 ec, $F8 ec, \         #####
    $00 ec, $F8 ec, \         #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3280 'r' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3C ec, $E0 ec, \   ####  ###
    $3D ec, $F0 ec, \   #### #####
    $0F ec, $30 ec, \     ####  ##
    $0E ec, $00 ec, \     ###
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $3F ec, $C0 ec, \   ########
    $3F ec, $C0 ec, \   ########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3320 's' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $07 ec, $E0 ec, \      ######
    $1F ec, $E0 ec, \    ########
    $18 ec, $60 ec, \    ##    ##
    $1E ec, $00 ec, \    ####
    $0F ec, $C0 ec, \     ######
    $01 ec, $E0 ec, \        ####
    $18 ec, $60 ec, \    ##    ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $80 ec, \    ######
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3360 't' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $3F ec, $E0 ec, \   #########
    $3F ec, $E0 ec, \   #########
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $00 ec, \     ##
    $0C ec, $30 ec, \     ##    ##
    $0F ec, $F0 ec, \     ########
    $07 ec, $C0 ec, \      #####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3400 'u' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $38 ec, $E0 ec, \   ###   ###
    $38 ec, $E0 ec, \   ###   ###
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $60 ec, \    ##    ##
    $18 ec, $E0 ec, \    ##   ###
    $1F ec, $F0 ec, \    #########
    $0F ec, $70 ec, \     #### ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3440 'v' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $78 ec, $F0 ec, \  ####   ####
    $78 ec, $F0 ec, \  ####   ####
    $30 ec, $60 ec, \   ##     ##
    $18 ec, $C0 ec, \    ##   ##
    $18 ec, $C0 ec, \    ##   ##
    $0D ec, $80 ec, \     ## ##
    $0D ec, $80 ec, \     ## ##
    $07 ec, $00 ec, \      ###
    $07 ec, $00 ec, \      ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3480 'w' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $78 ec, $F0 ec, \  ####   ####
    $78 ec, $F0 ec, \  ####   ####
    $32 ec, $60 ec, \   ##  #  ##
    $32 ec, $60 ec, \   ##  #  ##
    $37 ec, $E0 ec, \   ## ######
    $1D ec, $C0 ec, \    ### ###
    $1D ec, $C0 ec, \    ### ###
    $18 ec, $C0 ec, \    ##   ##
    $18 ec, $C0 ec, \    ##   ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3520 'x' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $3C ec, $F0 ec, \   ####  ####
    $3C ec, $F0 ec, \   ####  ####
    $0C ec, $C0 ec, \     ##  ##
    $07 ec, $80 ec, \      ####
    $03 ec, $00 ec, \       ##
    $07 ec, $80 ec, \      ####
    $0C ec, $C0 ec, \     ##  ##
    $3C ec, $F0 ec, \   ####  ####
    $3C ec, $F0 ec, \   ####  ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3560 'y' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $78 ec, $F0 ec, \  ####   ####
    $78 ec, $F0 ec, \  ####   ####
    $30 ec, $60 ec, \   ##     ##
    $18 ec, $C0 ec, \    ##   ##
    $18 ec, $C0 ec, \    ##   ##
    $0D ec, $80 ec, \     ## ##
    $0F ec, $80 ec, \     #####
    $07 ec, $00 ec, \      ###
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $0C ec, $00 ec, \     ##
    $7F ec, $00 ec, \  #######
    $7F ec, $00 ec, \  #######
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3600 'z' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $18 ec, $C0 ec, \    ##   ##
    $01 ec, $80 ec, \        ##
    $03 ec, $00 ec, \       ##
    $06 ec, $00 ec, \      ##
    $0C ec, $60 ec, \     ##   ##
    $1F ec, $E0 ec, \    ########
    $1F ec, $E0 ec, \    ########
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3640 '{' (14 pixels wide)
    $00 ec, $00 ec,
    $01 ec, $C0 ec, \        ###
    $03 ec, $C0 ec, \       ####
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $07 ec, $00 ec, \      ###
    $0E ec, $00 ec, \     ###
    $07 ec, $00 ec, \      ###
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $C0 ec, \       ####
    $01 ec, $C0 ec, \        ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3680 '|' (14 pixels wide)
    $00 ec, $00 ec,
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $03 ec, $00 ec, \       ##
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3720 '}' (14 pixels wide)
    $00 ec, $00 ec,
    $1C ec, $00 ec, \    ###
    $1E ec, $00 ec, \    ####
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $07 ec, $00 ec, \      ###
    $03 ec, $80 ec, \       ###
    $07 ec, $00 ec, \      ###
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $06 ec, $00 ec, \      ##
    $1E ec, $00 ec, \    ####
    $1C ec, $00 ec, \    ###
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,

    \ @3760 '~' (14 pixels wide)
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $0E ec, $00 ec, \     ###
    $3F ec, $30 ec, \   ######  ##
    $33 ec, $F0 ec, \   ##  ######
    $01 ec, $E0 ec, \        ####
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    $00 ec, $00 ec,
    ecalign


14 constant Font20_w    \ Width
20 constant Font20_h    \ Height
2  constant Font20_bw   \ bytes Width
20 constant Font20_bh   \ bytes Height

