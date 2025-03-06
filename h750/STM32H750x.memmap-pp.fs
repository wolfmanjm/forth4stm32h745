\ TEMPLATE FILE for STM32H750x
\ created by svdcutter for Mecrisp-Stellaris Forth by Matthias Koch
\ sdvcutter  takes a CMSIS-SVD file plus a hand edited config.xml file as input 
\ By Terry Porter "terry@tjporter.com.au", released under the GPL V2 Licence
\ Available forth template words as selected by config.xm 

compiletoflash
: WRITEONLY ( -- ) ." write-only" cr ;

$58003800 constant COMP1 ( COMP1 ) 
COMP1 $0 + constant COMP1_COMP1_SR ( read-only )  \ Comparator status register
COMP1 $4 + constant COMP1_COMP1_ICFR ( write-only )  \ Comparator interrupt clear flag  register
COMP1 $8 + constant COMP1_COMP1_OR ( read-write )  \ Comparator option register
COMP1 $C + constant COMP1_COMP1_CFGR1 ( read-write )  \ Comparator configuration register  1
COMP1 $10 + constant COMP1_COMP1_CFGR2 ( read-write )  \ Comparator configuration register  2
: COMP1_COMP1_SR. cr ." COMP1_COMP1_SR.  RO   $" COMP1_COMP1_SR @ dup hex.  bin1. ;
: COMP1_COMP1_ICFR. cr ." COMP1_COMP1_ICFR " WRITEONLY ; 
: COMP1_COMP1_OR. cr ." COMP1_COMP1_OR.  RW   $" COMP1_COMP1_OR @ dup hex.  bin1. ;
: COMP1_COMP1_CFGR1. cr ." COMP1_COMP1_CFGR1.  RW   $" COMP1_COMP1_CFGR1 @ dup hex.  bin1. ;
: COMP1_COMP1_CFGR2. cr ." COMP1_COMP1_CFGR2.  RW   $" COMP1_COMP1_CFGR2 @ dup hex.  bin1. ;
: COMP1.
COMP1_COMP1_SR.
COMP1_COMP1_ICFR.
COMP1_COMP1_OR.
COMP1_COMP1_CFGR1.
COMP1_COMP1_CFGR2.
;

$40008400 constant CRS ( CRS ) 
CRS $0 + constant CRS_CRS_CR (  )  \ CRS control register
CRS $4 + constant CRS_CRS_CFGR ( read-write )  \ This register can be written only when the  frequency error counter is disabled CEN bit is cleared  in CRS_CR. When the counter is enabled, this register is  write-protected.
CRS $8 + constant CRS_CRS_ISR ( read-only )  \ CRS interrupt and status  register
CRS $C + constant CRS_CRS_ICR ( read-write )  \ CRS interrupt flag clear  register
: CRS_CRS_CR. cr ." CRS_CRS_CR.   $" CRS_CRS_CR @ dup hex.  bin1. ;
: CRS_CRS_CFGR. cr ." CRS_CRS_CFGR.  RW   $" CRS_CRS_CFGR @ dup hex.  bin1. ;
: CRS_CRS_ISR. cr ." CRS_CRS_ISR.  RO   $" CRS_CRS_ISR @ dup hex.  bin1. ;
: CRS_CRS_ICR. cr ." CRS_CRS_ICR.  RW   $" CRS_CRS_ICR @ dup hex.  bin1. ;
: CRS.
CRS_CRS_CR.
CRS_CRS_CFGR.
CRS_CRS_ISR.
CRS_CRS_ICR.
;

$40006C00 constant CEC ( CEC ) 
CEC $0 + constant CEC_CEC_CR ( read-write )  \ CEC control register
CEC $4 + constant CEC_CEC_CFGR ( read-write )  \ This register is used to configure the  HDMI-CEC controller. It is mandatory to write CEC_CFGR  only when CECEN=0.
CEC $8 + constant CEC_CEC_TXDR ( write-only )  \ CEC Tx data register
CEC $C + constant CEC_CEC_RXDR ( read-only )  \ CEC Rx Data Register
CEC $10 + constant CEC_CEC_ISR ( read-write )  \ CEC Interrupt and Status  Register
CEC $14 + constant CEC_CEC_IER ( read-write )  \ CEC interrupt enable register
: CEC_CEC_CR. cr ." CEC_CEC_CR.  RW   $" CEC_CEC_CR @ dup hex.  bin1. ;
: CEC_CEC_CFGR. cr ." CEC_CEC_CFGR.  RW   $" CEC_CEC_CFGR @ dup hex.  bin1. ;
: CEC_CEC_TXDR. cr ." CEC_CEC_TXDR " WRITEONLY ; 
: CEC_CEC_RXDR. cr ." CEC_CEC_RXDR.  RO   $" CEC_CEC_RXDR @ dup hex.  bin1. ;
: CEC_CEC_ISR. cr ." CEC_CEC_ISR.  RW   $" CEC_CEC_ISR @ dup hex.  bin1. ;
: CEC_CEC_IER. cr ." CEC_CEC_IER.  RW   $" CEC_CEC_IER @ dup hex.  bin1. ;
: CEC.
CEC_CEC_CR.
CEC_CEC_CFGR.
CEC_CEC_TXDR.
CEC_CEC_RXDR.
CEC_CEC_ISR.
CEC_CEC_IER.
;

$58026400 constant HSEM ( HSEM ) 
HSEM $0 + constant HSEM_HSEM_R0 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $4 + constant HSEM_HSEM_R1 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $8 + constant HSEM_HSEM_R2 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $C + constant HSEM_HSEM_R3 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $10 + constant HSEM_HSEM_R4 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $14 + constant HSEM_HSEM_R5 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $18 + constant HSEM_HSEM_R6 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $1C + constant HSEM_HSEM_R7 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $20 + constant HSEM_HSEM_R8 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $24 + constant HSEM_HSEM_R9 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $28 + constant HSEM_HSEM_R10 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $2C + constant HSEM_HSEM_R11 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $30 + constant HSEM_HSEM_R12 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $34 + constant HSEM_HSEM_R13 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $38 + constant HSEM_HSEM_R14 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $3C + constant HSEM_HSEM_R15 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $40 + constant HSEM_HSEM_R16 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $44 + constant HSEM_HSEM_R17 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $48 + constant HSEM_HSEM_R18 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $4C + constant HSEM_HSEM_R19 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $50 + constant HSEM_HSEM_R20 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $54 + constant HSEM_HSEM_R21 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $58 + constant HSEM_HSEM_R22 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $5C + constant HSEM_HSEM_R23 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $60 + constant HSEM_HSEM_R24 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $64 + constant HSEM_HSEM_R25 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $68 + constant HSEM_HSEM_R26 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $6C + constant HSEM_HSEM_R27 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $70 + constant HSEM_HSEM_R28 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $74 + constant HSEM_HSEM_R29 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $78 + constant HSEM_HSEM_R30 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $7C + constant HSEM_HSEM_R31 ( read-write )  \ HSEM register HSEM_R0 HSEM_R31
HSEM $80 + constant HSEM_HSEM_RLR0 ( read-only )  \ HSEM Read lock register
HSEM $84 + constant HSEM_HSEM_RLR1 ( read-only )  \ HSEM Read lock register
HSEM $88 + constant HSEM_HSEM_RLR2 ( read-only )  \ HSEM Read lock register
HSEM $8C + constant HSEM_HSEM_RLR3 ( read-only )  \ HSEM Read lock register
HSEM $90 + constant HSEM_HSEM_RLR4 ( read-only )  \ HSEM Read lock register
HSEM $94 + constant HSEM_HSEM_RLR5 ( read-only )  \ HSEM Read lock register
HSEM $98 + constant HSEM_HSEM_RLR6 ( read-only )  \ HSEM Read lock register
HSEM $9C + constant HSEM_HSEM_RLR7 ( read-only )  \ HSEM Read lock register
HSEM $A0 + constant HSEM_HSEM_RLR8 ( read-only )  \ HSEM Read lock register
HSEM $A4 + constant HSEM_HSEM_RLR9 ( read-only )  \ HSEM Read lock register
HSEM $A8 + constant HSEM_HSEM_RLR10 ( read-only )  \ HSEM Read lock register
HSEM $AC + constant HSEM_HSEM_RLR11 ( read-only )  \ HSEM Read lock register
HSEM $B0 + constant HSEM_HSEM_RLR12 ( read-only )  \ HSEM Read lock register
HSEM $B4 + constant HSEM_HSEM_RLR13 ( read-only )  \ HSEM Read lock register
HSEM $B8 + constant HSEM_HSEM_RLR14 ( read-only )  \ HSEM Read lock register
HSEM $BC + constant HSEM_HSEM_RLR15 ( read-only )  \ HSEM Read lock register
HSEM $C0 + constant HSEM_HSEM_RLR16 ( read-only )  \ HSEM Read lock register
HSEM $C4 + constant HSEM_HSEM_RLR17 ( read-only )  \ HSEM Read lock register
HSEM $C8 + constant HSEM_HSEM_RLR18 ( read-only )  \ HSEM Read lock register
HSEM $CC + constant HSEM_HSEM_RLR19 ( read-only )  \ HSEM Read lock register
HSEM $D0 + constant HSEM_HSEM_RLR20 ( read-only )  \ HSEM Read lock register
HSEM $D4 + constant HSEM_HSEM_RLR21 ( read-only )  \ HSEM Read lock register
HSEM $D8 + constant HSEM_HSEM_RLR22 ( read-only )  \ HSEM Read lock register
HSEM $DC + constant HSEM_HSEM_RLR23 ( read-only )  \ HSEM Read lock register
HSEM $E0 + constant HSEM_HSEM_RLR24 ( read-only )  \ HSEM Read lock register
HSEM $E4 + constant HSEM_HSEM_RLR25 ( read-only )  \ HSEM Read lock register
HSEM $E8 + constant HSEM_HSEM_RLR26 ( read-only )  \ HSEM Read lock register
HSEM $EC + constant HSEM_HSEM_RLR27 ( read-only )  \ HSEM Read lock register
HSEM $F0 + constant HSEM_HSEM_RLR28 ( read-only )  \ HSEM Read lock register
HSEM $F4 + constant HSEM_HSEM_RLR29 ( read-only )  \ HSEM Read lock register
HSEM $F8 + constant HSEM_HSEM_RLR30 ( read-only )  \ HSEM Read lock register
HSEM $FC + constant HSEM_HSEM_RLR31 ( read-only )  \ HSEM Read lock register
HSEM $100 + constant HSEM_HSEM_IER ( read-write )  \ HSEM Interrupt enable register
HSEM $104 + constant HSEM_HSEM_ICR ( read-only )  \ HSEM Interrupt clear register
HSEM $108 + constant HSEM_HSEM_ISR ( read-only )  \ HSEM Interrupt status register
HSEM $10C + constant HSEM_HSEM_MISR ( read-only )  \ HSEM Masked interrupt status  register
HSEM $140 + constant HSEM_HSEM_CR ( read-write )  \ HSEM Clear register
HSEM $144 + constant HSEM_HSEM_KEYR ( read-write )  \ HSEM Interrupt clear register
: HSEM_HSEM_R0. cr ." HSEM_HSEM_R0.  RW   $" HSEM_HSEM_R0 @ dup hex.  bin1. ;
: HSEM_HSEM_R1. cr ." HSEM_HSEM_R1.  RW   $" HSEM_HSEM_R1 @ dup hex.  bin1. ;
: HSEM_HSEM_R2. cr ." HSEM_HSEM_R2.  RW   $" HSEM_HSEM_R2 @ dup hex.  bin1. ;
: HSEM_HSEM_R3. cr ." HSEM_HSEM_R3.  RW   $" HSEM_HSEM_R3 @ dup hex.  bin1. ;
: HSEM_HSEM_R4. cr ." HSEM_HSEM_R4.  RW   $" HSEM_HSEM_R4 @ dup hex.  bin1. ;
: HSEM_HSEM_R5. cr ." HSEM_HSEM_R5.  RW   $" HSEM_HSEM_R5 @ dup hex.  bin1. ;
: HSEM_HSEM_R6. cr ." HSEM_HSEM_R6.  RW   $" HSEM_HSEM_R6 @ dup hex.  bin1. ;
: HSEM_HSEM_R7. cr ." HSEM_HSEM_R7.  RW   $" HSEM_HSEM_R7 @ dup hex.  bin1. ;
: HSEM_HSEM_R8. cr ." HSEM_HSEM_R8.  RW   $" HSEM_HSEM_R8 @ dup hex.  bin1. ;
: HSEM_HSEM_R9. cr ." HSEM_HSEM_R9.  RW   $" HSEM_HSEM_R9 @ dup hex.  bin1. ;
: HSEM_HSEM_R10. cr ." HSEM_HSEM_R10.  RW   $" HSEM_HSEM_R10 @ dup hex.  bin1. ;
: HSEM_HSEM_R11. cr ." HSEM_HSEM_R11.  RW   $" HSEM_HSEM_R11 @ dup hex.  bin1. ;
: HSEM_HSEM_R12. cr ." HSEM_HSEM_R12.  RW   $" HSEM_HSEM_R12 @ dup hex.  bin1. ;
: HSEM_HSEM_R13. cr ." HSEM_HSEM_R13.  RW   $" HSEM_HSEM_R13 @ dup hex.  bin1. ;
: HSEM_HSEM_R14. cr ." HSEM_HSEM_R14.  RW   $" HSEM_HSEM_R14 @ dup hex.  bin1. ;
: HSEM_HSEM_R15. cr ." HSEM_HSEM_R15.  RW   $" HSEM_HSEM_R15 @ dup hex.  bin1. ;
: HSEM_HSEM_R16. cr ." HSEM_HSEM_R16.  RW   $" HSEM_HSEM_R16 @ dup hex.  bin1. ;
: HSEM_HSEM_R17. cr ." HSEM_HSEM_R17.  RW   $" HSEM_HSEM_R17 @ dup hex.  bin1. ;
: HSEM_HSEM_R18. cr ." HSEM_HSEM_R18.  RW   $" HSEM_HSEM_R18 @ dup hex.  bin1. ;
: HSEM_HSEM_R19. cr ." HSEM_HSEM_R19.  RW   $" HSEM_HSEM_R19 @ dup hex.  bin1. ;
: HSEM_HSEM_R20. cr ." HSEM_HSEM_R20.  RW   $" HSEM_HSEM_R20 @ dup hex.  bin1. ;
: HSEM_HSEM_R21. cr ." HSEM_HSEM_R21.  RW   $" HSEM_HSEM_R21 @ dup hex.  bin1. ;
: HSEM_HSEM_R22. cr ." HSEM_HSEM_R22.  RW   $" HSEM_HSEM_R22 @ dup hex.  bin1. ;
: HSEM_HSEM_R23. cr ." HSEM_HSEM_R23.  RW   $" HSEM_HSEM_R23 @ dup hex.  bin1. ;
: HSEM_HSEM_R24. cr ." HSEM_HSEM_R24.  RW   $" HSEM_HSEM_R24 @ dup hex.  bin1. ;
: HSEM_HSEM_R25. cr ." HSEM_HSEM_R25.  RW   $" HSEM_HSEM_R25 @ dup hex.  bin1. ;
: HSEM_HSEM_R26. cr ." HSEM_HSEM_R26.  RW   $" HSEM_HSEM_R26 @ dup hex.  bin1. ;
: HSEM_HSEM_R27. cr ." HSEM_HSEM_R27.  RW   $" HSEM_HSEM_R27 @ dup hex.  bin1. ;
: HSEM_HSEM_R28. cr ." HSEM_HSEM_R28.  RW   $" HSEM_HSEM_R28 @ dup hex.  bin1. ;
: HSEM_HSEM_R29. cr ." HSEM_HSEM_R29.  RW   $" HSEM_HSEM_R29 @ dup hex.  bin1. ;
: HSEM_HSEM_R30. cr ." HSEM_HSEM_R30.  RW   $" HSEM_HSEM_R30 @ dup hex.  bin1. ;
: HSEM_HSEM_R31. cr ." HSEM_HSEM_R31.  RW   $" HSEM_HSEM_R31 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR0. cr ." HSEM_HSEM_RLR0.  RO   $" HSEM_HSEM_RLR0 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR1. cr ." HSEM_HSEM_RLR1.  RO   $" HSEM_HSEM_RLR1 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR2. cr ." HSEM_HSEM_RLR2.  RO   $" HSEM_HSEM_RLR2 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR3. cr ." HSEM_HSEM_RLR3.  RO   $" HSEM_HSEM_RLR3 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR4. cr ." HSEM_HSEM_RLR4.  RO   $" HSEM_HSEM_RLR4 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR5. cr ." HSEM_HSEM_RLR5.  RO   $" HSEM_HSEM_RLR5 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR6. cr ." HSEM_HSEM_RLR6.  RO   $" HSEM_HSEM_RLR6 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR7. cr ." HSEM_HSEM_RLR7.  RO   $" HSEM_HSEM_RLR7 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR8. cr ." HSEM_HSEM_RLR8.  RO   $" HSEM_HSEM_RLR8 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR9. cr ." HSEM_HSEM_RLR9.  RO   $" HSEM_HSEM_RLR9 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR10. cr ." HSEM_HSEM_RLR10.  RO   $" HSEM_HSEM_RLR10 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR11. cr ." HSEM_HSEM_RLR11.  RO   $" HSEM_HSEM_RLR11 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR12. cr ." HSEM_HSEM_RLR12.  RO   $" HSEM_HSEM_RLR12 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR13. cr ." HSEM_HSEM_RLR13.  RO   $" HSEM_HSEM_RLR13 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR14. cr ." HSEM_HSEM_RLR14.  RO   $" HSEM_HSEM_RLR14 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR15. cr ." HSEM_HSEM_RLR15.  RO   $" HSEM_HSEM_RLR15 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR16. cr ." HSEM_HSEM_RLR16.  RO   $" HSEM_HSEM_RLR16 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR17. cr ." HSEM_HSEM_RLR17.  RO   $" HSEM_HSEM_RLR17 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR18. cr ." HSEM_HSEM_RLR18.  RO   $" HSEM_HSEM_RLR18 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR19. cr ." HSEM_HSEM_RLR19.  RO   $" HSEM_HSEM_RLR19 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR20. cr ." HSEM_HSEM_RLR20.  RO   $" HSEM_HSEM_RLR20 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR21. cr ." HSEM_HSEM_RLR21.  RO   $" HSEM_HSEM_RLR21 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR22. cr ." HSEM_HSEM_RLR22.  RO   $" HSEM_HSEM_RLR22 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR23. cr ." HSEM_HSEM_RLR23.  RO   $" HSEM_HSEM_RLR23 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR24. cr ." HSEM_HSEM_RLR24.  RO   $" HSEM_HSEM_RLR24 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR25. cr ." HSEM_HSEM_RLR25.  RO   $" HSEM_HSEM_RLR25 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR26. cr ." HSEM_HSEM_RLR26.  RO   $" HSEM_HSEM_RLR26 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR27. cr ." HSEM_HSEM_RLR27.  RO   $" HSEM_HSEM_RLR27 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR28. cr ." HSEM_HSEM_RLR28.  RO   $" HSEM_HSEM_RLR28 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR29. cr ." HSEM_HSEM_RLR29.  RO   $" HSEM_HSEM_RLR29 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR30. cr ." HSEM_HSEM_RLR30.  RO   $" HSEM_HSEM_RLR30 @ dup hex.  bin1. ;
: HSEM_HSEM_RLR31. cr ." HSEM_HSEM_RLR31.  RO   $" HSEM_HSEM_RLR31 @ dup hex.  bin1. ;
: HSEM_HSEM_IER. cr ." HSEM_HSEM_IER.  RW   $" HSEM_HSEM_IER @ dup hex.  bin1. ;
: HSEM_HSEM_ICR. cr ." HSEM_HSEM_ICR.  RO   $" HSEM_HSEM_ICR @ dup hex.  bin1. ;
: HSEM_HSEM_ISR. cr ." HSEM_HSEM_ISR.  RO   $" HSEM_HSEM_ISR @ dup hex.  bin1. ;
: HSEM_HSEM_MISR. cr ." HSEM_HSEM_MISR.  RO   $" HSEM_HSEM_MISR @ dup hex.  bin1. ;
: HSEM_HSEM_CR. cr ." HSEM_HSEM_CR.  RW   $" HSEM_HSEM_CR @ dup hex.  bin1. ;
: HSEM_HSEM_KEYR. cr ." HSEM_HSEM_KEYR.  RW   $" HSEM_HSEM_KEYR @ dup hex.  bin1. ;
: HSEM.
HSEM_HSEM_R0.
HSEM_HSEM_R1.
HSEM_HSEM_R2.
HSEM_HSEM_R3.
HSEM_HSEM_R4.
HSEM_HSEM_R5.
HSEM_HSEM_R6.
HSEM_HSEM_R7.
HSEM_HSEM_R8.
HSEM_HSEM_R9.
HSEM_HSEM_R10.
HSEM_HSEM_R11.
HSEM_HSEM_R12.
HSEM_HSEM_R13.
HSEM_HSEM_R14.
HSEM_HSEM_R15.
HSEM_HSEM_R16.
HSEM_HSEM_R17.
HSEM_HSEM_R18.
HSEM_HSEM_R19.
HSEM_HSEM_R20.
HSEM_HSEM_R21.
HSEM_HSEM_R22.
HSEM_HSEM_R23.
HSEM_HSEM_R24.
HSEM_HSEM_R25.
HSEM_HSEM_R26.
HSEM_HSEM_R27.
HSEM_HSEM_R28.
HSEM_HSEM_R29.
HSEM_HSEM_R30.
HSEM_HSEM_R31.
HSEM_HSEM_RLR0.
HSEM_HSEM_RLR1.
HSEM_HSEM_RLR2.
HSEM_HSEM_RLR3.
HSEM_HSEM_RLR4.
HSEM_HSEM_RLR5.
HSEM_HSEM_RLR6.
HSEM_HSEM_RLR7.
HSEM_HSEM_RLR8.
HSEM_HSEM_RLR9.
HSEM_HSEM_RLR10.
HSEM_HSEM_RLR11.
HSEM_HSEM_RLR12.
HSEM_HSEM_RLR13.
HSEM_HSEM_RLR14.
HSEM_HSEM_RLR15.
HSEM_HSEM_RLR16.
HSEM_HSEM_RLR17.
HSEM_HSEM_RLR18.
HSEM_HSEM_RLR19.
HSEM_HSEM_RLR20.
HSEM_HSEM_RLR21.
HSEM_HSEM_RLR22.
HSEM_HSEM_RLR23.
HSEM_HSEM_RLR24.
HSEM_HSEM_RLR25.
HSEM_HSEM_RLR26.
HSEM_HSEM_RLR27.
HSEM_HSEM_RLR28.
HSEM_HSEM_RLR29.
HSEM_HSEM_RLR30.
HSEM_HSEM_RLR31.
HSEM_HSEM_IER.
HSEM_HSEM_ICR.
HSEM_HSEM_ISR.
HSEM_HSEM_MISR.
HSEM_HSEM_CR.
HSEM_HSEM_KEYR.
;

$40005400 constant I2C1 ( I2C ) 
I2C1 $0 + constant I2C1_I2C_CR1 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C1 $4 + constant I2C1_I2C_CR2 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C1 $8 + constant I2C1_I2C_OAR1 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C1 $C + constant I2C1_I2C_OAR2 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C1 $10 + constant I2C1_I2C_TIMINGR ( read-write )  \ Access: No wait states
I2C1 $14 + constant I2C1_I2C_TIMEOUTR ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C1 $18 + constant I2C1_I2C_ISR (  )  \ Access: No wait states
I2C1 $1C + constant I2C1_I2C_ICR ( write-only )  \ Access: No wait states
I2C1 $20 + constant I2C1_I2C_PECR ( read-only )  \ Access: No wait states
I2C1 $24 + constant I2C1_I2C_RXDR ( read-only )  \ Access: No wait states
I2C1 $28 + constant I2C1_I2C_TXDR ( read-write )  \ Access: No wait states
: I2C1_I2C_CR1. cr ." I2C1_I2C_CR1.  RW   $" I2C1_I2C_CR1 @ dup hex.  bin1. ;
: I2C1_I2C_CR2. cr ." I2C1_I2C_CR2.  RW   $" I2C1_I2C_CR2 @ dup hex.  bin1. ;
: I2C1_I2C_OAR1. cr ." I2C1_I2C_OAR1.  RW   $" I2C1_I2C_OAR1 @ dup hex.  bin1. ;
: I2C1_I2C_OAR2. cr ." I2C1_I2C_OAR2.  RW   $" I2C1_I2C_OAR2 @ dup hex.  bin1. ;
: I2C1_I2C_TIMINGR. cr ." I2C1_I2C_TIMINGR.  RW   $" I2C1_I2C_TIMINGR @ dup hex.  bin1. ;
: I2C1_I2C_TIMEOUTR. cr ." I2C1_I2C_TIMEOUTR.  RW   $" I2C1_I2C_TIMEOUTR @ dup hex.  bin1. ;
: I2C1_I2C_ISR. cr ." I2C1_I2C_ISR.   $" I2C1_I2C_ISR @ dup hex.  bin1. ;
: I2C1_I2C_ICR. cr ." I2C1_I2C_ICR " WRITEONLY ; 
: I2C1_I2C_PECR. cr ." I2C1_I2C_PECR.  RO   $" I2C1_I2C_PECR @ dup hex.  bin1. ;
: I2C1_I2C_RXDR. cr ." I2C1_I2C_RXDR.  RO   $" I2C1_I2C_RXDR @ dup hex.  bin1. ;
: I2C1_I2C_TXDR. cr ." I2C1_I2C_TXDR.  RW   $" I2C1_I2C_TXDR @ dup hex.  bin1. ;
: I2C1.
I2C1_I2C_CR1.
I2C1_I2C_CR2.
I2C1_I2C_OAR1.
I2C1_I2C_OAR2.
I2C1_I2C_TIMINGR.
I2C1_I2C_TIMEOUTR.
I2C1_I2C_ISR.
I2C1_I2C_ICR.
I2C1_I2C_PECR.
I2C1_I2C_RXDR.
I2C1_I2C_TXDR.
;

$40005800 constant I2C2 ( I2C ) 
I2C2 $0 + constant I2C2_I2C_CR1 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C2 $4 + constant I2C2_I2C_CR2 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C2 $8 + constant I2C2_I2C_OAR1 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C2 $C + constant I2C2_I2C_OAR2 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C2 $10 + constant I2C2_I2C_TIMINGR ( read-write )  \ Access: No wait states
I2C2 $14 + constant I2C2_I2C_TIMEOUTR ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C2 $18 + constant I2C2_I2C_ISR (  )  \ Access: No wait states
I2C2 $1C + constant I2C2_I2C_ICR ( write-only )  \ Access: No wait states
I2C2 $20 + constant I2C2_I2C_PECR ( read-only )  \ Access: No wait states
I2C2 $24 + constant I2C2_I2C_RXDR ( read-only )  \ Access: No wait states
I2C2 $28 + constant I2C2_I2C_TXDR ( read-write )  \ Access: No wait states
: I2C2_I2C_CR1. cr ." I2C2_I2C_CR1.  RW   $" I2C2_I2C_CR1 @ dup hex.  bin1. ;
: I2C2_I2C_CR2. cr ." I2C2_I2C_CR2.  RW   $" I2C2_I2C_CR2 @ dup hex.  bin1. ;
: I2C2_I2C_OAR1. cr ." I2C2_I2C_OAR1.  RW   $" I2C2_I2C_OAR1 @ dup hex.  bin1. ;
: I2C2_I2C_OAR2. cr ." I2C2_I2C_OAR2.  RW   $" I2C2_I2C_OAR2 @ dup hex.  bin1. ;
: I2C2_I2C_TIMINGR. cr ." I2C2_I2C_TIMINGR.  RW   $" I2C2_I2C_TIMINGR @ dup hex.  bin1. ;
: I2C2_I2C_TIMEOUTR. cr ." I2C2_I2C_TIMEOUTR.  RW   $" I2C2_I2C_TIMEOUTR @ dup hex.  bin1. ;
: I2C2_I2C_ISR. cr ." I2C2_I2C_ISR.   $" I2C2_I2C_ISR @ dup hex.  bin1. ;
: I2C2_I2C_ICR. cr ." I2C2_I2C_ICR " WRITEONLY ; 
: I2C2_I2C_PECR. cr ." I2C2_I2C_PECR.  RO   $" I2C2_I2C_PECR @ dup hex.  bin1. ;
: I2C2_I2C_RXDR. cr ." I2C2_I2C_RXDR.  RO   $" I2C2_I2C_RXDR @ dup hex.  bin1. ;
: I2C2_I2C_TXDR. cr ." I2C2_I2C_TXDR.  RW   $" I2C2_I2C_TXDR @ dup hex.  bin1. ;
: I2C2.
I2C2_I2C_CR1.
I2C2_I2C_CR2.
I2C2_I2C_OAR1.
I2C2_I2C_OAR2.
I2C2_I2C_TIMINGR.
I2C2_I2C_TIMEOUTR.
I2C2_I2C_ISR.
I2C2_I2C_ICR.
I2C2_I2C_PECR.
I2C2_I2C_RXDR.
I2C2_I2C_TXDR.
;

$40005C00 constant I2C3 ( I2C ) 
I2C3 $0 + constant I2C3_I2C_CR1 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C3 $4 + constant I2C3_I2C_CR2 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C3 $8 + constant I2C3_I2C_OAR1 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C3 $C + constant I2C3_I2C_OAR2 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C3 $10 + constant I2C3_I2C_TIMINGR ( read-write )  \ Access: No wait states
I2C3 $14 + constant I2C3_I2C_TIMEOUTR ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C3 $18 + constant I2C3_I2C_ISR (  )  \ Access: No wait states
I2C3 $1C + constant I2C3_I2C_ICR ( write-only )  \ Access: No wait states
I2C3 $20 + constant I2C3_I2C_PECR ( read-only )  \ Access: No wait states
I2C3 $24 + constant I2C3_I2C_RXDR ( read-only )  \ Access: No wait states
I2C3 $28 + constant I2C3_I2C_TXDR ( read-write )  \ Access: No wait states
: I2C3_I2C_CR1. cr ." I2C3_I2C_CR1.  RW   $" I2C3_I2C_CR1 @ dup hex.  bin1. ;
: I2C3_I2C_CR2. cr ." I2C3_I2C_CR2.  RW   $" I2C3_I2C_CR2 @ dup hex.  bin1. ;
: I2C3_I2C_OAR1. cr ." I2C3_I2C_OAR1.  RW   $" I2C3_I2C_OAR1 @ dup hex.  bin1. ;
: I2C3_I2C_OAR2. cr ." I2C3_I2C_OAR2.  RW   $" I2C3_I2C_OAR2 @ dup hex.  bin1. ;
: I2C3_I2C_TIMINGR. cr ." I2C3_I2C_TIMINGR.  RW   $" I2C3_I2C_TIMINGR @ dup hex.  bin1. ;
: I2C3_I2C_TIMEOUTR. cr ." I2C3_I2C_TIMEOUTR.  RW   $" I2C3_I2C_TIMEOUTR @ dup hex.  bin1. ;
: I2C3_I2C_ISR. cr ." I2C3_I2C_ISR.   $" I2C3_I2C_ISR @ dup hex.  bin1. ;
: I2C3_I2C_ICR. cr ." I2C3_I2C_ICR " WRITEONLY ; 
: I2C3_I2C_PECR. cr ." I2C3_I2C_PECR.  RO   $" I2C3_I2C_PECR @ dup hex.  bin1. ;
: I2C3_I2C_RXDR. cr ." I2C3_I2C_RXDR.  RO   $" I2C3_I2C_RXDR @ dup hex.  bin1. ;
: I2C3_I2C_TXDR. cr ." I2C3_I2C_TXDR.  RW   $" I2C3_I2C_TXDR @ dup hex.  bin1. ;
: I2C3.
I2C3_I2C_CR1.
I2C3_I2C_CR2.
I2C3_I2C_OAR1.
I2C3_I2C_OAR2.
I2C3_I2C_TIMINGR.
I2C3_I2C_TIMEOUTR.
I2C3_I2C_ISR.
I2C3_I2C_ICR.
I2C3_I2C_PECR.
I2C3_I2C_RXDR.
I2C3_I2C_TXDR.
;

$58001C00 constant I2C4 ( I2C ) 
I2C4 $0 + constant I2C4_I2C_CR1 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C4 $4 + constant I2C4_I2C_CR2 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C4 $8 + constant I2C4_I2C_OAR1 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C4 $C + constant I2C4_I2C_OAR2 ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C4 $10 + constant I2C4_I2C_TIMINGR ( read-write )  \ Access: No wait states
I2C4 $14 + constant I2C4_I2C_TIMEOUTR ( read-write )  \ Access: No wait states, except if a write  access occurs while a write access to this register is  ongoing. In this case, wait states are inserted in the  second write access until the previous one is completed.  The latency of the second write access can be up to 2 x  PCLK1 + 6 x I2CCLK.
I2C4 $18 + constant I2C4_I2C_ISR (  )  \ Access: No wait states
I2C4 $1C + constant I2C4_I2C_ICR ( write-only )  \ Access: No wait states
I2C4 $20 + constant I2C4_I2C_PECR ( read-only )  \ Access: No wait states
I2C4 $24 + constant I2C4_I2C_RXDR ( read-only )  \ Access: No wait states
I2C4 $28 + constant I2C4_I2C_TXDR ( read-write )  \ Access: No wait states
: I2C4_I2C_CR1. cr ." I2C4_I2C_CR1.  RW   $" I2C4_I2C_CR1 @ dup hex.  bin1. ;
: I2C4_I2C_CR2. cr ." I2C4_I2C_CR2.  RW   $" I2C4_I2C_CR2 @ dup hex.  bin1. ;
: I2C4_I2C_OAR1. cr ." I2C4_I2C_OAR1.  RW   $" I2C4_I2C_OAR1 @ dup hex.  bin1. ;
: I2C4_I2C_OAR2. cr ." I2C4_I2C_OAR2.  RW   $" I2C4_I2C_OAR2 @ dup hex.  bin1. ;
: I2C4_I2C_TIMINGR. cr ." I2C4_I2C_TIMINGR.  RW   $" I2C4_I2C_TIMINGR @ dup hex.  bin1. ;
: I2C4_I2C_TIMEOUTR. cr ." I2C4_I2C_TIMEOUTR.  RW   $" I2C4_I2C_TIMEOUTR @ dup hex.  bin1. ;
: I2C4_I2C_ISR. cr ." I2C4_I2C_ISR.   $" I2C4_I2C_ISR @ dup hex.  bin1. ;
: I2C4_I2C_ICR. cr ." I2C4_I2C_ICR " WRITEONLY ; 
: I2C4_I2C_PECR. cr ." I2C4_I2C_PECR.  RO   $" I2C4_I2C_PECR @ dup hex.  bin1. ;
: I2C4_I2C_RXDR. cr ." I2C4_I2C_RXDR.  RO   $" I2C4_I2C_RXDR @ dup hex.  bin1. ;
: I2C4_I2C_TXDR. cr ." I2C4_I2C_TXDR.  RW   $" I2C4_I2C_TXDR @ dup hex.  bin1. ;
: I2C4.
I2C4_I2C_CR1.
I2C4_I2C_CR2.
I2C4_I2C_OAR1.
I2C4_I2C_OAR2.
I2C4_I2C_TIMINGR.
I2C4_I2C_TIMEOUTR.
I2C4_I2C_ISR.
I2C4_I2C_ICR.
I2C4_I2C_PECR.
I2C4_I2C_RXDR.
I2C4_I2C_TXDR.
;

$58020000 constant GPIOA ( GPIO ) 
GPIOA $0 + constant GPIOA_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOA $4 + constant GPIOA_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOA $8 + constant GPIOA_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOA $C + constant GPIOA_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOA $10 + constant GPIOA_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOA $14 + constant GPIOA_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOA $18 + constant GPIOA_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOA $1C + constant GPIOA_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOA $20 + constant GPIOA_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOA $24 + constant GPIOA_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOA_GPIO_MODER. cr ." GPIOA_GPIO_MODER.  RW   $" GPIOA_GPIO_MODER @ dup hex.  bin1. ;
: GPIOA_GPIO_OTYPER. cr ." GPIOA_GPIO_OTYPER.  RW   $" GPIOA_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOA_GPIO_OSPEEDR. cr ." GPIOA_GPIO_OSPEEDR.  RW   $" GPIOA_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOA_GPIO_PUPDR. cr ." GPIOA_GPIO_PUPDR.  RW   $" GPIOA_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOA_GPIO_IDR. cr ." GPIOA_GPIO_IDR.  RO   $" GPIOA_GPIO_IDR @ dup hex.  bin1. ;
: GPIOA_GPIO_ODR. cr ." GPIOA_GPIO_ODR.  RW   $" GPIOA_GPIO_ODR @ dup hex.  bin1. ;
: GPIOA_GPIO_BSRR. cr ." GPIOA_GPIO_BSRR " WRITEONLY ; 
: GPIOA_GPIO_LCKR. cr ." GPIOA_GPIO_LCKR.  RW   $" GPIOA_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOA_GPIO_AFRL. cr ." GPIOA_GPIO_AFRL.  RW   $" GPIOA_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOA_GPIO_AFRH. cr ." GPIOA_GPIO_AFRH.  RW   $" GPIOA_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOA.
GPIOA_GPIO_MODER.
GPIOA_GPIO_OTYPER.
GPIOA_GPIO_OSPEEDR.
GPIOA_GPIO_PUPDR.
GPIOA_GPIO_IDR.
GPIOA_GPIO_ODR.
GPIOA_GPIO_BSRR.
GPIOA_GPIO_LCKR.
GPIOA_GPIO_AFRL.
GPIOA_GPIO_AFRH.
;

$58020400 constant GPIOB ( GPIO ) 
GPIOB $0 + constant GPIOB_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOB $4 + constant GPIOB_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOB $8 + constant GPIOB_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOB $C + constant GPIOB_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOB $10 + constant GPIOB_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOB $14 + constant GPIOB_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOB $18 + constant GPIOB_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOB $1C + constant GPIOB_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOB $20 + constant GPIOB_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOB $24 + constant GPIOB_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOB_GPIO_MODER. cr ." GPIOB_GPIO_MODER.  RW   $" GPIOB_GPIO_MODER @ dup hex.  bin1. ;
: GPIOB_GPIO_OTYPER. cr ." GPIOB_GPIO_OTYPER.  RW   $" GPIOB_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOB_GPIO_OSPEEDR. cr ." GPIOB_GPIO_OSPEEDR.  RW   $" GPIOB_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOB_GPIO_PUPDR. cr ." GPIOB_GPIO_PUPDR.  RW   $" GPIOB_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOB_GPIO_IDR. cr ." GPIOB_GPIO_IDR.  RO   $" GPIOB_GPIO_IDR @ dup hex.  bin1. ;
: GPIOB_GPIO_ODR. cr ." GPIOB_GPIO_ODR.  RW   $" GPIOB_GPIO_ODR @ dup hex.  bin1. ;
: GPIOB_GPIO_BSRR. cr ." GPIOB_GPIO_BSRR " WRITEONLY ; 
: GPIOB_GPIO_LCKR. cr ." GPIOB_GPIO_LCKR.  RW   $" GPIOB_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOB_GPIO_AFRL. cr ." GPIOB_GPIO_AFRL.  RW   $" GPIOB_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOB_GPIO_AFRH. cr ." GPIOB_GPIO_AFRH.  RW   $" GPIOB_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOB.
GPIOB_GPIO_MODER.
GPIOB_GPIO_OTYPER.
GPIOB_GPIO_OSPEEDR.
GPIOB_GPIO_PUPDR.
GPIOB_GPIO_IDR.
GPIOB_GPIO_ODR.
GPIOB_GPIO_BSRR.
GPIOB_GPIO_LCKR.
GPIOB_GPIO_AFRL.
GPIOB_GPIO_AFRH.
;

$58020800 constant GPIOC ( GPIO ) 
GPIOC $0 + constant GPIOC_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOC $4 + constant GPIOC_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOC $8 + constant GPIOC_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOC $C + constant GPIOC_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOC $10 + constant GPIOC_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOC $14 + constant GPIOC_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOC $18 + constant GPIOC_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOC $1C + constant GPIOC_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOC $20 + constant GPIOC_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOC $24 + constant GPIOC_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOC_GPIO_MODER. cr ." GPIOC_GPIO_MODER.  RW   $" GPIOC_GPIO_MODER @ dup hex.  bin1. ;
: GPIOC_GPIO_OTYPER. cr ." GPIOC_GPIO_OTYPER.  RW   $" GPIOC_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOC_GPIO_OSPEEDR. cr ." GPIOC_GPIO_OSPEEDR.  RW   $" GPIOC_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOC_GPIO_PUPDR. cr ." GPIOC_GPIO_PUPDR.  RW   $" GPIOC_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOC_GPIO_IDR. cr ." GPIOC_GPIO_IDR.  RO   $" GPIOC_GPIO_IDR @ dup hex.  bin1. ;
: GPIOC_GPIO_ODR. cr ." GPIOC_GPIO_ODR.  RW   $" GPIOC_GPIO_ODR @ dup hex.  bin1. ;
: GPIOC_GPIO_BSRR. cr ." GPIOC_GPIO_BSRR " WRITEONLY ; 
: GPIOC_GPIO_LCKR. cr ." GPIOC_GPIO_LCKR.  RW   $" GPIOC_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOC_GPIO_AFRL. cr ." GPIOC_GPIO_AFRL.  RW   $" GPIOC_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOC_GPIO_AFRH. cr ." GPIOC_GPIO_AFRH.  RW   $" GPIOC_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOC.
GPIOC_GPIO_MODER.
GPIOC_GPIO_OTYPER.
GPIOC_GPIO_OSPEEDR.
GPIOC_GPIO_PUPDR.
GPIOC_GPIO_IDR.
GPIOC_GPIO_ODR.
GPIOC_GPIO_BSRR.
GPIOC_GPIO_LCKR.
GPIOC_GPIO_AFRL.
GPIOC_GPIO_AFRH.
;

$58020C00 constant GPIOD ( GPIO ) 
GPIOD $0 + constant GPIOD_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOD $4 + constant GPIOD_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOD $8 + constant GPIOD_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOD $C + constant GPIOD_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOD $10 + constant GPIOD_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOD $14 + constant GPIOD_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOD $18 + constant GPIOD_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOD $1C + constant GPIOD_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOD $20 + constant GPIOD_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOD $24 + constant GPIOD_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOD_GPIO_MODER. cr ." GPIOD_GPIO_MODER.  RW   $" GPIOD_GPIO_MODER @ dup hex.  bin1. ;
: GPIOD_GPIO_OTYPER. cr ." GPIOD_GPIO_OTYPER.  RW   $" GPIOD_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOD_GPIO_OSPEEDR. cr ." GPIOD_GPIO_OSPEEDR.  RW   $" GPIOD_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOD_GPIO_PUPDR. cr ." GPIOD_GPIO_PUPDR.  RW   $" GPIOD_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOD_GPIO_IDR. cr ." GPIOD_GPIO_IDR.  RO   $" GPIOD_GPIO_IDR @ dup hex.  bin1. ;
: GPIOD_GPIO_ODR. cr ." GPIOD_GPIO_ODR.  RW   $" GPIOD_GPIO_ODR @ dup hex.  bin1. ;
: GPIOD_GPIO_BSRR. cr ." GPIOD_GPIO_BSRR " WRITEONLY ; 
: GPIOD_GPIO_LCKR. cr ." GPIOD_GPIO_LCKR.  RW   $" GPIOD_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOD_GPIO_AFRL. cr ." GPIOD_GPIO_AFRL.  RW   $" GPIOD_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOD_GPIO_AFRH. cr ." GPIOD_GPIO_AFRH.  RW   $" GPIOD_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOD.
GPIOD_GPIO_MODER.
GPIOD_GPIO_OTYPER.
GPIOD_GPIO_OSPEEDR.
GPIOD_GPIO_PUPDR.
GPIOD_GPIO_IDR.
GPIOD_GPIO_ODR.
GPIOD_GPIO_BSRR.
GPIOD_GPIO_LCKR.
GPIOD_GPIO_AFRL.
GPIOD_GPIO_AFRH.
;

$58021000 constant GPIOE ( GPIO ) 
GPIOE $0 + constant GPIOE_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOE $4 + constant GPIOE_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOE $8 + constant GPIOE_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOE $C + constant GPIOE_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOE $10 + constant GPIOE_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOE $14 + constant GPIOE_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOE $18 + constant GPIOE_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOE $1C + constant GPIOE_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOE $20 + constant GPIOE_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOE $24 + constant GPIOE_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOE_GPIO_MODER. cr ." GPIOE_GPIO_MODER.  RW   $" GPIOE_GPIO_MODER @ dup hex.  bin1. ;
: GPIOE_GPIO_OTYPER. cr ." GPIOE_GPIO_OTYPER.  RW   $" GPIOE_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOE_GPIO_OSPEEDR. cr ." GPIOE_GPIO_OSPEEDR.  RW   $" GPIOE_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOE_GPIO_PUPDR. cr ." GPIOE_GPIO_PUPDR.  RW   $" GPIOE_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOE_GPIO_IDR. cr ." GPIOE_GPIO_IDR.  RO   $" GPIOE_GPIO_IDR @ dup hex.  bin1. ;
: GPIOE_GPIO_ODR. cr ." GPIOE_GPIO_ODR.  RW   $" GPIOE_GPIO_ODR @ dup hex.  bin1. ;
: GPIOE_GPIO_BSRR. cr ." GPIOE_GPIO_BSRR " WRITEONLY ; 
: GPIOE_GPIO_LCKR. cr ." GPIOE_GPIO_LCKR.  RW   $" GPIOE_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOE_GPIO_AFRL. cr ." GPIOE_GPIO_AFRL.  RW   $" GPIOE_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOE_GPIO_AFRH. cr ." GPIOE_GPIO_AFRH.  RW   $" GPIOE_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOE.
GPIOE_GPIO_MODER.
GPIOE_GPIO_OTYPER.
GPIOE_GPIO_OSPEEDR.
GPIOE_GPIO_PUPDR.
GPIOE_GPIO_IDR.
GPIOE_GPIO_ODR.
GPIOE_GPIO_BSRR.
GPIOE_GPIO_LCKR.
GPIOE_GPIO_AFRL.
GPIOE_GPIO_AFRH.
;

$58021400 constant GPIOF ( GPIO ) 
GPIOF $0 + constant GPIOF_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOF $4 + constant GPIOF_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOF $8 + constant GPIOF_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOF $C + constant GPIOF_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOF $10 + constant GPIOF_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOF $14 + constant GPIOF_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOF $18 + constant GPIOF_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOF $1C + constant GPIOF_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOF $20 + constant GPIOF_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOF $24 + constant GPIOF_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOF_GPIO_MODER. cr ." GPIOF_GPIO_MODER.  RW   $" GPIOF_GPIO_MODER @ dup hex.  bin1. ;
: GPIOF_GPIO_OTYPER. cr ." GPIOF_GPIO_OTYPER.  RW   $" GPIOF_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOF_GPIO_OSPEEDR. cr ." GPIOF_GPIO_OSPEEDR.  RW   $" GPIOF_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOF_GPIO_PUPDR. cr ." GPIOF_GPIO_PUPDR.  RW   $" GPIOF_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOF_GPIO_IDR. cr ." GPIOF_GPIO_IDR.  RO   $" GPIOF_GPIO_IDR @ dup hex.  bin1. ;
: GPIOF_GPIO_ODR. cr ." GPIOF_GPIO_ODR.  RW   $" GPIOF_GPIO_ODR @ dup hex.  bin1. ;
: GPIOF_GPIO_BSRR. cr ." GPIOF_GPIO_BSRR " WRITEONLY ; 
: GPIOF_GPIO_LCKR. cr ." GPIOF_GPIO_LCKR.  RW   $" GPIOF_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOF_GPIO_AFRL. cr ." GPIOF_GPIO_AFRL.  RW   $" GPIOF_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOF_GPIO_AFRH. cr ." GPIOF_GPIO_AFRH.  RW   $" GPIOF_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOF.
GPIOF_GPIO_MODER.
GPIOF_GPIO_OTYPER.
GPIOF_GPIO_OSPEEDR.
GPIOF_GPIO_PUPDR.
GPIOF_GPIO_IDR.
GPIOF_GPIO_ODR.
GPIOF_GPIO_BSRR.
GPIOF_GPIO_LCKR.
GPIOF_GPIO_AFRL.
GPIOF_GPIO_AFRH.
;

$58021800 constant GPIOG ( GPIO ) 
GPIOG $0 + constant GPIOG_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOG $4 + constant GPIOG_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOG $8 + constant GPIOG_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOG $C + constant GPIOG_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOG $10 + constant GPIOG_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOG $14 + constant GPIOG_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOG $18 + constant GPIOG_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOG $1C + constant GPIOG_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOG $20 + constant GPIOG_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOG $24 + constant GPIOG_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOG_GPIO_MODER. cr ." GPIOG_GPIO_MODER.  RW   $" GPIOG_GPIO_MODER @ dup hex.  bin1. ;
: GPIOG_GPIO_OTYPER. cr ." GPIOG_GPIO_OTYPER.  RW   $" GPIOG_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOG_GPIO_OSPEEDR. cr ." GPIOG_GPIO_OSPEEDR.  RW   $" GPIOG_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOG_GPIO_PUPDR. cr ." GPIOG_GPIO_PUPDR.  RW   $" GPIOG_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOG_GPIO_IDR. cr ." GPIOG_GPIO_IDR.  RO   $" GPIOG_GPIO_IDR @ dup hex.  bin1. ;
: GPIOG_GPIO_ODR. cr ." GPIOG_GPIO_ODR.  RW   $" GPIOG_GPIO_ODR @ dup hex.  bin1. ;
: GPIOG_GPIO_BSRR. cr ." GPIOG_GPIO_BSRR " WRITEONLY ; 
: GPIOG_GPIO_LCKR. cr ." GPIOG_GPIO_LCKR.  RW   $" GPIOG_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOG_GPIO_AFRL. cr ." GPIOG_GPIO_AFRL.  RW   $" GPIOG_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOG_GPIO_AFRH. cr ." GPIOG_GPIO_AFRH.  RW   $" GPIOG_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOG.
GPIOG_GPIO_MODER.
GPIOG_GPIO_OTYPER.
GPIOG_GPIO_OSPEEDR.
GPIOG_GPIO_PUPDR.
GPIOG_GPIO_IDR.
GPIOG_GPIO_ODR.
GPIOG_GPIO_BSRR.
GPIOG_GPIO_LCKR.
GPIOG_GPIO_AFRL.
GPIOG_GPIO_AFRH.
;

$58021C00 constant GPIOH ( GPIO ) 
GPIOH $0 + constant GPIOH_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOH $4 + constant GPIOH_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOH $8 + constant GPIOH_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOH $C + constant GPIOH_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOH $10 + constant GPIOH_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOH $14 + constant GPIOH_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOH $18 + constant GPIOH_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOH $1C + constant GPIOH_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOH $20 + constant GPIOH_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOH $24 + constant GPIOH_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOH_GPIO_MODER. cr ." GPIOH_GPIO_MODER.  RW   $" GPIOH_GPIO_MODER @ dup hex.  bin1. ;
: GPIOH_GPIO_OTYPER. cr ." GPIOH_GPIO_OTYPER.  RW   $" GPIOH_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOH_GPIO_OSPEEDR. cr ." GPIOH_GPIO_OSPEEDR.  RW   $" GPIOH_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOH_GPIO_PUPDR. cr ." GPIOH_GPIO_PUPDR.  RW   $" GPIOH_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOH_GPIO_IDR. cr ." GPIOH_GPIO_IDR.  RO   $" GPIOH_GPIO_IDR @ dup hex.  bin1. ;
: GPIOH_GPIO_ODR. cr ." GPIOH_GPIO_ODR.  RW   $" GPIOH_GPIO_ODR @ dup hex.  bin1. ;
: GPIOH_GPIO_BSRR. cr ." GPIOH_GPIO_BSRR " WRITEONLY ; 
: GPIOH_GPIO_LCKR. cr ." GPIOH_GPIO_LCKR.  RW   $" GPIOH_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOH_GPIO_AFRL. cr ." GPIOH_GPIO_AFRL.  RW   $" GPIOH_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOH_GPIO_AFRH. cr ." GPIOH_GPIO_AFRH.  RW   $" GPIOH_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOH.
GPIOH_GPIO_MODER.
GPIOH_GPIO_OTYPER.
GPIOH_GPIO_OSPEEDR.
GPIOH_GPIO_PUPDR.
GPIOH_GPIO_IDR.
GPIOH_GPIO_ODR.
GPIOH_GPIO_BSRR.
GPIOH_GPIO_LCKR.
GPIOH_GPIO_AFRL.
GPIOH_GPIO_AFRH.
;

$58022000 constant GPIOI ( GPIO ) 
GPIOI $0 + constant GPIOI_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOI $4 + constant GPIOI_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOI $8 + constant GPIOI_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOI $C + constant GPIOI_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOI $10 + constant GPIOI_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOI $14 + constant GPIOI_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOI $18 + constant GPIOI_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOI $1C + constant GPIOI_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOI $20 + constant GPIOI_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOI $24 + constant GPIOI_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOI_GPIO_MODER. cr ." GPIOI_GPIO_MODER.  RW   $" GPIOI_GPIO_MODER @ dup hex.  bin1. ;
: GPIOI_GPIO_OTYPER. cr ." GPIOI_GPIO_OTYPER.  RW   $" GPIOI_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOI_GPIO_OSPEEDR. cr ." GPIOI_GPIO_OSPEEDR.  RW   $" GPIOI_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOI_GPIO_PUPDR. cr ." GPIOI_GPIO_PUPDR.  RW   $" GPIOI_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOI_GPIO_IDR. cr ." GPIOI_GPIO_IDR.  RO   $" GPIOI_GPIO_IDR @ dup hex.  bin1. ;
: GPIOI_GPIO_ODR. cr ." GPIOI_GPIO_ODR.  RW   $" GPIOI_GPIO_ODR @ dup hex.  bin1. ;
: GPIOI_GPIO_BSRR. cr ." GPIOI_GPIO_BSRR " WRITEONLY ; 
: GPIOI_GPIO_LCKR. cr ." GPIOI_GPIO_LCKR.  RW   $" GPIOI_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOI_GPIO_AFRL. cr ." GPIOI_GPIO_AFRL.  RW   $" GPIOI_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOI_GPIO_AFRH. cr ." GPIOI_GPIO_AFRH.  RW   $" GPIOI_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOI.
GPIOI_GPIO_MODER.
GPIOI_GPIO_OTYPER.
GPIOI_GPIO_OSPEEDR.
GPIOI_GPIO_PUPDR.
GPIOI_GPIO_IDR.
GPIOI_GPIO_ODR.
GPIOI_GPIO_BSRR.
GPIOI_GPIO_LCKR.
GPIOI_GPIO_AFRL.
GPIOI_GPIO_AFRH.
;

$58022400 constant GPIOJ ( GPIO ) 
GPIOJ $0 + constant GPIOJ_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOJ $4 + constant GPIOJ_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOJ $8 + constant GPIOJ_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOJ $C + constant GPIOJ_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOJ $10 + constant GPIOJ_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOJ $14 + constant GPIOJ_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOJ $18 + constant GPIOJ_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOJ $1C + constant GPIOJ_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOJ $20 + constant GPIOJ_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOJ $24 + constant GPIOJ_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOJ_GPIO_MODER. cr ." GPIOJ_GPIO_MODER.  RW   $" GPIOJ_GPIO_MODER @ dup hex.  bin1. ;
: GPIOJ_GPIO_OTYPER. cr ." GPIOJ_GPIO_OTYPER.  RW   $" GPIOJ_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOJ_GPIO_OSPEEDR. cr ." GPIOJ_GPIO_OSPEEDR.  RW   $" GPIOJ_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOJ_GPIO_PUPDR. cr ." GPIOJ_GPIO_PUPDR.  RW   $" GPIOJ_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOJ_GPIO_IDR. cr ." GPIOJ_GPIO_IDR.  RO   $" GPIOJ_GPIO_IDR @ dup hex.  bin1. ;
: GPIOJ_GPIO_ODR. cr ." GPIOJ_GPIO_ODR.  RW   $" GPIOJ_GPIO_ODR @ dup hex.  bin1. ;
: GPIOJ_GPIO_BSRR. cr ." GPIOJ_GPIO_BSRR " WRITEONLY ; 
: GPIOJ_GPIO_LCKR. cr ." GPIOJ_GPIO_LCKR.  RW   $" GPIOJ_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOJ_GPIO_AFRL. cr ." GPIOJ_GPIO_AFRL.  RW   $" GPIOJ_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOJ_GPIO_AFRH. cr ." GPIOJ_GPIO_AFRH.  RW   $" GPIOJ_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOJ.
GPIOJ_GPIO_MODER.
GPIOJ_GPIO_OTYPER.
GPIOJ_GPIO_OSPEEDR.
GPIOJ_GPIO_PUPDR.
GPIOJ_GPIO_IDR.
GPIOJ_GPIO_ODR.
GPIOJ_GPIO_BSRR.
GPIOJ_GPIO_LCKR.
GPIOJ_GPIO_AFRL.
GPIOJ_GPIO_AFRH.
;

$58022800 constant GPIOK ( GPIO ) 
GPIOK $0 + constant GPIOK_GPIO_MODER ( read-write )  \ GPIO port mode register
GPIOK $4 + constant GPIOK_GPIO_OTYPER ( read-write )  \ GPIO port output type register
GPIOK $8 + constant GPIOK_GPIO_OSPEEDR ( read-write )  \ GPIO port output speed  register
GPIOK $C + constant GPIOK_GPIO_PUPDR ( read-write )  \ GPIO port pull-up/pull-down  register
GPIOK $10 + constant GPIOK_GPIO_IDR ( read-only )  \ GPIO port input data register
GPIOK $14 + constant GPIOK_GPIO_ODR ( read-write )  \ GPIO port output data register
GPIOK $18 + constant GPIOK_GPIO_BSRR ( write-only )  \ GPIO port bit set/reset  register
GPIOK $1C + constant GPIOK_GPIO_LCKR ( read-write )  \ This register is used to lock the  configuration of the port bits when a correct write  sequence is applied to bit 16 LCKK. The value of bits  [15:0] is used to lock the configuration of the GPIO.  During the write sequence, the value of LCKR[15:0] must  not change. When the LOCK sequence has been applied on a  port bit, the value of this port bit can no longer be  modified until the next MCU reset or peripheral reset.A  specific write sequence is used to write to the  GPIOx_LCKR register. Only word access 32-bit long is  allowed during this locking sequence.Each lock bit  freezes a specific configuration register control and  alternate function registers.
GPIOK $20 + constant GPIOK_GPIO_AFRL ( read-write )  \ GPIO alternate function low  register
GPIOK $24 + constant GPIOK_GPIO_AFRH ( read-write )  \ GPIO alternate function high  register
: GPIOK_GPIO_MODER. cr ." GPIOK_GPIO_MODER.  RW   $" GPIOK_GPIO_MODER @ dup hex.  bin1. ;
: GPIOK_GPIO_OTYPER. cr ." GPIOK_GPIO_OTYPER.  RW   $" GPIOK_GPIO_OTYPER @ dup hex.  bin1. ;
: GPIOK_GPIO_OSPEEDR. cr ." GPIOK_GPIO_OSPEEDR.  RW   $" GPIOK_GPIO_OSPEEDR @ dup hex.  bin1. ;
: GPIOK_GPIO_PUPDR. cr ." GPIOK_GPIO_PUPDR.  RW   $" GPIOK_GPIO_PUPDR @ dup hex.  bin1. ;
: GPIOK_GPIO_IDR. cr ." GPIOK_GPIO_IDR.  RO   $" GPIOK_GPIO_IDR @ dup hex.  bin1. ;
: GPIOK_GPIO_ODR. cr ." GPIOK_GPIO_ODR.  RW   $" GPIOK_GPIO_ODR @ dup hex.  bin1. ;
: GPIOK_GPIO_BSRR. cr ." GPIOK_GPIO_BSRR " WRITEONLY ; 
: GPIOK_GPIO_LCKR. cr ." GPIOK_GPIO_LCKR.  RW   $" GPIOK_GPIO_LCKR @ dup hex.  bin1. ;
: GPIOK_GPIO_AFRL. cr ." GPIOK_GPIO_AFRL.  RW   $" GPIOK_GPIO_AFRL @ dup hex.  bin1. ;
: GPIOK_GPIO_AFRH. cr ." GPIOK_GPIO_AFRH.  RW   $" GPIOK_GPIO_AFRH @ dup hex.  bin1. ;
: GPIOK.
GPIOK_GPIO_MODER.
GPIOK_GPIO_OTYPER.
GPIOK_GPIO_OSPEEDR.
GPIOK_GPIO_PUPDR.
GPIOK_GPIO_IDR.
GPIOK_GPIO_ODR.
GPIOK_GPIO_BSRR.
GPIOK_GPIO_LCKR.
GPIOK_GPIO_AFRL.
GPIOK_GPIO_AFRH.
;

$52005000 constant QUADSPI ( QUADSPI ) 
QUADSPI $0 + constant QUADSPI_QUADSPI_CR ( read-write )  \ QUADSPI control register
QUADSPI $4 + constant QUADSPI_QUADSPI_DCR ( read-write )  \ QUADSPI device configuration  register
QUADSPI $8 + constant QUADSPI_QUADSPI_SR ( read-only )  \ QUADSPI status register
QUADSPI $C + constant QUADSPI_QUADSPI_FCR ( read-write )  \ QUADSPI flag clear register
QUADSPI $10 + constant QUADSPI_QUADSPI_DLR ( read-write )  \ QUADSPI data length register
QUADSPI $14 + constant QUADSPI_QUADSPI_CCR ( read-write )  \ QUADSPI communication configuration  register
QUADSPI $18 + constant QUADSPI_QUADSPI_AR ( read-write )  \ QUADSPI address register
QUADSPI $1C + constant QUADSPI_QUADSPI_ABR ( read-write )  \ QUADSPI alternate bytes  registers
QUADSPI $20 + constant QUADSPI_QUADSPI_DR ( read-write )  \ QUADSPI data register
QUADSPI $24 + constant QUADSPI_QUADSPI_PSMKR ( read-write )  \ QUADSPI polling status mask  register
QUADSPI $28 + constant QUADSPI_QUADSPI_PSMAR ( read-write )  \ QUADSPI polling status match  register
QUADSPI $2C + constant QUADSPI_QUADSPI_PIR ( read-write )  \ QUADSPI polling interval  register
QUADSPI $30 + constant QUADSPI_QUADSPI_LPTR ( read-write )  \ QUADSPI low-power timeout  register
: QUADSPI_QUADSPI_CR. cr ." QUADSPI_QUADSPI_CR.  RW   $" QUADSPI_QUADSPI_CR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_DCR. cr ." QUADSPI_QUADSPI_DCR.  RW   $" QUADSPI_QUADSPI_DCR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_SR. cr ." QUADSPI_QUADSPI_SR.  RO   $" QUADSPI_QUADSPI_SR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_FCR. cr ." QUADSPI_QUADSPI_FCR.  RW   $" QUADSPI_QUADSPI_FCR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_DLR. cr ." QUADSPI_QUADSPI_DLR.  RW   $" QUADSPI_QUADSPI_DLR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_CCR. cr ." QUADSPI_QUADSPI_CCR.  RW   $" QUADSPI_QUADSPI_CCR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_AR. cr ." QUADSPI_QUADSPI_AR.  RW   $" QUADSPI_QUADSPI_AR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_ABR. cr ." QUADSPI_QUADSPI_ABR.  RW   $" QUADSPI_QUADSPI_ABR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_DR. cr ." QUADSPI_QUADSPI_DR.  RW   $" QUADSPI_QUADSPI_DR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_PSMKR. cr ." QUADSPI_QUADSPI_PSMKR.  RW   $" QUADSPI_QUADSPI_PSMKR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_PSMAR. cr ." QUADSPI_QUADSPI_PSMAR.  RW   $" QUADSPI_QUADSPI_PSMAR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_PIR. cr ." QUADSPI_QUADSPI_PIR.  RW   $" QUADSPI_QUADSPI_PIR @ dup hex.  bin1. ;
: QUADSPI_QUADSPI_LPTR. cr ." QUADSPI_QUADSPI_LPTR.  RW   $" QUADSPI_QUADSPI_LPTR @ dup hex.  bin1. ;
: QUADSPI.
QUADSPI_QUADSPI_CR.
QUADSPI_QUADSPI_DCR.
QUADSPI_QUADSPI_SR.
QUADSPI_QUADSPI_FCR.
QUADSPI_QUADSPI_DLR.
QUADSPI_QUADSPI_CCR.
QUADSPI_QUADSPI_AR.
QUADSPI_QUADSPI_ABR.
QUADSPI_QUADSPI_DR.
QUADSPI_QUADSPI_PSMKR.
QUADSPI_QUADSPI_PSMAR.
QUADSPI_QUADSPI_PIR.
QUADSPI_QUADSPI_LPTR.
;

$48021800 constant RNG ( RNG ) 
RNG $0 + constant RNG_RNG_CR ( read-write )  \ RNG control register
RNG $4 + constant RNG_RNG_SR (  )  \ RNG status register
RNG $8 + constant RNG_RNG_DR ( read-only )  \ The RNG_DR register is a read-only register  that delivers a 32-bit random value when read. The  content of this register is valid when DRDY= 1, even if  RNGEN=0.
: RNG_RNG_CR. cr ." RNG_RNG_CR.  RW   $" RNG_RNG_CR @ dup hex.  bin1. ;
: RNG_RNG_SR. cr ." RNG_RNG_SR.   $" RNG_RNG_SR @ dup hex.  bin1. ;
: RNG_RNG_DR. cr ." RNG_RNG_DR.  RO   $" RNG_RNG_DR @ dup hex.  bin1. ;
: RNG.
RNG_RNG_CR.
RNG_RNG_SR.
RNG_RNG_DR.
;

$58004000 constant RTC ( RTC ) 
RTC $0 + constant RTC_RTC_TR ( read-write )  \ The RTC_TR is the calendar time shadow  register. This register must be written in initialization  mode only. Refer to Calendar initialization and  configuration on page9 and Reading the calendar on  page10.This register is write protected. The write access  procedure is described in RTC register write protection  on page9.
RTC $4 + constant RTC_RTC_DR ( read-write )  \ The RTC_DR is the calendar date shadow  register. This register must be written in initialization  mode only. Refer to Calendar initialization and  configuration on page9 and Reading the calendar on  page10.This register is write protected. The write access  procedure is described in RTC register write protection  on page9.
RTC $8 + constant RTC_RTC_CR (  )  \ RTC control register
RTC $C + constant RTC_RTC_ISR (  )  \ This register is write protected except for  RTC_ISR[13:8] bits. The write access procedure is  described in RTC register write protection on  page9.
RTC $10 + constant RTC_RTC_PRER ( read-write )  \ This register must be written in  initialization mode only. The initialization must be  performed in two separate write accesses. Refer to  Calendar initialization and configuration on page9.This  register is write protected. The write access procedure  is described in RTC register write protection on  page9.
RTC $14 + constant RTC_RTC_WUTR ( read-write )  \ This register can be written only when WUTWF  is set to 1 in RTC_ISR.This register is write protected.  The write access procedure is described in RTC register  write protection on page9.
RTC $1C + constant RTC_RTC_ALRMAR ( read-write )  \ This register can be written only when  ALRAWF is set to 1 in RTC_ISR, or in initialization  mode.This register is write protected. The write access  procedure is described in RTC register write protection  on page9.
RTC $20 + constant RTC_RTC_ALRMBR ( read-write )  \ This register can be written only when  ALRBWF is set to 1 in RTC_ISR, or in initialization  mode.This register is write protected. The write access  procedure is described in RTC register write protection  on page9.
RTC $24 + constant RTC_RTC_WPR ( write-only )  \ RTC write protection register
RTC $28 + constant RTC_RTC_SSR ( read-only )  \ RTC sub second register
RTC $2C + constant RTC_RTC_SHIFTR ( write-only )  \ This register is write protected. The write  access procedure is described in RTC register write  protection on page9.
RTC $30 + constant RTC_RTC_TSTR ( read-only )  \ The content of this register is valid only  when TSF is set to 1 in RTC_ISR. It is cleared when TSF  bit is reset.
RTC $34 + constant RTC_RTC_TSDR ( read-only )  \ The content of this register is valid only  when TSF is set to 1 in RTC_ISR. It is cleared when TSF  bit is reset.
RTC $38 + constant RTC_RTC_TSSSR ( read-only )  \ The content of this register is valid only  when RTC_ISR/TSF is set. It is cleared when the  RTC_ISR/TSF bit is reset.
RTC $3C + constant RTC_RTC_CALR ( read-write )  \ This register is write protected. The write  access procedure is described in RTC register write  protection on page9.
RTC $40 + constant RTC_RTC_TAMPCR ( read-write )  \ RTC tamper and alternate function  configuration register
RTC $44 + constant RTC_RTC_ALRMASSR ( read-write )  \ This register can be written only when ALRAE  is reset in RTC_CR register, or in initialization  mode.This register is write protected. The write access  procedure is described in RTC register write protection  on page9
RTC $48 + constant RTC_RTC_ALRMBSSR ( read-write )  \ This register can be written only when ALRBE  is reset in RTC_CR register, or in initialization  mode.This register is write protected.The write access  procedure is described in Section: RTC register write  protection.
RTC $50 + constant RTC_RTC_BKP0R ( read-write )  \ RTC backup registers
RTC $54 + constant RTC_RTC_BKP1R ( read-write )  \ RTC backup registers
RTC $58 + constant RTC_RTC_BKP2R ( read-write )  \ RTC backup registers
RTC $5C + constant RTC_RTC_BKP3R ( read-write )  \ RTC backup registers
RTC $60 + constant RTC_RTC_BKP4R ( read-write )  \ RTC backup registers
RTC $64 + constant RTC_RTC_BKP5R ( read-write )  \ RTC backup registers
RTC $68 + constant RTC_RTC_BKP6R ( read-write )  \ RTC backup registers
RTC $6C + constant RTC_RTC_BKP7R ( read-write )  \ RTC backup registers
RTC $70 + constant RTC_RTC_BKP8R ( read-write )  \ RTC backup registers
RTC $74 + constant RTC_RTC_BKP9R ( read-write )  \ RTC backup registers
RTC $78 + constant RTC_RTC_BKP10R ( read-write )  \ RTC backup registers
RTC $7C + constant RTC_RTC_BKP11R ( read-write )  \ RTC backup registers
RTC $80 + constant RTC_RTC_BKP12R ( read-write )  \ RTC backup registers
RTC $84 + constant RTC_RTC_BKP13R ( read-write )  \ RTC backup registers
RTC $88 + constant RTC_RTC_BKP14R ( read-write )  \ RTC backup registers
RTC $8C + constant RTC_RTC_BKP15R ( read-write )  \ RTC backup registers
RTC $4C + constant RTC_RTC_OR ( read-write )  \ RTC option register
RTC $90 + constant RTC_RTC_BKP16R ( read-write )  \ RTC backup registers
RTC $94 + constant RTC_RTC_BKP17R ( read-write )  \ RTC backup registers
RTC $98 + constant RTC_RTC_BKP18R ( read-write )  \ RTC backup registers
RTC $9C + constant RTC_RTC_BKP19R ( read-write )  \ RTC backup registers
RTC $A0 + constant RTC_RTC_BKP20R ( read-write )  \ RTC backup registers
RTC $A4 + constant RTC_RTC_BKP21R ( read-write )  \ RTC backup registers
RTC $A8 + constant RTC_RTC_BKP22R ( read-write )  \ RTC backup registers
RTC $AC + constant RTC_RTC_BKP23R ( read-write )  \ RTC backup registers
RTC $B0 + constant RTC_RTC_BKP24R ( read-write )  \ RTC backup registers
RTC $B4 + constant RTC_RTC_BKP25R ( read-write )  \ RTC backup registers
RTC $B8 + constant RTC_RTC_BKP26R ( read-write )  \ RTC backup registers
RTC $BC + constant RTC_RTC_BKP27R ( read-write )  \ RTC backup registers
RTC $C0 + constant RTC_RTC_BKP28R ( read-write )  \ RTC backup registers
RTC $C4 + constant RTC_RTC_BKP29R ( read-write )  \ RTC backup registers
RTC $C8 + constant RTC_RTC_BKP30R ( read-write )  \ RTC backup registers
RTC $CC + constant RTC_RTC_BKP31R ( read-write )  \ RTC backup registers
: RTC_RTC_TR. cr ." RTC_RTC_TR.  RW   $" RTC_RTC_TR @ dup hex.  bin1. ;
: RTC_RTC_DR. cr ." RTC_RTC_DR.  RW   $" RTC_RTC_DR @ dup hex.  bin1. ;
: RTC_RTC_CR. cr ." RTC_RTC_CR.   $" RTC_RTC_CR @ dup hex.  bin1. ;
: RTC_RTC_ISR. cr ." RTC_RTC_ISR.   $" RTC_RTC_ISR @ dup hex.  bin1. ;
: RTC_RTC_PRER. cr ." RTC_RTC_PRER.  RW   $" RTC_RTC_PRER @ dup hex.  bin1. ;
: RTC_RTC_WUTR. cr ." RTC_RTC_WUTR.  RW   $" RTC_RTC_WUTR @ dup hex.  bin1. ;
: RTC_RTC_ALRMAR. cr ." RTC_RTC_ALRMAR.  RW   $" RTC_RTC_ALRMAR @ dup hex.  bin1. ;
: RTC_RTC_ALRMBR. cr ." RTC_RTC_ALRMBR.  RW   $" RTC_RTC_ALRMBR @ dup hex.  bin1. ;
: RTC_RTC_WPR. cr ." RTC_RTC_WPR " WRITEONLY ; 
: RTC_RTC_SSR. cr ." RTC_RTC_SSR.  RO   $" RTC_RTC_SSR @ dup hex.  bin1. ;
: RTC_RTC_SHIFTR. cr ." RTC_RTC_SHIFTR " WRITEONLY ; 
: RTC_RTC_TSTR. cr ." RTC_RTC_TSTR.  RO   $" RTC_RTC_TSTR @ dup hex.  bin1. ;
: RTC_RTC_TSDR. cr ." RTC_RTC_TSDR.  RO   $" RTC_RTC_TSDR @ dup hex.  bin1. ;
: RTC_RTC_TSSSR. cr ." RTC_RTC_TSSSR.  RO   $" RTC_RTC_TSSSR @ dup hex.  bin1. ;
: RTC_RTC_CALR. cr ." RTC_RTC_CALR.  RW   $" RTC_RTC_CALR @ dup hex.  bin1. ;
: RTC_RTC_TAMPCR. cr ." RTC_RTC_TAMPCR.  RW   $" RTC_RTC_TAMPCR @ dup hex.  bin1. ;
: RTC_RTC_ALRMASSR. cr ." RTC_RTC_ALRMASSR.  RW   $" RTC_RTC_ALRMASSR @ dup hex.  bin1. ;
: RTC_RTC_ALRMBSSR. cr ." RTC_RTC_ALRMBSSR.  RW   $" RTC_RTC_ALRMBSSR @ dup hex.  bin1. ;
: RTC_RTC_BKP0R. cr ." RTC_RTC_BKP0R.  RW   $" RTC_RTC_BKP0R @ dup hex.  bin1. ;
: RTC_RTC_BKP1R. cr ." RTC_RTC_BKP1R.  RW   $" RTC_RTC_BKP1R @ dup hex.  bin1. ;
: RTC_RTC_BKP2R. cr ." RTC_RTC_BKP2R.  RW   $" RTC_RTC_BKP2R @ dup hex.  bin1. ;
: RTC_RTC_BKP3R. cr ." RTC_RTC_BKP3R.  RW   $" RTC_RTC_BKP3R @ dup hex.  bin1. ;
: RTC_RTC_BKP4R. cr ." RTC_RTC_BKP4R.  RW   $" RTC_RTC_BKP4R @ dup hex.  bin1. ;
: RTC_RTC_BKP5R. cr ." RTC_RTC_BKP5R.  RW   $" RTC_RTC_BKP5R @ dup hex.  bin1. ;
: RTC_RTC_BKP6R. cr ." RTC_RTC_BKP6R.  RW   $" RTC_RTC_BKP6R @ dup hex.  bin1. ;
: RTC_RTC_BKP7R. cr ." RTC_RTC_BKP7R.  RW   $" RTC_RTC_BKP7R @ dup hex.  bin1. ;
: RTC_RTC_BKP8R. cr ." RTC_RTC_BKP8R.  RW   $" RTC_RTC_BKP8R @ dup hex.  bin1. ;
: RTC_RTC_BKP9R. cr ." RTC_RTC_BKP9R.  RW   $" RTC_RTC_BKP9R @ dup hex.  bin1. ;
: RTC_RTC_BKP10R. cr ." RTC_RTC_BKP10R.  RW   $" RTC_RTC_BKP10R @ dup hex.  bin1. ;
: RTC_RTC_BKP11R. cr ." RTC_RTC_BKP11R.  RW   $" RTC_RTC_BKP11R @ dup hex.  bin1. ;
: RTC_RTC_BKP12R. cr ." RTC_RTC_BKP12R.  RW   $" RTC_RTC_BKP12R @ dup hex.  bin1. ;
: RTC_RTC_BKP13R. cr ." RTC_RTC_BKP13R.  RW   $" RTC_RTC_BKP13R @ dup hex.  bin1. ;
: RTC_RTC_BKP14R. cr ." RTC_RTC_BKP14R.  RW   $" RTC_RTC_BKP14R @ dup hex.  bin1. ;
: RTC_RTC_BKP15R. cr ." RTC_RTC_BKP15R.  RW   $" RTC_RTC_BKP15R @ dup hex.  bin1. ;
: RTC_RTC_OR. cr ." RTC_RTC_OR.  RW   $" RTC_RTC_OR @ dup hex.  bin1. ;
: RTC_RTC_BKP16R. cr ." RTC_RTC_BKP16R.  RW   $" RTC_RTC_BKP16R @ dup hex.  bin1. ;
: RTC_RTC_BKP17R. cr ." RTC_RTC_BKP17R.  RW   $" RTC_RTC_BKP17R @ dup hex.  bin1. ;
: RTC_RTC_BKP18R. cr ." RTC_RTC_BKP18R.  RW   $" RTC_RTC_BKP18R @ dup hex.  bin1. ;
: RTC_RTC_BKP19R. cr ." RTC_RTC_BKP19R.  RW   $" RTC_RTC_BKP19R @ dup hex.  bin1. ;
: RTC_RTC_BKP20R. cr ." RTC_RTC_BKP20R.  RW   $" RTC_RTC_BKP20R @ dup hex.  bin1. ;
: RTC_RTC_BKP21R. cr ." RTC_RTC_BKP21R.  RW   $" RTC_RTC_BKP21R @ dup hex.  bin1. ;
: RTC_RTC_BKP22R. cr ." RTC_RTC_BKP22R.  RW   $" RTC_RTC_BKP22R @ dup hex.  bin1. ;
: RTC_RTC_BKP23R. cr ." RTC_RTC_BKP23R.  RW   $" RTC_RTC_BKP23R @ dup hex.  bin1. ;
: RTC_RTC_BKP24R. cr ." RTC_RTC_BKP24R.  RW   $" RTC_RTC_BKP24R @ dup hex.  bin1. ;
: RTC_RTC_BKP25R. cr ." RTC_RTC_BKP25R.  RW   $" RTC_RTC_BKP25R @ dup hex.  bin1. ;
: RTC_RTC_BKP26R. cr ." RTC_RTC_BKP26R.  RW   $" RTC_RTC_BKP26R @ dup hex.  bin1. ;
: RTC_RTC_BKP27R. cr ." RTC_RTC_BKP27R.  RW   $" RTC_RTC_BKP27R @ dup hex.  bin1. ;
: RTC_RTC_BKP28R. cr ." RTC_RTC_BKP28R.  RW   $" RTC_RTC_BKP28R @ dup hex.  bin1. ;
: RTC_RTC_BKP29R. cr ." RTC_RTC_BKP29R.  RW   $" RTC_RTC_BKP29R @ dup hex.  bin1. ;
: RTC_RTC_BKP30R. cr ." RTC_RTC_BKP30R.  RW   $" RTC_RTC_BKP30R @ dup hex.  bin1. ;
: RTC_RTC_BKP31R. cr ." RTC_RTC_BKP31R.  RW   $" RTC_RTC_BKP31R @ dup hex.  bin1. ;
: RTC.
RTC_RTC_TR.
RTC_RTC_DR.
RTC_RTC_CR.
RTC_RTC_ISR.
RTC_RTC_PRER.
RTC_RTC_WUTR.
RTC_RTC_ALRMAR.
RTC_RTC_ALRMBR.
RTC_RTC_WPR.
RTC_RTC_SSR.
RTC_RTC_SHIFTR.
RTC_RTC_TSTR.
RTC_RTC_TSDR.
RTC_RTC_TSSSR.
RTC_RTC_CALR.
RTC_RTC_TAMPCR.
RTC_RTC_ALRMASSR.
RTC_RTC_ALRMBSSR.
RTC_RTC_BKP0R.
RTC_RTC_BKP1R.
RTC_RTC_BKP2R.
RTC_RTC_BKP3R.
RTC_RTC_BKP4R.
RTC_RTC_BKP5R.
RTC_RTC_BKP6R.
RTC_RTC_BKP7R.
RTC_RTC_BKP8R.
RTC_RTC_BKP9R.
RTC_RTC_BKP10R.
RTC_RTC_BKP11R.
RTC_RTC_BKP12R.
RTC_RTC_BKP13R.
RTC_RTC_BKP14R.
RTC_RTC_BKP15R.
RTC_RTC_OR.
RTC_RTC_BKP16R.
RTC_RTC_BKP17R.
RTC_RTC_BKP18R.
RTC_RTC_BKP19R.
RTC_RTC_BKP20R.
RTC_RTC_BKP21R.
RTC_RTC_BKP22R.
RTC_RTC_BKP23R.
RTC_RTC_BKP24R.
RTC_RTC_BKP25R.
RTC_RTC_BKP26R.
RTC_RTC_BKP27R.
RTC_RTC_BKP28R.
RTC_RTC_BKP29R.
RTC_RTC_BKP30R.
RTC_RTC_BKP31R.
;

$52007000 constant SDMMC1 ( SDMMC1 ) 
SDMMC1 $0 + constant SDMMC1_SDMMC_POWER ( read-write )  \ SDMMC power control register
SDMMC1 $4 + constant SDMMC1_SDMMC_CLKCR ( read-write )  \ The SDMMC_CLKCR register controls the  SDMMC_CK output clock, the SDMMC_RX_CLK receive clock,  and the bus width.
SDMMC1 $8 + constant SDMMC1_SDMMC_ARGR ( read-write )  \ The SDMMC_ARGR register contains a 32-bit  command argument, which is sent to a card as part of a  command message.
SDMMC1 $C + constant SDMMC1_SDMMC_CMDR ( read-write )  \ The SDMMC_CMDR register contains the command  index and command type bits. The command index is sent to  a card as part of a command message. The command type  bits control the command path state machine  CPSM.
SDMMC1 $14 + constant SDMMC1_SDMMC_RESP1R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC1 $18 + constant SDMMC1_SDMMC_RESP2R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC1 $1C + constant SDMMC1_SDMMC_RESP3R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC1 $20 + constant SDMMC1_SDMMC_RESP4R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC1 $24 + constant SDMMC1_SDMMC_DTIMER ( read-write )  \ The SDMMC_DTIMER register contains the data  timeout period, in card bus clock periods. A counter  loads the value from the SDMMC_DTIMER register, and  starts decrementing when the data path state machine  DPSM enters the Wait_R or Busy state. If the timer  reaches 0 while the DPSM is in either of these states,  the timeout status flag is set.
SDMMC1 $28 + constant SDMMC1_SDMMC_DLENR ( read-write )  \ The SDMMC_DLENR register contains the number  of data bytes to be transferred. The value is loaded into  the data counter when data transfer starts.
SDMMC1 $2C + constant SDMMC1_SDMMC_DCTRL ( read-write )  \ The SDMMC_DCTRL register control the data  path state machine DPSM.
SDMMC1 $30 + constant SDMMC1_SDMMC_DCNTR ( read-only )  \ The SDMMC_DCNTR register loads the value  from the data length register see SDMMC_DLENR when the  DPSM moves from the Idle state to the Wait_R or Wait_S  state. As data is transferred, the counter decrements the  value until it reaches 0. The DPSM then moves to the Idle  state and when there has been no error, the data status  end flag DATAEND is set.
SDMMC1 $34 + constant SDMMC1_SDMMC_STAR ( read-only )  \ The SDMMC_STAR register is a read-only  register. It contains two types of flag:Static flags  bits [29,21,11:0]: these bits remain asserted until  they are cleared by writing to the SDMMC interrupt Clear  register see SDMMC_ICRDynamic flags bits [20:12]:  these bits change state depending on the state of the  underlying logic for example, FIFO full and empty flags  are asserted and de-asserted as data while written to the  FIFO
SDMMC1 $38 + constant SDMMC1_SDMMC_ICR ( read-write )  \ The SDMMC_ICR register is a write-only  register. Writing a bit with 1 clears the corresponding  bit in the SDMMC_STAR status register.
SDMMC1 $3C + constant SDMMC1_SDMMC_MASKR ( read-write )  \ The interrupt mask register determines which  status flags generate an interrupt request by setting the  corresponding bit to 1.
SDMMC1 $40 + constant SDMMC1_SDMMC_ACKTIMER ( read-write )  \ The SDMMC_ACKTIMER register contains the  acknowledgment timeout period, in SDMMC_CK bus clock  periods. A counter loads the value from the  SDMMC_ACKTIMER register, and starts decrementing when the  data path state machine DPSM enters the Wait_Ack state.  If the timer reaches 0 while the DPSM is in this states,  the acknowledgment timeout status flag is  set.
SDMMC1 $50 + constant SDMMC1_SDMMC_IDMACTRLR ( read-write )  \ The receive and transmit FIFOs can be read  or written as 32-bit wide registers. The FIFOs contain 32  entries on 32 sequential addresses. This allows the CPU  to use its load and store multiple operands to read  from/write to the FIFO.
SDMMC1 $54 + constant SDMMC1_SDMMC_IDMABSIZER ( read-write )  \ The SDMMC_IDMABSIZER register contains the  buffers size when in double buffer  configuration.
SDMMC1 $58 + constant SDMMC1_SDMMC_IDMABASE0R ( read-write )  \ The SDMMC_IDMABASE0R register contains the  memory buffer base address in single buffer configuration  and the buffer 0 base address in double buffer  configuration.
SDMMC1 $5C + constant SDMMC1_SDMMC_IDMABASE1R ( read-write )  \ The SDMMC_IDMABASE1R register contains the  double buffer configuration second buffer memory base  address.
SDMMC1 $80 + constant SDMMC1_SDMMC_FIFOR ( read-write )  \ The receive and transmit FIFOs can be only  read or written as word 32-bit wide registers. The  FIFOs contain 16 entries on sequential addresses. This  allows the CPU to use its load and store multiple  operands to read from/write to the FIFO.When accessing  SDMMC_FIFOR with half word or byte access an AHB bus  fault is generated.
SDMMC1 $3F4 + constant SDMMC1_SDMMC_VER ( read-only )  \ SDMMC IP version register
SDMMC1 $3F8 + constant SDMMC1_SDMMC_ID ( read-only )  \ SDMMC IP identification  register
SDMMC1 $10 + constant SDMMC1_SDMMC_RESPCMDR ( read-only )  \ SDMMC command response  register
: SDMMC1_SDMMC_POWER. cr ." SDMMC1_SDMMC_POWER.  RW   $" SDMMC1_SDMMC_POWER @ dup hex.  bin1. ;
: SDMMC1_SDMMC_CLKCR. cr ." SDMMC1_SDMMC_CLKCR.  RW   $" SDMMC1_SDMMC_CLKCR @ dup hex.  bin1. ;
: SDMMC1_SDMMC_ARGR. cr ." SDMMC1_SDMMC_ARGR.  RW   $" SDMMC1_SDMMC_ARGR @ dup hex.  bin1. ;
: SDMMC1_SDMMC_CMDR. cr ." SDMMC1_SDMMC_CMDR.  RW   $" SDMMC1_SDMMC_CMDR @ dup hex.  bin1. ;
: SDMMC1_SDMMC_RESP1R. cr ." SDMMC1_SDMMC_RESP1R.  RO   $" SDMMC1_SDMMC_RESP1R @ dup hex.  bin1. ;
: SDMMC1_SDMMC_RESP2R. cr ." SDMMC1_SDMMC_RESP2R.  RO   $" SDMMC1_SDMMC_RESP2R @ dup hex.  bin1. ;
: SDMMC1_SDMMC_RESP3R. cr ." SDMMC1_SDMMC_RESP3R.  RO   $" SDMMC1_SDMMC_RESP3R @ dup hex.  bin1. ;
: SDMMC1_SDMMC_RESP4R. cr ." SDMMC1_SDMMC_RESP4R.  RO   $" SDMMC1_SDMMC_RESP4R @ dup hex.  bin1. ;
: SDMMC1_SDMMC_DTIMER. cr ." SDMMC1_SDMMC_DTIMER.  RW   $" SDMMC1_SDMMC_DTIMER @ dup hex.  bin1. ;
: SDMMC1_SDMMC_DLENR. cr ." SDMMC1_SDMMC_DLENR.  RW   $" SDMMC1_SDMMC_DLENR @ dup hex.  bin1. ;
: SDMMC1_SDMMC_DCTRL. cr ." SDMMC1_SDMMC_DCTRL.  RW   $" SDMMC1_SDMMC_DCTRL @ dup hex.  bin1. ;
: SDMMC1_SDMMC_DCNTR. cr ." SDMMC1_SDMMC_DCNTR.  RO   $" SDMMC1_SDMMC_DCNTR @ dup hex.  bin1. ;
: SDMMC1_SDMMC_STAR. cr ." SDMMC1_SDMMC_STAR.  RO   $" SDMMC1_SDMMC_STAR @ dup hex.  bin1. ;
: SDMMC1_SDMMC_ICR. cr ." SDMMC1_SDMMC_ICR.  RW   $" SDMMC1_SDMMC_ICR @ dup hex.  bin1. ;
: SDMMC1_SDMMC_MASKR. cr ." SDMMC1_SDMMC_MASKR.  RW   $" SDMMC1_SDMMC_MASKR @ dup hex.  bin1. ;
: SDMMC1_SDMMC_ACKTIMER. cr ." SDMMC1_SDMMC_ACKTIMER.  RW   $" SDMMC1_SDMMC_ACKTIMER @ dup hex.  bin1. ;
: SDMMC1_SDMMC_IDMACTRLR. cr ." SDMMC1_SDMMC_IDMACTRLR.  RW   $" SDMMC1_SDMMC_IDMACTRLR @ dup hex.  bin1. ;
: SDMMC1_SDMMC_IDMABSIZER. cr ." SDMMC1_SDMMC_IDMABSIZER.  RW   $" SDMMC1_SDMMC_IDMABSIZER @ dup hex.  bin1. ;
: SDMMC1_SDMMC_IDMABASE0R. cr ." SDMMC1_SDMMC_IDMABASE0R.  RW   $" SDMMC1_SDMMC_IDMABASE0R @ dup hex.  bin1. ;
: SDMMC1_SDMMC_IDMABASE1R. cr ." SDMMC1_SDMMC_IDMABASE1R.  RW   $" SDMMC1_SDMMC_IDMABASE1R @ dup hex.  bin1. ;
: SDMMC1_SDMMC_FIFOR. cr ." SDMMC1_SDMMC_FIFOR.  RW   $" SDMMC1_SDMMC_FIFOR @ dup hex.  bin1. ;
: SDMMC1_SDMMC_VER. cr ." SDMMC1_SDMMC_VER.  RO   $" SDMMC1_SDMMC_VER @ dup hex.  bin1. ;
: SDMMC1_SDMMC_ID. cr ." SDMMC1_SDMMC_ID.  RO   $" SDMMC1_SDMMC_ID @ dup hex.  bin1. ;
: SDMMC1_SDMMC_RESPCMDR. cr ." SDMMC1_SDMMC_RESPCMDR.  RO   $" SDMMC1_SDMMC_RESPCMDR @ dup hex.  bin1. ;
: SDMMC1.
SDMMC1_SDMMC_POWER.
SDMMC1_SDMMC_CLKCR.
SDMMC1_SDMMC_ARGR.
SDMMC1_SDMMC_CMDR.
SDMMC1_SDMMC_RESP1R.
SDMMC1_SDMMC_RESP2R.
SDMMC1_SDMMC_RESP3R.
SDMMC1_SDMMC_RESP4R.
SDMMC1_SDMMC_DTIMER.
SDMMC1_SDMMC_DLENR.
SDMMC1_SDMMC_DCTRL.
SDMMC1_SDMMC_DCNTR.
SDMMC1_SDMMC_STAR.
SDMMC1_SDMMC_ICR.
SDMMC1_SDMMC_MASKR.
SDMMC1_SDMMC_ACKTIMER.
SDMMC1_SDMMC_IDMACTRLR.
SDMMC1_SDMMC_IDMABSIZER.
SDMMC1_SDMMC_IDMABASE0R.
SDMMC1_SDMMC_IDMABASE1R.
SDMMC1_SDMMC_FIFOR.
SDMMC1_SDMMC_VER.
SDMMC1_SDMMC_ID.
SDMMC1_SDMMC_RESPCMDR.
;

$48022400 constant SDMMC2 ( SDMMC1 ) 
SDMMC2 $0 + constant SDMMC2_SDMMC_POWER ( read-write )  \ SDMMC power control register
SDMMC2 $4 + constant SDMMC2_SDMMC_CLKCR ( read-write )  \ The SDMMC_CLKCR register controls the  SDMMC_CK output clock, the SDMMC_RX_CLK receive clock,  and the bus width.
SDMMC2 $8 + constant SDMMC2_SDMMC_ARGR ( read-write )  \ The SDMMC_ARGR register contains a 32-bit  command argument, which is sent to a card as part of a  command message.
SDMMC2 $C + constant SDMMC2_SDMMC_CMDR ( read-write )  \ The SDMMC_CMDR register contains the command  index and command type bits. The command index is sent to  a card as part of a command message. The command type  bits control the command path state machine  CPSM.
SDMMC2 $14 + constant SDMMC2_SDMMC_RESP1R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC2 $18 + constant SDMMC2_SDMMC_RESP2R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC2 $1C + constant SDMMC2_SDMMC_RESP3R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC2 $20 + constant SDMMC2_SDMMC_RESP4R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC2 $24 + constant SDMMC2_SDMMC_DTIMER ( read-write )  \ The SDMMC_DTIMER register contains the data  timeout period, in card bus clock periods. A counter  loads the value from the SDMMC_DTIMER register, and  starts decrementing when the data path state machine  DPSM enters the Wait_R or Busy state. If the timer  reaches 0 while the DPSM is in either of these states,  the timeout status flag is set.
SDMMC2 $28 + constant SDMMC2_SDMMC_DLENR ( read-write )  \ The SDMMC_DLENR register contains the number  of data bytes to be transferred. The value is loaded into  the data counter when data transfer starts.
SDMMC2 $2C + constant SDMMC2_SDMMC_DCTRL ( read-write )  \ The SDMMC_DCTRL register control the data  path state machine DPSM.
SDMMC2 $30 + constant SDMMC2_SDMMC_DCNTR ( read-only )  \ The SDMMC_DCNTR register loads the value  from the data length register see SDMMC_DLENR when the  DPSM moves from the Idle state to the Wait_R or Wait_S  state. As data is transferred, the counter decrements the  value until it reaches 0. The DPSM then moves to the Idle  state and when there has been no error, the data status  end flag DATAEND is set.
SDMMC2 $34 + constant SDMMC2_SDMMC_STAR ( read-only )  \ The SDMMC_STAR register is a read-only  register. It contains two types of flag:Static flags  bits [29,21,11:0]: these bits remain asserted until  they are cleared by writing to the SDMMC interrupt Clear  register see SDMMC_ICRDynamic flags bits [20:12]:  these bits change state depending on the state of the  underlying logic for example, FIFO full and empty flags  are asserted and de-asserted as data while written to the  FIFO
SDMMC2 $38 + constant SDMMC2_SDMMC_ICR ( read-write )  \ The SDMMC_ICR register is a write-only  register. Writing a bit with 1 clears the corresponding  bit in the SDMMC_STAR status register.
SDMMC2 $3C + constant SDMMC2_SDMMC_MASKR ( read-write )  \ The interrupt mask register determines which  status flags generate an interrupt request by setting the  corresponding bit to 1.
SDMMC2 $40 + constant SDMMC2_SDMMC_ACKTIMER ( read-write )  \ The SDMMC_ACKTIMER register contains the  acknowledgment timeout period, in SDMMC_CK bus clock  periods. A counter loads the value from the  SDMMC_ACKTIMER register, and starts decrementing when the  data path state machine DPSM enters the Wait_Ack state.  If the timer reaches 0 while the DPSM is in this states,  the acknowledgment timeout status flag is  set.
SDMMC2 $50 + constant SDMMC2_SDMMC_IDMACTRLR ( read-write )  \ The receive and transmit FIFOs can be read  or written as 32-bit wide registers. The FIFOs contain 32  entries on 32 sequential addresses. This allows the CPU  to use its load and store multiple operands to read  from/write to the FIFO.
SDMMC2 $54 + constant SDMMC2_SDMMC_IDMABSIZER ( read-write )  \ The SDMMC_IDMABSIZER register contains the  buffers size when in double buffer  configuration.
SDMMC2 $58 + constant SDMMC2_SDMMC_IDMABASE0R ( read-write )  \ The SDMMC_IDMABASE0R register contains the  memory buffer base address in single buffer configuration  and the buffer 0 base address in double buffer  configuration.
SDMMC2 $5C + constant SDMMC2_SDMMC_IDMABASE1R ( read-write )  \ The SDMMC_IDMABASE1R register contains the  double buffer configuration second buffer memory base  address.
SDMMC2 $80 + constant SDMMC2_SDMMC_FIFOR ( read-write )  \ The receive and transmit FIFOs can be only  read or written as word 32-bit wide registers. The  FIFOs contain 16 entries on sequential addresses. This  allows the CPU to use its load and store multiple  operands to read from/write to the FIFO.When accessing  SDMMC_FIFOR with half word or byte access an AHB bus  fault is generated.
SDMMC2 $3F4 + constant SDMMC2_SDMMC_VER ( read-only )  \ SDMMC IP version register
SDMMC2 $3F8 + constant SDMMC2_SDMMC_ID ( read-only )  \ SDMMC IP identification  register
SDMMC2 $10 + constant SDMMC2_SDMMC_RESPCMDR ( read-only )  \ SDMMC command response  register
: SDMMC2_SDMMC_POWER. cr ." SDMMC2_SDMMC_POWER.  RW   $" SDMMC2_SDMMC_POWER @ dup hex.  bin1. ;
: SDMMC2_SDMMC_CLKCR. cr ." SDMMC2_SDMMC_CLKCR.  RW   $" SDMMC2_SDMMC_CLKCR @ dup hex.  bin1. ;
: SDMMC2_SDMMC_ARGR. cr ." SDMMC2_SDMMC_ARGR.  RW   $" SDMMC2_SDMMC_ARGR @ dup hex.  bin1. ;
: SDMMC2_SDMMC_CMDR. cr ." SDMMC2_SDMMC_CMDR.  RW   $" SDMMC2_SDMMC_CMDR @ dup hex.  bin1. ;
: SDMMC2_SDMMC_RESP1R. cr ." SDMMC2_SDMMC_RESP1R.  RO   $" SDMMC2_SDMMC_RESP1R @ dup hex.  bin1. ;
: SDMMC2_SDMMC_RESP2R. cr ." SDMMC2_SDMMC_RESP2R.  RO   $" SDMMC2_SDMMC_RESP2R @ dup hex.  bin1. ;
: SDMMC2_SDMMC_RESP3R. cr ." SDMMC2_SDMMC_RESP3R.  RO   $" SDMMC2_SDMMC_RESP3R @ dup hex.  bin1. ;
: SDMMC2_SDMMC_RESP4R. cr ." SDMMC2_SDMMC_RESP4R.  RO   $" SDMMC2_SDMMC_RESP4R @ dup hex.  bin1. ;
: SDMMC2_SDMMC_DTIMER. cr ." SDMMC2_SDMMC_DTIMER.  RW   $" SDMMC2_SDMMC_DTIMER @ dup hex.  bin1. ;
: SDMMC2_SDMMC_DLENR. cr ." SDMMC2_SDMMC_DLENR.  RW   $" SDMMC2_SDMMC_DLENR @ dup hex.  bin1. ;
: SDMMC2_SDMMC_DCTRL. cr ." SDMMC2_SDMMC_DCTRL.  RW   $" SDMMC2_SDMMC_DCTRL @ dup hex.  bin1. ;
: SDMMC2_SDMMC_DCNTR. cr ." SDMMC2_SDMMC_DCNTR.  RO   $" SDMMC2_SDMMC_DCNTR @ dup hex.  bin1. ;
: SDMMC2_SDMMC_STAR. cr ." SDMMC2_SDMMC_STAR.  RO   $" SDMMC2_SDMMC_STAR @ dup hex.  bin1. ;
: SDMMC2_SDMMC_ICR. cr ." SDMMC2_SDMMC_ICR.  RW   $" SDMMC2_SDMMC_ICR @ dup hex.  bin1. ;
: SDMMC2_SDMMC_MASKR. cr ." SDMMC2_SDMMC_MASKR.  RW   $" SDMMC2_SDMMC_MASKR @ dup hex.  bin1. ;
: SDMMC2_SDMMC_ACKTIMER. cr ." SDMMC2_SDMMC_ACKTIMER.  RW   $" SDMMC2_SDMMC_ACKTIMER @ dup hex.  bin1. ;
: SDMMC2_SDMMC_IDMACTRLR. cr ." SDMMC2_SDMMC_IDMACTRLR.  RW   $" SDMMC2_SDMMC_IDMACTRLR @ dup hex.  bin1. ;
: SDMMC2_SDMMC_IDMABSIZER. cr ." SDMMC2_SDMMC_IDMABSIZER.  RW   $" SDMMC2_SDMMC_IDMABSIZER @ dup hex.  bin1. ;
: SDMMC2_SDMMC_IDMABASE0R. cr ." SDMMC2_SDMMC_IDMABASE0R.  RW   $" SDMMC2_SDMMC_IDMABASE0R @ dup hex.  bin1. ;
: SDMMC2_SDMMC_IDMABASE1R. cr ." SDMMC2_SDMMC_IDMABASE1R.  RW   $" SDMMC2_SDMMC_IDMABASE1R @ dup hex.  bin1. ;
: SDMMC2_SDMMC_FIFOR. cr ." SDMMC2_SDMMC_FIFOR.  RW   $" SDMMC2_SDMMC_FIFOR @ dup hex.  bin1. ;
: SDMMC2_SDMMC_VER. cr ." SDMMC2_SDMMC_VER.  RO   $" SDMMC2_SDMMC_VER @ dup hex.  bin1. ;
: SDMMC2_SDMMC_ID. cr ." SDMMC2_SDMMC_ID.  RO   $" SDMMC2_SDMMC_ID @ dup hex.  bin1. ;
: SDMMC2_SDMMC_RESPCMDR. cr ." SDMMC2_SDMMC_RESPCMDR.  RO   $" SDMMC2_SDMMC_RESPCMDR @ dup hex.  bin1. ;
: SDMMC2.
SDMMC2_SDMMC_POWER.
SDMMC2_SDMMC_CLKCR.
SDMMC2_SDMMC_ARGR.
SDMMC2_SDMMC_CMDR.
SDMMC2_SDMMC_RESP1R.
SDMMC2_SDMMC_RESP2R.
SDMMC2_SDMMC_RESP3R.
SDMMC2_SDMMC_RESP4R.
SDMMC2_SDMMC_DTIMER.
SDMMC2_SDMMC_DLENR.
SDMMC2_SDMMC_DCTRL.
SDMMC2_SDMMC_DCNTR.
SDMMC2_SDMMC_STAR.
SDMMC2_SDMMC_ICR.
SDMMC2_SDMMC_MASKR.
SDMMC2_SDMMC_ACKTIMER.
SDMMC2_SDMMC_IDMACTRLR.
SDMMC2_SDMMC_IDMABSIZER.
SDMMC2_SDMMC_IDMABASE0R.
SDMMC2_SDMMC_IDMABASE1R.
SDMMC2_SDMMC_FIFOR.
SDMMC2_SDMMC_VER.
SDMMC2_SDMMC_ID.
SDMMC2_SDMMC_RESPCMDR.
;

$58003C00 constant VREFBUF ( VREFBUF ) 
VREFBUF $0 + constant VREFBUF_VREFBUF_CSR (  )  \ VREFBUF control and status  register
VREFBUF $4 + constant VREFBUF_VREFBUF_CCR ( read-write )  \ VREFBUF calibration control  register
: VREFBUF_VREFBUF_CSR. cr ." VREFBUF_VREFBUF_CSR.   $" VREFBUF_VREFBUF_CSR @ dup hex.  bin1. ;
: VREFBUF_VREFBUF_CCR. cr ." VREFBUF_VREFBUF_CCR.  RW   $" VREFBUF_VREFBUF_CCR @ dup hex.  bin1. ;
: VREFBUF.
VREFBUF_VREFBUF_CSR.
VREFBUF_VREFBUF_CCR.
;

$58024800 constant PWR ( PWR ) 
PWR $0 + constant PWR_PWR_CR1 ( read-write )  \ PWR control register 1
PWR $4 + constant PWR_PWR_CSR1 ( read-only )  \ PWR control status register 1
PWR $8 + constant PWR_PWR_CR2 (  )  \ This register is not reset by wakeup from  Standby mode, RESET signal and VDD POR. It is only reset  by VSW POR and VSWRST reset. This register shall not be  accessed when VSWRST bit in RCC_BDCR register resets the  VSW domain.After reset, PWR_CR2 register is  write-protected. Prior to modifying its content, the DBP  bit in PWR_CR1 register must be set to disable the write  protection.
PWR $C + constant PWR_PWR_CR3 (  )  \ Reset only by POR only, not reset by wakeup  from Standby mode and RESET pad. The lower byte of this  register is written once after POR and shall be written  before changing VOS level or ck_sys clock frequency. No  limitation applies to the upper bytes.Programming data  corresponding to an invalid combination of SDLEVEL,  SDEXTHP, SDEN, LDOEN and BYPASS bits see Table9 will be  ignored: data will not be written, the written-once  mechanism will lock the register and any further write  access will be ignored. The default supply configuration  will be kept and the ACTVOSRDY bit in PWR control status  register 1 PWR_CSR1 will go on indicating invalid  voltage levels. The system shall be power cycled before  writing a new value.
PWR $10 + constant PWR_PWR_CPUCR (  )  \ This register allows controlling CPU1  power.
PWR $18 + constant PWR_PWR_D3CR (  )  \ This register allows controlling D3 domain  power.Following reset VOSRDY will be read 1 by  software
PWR $20 + constant PWR_PWR_WKUPCR ( read-write )  \ reset only by system reset, not reset by  wakeup from Standby mode5 wait states are required when  writing this register when clearing a WKUPF bit in  PWR_WKUPFR, the AHB write access will complete after the  WKUPF has been cleared.
PWR $24 + constant PWR_PWR_WKUPFR ( read-write )  \ reset only by system reset, not reset by  wakeup from Standby mode
PWR $28 + constant PWR_PWR_WKUPEPR ( read-write )  \ Reset only by system reset, not reset by  wakeup from Standby mode
: PWR_PWR_CR1. cr ." PWR_PWR_CR1.  RW   $" PWR_PWR_CR1 @ dup hex.  bin1. ;
: PWR_PWR_CSR1. cr ." PWR_PWR_CSR1.  RO   $" PWR_PWR_CSR1 @ dup hex.  bin1. ;
: PWR_PWR_CR2. cr ." PWR_PWR_CR2.   $" PWR_PWR_CR2 @ dup hex.  bin1. ;
: PWR_PWR_CR3. cr ." PWR_PWR_CR3.   $" PWR_PWR_CR3 @ dup hex.  bin1. ;
: PWR_PWR_CPUCR. cr ." PWR_PWR_CPUCR.   $" PWR_PWR_CPUCR @ dup hex.  bin1. ;
: PWR_PWR_D3CR. cr ." PWR_PWR_D3CR.   $" PWR_PWR_D3CR @ dup hex.  bin1. ;
: PWR_PWR_WKUPCR. cr ." PWR_PWR_WKUPCR.  RW   $" PWR_PWR_WKUPCR @ dup hex.  bin1. ;
: PWR_PWR_WKUPFR. cr ." PWR_PWR_WKUPFR.  RW   $" PWR_PWR_WKUPFR @ dup hex.  bin1. ;
: PWR_PWR_WKUPEPR. cr ." PWR_PWR_WKUPEPR.  RW   $" PWR_PWR_WKUPEPR @ dup hex.  bin1. ;
: PWR.
PWR_PWR_CR1.
PWR_PWR_CSR1.
PWR_PWR_CR2.
PWR_PWR_CR3.
PWR_PWR_CPUCR.
PWR_PWR_D3CR.
PWR_PWR_WKUPCR.
PWR_PWR_WKUPFR.
PWR_PWR_WKUPEPR.
;

$40013000 constant SPI1 ( Serial peripheral interface ) 
SPI1 $0 + constant SPI1_CR1 (  )  \ control register 1
SPI1 $4 + constant SPI1_CR2 (  )  \ control register 2
SPI1 $8 + constant SPI1_CFG1 ( read-write )  \ configuration register 1
SPI1 $C + constant SPI1_CFG2 ( read-write )  \ configuration register 2
SPI1 $10 + constant SPI1_IER (  )  \ Interrupt Enable Register
SPI1 $14 + constant SPI1_SR ( read-only )  \ Status Register
SPI1 $18 + constant SPI1_IFCR ( write-only )  \ Interrupt/Status Flags Clear  Register
SPI1 $20 + constant SPI1_TXDR ( write-only )  \ Transmit Data Register
SPI1 $30 + constant SPI1_RXDR ( read-only )  \ Receive Data Register
SPI1 $40 + constant SPI1_CRCPOLY ( read-write )  \ Polynomial Register
SPI1 $44 + constant SPI1_TXCRC ( read-write )  \ Transmitter CRC Register
SPI1 $48 + constant SPI1_RXCRC ( read-write )  \ Receiver CRC Register
SPI1 $4C + constant SPI1_UDRDR ( read-write )  \ Underrun Data Register
SPI1 $50 + constant SPI1_CGFR ( read-write )  \ configuration register
: SPI1_CR1. cr ." SPI1_CR1.   $" SPI1_CR1 @ dup hex.  bin1. ;
: SPI1_CR2. cr ." SPI1_CR2.   $" SPI1_CR2 @ dup hex.  bin1. ;
: SPI1_CFG1. cr ." SPI1_CFG1.  RW   $" SPI1_CFG1 @ dup hex.  bin1. ;
: SPI1_CFG2. cr ." SPI1_CFG2.  RW   $" SPI1_CFG2 @ dup hex.  bin1. ;
: SPI1_IER. cr ." SPI1_IER.   $" SPI1_IER @ dup hex.  bin1. ;
: SPI1_SR. cr ." SPI1_SR.  RO   $" SPI1_SR @ dup hex.  bin1. ;
: SPI1_IFCR. cr ." SPI1_IFCR " WRITEONLY ; 
: SPI1_TXDR. cr ." SPI1_TXDR " WRITEONLY ; 
: SPI1_RXDR. cr ." SPI1_RXDR.  RO   $" SPI1_RXDR @ dup hex.  bin1. ;
: SPI1_CRCPOLY. cr ." SPI1_CRCPOLY.  RW   $" SPI1_CRCPOLY @ dup hex.  bin1. ;
: SPI1_TXCRC. cr ." SPI1_TXCRC.  RW   $" SPI1_TXCRC @ dup hex.  bin1. ;
: SPI1_RXCRC. cr ." SPI1_RXCRC.  RW   $" SPI1_RXCRC @ dup hex.  bin1. ;
: SPI1_UDRDR. cr ." SPI1_UDRDR.  RW   $" SPI1_UDRDR @ dup hex.  bin1. ;
: SPI1_CGFR. cr ." SPI1_CGFR.  RW   $" SPI1_CGFR @ dup hex.  bin1. ;
: SPI1.
SPI1_CR1.
SPI1_CR2.
SPI1_CFG1.
SPI1_CFG2.
SPI1_IER.
SPI1_SR.
SPI1_IFCR.
SPI1_TXDR.
SPI1_RXDR.
SPI1_CRCPOLY.
SPI1_TXCRC.
SPI1_RXCRC.
SPI1_UDRDR.
SPI1_CGFR.
;

$40003800 constant SPI2 ( Serial peripheral interface ) 
SPI2 $0 + constant SPI2_CR1 (  )  \ control register 1
SPI2 $4 + constant SPI2_CR2 (  )  \ control register 2
SPI2 $8 + constant SPI2_CFG1 ( read-write )  \ configuration register 1
SPI2 $C + constant SPI2_CFG2 ( read-write )  \ configuration register 2
SPI2 $10 + constant SPI2_IER (  )  \ Interrupt Enable Register
SPI2 $14 + constant SPI2_SR ( read-only )  \ Status Register
SPI2 $18 + constant SPI2_IFCR ( write-only )  \ Interrupt/Status Flags Clear  Register
SPI2 $20 + constant SPI2_TXDR ( write-only )  \ Transmit Data Register
SPI2 $30 + constant SPI2_RXDR ( read-only )  \ Receive Data Register
SPI2 $40 + constant SPI2_CRCPOLY ( read-write )  \ Polynomial Register
SPI2 $44 + constant SPI2_TXCRC ( read-write )  \ Transmitter CRC Register
SPI2 $48 + constant SPI2_RXCRC ( read-write )  \ Receiver CRC Register
SPI2 $4C + constant SPI2_UDRDR ( read-write )  \ Underrun Data Register
SPI2 $50 + constant SPI2_CGFR ( read-write )  \ configuration register
: SPI2_CR1. cr ." SPI2_CR1.   $" SPI2_CR1 @ dup hex.  bin1. ;
: SPI2_CR2. cr ." SPI2_CR2.   $" SPI2_CR2 @ dup hex.  bin1. ;
: SPI2_CFG1. cr ." SPI2_CFG1.  RW   $" SPI2_CFG1 @ dup hex.  bin1. ;
: SPI2_CFG2. cr ." SPI2_CFG2.  RW   $" SPI2_CFG2 @ dup hex.  bin1. ;
: SPI2_IER. cr ." SPI2_IER.   $" SPI2_IER @ dup hex.  bin1. ;
: SPI2_SR. cr ." SPI2_SR.  RO   $" SPI2_SR @ dup hex.  bin1. ;
: SPI2_IFCR. cr ." SPI2_IFCR " WRITEONLY ; 
: SPI2_TXDR. cr ." SPI2_TXDR " WRITEONLY ; 
: SPI2_RXDR. cr ." SPI2_RXDR.  RO   $" SPI2_RXDR @ dup hex.  bin1. ;
: SPI2_CRCPOLY. cr ." SPI2_CRCPOLY.  RW   $" SPI2_CRCPOLY @ dup hex.  bin1. ;
: SPI2_TXCRC. cr ." SPI2_TXCRC.  RW   $" SPI2_TXCRC @ dup hex.  bin1. ;
: SPI2_RXCRC. cr ." SPI2_RXCRC.  RW   $" SPI2_RXCRC @ dup hex.  bin1. ;
: SPI2_UDRDR. cr ." SPI2_UDRDR.  RW   $" SPI2_UDRDR @ dup hex.  bin1. ;
: SPI2_CGFR. cr ." SPI2_CGFR.  RW   $" SPI2_CGFR @ dup hex.  bin1. ;
: SPI2.
SPI2_CR1.
SPI2_CR2.
SPI2_CFG1.
SPI2_CFG2.
SPI2_IER.
SPI2_SR.
SPI2_IFCR.
SPI2_TXDR.
SPI2_RXDR.
SPI2_CRCPOLY.
SPI2_TXCRC.
SPI2_RXCRC.
SPI2_UDRDR.
SPI2_CGFR.
;

$40003C00 constant SPI3 ( Serial peripheral interface ) 
SPI3 $0 + constant SPI3_CR1 (  )  \ control register 1
SPI3 $4 + constant SPI3_CR2 (  )  \ control register 2
SPI3 $8 + constant SPI3_CFG1 ( read-write )  \ configuration register 1
SPI3 $C + constant SPI3_CFG2 ( read-write )  \ configuration register 2
SPI3 $10 + constant SPI3_IER (  )  \ Interrupt Enable Register
SPI3 $14 + constant SPI3_SR ( read-only )  \ Status Register
SPI3 $18 + constant SPI3_IFCR ( write-only )  \ Interrupt/Status Flags Clear  Register
SPI3 $20 + constant SPI3_TXDR ( write-only )  \ Transmit Data Register
SPI3 $30 + constant SPI3_RXDR ( read-only )  \ Receive Data Register
SPI3 $40 + constant SPI3_CRCPOLY ( read-write )  \ Polynomial Register
SPI3 $44 + constant SPI3_TXCRC ( read-write )  \ Transmitter CRC Register
SPI3 $48 + constant SPI3_RXCRC ( read-write )  \ Receiver CRC Register
SPI3 $4C + constant SPI3_UDRDR ( read-write )  \ Underrun Data Register
SPI3 $50 + constant SPI3_CGFR ( read-write )  \ configuration register
: SPI3_CR1. cr ." SPI3_CR1.   $" SPI3_CR1 @ dup hex.  bin1. ;
: SPI3_CR2. cr ." SPI3_CR2.   $" SPI3_CR2 @ dup hex.  bin1. ;
: SPI3_CFG1. cr ." SPI3_CFG1.  RW   $" SPI3_CFG1 @ dup hex.  bin1. ;
: SPI3_CFG2. cr ." SPI3_CFG2.  RW   $" SPI3_CFG2 @ dup hex.  bin1. ;
: SPI3_IER. cr ." SPI3_IER.   $" SPI3_IER @ dup hex.  bin1. ;
: SPI3_SR. cr ." SPI3_SR.  RO   $" SPI3_SR @ dup hex.  bin1. ;
: SPI3_IFCR. cr ." SPI3_IFCR " WRITEONLY ; 
: SPI3_TXDR. cr ." SPI3_TXDR " WRITEONLY ; 
: SPI3_RXDR. cr ." SPI3_RXDR.  RO   $" SPI3_RXDR @ dup hex.  bin1. ;
: SPI3_CRCPOLY. cr ." SPI3_CRCPOLY.  RW   $" SPI3_CRCPOLY @ dup hex.  bin1. ;
: SPI3_TXCRC. cr ." SPI3_TXCRC.  RW   $" SPI3_TXCRC @ dup hex.  bin1. ;
: SPI3_RXCRC. cr ." SPI3_RXCRC.  RW   $" SPI3_RXCRC @ dup hex.  bin1. ;
: SPI3_UDRDR. cr ." SPI3_UDRDR.  RW   $" SPI3_UDRDR @ dup hex.  bin1. ;
: SPI3_CGFR. cr ." SPI3_CGFR.  RW   $" SPI3_CGFR @ dup hex.  bin1. ;
: SPI3.
SPI3_CR1.
SPI3_CR2.
SPI3_CFG1.
SPI3_CFG2.
SPI3_IER.
SPI3_SR.
SPI3_IFCR.
SPI3_TXDR.
SPI3_RXDR.
SPI3_CRCPOLY.
SPI3_TXCRC.
SPI3_RXCRC.
SPI3_UDRDR.
SPI3_CGFR.
;

$40013400 constant SPI4 ( Serial peripheral interface ) 
SPI4 $0 + constant SPI4_CR1 (  )  \ control register 1
SPI4 $4 + constant SPI4_CR2 (  )  \ control register 2
SPI4 $8 + constant SPI4_CFG1 ( read-write )  \ configuration register 1
SPI4 $C + constant SPI4_CFG2 ( read-write )  \ configuration register 2
SPI4 $10 + constant SPI4_IER (  )  \ Interrupt Enable Register
SPI4 $14 + constant SPI4_SR ( read-only )  \ Status Register
SPI4 $18 + constant SPI4_IFCR ( write-only )  \ Interrupt/Status Flags Clear  Register
SPI4 $20 + constant SPI4_TXDR ( write-only )  \ Transmit Data Register
SPI4 $30 + constant SPI4_RXDR ( read-only )  \ Receive Data Register
SPI4 $40 + constant SPI4_CRCPOLY ( read-write )  \ Polynomial Register
SPI4 $44 + constant SPI4_TXCRC ( read-write )  \ Transmitter CRC Register
SPI4 $48 + constant SPI4_RXCRC ( read-write )  \ Receiver CRC Register
SPI4 $4C + constant SPI4_UDRDR ( read-write )  \ Underrun Data Register
SPI4 $50 + constant SPI4_CGFR ( read-write )  \ configuration register
: SPI4_CR1. cr ." SPI4_CR1.   $" SPI4_CR1 @ dup hex.  bin1. ;
: SPI4_CR2. cr ." SPI4_CR2.   $" SPI4_CR2 @ dup hex.  bin1. ;
: SPI4_CFG1. cr ." SPI4_CFG1.  RW   $" SPI4_CFG1 @ dup hex.  bin1. ;
: SPI4_CFG2. cr ." SPI4_CFG2.  RW   $" SPI4_CFG2 @ dup hex.  bin1. ;
: SPI4_IER. cr ." SPI4_IER.   $" SPI4_IER @ dup hex.  bin1. ;
: SPI4_SR. cr ." SPI4_SR.  RO   $" SPI4_SR @ dup hex.  bin1. ;
: SPI4_IFCR. cr ." SPI4_IFCR " WRITEONLY ; 
: SPI4_TXDR. cr ." SPI4_TXDR " WRITEONLY ; 
: SPI4_RXDR. cr ." SPI4_RXDR.  RO   $" SPI4_RXDR @ dup hex.  bin1. ;
: SPI4_CRCPOLY. cr ." SPI4_CRCPOLY.  RW   $" SPI4_CRCPOLY @ dup hex.  bin1. ;
: SPI4_TXCRC. cr ." SPI4_TXCRC.  RW   $" SPI4_TXCRC @ dup hex.  bin1. ;
: SPI4_RXCRC. cr ." SPI4_RXCRC.  RW   $" SPI4_RXCRC @ dup hex.  bin1. ;
: SPI4_UDRDR. cr ." SPI4_UDRDR.  RW   $" SPI4_UDRDR @ dup hex.  bin1. ;
: SPI4_CGFR. cr ." SPI4_CGFR.  RW   $" SPI4_CGFR @ dup hex.  bin1. ;
: SPI4.
SPI4_CR1.
SPI4_CR2.
SPI4_CFG1.
SPI4_CFG2.
SPI4_IER.
SPI4_SR.
SPI4_IFCR.
SPI4_TXDR.
SPI4_RXDR.
SPI4_CRCPOLY.
SPI4_TXCRC.
SPI4_RXCRC.
SPI4_UDRDR.
SPI4_CGFR.
;

$40015000 constant SPI5 ( Serial peripheral interface ) 
SPI5 $0 + constant SPI5_CR1 (  )  \ control register 1
SPI5 $4 + constant SPI5_CR2 (  )  \ control register 2
SPI5 $8 + constant SPI5_CFG1 ( read-write )  \ configuration register 1
SPI5 $C + constant SPI5_CFG2 ( read-write )  \ configuration register 2
SPI5 $10 + constant SPI5_IER (  )  \ Interrupt Enable Register
SPI5 $14 + constant SPI5_SR ( read-only )  \ Status Register
SPI5 $18 + constant SPI5_IFCR ( write-only )  \ Interrupt/Status Flags Clear  Register
SPI5 $20 + constant SPI5_TXDR ( write-only )  \ Transmit Data Register
SPI5 $30 + constant SPI5_RXDR ( read-only )  \ Receive Data Register
SPI5 $40 + constant SPI5_CRCPOLY ( read-write )  \ Polynomial Register
SPI5 $44 + constant SPI5_TXCRC ( read-write )  \ Transmitter CRC Register
SPI5 $48 + constant SPI5_RXCRC ( read-write )  \ Receiver CRC Register
SPI5 $4C + constant SPI5_UDRDR ( read-write )  \ Underrun Data Register
SPI5 $50 + constant SPI5_CGFR ( read-write )  \ configuration register
: SPI5_CR1. cr ." SPI5_CR1.   $" SPI5_CR1 @ dup hex.  bin1. ;
: SPI5_CR2. cr ." SPI5_CR2.   $" SPI5_CR2 @ dup hex.  bin1. ;
: SPI5_CFG1. cr ." SPI5_CFG1.  RW   $" SPI5_CFG1 @ dup hex.  bin1. ;
: SPI5_CFG2. cr ." SPI5_CFG2.  RW   $" SPI5_CFG2 @ dup hex.  bin1. ;
: SPI5_IER. cr ." SPI5_IER.   $" SPI5_IER @ dup hex.  bin1. ;
: SPI5_SR. cr ." SPI5_SR.  RO   $" SPI5_SR @ dup hex.  bin1. ;
: SPI5_IFCR. cr ." SPI5_IFCR " WRITEONLY ; 
: SPI5_TXDR. cr ." SPI5_TXDR " WRITEONLY ; 
: SPI5_RXDR. cr ." SPI5_RXDR.  RO   $" SPI5_RXDR @ dup hex.  bin1. ;
: SPI5_CRCPOLY. cr ." SPI5_CRCPOLY.  RW   $" SPI5_CRCPOLY @ dup hex.  bin1. ;
: SPI5_TXCRC. cr ." SPI5_TXCRC.  RW   $" SPI5_TXCRC @ dup hex.  bin1. ;
: SPI5_RXCRC. cr ." SPI5_RXCRC.  RW   $" SPI5_RXCRC @ dup hex.  bin1. ;
: SPI5_UDRDR. cr ." SPI5_UDRDR.  RW   $" SPI5_UDRDR @ dup hex.  bin1. ;
: SPI5_CGFR. cr ." SPI5_CGFR.  RW   $" SPI5_CGFR @ dup hex.  bin1. ;
: SPI5.
SPI5_CR1.
SPI5_CR2.
SPI5_CFG1.
SPI5_CFG2.
SPI5_IER.
SPI5_SR.
SPI5_IFCR.
SPI5_TXDR.
SPI5_RXDR.
SPI5_CRCPOLY.
SPI5_TXCRC.
SPI5_RXCRC.
SPI5_UDRDR.
SPI5_CGFR.
;

$58001400 constant SPI6 ( Serial peripheral interface ) 
SPI6 $0 + constant SPI6_CR1 (  )  \ control register 1
SPI6 $4 + constant SPI6_CR2 (  )  \ control register 2
SPI6 $8 + constant SPI6_CFG1 ( read-write )  \ configuration register 1
SPI6 $C + constant SPI6_CFG2 ( read-write )  \ configuration register 2
SPI6 $10 + constant SPI6_IER (  )  \ Interrupt Enable Register
SPI6 $14 + constant SPI6_SR ( read-only )  \ Status Register
SPI6 $18 + constant SPI6_IFCR ( write-only )  \ Interrupt/Status Flags Clear  Register
SPI6 $20 + constant SPI6_TXDR ( write-only )  \ Transmit Data Register
SPI6 $30 + constant SPI6_RXDR ( read-only )  \ Receive Data Register
SPI6 $40 + constant SPI6_CRCPOLY ( read-write )  \ Polynomial Register
SPI6 $44 + constant SPI6_TXCRC ( read-write )  \ Transmitter CRC Register
SPI6 $48 + constant SPI6_RXCRC ( read-write )  \ Receiver CRC Register
SPI6 $4C + constant SPI6_UDRDR ( read-write )  \ Underrun Data Register
SPI6 $50 + constant SPI6_CGFR ( read-write )  \ configuration register
: SPI6_CR1. cr ." SPI6_CR1.   $" SPI6_CR1 @ dup hex.  bin1. ;
: SPI6_CR2. cr ." SPI6_CR2.   $" SPI6_CR2 @ dup hex.  bin1. ;
: SPI6_CFG1. cr ." SPI6_CFG1.  RW   $" SPI6_CFG1 @ dup hex.  bin1. ;
: SPI6_CFG2. cr ." SPI6_CFG2.  RW   $" SPI6_CFG2 @ dup hex.  bin1. ;
: SPI6_IER. cr ." SPI6_IER.   $" SPI6_IER @ dup hex.  bin1. ;
: SPI6_SR. cr ." SPI6_SR.  RO   $" SPI6_SR @ dup hex.  bin1. ;
: SPI6_IFCR. cr ." SPI6_IFCR " WRITEONLY ; 
: SPI6_TXDR. cr ." SPI6_TXDR " WRITEONLY ; 
: SPI6_RXDR. cr ." SPI6_RXDR.  RO   $" SPI6_RXDR @ dup hex.  bin1. ;
: SPI6_CRCPOLY. cr ." SPI6_CRCPOLY.  RW   $" SPI6_CRCPOLY @ dup hex.  bin1. ;
: SPI6_TXCRC. cr ." SPI6_TXCRC.  RW   $" SPI6_TXCRC @ dup hex.  bin1. ;
: SPI6_RXCRC. cr ." SPI6_RXCRC.  RW   $" SPI6_RXCRC @ dup hex.  bin1. ;
: SPI6_UDRDR. cr ." SPI6_UDRDR.  RW   $" SPI6_UDRDR @ dup hex.  bin1. ;
: SPI6_CGFR. cr ." SPI6_CGFR.  RW   $" SPI6_CGFR @ dup hex.  bin1. ;
: SPI6.
SPI6_CR1.
SPI6_CR2.
SPI6_CFG1.
SPI6_CFG2.
SPI6_IER.
SPI6_SR.
SPI6_IFCR.
SPI6_TXDR.
SPI6_RXDR.
SPI6_CRCPOLY.
SPI6_TXCRC.
SPI6_RXCRC.
SPI6_UDRDR.
SPI6_CGFR.
;

$58026000 constant ADC3 ( Analog to Digital Converter ) 
ADC3 $0 + constant ADC3_ISR ( read-write )  \ ADC interrupt and status  register
ADC3 $4 + constant ADC3_IER ( read-write )  \ ADC interrupt enable register
ADC3 $8 + constant ADC3_CR ( read-write )  \ ADC control register
ADC3 $C + constant ADC3_CFGR ( read-write )  \ ADC configuration register 1
ADC3 $10 + constant ADC3_CFGR2 ( read-write )  \ ADC configuration register 2
ADC3 $14 + constant ADC3_SMPR1 ( read-write )  \ ADC sampling time register 1
ADC3 $18 + constant ADC3_SMPR2 ( read-write )  \ ADC sampling time register 2
ADC3 $20 + constant ADC3_LTR1 ( read-write )  \ ADC analog watchdog 1 threshold  register
ADC3 $24 + constant ADC3_LHTR1 ( read-write )  \ ADC analog watchdog 2 threshold  register
ADC3 $30 + constant ADC3_SQR1 ( read-write )  \ ADC group regular sequencer ranks register  1
ADC3 $34 + constant ADC3_SQR2 ( read-write )  \ ADC group regular sequencer ranks register  2
ADC3 $38 + constant ADC3_SQR3 ( read-write )  \ ADC group regular sequencer ranks register  3
ADC3 $3C + constant ADC3_SQR4 ( read-write )  \ ADC group regular sequencer ranks register  4
ADC3 $40 + constant ADC3_DR ( read-only )  \ ADC group regular conversion data  register
ADC3 $4C + constant ADC3_JSQR ( read-write )  \ ADC group injected sequencer  register
ADC3 $60 + constant ADC3_OFR1 ( read-write )  \ ADC offset number 1 register
ADC3 $64 + constant ADC3_OFR2 ( read-write )  \ ADC offset number 2 register
ADC3 $68 + constant ADC3_OFR3 ( read-write )  \ ADC offset number 3 register
ADC3 $6C + constant ADC3_OFR4 ( read-write )  \ ADC offset number 4 register
ADC3 $80 + constant ADC3_JDR1 ( read-only )  \ ADC group injected sequencer rank 1  register
ADC3 $84 + constant ADC3_JDR2 ( read-only )  \ ADC group injected sequencer rank 2  register
ADC3 $88 + constant ADC3_JDR3 ( read-only )  \ ADC group injected sequencer rank 3  register
ADC3 $8C + constant ADC3_JDR4 ( read-only )  \ ADC group injected sequencer rank 4  register
ADC3 $A0 + constant ADC3_AWD2CR ( read-write )  \ ADC analog watchdog 2 configuration  register
ADC3 $A4 + constant ADC3_AWD3CR ( read-write )  \ ADC analog watchdog 3 configuration  register
ADC3 $C0 + constant ADC3_DIFSEL ( read-write )  \ ADC channel differential or single-ended  mode selection register
ADC3 $C4 + constant ADC3_CALFACT ( read-write )  \ ADC calibration factors  register
ADC3 $8 + constant ADC3_CCR ( read-write )  \ ADC common control register
ADC3 $1C + constant ADC3_PCSEL ( read-write )  \ ADC pre channel selection  register
ADC3 $B0 + constant ADC3_LTR2 ( read-write )  \ ADC watchdog lower threshold register  2
ADC3 $B4 + constant ADC3_HTR2 ( read-write )  \ ADC watchdog higher threshold register  2
ADC3 $B8 + constant ADC3_LTR3 ( read-write )  \ ADC watchdog lower threshold register  3
ADC3 $BC + constant ADC3_HTR3 ( read-write )  \ ADC watchdog higher threshold register  3
ADC3 $C8 + constant ADC3_CALFACT2 ( read-write )  \ ADC Calibration Factor register  2
: ADC3_ISR. cr ." ADC3_ISR.  RW   $" ADC3_ISR @ dup hex.  bin1. ;
: ADC3_IER. cr ." ADC3_IER.  RW   $" ADC3_IER @ dup hex.  bin1. ;
: ADC3_CR. cr ." ADC3_CR.  RW   $" ADC3_CR @ dup hex.  bin1. ;
: ADC3_CFGR. cr ." ADC3_CFGR.  RW   $" ADC3_CFGR @ dup hex.  bin1. ;
: ADC3_CFGR2. cr ." ADC3_CFGR2.  RW   $" ADC3_CFGR2 @ dup hex.  bin1. ;
: ADC3_SMPR1. cr ." ADC3_SMPR1.  RW   $" ADC3_SMPR1 @ dup hex.  bin1. ;
: ADC3_SMPR2. cr ." ADC3_SMPR2.  RW   $" ADC3_SMPR2 @ dup hex.  bin1. ;
: ADC3_LTR1. cr ." ADC3_LTR1.  RW   $" ADC3_LTR1 @ dup hex.  bin1. ;
: ADC3_LHTR1. cr ." ADC3_LHTR1.  RW   $" ADC3_LHTR1 @ dup hex.  bin1. ;
: ADC3_SQR1. cr ." ADC3_SQR1.  RW   $" ADC3_SQR1 @ dup hex.  bin1. ;
: ADC3_SQR2. cr ." ADC3_SQR2.  RW   $" ADC3_SQR2 @ dup hex.  bin1. ;
: ADC3_SQR3. cr ." ADC3_SQR3.  RW   $" ADC3_SQR3 @ dup hex.  bin1. ;
: ADC3_SQR4. cr ." ADC3_SQR4.  RW   $" ADC3_SQR4 @ dup hex.  bin1. ;
: ADC3_DR. cr ." ADC3_DR.  RO   $" ADC3_DR @ dup hex.  bin1. ;
: ADC3_JSQR. cr ." ADC3_JSQR.  RW   $" ADC3_JSQR @ dup hex.  bin1. ;
: ADC3_OFR1. cr ." ADC3_OFR1.  RW   $" ADC3_OFR1 @ dup hex.  bin1. ;
: ADC3_OFR2. cr ." ADC3_OFR2.  RW   $" ADC3_OFR2 @ dup hex.  bin1. ;
: ADC3_OFR3. cr ." ADC3_OFR3.  RW   $" ADC3_OFR3 @ dup hex.  bin1. ;
: ADC3_OFR4. cr ." ADC3_OFR4.  RW   $" ADC3_OFR4 @ dup hex.  bin1. ;
: ADC3_JDR1. cr ." ADC3_JDR1.  RO   $" ADC3_JDR1 @ dup hex.  bin1. ;
: ADC3_JDR2. cr ." ADC3_JDR2.  RO   $" ADC3_JDR2 @ dup hex.  bin1. ;
: ADC3_JDR3. cr ." ADC3_JDR3.  RO   $" ADC3_JDR3 @ dup hex.  bin1. ;
: ADC3_JDR4. cr ." ADC3_JDR4.  RO   $" ADC3_JDR4 @ dup hex.  bin1. ;
: ADC3_AWD2CR. cr ." ADC3_AWD2CR.  RW   $" ADC3_AWD2CR @ dup hex.  bin1. ;
: ADC3_AWD3CR. cr ." ADC3_AWD3CR.  RW   $" ADC3_AWD3CR @ dup hex.  bin1. ;
: ADC3_DIFSEL. cr ." ADC3_DIFSEL.  RW   $" ADC3_DIFSEL @ dup hex.  bin1. ;
: ADC3_CALFACT. cr ." ADC3_CALFACT.  RW   $" ADC3_CALFACT @ dup hex.  bin1. ;
: ADC3_CCR. cr ." ADC3_CCR.  RW   $" ADC3_CCR @ dup hex.  bin1. ;
: ADC3_PCSEL. cr ." ADC3_PCSEL.  RW   $" ADC3_PCSEL @ dup hex.  bin1. ;
: ADC3_LTR2. cr ." ADC3_LTR2.  RW   $" ADC3_LTR2 @ dup hex.  bin1. ;
: ADC3_HTR2. cr ." ADC3_HTR2.  RW   $" ADC3_HTR2 @ dup hex.  bin1. ;
: ADC3_LTR3. cr ." ADC3_LTR3.  RW   $" ADC3_LTR3 @ dup hex.  bin1. ;
: ADC3_HTR3. cr ." ADC3_HTR3.  RW   $" ADC3_HTR3 @ dup hex.  bin1. ;
: ADC3_CALFACT2. cr ." ADC3_CALFACT2.  RW   $" ADC3_CALFACT2 @ dup hex.  bin1. ;
: ADC3.
ADC3_ISR.
ADC3_IER.
ADC3_CR.
ADC3_CFGR.
ADC3_CFGR2.
ADC3_SMPR1.
ADC3_SMPR2.
ADC3_LTR1.
ADC3_LHTR1.
ADC3_SQR1.
ADC3_SQR2.
ADC3_SQR3.
ADC3_SQR4.
ADC3_DR.
ADC3_JSQR.
ADC3_OFR1.
ADC3_OFR2.
ADC3_OFR3.
ADC3_OFR4.
ADC3_JDR1.
ADC3_JDR2.
ADC3_JDR3.
ADC3_JDR4.
ADC3_AWD2CR.
ADC3_AWD3CR.
ADC3_DIFSEL.
ADC3_CALFACT.
ADC3_CCR.
ADC3_PCSEL.
ADC3_LTR2.
ADC3_HTR2.
ADC3_LTR3.
ADC3_HTR3.
ADC3_CALFACT2.
;

$40022000 constant ADC1 ( Analog to Digital Converter ) 
ADC1 $0 + constant ADC1_ISR ( read-write )  \ ADC interrupt and status  register
ADC1 $4 + constant ADC1_IER ( read-write )  \ ADC interrupt enable register
ADC1 $8 + constant ADC1_CR ( read-write )  \ ADC control register
ADC1 $C + constant ADC1_CFGR ( read-write )  \ ADC configuration register 1
ADC1 $10 + constant ADC1_CFGR2 ( read-write )  \ ADC configuration register 2
ADC1 $14 + constant ADC1_SMPR1 ( read-write )  \ ADC sampling time register 1
ADC1 $18 + constant ADC1_SMPR2 ( read-write )  \ ADC sampling time register 2
ADC1 $20 + constant ADC1_LTR1 ( read-write )  \ ADC analog watchdog 1 threshold  register
ADC1 $24 + constant ADC1_LHTR1 ( read-write )  \ ADC analog watchdog 2 threshold  register
ADC1 $30 + constant ADC1_SQR1 ( read-write )  \ ADC group regular sequencer ranks register  1
ADC1 $34 + constant ADC1_SQR2 ( read-write )  \ ADC group regular sequencer ranks register  2
ADC1 $38 + constant ADC1_SQR3 ( read-write )  \ ADC group regular sequencer ranks register  3
ADC1 $3C + constant ADC1_SQR4 ( read-write )  \ ADC group regular sequencer ranks register  4
ADC1 $40 + constant ADC1_DR ( read-only )  \ ADC group regular conversion data  register
ADC1 $4C + constant ADC1_JSQR ( read-write )  \ ADC group injected sequencer  register
ADC1 $60 + constant ADC1_OFR1 ( read-write )  \ ADC offset number 1 register
ADC1 $64 + constant ADC1_OFR2 ( read-write )  \ ADC offset number 2 register
ADC1 $68 + constant ADC1_OFR3 ( read-write )  \ ADC offset number 3 register
ADC1 $6C + constant ADC1_OFR4 ( read-write )  \ ADC offset number 4 register
ADC1 $80 + constant ADC1_JDR1 ( read-only )  \ ADC group injected sequencer rank 1  register
ADC1 $84 + constant ADC1_JDR2 ( read-only )  \ ADC group injected sequencer rank 2  register
ADC1 $88 + constant ADC1_JDR3 ( read-only )  \ ADC group injected sequencer rank 3  register
ADC1 $8C + constant ADC1_JDR4 ( read-only )  \ ADC group injected sequencer rank 4  register
ADC1 $A0 + constant ADC1_AWD2CR ( read-write )  \ ADC analog watchdog 2 configuration  register
ADC1 $A4 + constant ADC1_AWD3CR ( read-write )  \ ADC analog watchdog 3 configuration  register
ADC1 $C0 + constant ADC1_DIFSEL ( read-write )  \ ADC channel differential or single-ended  mode selection register
ADC1 $C4 + constant ADC1_CALFACT ( read-write )  \ ADC calibration factors  register
ADC1 $8 + constant ADC1_CCR ( read-write )  \ ADC common control register
ADC1 $1C + constant ADC1_PCSEL ( read-write )  \ ADC pre channel selection  register
ADC1 $B0 + constant ADC1_LTR2 ( read-write )  \ ADC watchdog lower threshold register  2
ADC1 $B4 + constant ADC1_HTR2 ( read-write )  \ ADC watchdog higher threshold register  2
ADC1 $B8 + constant ADC1_LTR3 ( read-write )  \ ADC watchdog lower threshold register  3
ADC1 $BC + constant ADC1_HTR3 ( read-write )  \ ADC watchdog higher threshold register  3
ADC1 $C8 + constant ADC1_CALFACT2 ( read-write )  \ ADC Calibration Factor register  2
: ADC1_ISR. cr ." ADC1_ISR.  RW   $" ADC1_ISR @ dup hex.  bin1. ;
: ADC1_IER. cr ." ADC1_IER.  RW   $" ADC1_IER @ dup hex.  bin1. ;
: ADC1_CR. cr ." ADC1_CR.  RW   $" ADC1_CR @ dup hex.  bin1. ;
: ADC1_CFGR. cr ." ADC1_CFGR.  RW   $" ADC1_CFGR @ dup hex.  bin1. ;
: ADC1_CFGR2. cr ." ADC1_CFGR2.  RW   $" ADC1_CFGR2 @ dup hex.  bin1. ;
: ADC1_SMPR1. cr ." ADC1_SMPR1.  RW   $" ADC1_SMPR1 @ dup hex.  bin1. ;
: ADC1_SMPR2. cr ." ADC1_SMPR2.  RW   $" ADC1_SMPR2 @ dup hex.  bin1. ;
: ADC1_LTR1. cr ." ADC1_LTR1.  RW   $" ADC1_LTR1 @ dup hex.  bin1. ;
: ADC1_LHTR1. cr ." ADC1_LHTR1.  RW   $" ADC1_LHTR1 @ dup hex.  bin1. ;
: ADC1_SQR1. cr ." ADC1_SQR1.  RW   $" ADC1_SQR1 @ dup hex.  bin1. ;
: ADC1_SQR2. cr ." ADC1_SQR2.  RW   $" ADC1_SQR2 @ dup hex.  bin1. ;
: ADC1_SQR3. cr ." ADC1_SQR3.  RW   $" ADC1_SQR3 @ dup hex.  bin1. ;
: ADC1_SQR4. cr ." ADC1_SQR4.  RW   $" ADC1_SQR4 @ dup hex.  bin1. ;
: ADC1_DR. cr ." ADC1_DR.  RO   $" ADC1_DR @ dup hex.  bin1. ;
: ADC1_JSQR. cr ." ADC1_JSQR.  RW   $" ADC1_JSQR @ dup hex.  bin1. ;
: ADC1_OFR1. cr ." ADC1_OFR1.  RW   $" ADC1_OFR1 @ dup hex.  bin1. ;
: ADC1_OFR2. cr ." ADC1_OFR2.  RW   $" ADC1_OFR2 @ dup hex.  bin1. ;
: ADC1_OFR3. cr ." ADC1_OFR3.  RW   $" ADC1_OFR3 @ dup hex.  bin1. ;
: ADC1_OFR4. cr ." ADC1_OFR4.  RW   $" ADC1_OFR4 @ dup hex.  bin1. ;
: ADC1_JDR1. cr ." ADC1_JDR1.  RO   $" ADC1_JDR1 @ dup hex.  bin1. ;
: ADC1_JDR2. cr ." ADC1_JDR2.  RO   $" ADC1_JDR2 @ dup hex.  bin1. ;
: ADC1_JDR3. cr ." ADC1_JDR3.  RO   $" ADC1_JDR3 @ dup hex.  bin1. ;
: ADC1_JDR4. cr ." ADC1_JDR4.  RO   $" ADC1_JDR4 @ dup hex.  bin1. ;
: ADC1_AWD2CR. cr ." ADC1_AWD2CR.  RW   $" ADC1_AWD2CR @ dup hex.  bin1. ;
: ADC1_AWD3CR. cr ." ADC1_AWD3CR.  RW   $" ADC1_AWD3CR @ dup hex.  bin1. ;
: ADC1_DIFSEL. cr ." ADC1_DIFSEL.  RW   $" ADC1_DIFSEL @ dup hex.  bin1. ;
: ADC1_CALFACT. cr ." ADC1_CALFACT.  RW   $" ADC1_CALFACT @ dup hex.  bin1. ;
: ADC1_CCR. cr ." ADC1_CCR.  RW   $" ADC1_CCR @ dup hex.  bin1. ;
: ADC1_PCSEL. cr ." ADC1_PCSEL.  RW   $" ADC1_PCSEL @ dup hex.  bin1. ;
: ADC1_LTR2. cr ." ADC1_LTR2.  RW   $" ADC1_LTR2 @ dup hex.  bin1. ;
: ADC1_HTR2. cr ." ADC1_HTR2.  RW   $" ADC1_HTR2 @ dup hex.  bin1. ;
: ADC1_LTR3. cr ." ADC1_LTR3.  RW   $" ADC1_LTR3 @ dup hex.  bin1. ;
: ADC1_HTR3. cr ." ADC1_HTR3.  RW   $" ADC1_HTR3 @ dup hex.  bin1. ;
: ADC1_CALFACT2. cr ." ADC1_CALFACT2.  RW   $" ADC1_CALFACT2 @ dup hex.  bin1. ;
: ADC1.
ADC1_ISR.
ADC1_IER.
ADC1_CR.
ADC1_CFGR.
ADC1_CFGR2.
ADC1_SMPR1.
ADC1_SMPR2.
ADC1_LTR1.
ADC1_LHTR1.
ADC1_SQR1.
ADC1_SQR2.
ADC1_SQR3.
ADC1_SQR4.
ADC1_DR.
ADC1_JSQR.
ADC1_OFR1.
ADC1_OFR2.
ADC1_OFR3.
ADC1_OFR4.
ADC1_JDR1.
ADC1_JDR2.
ADC1_JDR3.
ADC1_JDR4.
ADC1_AWD2CR.
ADC1_AWD3CR.
ADC1_DIFSEL.
ADC1_CALFACT.
ADC1_CCR.
ADC1_PCSEL.
ADC1_LTR2.
ADC1_HTR2.
ADC1_LTR3.
ADC1_HTR3.
ADC1_CALFACT2.
;

$40022100 constant ADC2 ( Analog to Digital Converter ) 
ADC2 $0 + constant ADC2_ISR ( read-write )  \ ADC interrupt and status  register
ADC2 $4 + constant ADC2_IER ( read-write )  \ ADC interrupt enable register
ADC2 $8 + constant ADC2_CR ( read-write )  \ ADC control register
ADC2 $C + constant ADC2_CFGR ( read-write )  \ ADC configuration register 1
ADC2 $10 + constant ADC2_CFGR2 ( read-write )  \ ADC configuration register 2
ADC2 $14 + constant ADC2_SMPR1 ( read-write )  \ ADC sampling time register 1
ADC2 $18 + constant ADC2_SMPR2 ( read-write )  \ ADC sampling time register 2
ADC2 $20 + constant ADC2_LTR1 ( read-write )  \ ADC analog watchdog 1 threshold  register
ADC2 $24 + constant ADC2_LHTR1 ( read-write )  \ ADC analog watchdog 2 threshold  register
ADC2 $30 + constant ADC2_SQR1 ( read-write )  \ ADC group regular sequencer ranks register  1
ADC2 $34 + constant ADC2_SQR2 ( read-write )  \ ADC group regular sequencer ranks register  2
ADC2 $38 + constant ADC2_SQR3 ( read-write )  \ ADC group regular sequencer ranks register  3
ADC2 $3C + constant ADC2_SQR4 ( read-write )  \ ADC group regular sequencer ranks register  4
ADC2 $40 + constant ADC2_DR ( read-only )  \ ADC group regular conversion data  register
ADC2 $4C + constant ADC2_JSQR ( read-write )  \ ADC group injected sequencer  register
ADC2 $60 + constant ADC2_OFR1 ( read-write )  \ ADC offset number 1 register
ADC2 $64 + constant ADC2_OFR2 ( read-write )  \ ADC offset number 2 register
ADC2 $68 + constant ADC2_OFR3 ( read-write )  \ ADC offset number 3 register
ADC2 $6C + constant ADC2_OFR4 ( read-write )  \ ADC offset number 4 register
ADC2 $80 + constant ADC2_JDR1 ( read-only )  \ ADC group injected sequencer rank 1  register
ADC2 $84 + constant ADC2_JDR2 ( read-only )  \ ADC group injected sequencer rank 2  register
ADC2 $88 + constant ADC2_JDR3 ( read-only )  \ ADC group injected sequencer rank 3  register
ADC2 $8C + constant ADC2_JDR4 ( read-only )  \ ADC group injected sequencer rank 4  register
ADC2 $A0 + constant ADC2_AWD2CR ( read-write )  \ ADC analog watchdog 2 configuration  register
ADC2 $A4 + constant ADC2_AWD3CR ( read-write )  \ ADC analog watchdog 3 configuration  register
ADC2 $C0 + constant ADC2_DIFSEL ( read-write )  \ ADC channel differential or single-ended  mode selection register
ADC2 $C4 + constant ADC2_CALFACT ( read-write )  \ ADC calibration factors  register
ADC2 $8 + constant ADC2_CCR ( read-write )  \ ADC common control register
ADC2 $1C + constant ADC2_PCSEL ( read-write )  \ ADC pre channel selection  register
ADC2 $B0 + constant ADC2_LTR2 ( read-write )  \ ADC watchdog lower threshold register  2
ADC2 $B4 + constant ADC2_HTR2 ( read-write )  \ ADC watchdog higher threshold register  2
ADC2 $B8 + constant ADC2_LTR3 ( read-write )  \ ADC watchdog lower threshold register  3
ADC2 $BC + constant ADC2_HTR3 ( read-write )  \ ADC watchdog higher threshold register  3
ADC2 $C8 + constant ADC2_CALFACT2 ( read-write )  \ ADC Calibration Factor register  2
: ADC2_ISR. cr ." ADC2_ISR.  RW   $" ADC2_ISR @ dup hex.  bin1. ;
: ADC2_IER. cr ." ADC2_IER.  RW   $" ADC2_IER @ dup hex.  bin1. ;
: ADC2_CR. cr ." ADC2_CR.  RW   $" ADC2_CR @ dup hex.  bin1. ;
: ADC2_CFGR. cr ." ADC2_CFGR.  RW   $" ADC2_CFGR @ dup hex.  bin1. ;
: ADC2_CFGR2. cr ." ADC2_CFGR2.  RW   $" ADC2_CFGR2 @ dup hex.  bin1. ;
: ADC2_SMPR1. cr ." ADC2_SMPR1.  RW   $" ADC2_SMPR1 @ dup hex.  bin1. ;
: ADC2_SMPR2. cr ." ADC2_SMPR2.  RW   $" ADC2_SMPR2 @ dup hex.  bin1. ;
: ADC2_LTR1. cr ." ADC2_LTR1.  RW   $" ADC2_LTR1 @ dup hex.  bin1. ;
: ADC2_LHTR1. cr ." ADC2_LHTR1.  RW   $" ADC2_LHTR1 @ dup hex.  bin1. ;
: ADC2_SQR1. cr ." ADC2_SQR1.  RW   $" ADC2_SQR1 @ dup hex.  bin1. ;
: ADC2_SQR2. cr ." ADC2_SQR2.  RW   $" ADC2_SQR2 @ dup hex.  bin1. ;
: ADC2_SQR3. cr ." ADC2_SQR3.  RW   $" ADC2_SQR3 @ dup hex.  bin1. ;
: ADC2_SQR4. cr ." ADC2_SQR4.  RW   $" ADC2_SQR4 @ dup hex.  bin1. ;
: ADC2_DR. cr ." ADC2_DR.  RO   $" ADC2_DR @ dup hex.  bin1. ;
: ADC2_JSQR. cr ." ADC2_JSQR.  RW   $" ADC2_JSQR @ dup hex.  bin1. ;
: ADC2_OFR1. cr ." ADC2_OFR1.  RW   $" ADC2_OFR1 @ dup hex.  bin1. ;
: ADC2_OFR2. cr ." ADC2_OFR2.  RW   $" ADC2_OFR2 @ dup hex.  bin1. ;
: ADC2_OFR3. cr ." ADC2_OFR3.  RW   $" ADC2_OFR3 @ dup hex.  bin1. ;
: ADC2_OFR4. cr ." ADC2_OFR4.  RW   $" ADC2_OFR4 @ dup hex.  bin1. ;
: ADC2_JDR1. cr ." ADC2_JDR1.  RO   $" ADC2_JDR1 @ dup hex.  bin1. ;
: ADC2_JDR2. cr ." ADC2_JDR2.  RO   $" ADC2_JDR2 @ dup hex.  bin1. ;
: ADC2_JDR3. cr ." ADC2_JDR3.  RO   $" ADC2_JDR3 @ dup hex.  bin1. ;
: ADC2_JDR4. cr ." ADC2_JDR4.  RO   $" ADC2_JDR4 @ dup hex.  bin1. ;
: ADC2_AWD2CR. cr ." ADC2_AWD2CR.  RW   $" ADC2_AWD2CR @ dup hex.  bin1. ;
: ADC2_AWD3CR. cr ." ADC2_AWD3CR.  RW   $" ADC2_AWD3CR @ dup hex.  bin1. ;
: ADC2_DIFSEL. cr ." ADC2_DIFSEL.  RW   $" ADC2_DIFSEL @ dup hex.  bin1. ;
: ADC2_CALFACT. cr ." ADC2_CALFACT.  RW   $" ADC2_CALFACT @ dup hex.  bin1. ;
: ADC2_CCR. cr ." ADC2_CCR.  RW   $" ADC2_CCR @ dup hex.  bin1. ;
: ADC2_PCSEL. cr ." ADC2_PCSEL.  RW   $" ADC2_PCSEL @ dup hex.  bin1. ;
: ADC2_LTR2. cr ." ADC2_LTR2.  RW   $" ADC2_LTR2 @ dup hex.  bin1. ;
: ADC2_HTR2. cr ." ADC2_HTR2.  RW   $" ADC2_HTR2 @ dup hex.  bin1. ;
: ADC2_LTR3. cr ." ADC2_LTR3.  RW   $" ADC2_LTR3 @ dup hex.  bin1. ;
: ADC2_HTR3. cr ." ADC2_HTR3.  RW   $" ADC2_HTR3 @ dup hex.  bin1. ;
: ADC2_CALFACT2. cr ." ADC2_CALFACT2.  RW   $" ADC2_CALFACT2 @ dup hex.  bin1. ;
: ADC2.
ADC2_ISR.
ADC2_IER.
ADC2_CR.
ADC2_CFGR.
ADC2_CFGR2.
ADC2_SMPR1.
ADC2_SMPR2.
ADC2_LTR1.
ADC2_LHTR1.
ADC2_SQR1.
ADC2_SQR2.
ADC2_SQR3.
ADC2_SQR4.
ADC2_DR.
ADC2_JSQR.
ADC2_OFR1.
ADC2_OFR2.
ADC2_OFR3.
ADC2_OFR4.
ADC2_JDR1.
ADC2_JDR2.
ADC2_JDR3.
ADC2_JDR4.
ADC2_AWD2CR.
ADC2_AWD3CR.
ADC2_DIFSEL.
ADC2_CALFACT.
ADC2_CCR.
ADC2_PCSEL.
ADC2_LTR2.
ADC2_HTR2.
ADC2_LTR3.
ADC2_HTR3.
ADC2_CALFACT2.
;

$58026300 constant ADC3_Common ( Analog-to-Digital Converter ) 
ADC3_Common $0 + constant ADC3_Common_CSR ( read-only )  \ ADC Common status register
ADC3_Common $8 + constant ADC3_Common_CCR ( read-write )  \ ADC common control register
ADC3_Common $C + constant ADC3_Common_CDR ( read-only )  \ ADC common regular data register for dual  and triple modes
: ADC3_Common_CSR. cr ." ADC3_Common_CSR.  RO   $" ADC3_Common_CSR @ dup hex.  bin1. ;
: ADC3_Common_CCR. cr ." ADC3_Common_CCR.  RW   $" ADC3_Common_CCR @ dup hex.  bin1. ;
: ADC3_Common_CDR. cr ." ADC3_Common_CDR.  RO   $" ADC3_Common_CDR @ dup hex.  bin1. ;
: ADC3_Common.
ADC3_Common_CSR.
ADC3_Common_CCR.
ADC3_Common_CDR.
;

$40022300 constant ADC12_Common ( Analog-to-Digital Converter ) 
ADC12_Common $0 + constant ADC12_Common_CSR ( read-only )  \ ADC Common status register
ADC12_Common $8 + constant ADC12_Common_CCR ( read-write )  \ ADC common control register
ADC12_Common $C + constant ADC12_Common_CDR ( read-only )  \ ADC common regular data register for dual  and triple modes
: ADC12_Common_CSR. cr ." ADC12_Common_CSR.  RO   $" ADC12_Common_CSR @ dup hex.  bin1. ;
: ADC12_Common_CCR. cr ." ADC12_Common_CCR.  RW   $" ADC12_Common_CCR @ dup hex.  bin1. ;
: ADC12_Common_CDR. cr ." ADC12_Common_CDR.  RO   $" ADC12_Common_CDR @ dup hex.  bin1. ;
: ADC12_Common.
ADC12_Common_CSR.
ADC12_Common_CCR.
ADC12_Common_CDR.
;

$40020800 constant DMAMUX1 ( DMAMUX ) 
DMAMUX1 $0 + constant DMAMUX1_DMAMUX1_C0CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $4 + constant DMAMUX1_DMAMUX1_C1CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $8 + constant DMAMUX1_DMAMUX1_C2CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $C + constant DMAMUX1_DMAMUX1_C3CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $10 + constant DMAMUX1_DMAMUX1_C4CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $14 + constant DMAMUX1_DMAMUX1_C5CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $18 + constant DMAMUX1_DMAMUX1_C6CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $1C + constant DMAMUX1_DMAMUX1_C7CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $20 + constant DMAMUX1_DMAMUX1_C8CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $24 + constant DMAMUX1_DMAMUX1_C9CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $28 + constant DMAMUX1_DMAMUX1_C10CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $2C + constant DMAMUX1_DMAMUX1_C11CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $30 + constant DMAMUX1_DMAMUX1_C12CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $34 + constant DMAMUX1_DMAMUX1_C13CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $38 + constant DMAMUX1_DMAMUX1_C14CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $3C + constant DMAMUX1_DMAMUX1_C15CR ( read-write )  \ DMAMux - DMA request line multiplexer  channel x control register
DMAMUX1 $100 + constant DMAMUX1_DMAMUX1_RG0CR ( read-write )  \ DMAMux - DMA request generator channel x  control register
DMAMUX1 $104 + constant DMAMUX1_DMAMUX1_RG1CR ( read-write )  \ DMAMux - DMA request generator channel x  control register
DMAMUX1 $108 + constant DMAMUX1_DMAMUX1_RG2CR ( read-write )  \ DMAMux - DMA request generator channel x  control register
DMAMUX1 $10C + constant DMAMUX1_DMAMUX1_RG3CR ( read-write )  \ DMAMux - DMA request generator channel x  control register
DMAMUX1 $110 + constant DMAMUX1_DMAMUX1_RG4CR ( read-write )  \ DMAMux - DMA request generator channel x  control register
DMAMUX1 $114 + constant DMAMUX1_DMAMUX1_RG5CR ( read-write )  \ DMAMux - DMA request generator channel x  control register
DMAMUX1 $118 + constant DMAMUX1_DMAMUX1_RG6CR ( read-write )  \ DMAMux - DMA request generator channel x  control register
DMAMUX1 $11C + constant DMAMUX1_DMAMUX1_RG7CR ( read-write )  \ DMAMux - DMA request generator channel x  control register
DMAMUX1 $140 + constant DMAMUX1_DMAMUX1_RGSR ( read-only )  \ DMAMux - DMA request generator status  register
DMAMUX1 $144 + constant DMAMUX1_DMAMUX1_RGCFR ( write-only )  \ DMAMux - DMA request generator clear flag  register
DMAMUX1 $80 + constant DMAMUX1_DMAMUX1_CSR ( read-only )  \ DMAMUX request line multiplexer interrupt  channel status register
DMAMUX1 $84 + constant DMAMUX1_DMAMUX1_CFR ( write-only )  \ DMAMUX request line multiplexer interrupt  clear flag register
: DMAMUX1_DMAMUX1_C0CR. cr ." DMAMUX1_DMAMUX1_C0CR.  RW   $" DMAMUX1_DMAMUX1_C0CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C1CR. cr ." DMAMUX1_DMAMUX1_C1CR.  RW   $" DMAMUX1_DMAMUX1_C1CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C2CR. cr ." DMAMUX1_DMAMUX1_C2CR.  RW   $" DMAMUX1_DMAMUX1_C2CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C3CR. cr ." DMAMUX1_DMAMUX1_C3CR.  RW   $" DMAMUX1_DMAMUX1_C3CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C4CR. cr ." DMAMUX1_DMAMUX1_C4CR.  RW   $" DMAMUX1_DMAMUX1_C4CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C5CR. cr ." DMAMUX1_DMAMUX1_C5CR.  RW   $" DMAMUX1_DMAMUX1_C5CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C6CR. cr ." DMAMUX1_DMAMUX1_C6CR.  RW   $" DMAMUX1_DMAMUX1_C6CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C7CR. cr ." DMAMUX1_DMAMUX1_C7CR.  RW   $" DMAMUX1_DMAMUX1_C7CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C8CR. cr ." DMAMUX1_DMAMUX1_C8CR.  RW   $" DMAMUX1_DMAMUX1_C8CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C9CR. cr ." DMAMUX1_DMAMUX1_C9CR.  RW   $" DMAMUX1_DMAMUX1_C9CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C10CR. cr ." DMAMUX1_DMAMUX1_C10CR.  RW   $" DMAMUX1_DMAMUX1_C10CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C11CR. cr ." DMAMUX1_DMAMUX1_C11CR.  RW   $" DMAMUX1_DMAMUX1_C11CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C12CR. cr ." DMAMUX1_DMAMUX1_C12CR.  RW   $" DMAMUX1_DMAMUX1_C12CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C13CR. cr ." DMAMUX1_DMAMUX1_C13CR.  RW   $" DMAMUX1_DMAMUX1_C13CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C14CR. cr ." DMAMUX1_DMAMUX1_C14CR.  RW   $" DMAMUX1_DMAMUX1_C14CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_C15CR. cr ." DMAMUX1_DMAMUX1_C15CR.  RW   $" DMAMUX1_DMAMUX1_C15CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_RG0CR. cr ." DMAMUX1_DMAMUX1_RG0CR.  RW   $" DMAMUX1_DMAMUX1_RG0CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_RG1CR. cr ." DMAMUX1_DMAMUX1_RG1CR.  RW   $" DMAMUX1_DMAMUX1_RG1CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_RG2CR. cr ." DMAMUX1_DMAMUX1_RG2CR.  RW   $" DMAMUX1_DMAMUX1_RG2CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_RG3CR. cr ." DMAMUX1_DMAMUX1_RG3CR.  RW   $" DMAMUX1_DMAMUX1_RG3CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_RG4CR. cr ." DMAMUX1_DMAMUX1_RG4CR.  RW   $" DMAMUX1_DMAMUX1_RG4CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_RG5CR. cr ." DMAMUX1_DMAMUX1_RG5CR.  RW   $" DMAMUX1_DMAMUX1_RG5CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_RG6CR. cr ." DMAMUX1_DMAMUX1_RG6CR.  RW   $" DMAMUX1_DMAMUX1_RG6CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_RG7CR. cr ." DMAMUX1_DMAMUX1_RG7CR.  RW   $" DMAMUX1_DMAMUX1_RG7CR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_RGSR. cr ." DMAMUX1_DMAMUX1_RGSR.  RO   $" DMAMUX1_DMAMUX1_RGSR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_RGCFR. cr ." DMAMUX1_DMAMUX1_RGCFR " WRITEONLY ; 
: DMAMUX1_DMAMUX1_CSR. cr ." DMAMUX1_DMAMUX1_CSR.  RO   $" DMAMUX1_DMAMUX1_CSR @ dup hex.  bin1. ;
: DMAMUX1_DMAMUX1_CFR. cr ." DMAMUX1_DMAMUX1_CFR " WRITEONLY ; 
: DMAMUX1.
DMAMUX1_DMAMUX1_C0CR.
DMAMUX1_DMAMUX1_C1CR.
DMAMUX1_DMAMUX1_C2CR.
DMAMUX1_DMAMUX1_C3CR.
DMAMUX1_DMAMUX1_C4CR.
DMAMUX1_DMAMUX1_C5CR.
DMAMUX1_DMAMUX1_C6CR.
DMAMUX1_DMAMUX1_C7CR.
DMAMUX1_DMAMUX1_C8CR.
DMAMUX1_DMAMUX1_C9CR.
DMAMUX1_DMAMUX1_C10CR.
DMAMUX1_DMAMUX1_C11CR.
DMAMUX1_DMAMUX1_C12CR.
DMAMUX1_DMAMUX1_C13CR.
DMAMUX1_DMAMUX1_C14CR.
DMAMUX1_DMAMUX1_C15CR.
DMAMUX1_DMAMUX1_RG0CR.
DMAMUX1_DMAMUX1_RG1CR.
DMAMUX1_DMAMUX1_RG2CR.
DMAMUX1_DMAMUX1_RG3CR.
DMAMUX1_DMAMUX1_RG4CR.
DMAMUX1_DMAMUX1_RG5CR.
DMAMUX1_DMAMUX1_RG6CR.
DMAMUX1_DMAMUX1_RG7CR.
DMAMUX1_DMAMUX1_RGSR.
DMAMUX1_DMAMUX1_RGCFR.
DMAMUX1_DMAMUX1_CSR.
DMAMUX1_DMAMUX1_CFR.
;

$58024C00 constant CRC ( Cryptographic processor ) 
CRC $0 + constant CRC_DR ( read-write )  \ Data register
CRC $4 + constant CRC_IDR ( read-write )  \ Independent Data register
CRC $8 + constant CRC_CR (  )  \ Control register
CRC $C + constant CRC_INIT ( read-write )  \ Initial CRC value
CRC $10 + constant CRC_POL ( read-write )  \ CRC polynomial
: CRC_DR. cr ." CRC_DR.  RW   $" CRC_DR @ dup hex.  bin1. ;
: CRC_IDR. cr ." CRC_IDR.  RW   $" CRC_IDR @ dup hex.  bin1. ;
: CRC_CR. cr ." CRC_CR.   $" CRC_CR @ dup hex.  bin1. ;
: CRC_INIT. cr ." CRC_INIT.  RW   $" CRC_INIT @ dup hex.  bin1. ;
: CRC_POL. cr ." CRC_POL.  RW   $" CRC_POL @ dup hex.  bin1. ;
: CRC.
CRC_DR.
CRC_IDR.
CRC_CR.
CRC_INIT.
CRC_POL.
;

$58024400 constant RCC ( Reset and clock control ) 
RCC $0 + constant RCC_CR ( read-write )  \ clock control register
RCC $4 + constant RCC_ICSCR (  )  \ RCC Internal Clock Source Calibration  Register
RCC $8 + constant RCC_CRRCR ( read-only )  \ RCC Clock Recovery RC Register
RCC $10 + constant RCC_CFGR ( read-write )  \ RCC Clock Configuration  Register
RCC $18 + constant RCC_D1CFGR ( read-write )  \ RCC Domain 1 Clock Configuration  Register
RCC $1C + constant RCC_D2CFGR ( read-write )  \ RCC Domain 2 Clock Configuration  Register
RCC $20 + constant RCC_D3CFGR ( read-write )  \ RCC Domain 3 Clock Configuration  Register
RCC $28 + constant RCC_PLLCKSELR ( read-write )  \ RCC PLLs Clock Source Selection  Register
RCC $2C + constant RCC_PLLCFGR ( read-write )  \ RCC PLLs Configuration  Register
RCC $30 + constant RCC_PLL1DIVR ( read-write )  \ RCC PLL1 Dividers Configuration  Register
RCC $34 + constant RCC_PLL1FRACR ( read-write )  \ RCC PLL1 Fractional Divider  Register
RCC $38 + constant RCC_PLL2DIVR ( read-write )  \ RCC PLL2 Dividers Configuration  Register
RCC $3C + constant RCC_PLL2FRACR ( read-write )  \ RCC PLL2 Fractional Divider  Register
RCC $40 + constant RCC_PLL3DIVR ( read-write )  \ RCC PLL3 Dividers Configuration  Register
RCC $44 + constant RCC_PLL3FRACR ( read-write )  \ RCC PLL3 Fractional Divider  Register
RCC $4C + constant RCC_D1CCIPR ( read-write )  \ RCC Domain 1 Kernel Clock Configuration  Register
RCC $50 + constant RCC_D2CCIP1R ( read-write )  \ RCC Domain 2 Kernel Clock Configuration  Register
RCC $54 + constant RCC_D2CCIP2R ( read-write )  \ RCC Domain 2 Kernel Clock Configuration  Register
RCC $58 + constant RCC_D3CCIPR ( read-write )  \ RCC Domain 3 Kernel Clock Configuration  Register
RCC $60 + constant RCC_CIER ( read-write )  \ RCC Clock Source Interrupt Enable  Register
RCC $64 + constant RCC_CIFR ( read-write )  \ RCC Clock Source Interrupt Flag  Register
RCC $68 + constant RCC_CICR ( read-write )  \ RCC Clock Source Interrupt Clear  Register
RCC $70 + constant RCC_BDCR ( read-write )  \ RCC Backup Domain Control  Register
RCC $74 + constant RCC_CSR ( read-write )  \ RCC Clock Control and Status  Register
RCC $7C + constant RCC_AHB3RSTR ( read-write )  \ RCC AHB3 Reset Register
RCC $80 + constant RCC_AHB1RSTR ( read-write )  \ RCC AHB1 Peripheral Reset  Register
RCC $84 + constant RCC_AHB2RSTR ( read-write )  \ RCC AHB2 Peripheral Reset  Register
RCC $88 + constant RCC_AHB4RSTR ( read-write )  \ RCC AHB4 Peripheral Reset  Register
RCC $8C + constant RCC_APB3RSTR ( read-write )  \ RCC APB3 Peripheral Reset  Register
RCC $90 + constant RCC_APB1LRSTR ( read-write )  \ RCC APB1 Peripheral Reset  Register
RCC $94 + constant RCC_APB1HRSTR ( read-write )  \ RCC APB1 Peripheral Reset  Register
RCC $98 + constant RCC_APB2RSTR ( read-write )  \ RCC APB2 Peripheral Reset  Register
RCC $9C + constant RCC_APB4RSTR ( read-write )  \ RCC APB4 Peripheral Reset  Register
RCC $A0 + constant RCC_GCR ( read-write )  \ RCC Global Control Register
RCC $A8 + constant RCC_D3AMR ( read-write )  \ RCC D3 Autonomous mode  Register
RCC $D0 + constant RCC_RSR ( read-write )  \ RCC Reset Status Register
RCC $130 + constant RCC_C1_RSR ( read-write )  \ RCC Reset Status Register
RCC $134 + constant RCC_C1_AHB3ENR ( read-write )  \ RCC AHB3 Clock Register
RCC $D4 + constant RCC_AHB3ENR ( read-write )  \ RCC AHB3 Clock Register
RCC $D8 + constant RCC_AHB1ENR ( read-write )  \ RCC AHB1 Clock Register
RCC $138 + constant RCC_C1_AHB1ENR ( read-write )  \ RCC AHB1 Clock Register
RCC $13C + constant RCC_C1_AHB2ENR ( read-write )  \ RCC AHB2 Clock Register
RCC $DC + constant RCC_AHB2ENR ( read-write )  \ RCC AHB2 Clock Register
RCC $E0 + constant RCC_AHB4ENR ( read-write )  \ RCC AHB4 Clock Register
RCC $140 + constant RCC_C1_AHB4ENR ( read-write )  \ RCC AHB4 Clock Register
RCC $144 + constant RCC_C1_APB3ENR ( read-write )  \ RCC APB3 Clock Register
RCC $E4 + constant RCC_APB3ENR ( read-write )  \ RCC APB3 Clock Register
RCC $E8 + constant RCC_APB1LENR ( read-write )  \ RCC APB1 Clock Register
RCC $148 + constant RCC_C1_APB1LENR ( read-write )  \ RCC APB1 Clock Register
RCC $EC + constant RCC_APB1HENR ( read-write )  \ RCC APB1 Clock Register
RCC $14C + constant RCC_C1_APB1HENR ( read-write )  \ RCC APB1 Clock Register
RCC $150 + constant RCC_C1_APB2ENR ( read-write )  \ RCC APB2 Clock Register
RCC $F0 + constant RCC_APB2ENR ( read-write )  \ RCC APB2 Clock Register
RCC $F4 + constant RCC_APB4ENR ( read-write )  \ RCC APB4 Clock Register
RCC $154 + constant RCC_C1_APB4ENR ( read-write )  \ RCC APB4 Clock Register
RCC $15C + constant RCC_C1_AHB3LPENR ( read-write )  \ RCC AHB3 Sleep Clock Register
RCC $FC + constant RCC_AHB3LPENR ( read-write )  \ RCC AHB3 Sleep Clock Register
RCC $100 + constant RCC_AHB1LPENR ( read-write )  \ RCC AHB1 Sleep Clock Register
RCC $160 + constant RCC_C1_AHB1LPENR ( read-write )  \ RCC AHB1 Sleep Clock Register
RCC $164 + constant RCC_C1_AHB2LPENR ( read-write )  \ RCC AHB2 Sleep Clock Register
RCC $104 + constant RCC_AHB2LPENR ( read-write )  \ RCC AHB2 Sleep Clock Register
RCC $108 + constant RCC_AHB4LPENR ( read-write )  \ RCC AHB4 Sleep Clock Register
RCC $168 + constant RCC_C1_AHB4LPENR ( read-write )  \ RCC AHB4 Sleep Clock Register
RCC $16C + constant RCC_C1_APB3LPENR ( read-write )  \ RCC APB3 Sleep Clock Register
RCC $10C + constant RCC_APB3LPENR ( read-write )  \ RCC APB3 Sleep Clock Register
RCC $110 + constant RCC_APB1LLPENR ( read-write )  \ RCC APB1 Low Sleep Clock  Register
RCC $170 + constant RCC_C1_APB1LLPENR ( read-write )  \ RCC APB1 Low Sleep Clock  Register
RCC $174 + constant RCC_C1_APB1HLPENR ( read-write )  \ RCC APB1 High Sleep Clock  Register
RCC $114 + constant RCC_APB1HLPENR ( read-write )  \ RCC APB1 High Sleep Clock  Register
RCC $118 + constant RCC_APB2LPENR ( read-write )  \ RCC APB2 Sleep Clock Register
RCC $178 + constant RCC_C1_APB2LPENR ( read-write )  \ RCC APB2 Sleep Clock Register
RCC $17C + constant RCC_C1_APB4LPENR ( read-write )  \ RCC APB4 Sleep Clock Register
RCC $11C + constant RCC_APB4LPENR ( read-write )  \ RCC APB4 Sleep Clock Register
: RCC_CR. cr ." RCC_CR.  RW   $" RCC_CR @ dup hex.  bin1. ;
: RCC_ICSCR. cr ." RCC_ICSCR.   $" RCC_ICSCR @ dup hex.  bin1. ;
: RCC_CRRCR. cr ." RCC_CRRCR.  RO   $" RCC_CRRCR @ dup hex.  bin1. ;
: RCC_CFGR. cr ." RCC_CFGR.  RW   $" RCC_CFGR @ dup hex.  bin1. ;
: RCC_D1CFGR. cr ." RCC_D1CFGR.  RW   $" RCC_D1CFGR @ dup hex.  bin1. ;
: RCC_D2CFGR. cr ." RCC_D2CFGR.  RW   $" RCC_D2CFGR @ dup hex.  bin1. ;
: RCC_D3CFGR. cr ." RCC_D3CFGR.  RW   $" RCC_D3CFGR @ dup hex.  bin1. ;
: RCC_PLLCKSELR. cr ." RCC_PLLCKSELR.  RW   $" RCC_PLLCKSELR @ dup hex.  bin1. ;
: RCC_PLLCFGR. cr ." RCC_PLLCFGR.  RW   $" RCC_PLLCFGR @ dup hex.  bin1. ;
: RCC_PLL1DIVR. cr ." RCC_PLL1DIVR.  RW   $" RCC_PLL1DIVR @ dup hex.  bin1. ;
: RCC_PLL1FRACR. cr ." RCC_PLL1FRACR.  RW   $" RCC_PLL1FRACR @ dup hex.  bin1. ;
: RCC_PLL2DIVR. cr ." RCC_PLL2DIVR.  RW   $" RCC_PLL2DIVR @ dup hex.  bin1. ;
: RCC_PLL2FRACR. cr ." RCC_PLL2FRACR.  RW   $" RCC_PLL2FRACR @ dup hex.  bin1. ;
: RCC_PLL3DIVR. cr ." RCC_PLL3DIVR.  RW   $" RCC_PLL3DIVR @ dup hex.  bin1. ;
: RCC_PLL3FRACR. cr ." RCC_PLL3FRACR.  RW   $" RCC_PLL3FRACR @ dup hex.  bin1. ;
: RCC_D1CCIPR. cr ." RCC_D1CCIPR.  RW   $" RCC_D1CCIPR @ dup hex.  bin1. ;
: RCC_D2CCIP1R. cr ." RCC_D2CCIP1R.  RW   $" RCC_D2CCIP1R @ dup hex.  bin1. ;
: RCC_D2CCIP2R. cr ." RCC_D2CCIP2R.  RW   $" RCC_D2CCIP2R @ dup hex.  bin1. ;
: RCC_D3CCIPR. cr ." RCC_D3CCIPR.  RW   $" RCC_D3CCIPR @ dup hex.  bin1. ;
: RCC_CIER. cr ." RCC_CIER.  RW   $" RCC_CIER @ dup hex.  bin1. ;
: RCC_CIFR. cr ." RCC_CIFR.  RW   $" RCC_CIFR @ dup hex.  bin1. ;
: RCC_CICR. cr ." RCC_CICR.  RW   $" RCC_CICR @ dup hex.  bin1. ;
: RCC_BDCR. cr ." RCC_BDCR.  RW   $" RCC_BDCR @ dup hex.  bin1. ;
: RCC_CSR. cr ." RCC_CSR.  RW   $" RCC_CSR @ dup hex.  bin1. ;
: RCC_AHB3RSTR. cr ." RCC_AHB3RSTR.  RW   $" RCC_AHB3RSTR @ dup hex.  bin1. ;
: RCC_AHB1RSTR. cr ." RCC_AHB1RSTR.  RW   $" RCC_AHB1RSTR @ dup hex.  bin1. ;
: RCC_AHB2RSTR. cr ." RCC_AHB2RSTR.  RW   $" RCC_AHB2RSTR @ dup hex.  bin1. ;
: RCC_AHB4RSTR. cr ." RCC_AHB4RSTR.  RW   $" RCC_AHB4RSTR @ dup hex.  bin1. ;
: RCC_APB3RSTR. cr ." RCC_APB3RSTR.  RW   $" RCC_APB3RSTR @ dup hex.  bin1. ;
: RCC_APB1LRSTR. cr ." RCC_APB1LRSTR.  RW   $" RCC_APB1LRSTR @ dup hex.  bin1. ;
: RCC_APB1HRSTR. cr ." RCC_APB1HRSTR.  RW   $" RCC_APB1HRSTR @ dup hex.  bin1. ;
: RCC_APB2RSTR. cr ." RCC_APB2RSTR.  RW   $" RCC_APB2RSTR @ dup hex.  bin1. ;
: RCC_APB4RSTR. cr ." RCC_APB4RSTR.  RW   $" RCC_APB4RSTR @ dup hex.  bin1. ;
: RCC_GCR. cr ." RCC_GCR.  RW   $" RCC_GCR @ dup hex.  bin1. ;
: RCC_D3AMR. cr ." RCC_D3AMR.  RW   $" RCC_D3AMR @ dup hex.  bin1. ;
: RCC_RSR. cr ." RCC_RSR.  RW   $" RCC_RSR @ dup hex.  bin1. ;
: RCC_C1_RSR. cr ." RCC_C1_RSR.  RW   $" RCC_C1_RSR @ dup hex.  bin1. ;
: RCC_C1_AHB3ENR. cr ." RCC_C1_AHB3ENR.  RW   $" RCC_C1_AHB3ENR @ dup hex.  bin1. ;
: RCC_AHB3ENR. cr ." RCC_AHB3ENR.  RW   $" RCC_AHB3ENR @ dup hex.  bin1. ;
: RCC_AHB1ENR. cr ." RCC_AHB1ENR.  RW   $" RCC_AHB1ENR @ dup hex.  bin1. ;
: RCC_C1_AHB1ENR. cr ." RCC_C1_AHB1ENR.  RW   $" RCC_C1_AHB1ENR @ dup hex.  bin1. ;
: RCC_C1_AHB2ENR. cr ." RCC_C1_AHB2ENR.  RW   $" RCC_C1_AHB2ENR @ dup hex.  bin1. ;
: RCC_AHB2ENR. cr ." RCC_AHB2ENR.  RW   $" RCC_AHB2ENR @ dup hex.  bin1. ;
: RCC_AHB4ENR. cr ." RCC_AHB4ENR.  RW   $" RCC_AHB4ENR @ dup hex.  bin1. ;
: RCC_C1_AHB4ENR. cr ." RCC_C1_AHB4ENR.  RW   $" RCC_C1_AHB4ENR @ dup hex.  bin1. ;
: RCC_C1_APB3ENR. cr ." RCC_C1_APB3ENR.  RW   $" RCC_C1_APB3ENR @ dup hex.  bin1. ;
: RCC_APB3ENR. cr ." RCC_APB3ENR.  RW   $" RCC_APB3ENR @ dup hex.  bin1. ;
: RCC_APB1LENR. cr ." RCC_APB1LENR.  RW   $" RCC_APB1LENR @ dup hex.  bin1. ;
: RCC_C1_APB1LENR. cr ." RCC_C1_APB1LENR.  RW   $" RCC_C1_APB1LENR @ dup hex.  bin1. ;
: RCC_APB1HENR. cr ." RCC_APB1HENR.  RW   $" RCC_APB1HENR @ dup hex.  bin1. ;
: RCC_C1_APB1HENR. cr ." RCC_C1_APB1HENR.  RW   $" RCC_C1_APB1HENR @ dup hex.  bin1. ;
: RCC_C1_APB2ENR. cr ." RCC_C1_APB2ENR.  RW   $" RCC_C1_APB2ENR @ dup hex.  bin1. ;
: RCC_APB2ENR. cr ." RCC_APB2ENR.  RW   $" RCC_APB2ENR @ dup hex.  bin1. ;
: RCC_APB4ENR. cr ." RCC_APB4ENR.  RW   $" RCC_APB4ENR @ dup hex.  bin1. ;
: RCC_C1_APB4ENR. cr ." RCC_C1_APB4ENR.  RW   $" RCC_C1_APB4ENR @ dup hex.  bin1. ;
: RCC_C1_AHB3LPENR. cr ." RCC_C1_AHB3LPENR.  RW   $" RCC_C1_AHB3LPENR @ dup hex.  bin1. ;
: RCC_AHB3LPENR. cr ." RCC_AHB3LPENR.  RW   $" RCC_AHB3LPENR @ dup hex.  bin1. ;
: RCC_AHB1LPENR. cr ." RCC_AHB1LPENR.  RW   $" RCC_AHB1LPENR @ dup hex.  bin1. ;
: RCC_C1_AHB1LPENR. cr ." RCC_C1_AHB1LPENR.  RW   $" RCC_C1_AHB1LPENR @ dup hex.  bin1. ;
: RCC_C1_AHB2LPENR. cr ." RCC_C1_AHB2LPENR.  RW   $" RCC_C1_AHB2LPENR @ dup hex.  bin1. ;
: RCC_AHB2LPENR. cr ." RCC_AHB2LPENR.  RW   $" RCC_AHB2LPENR @ dup hex.  bin1. ;
: RCC_AHB4LPENR. cr ." RCC_AHB4LPENR.  RW   $" RCC_AHB4LPENR @ dup hex.  bin1. ;
: RCC_C1_AHB4LPENR. cr ." RCC_C1_AHB4LPENR.  RW   $" RCC_C1_AHB4LPENR @ dup hex.  bin1. ;
: RCC_C1_APB3LPENR. cr ." RCC_C1_APB3LPENR.  RW   $" RCC_C1_APB3LPENR @ dup hex.  bin1. ;
: RCC_APB3LPENR. cr ." RCC_APB3LPENR.  RW   $" RCC_APB3LPENR @ dup hex.  bin1. ;
: RCC_APB1LLPENR. cr ." RCC_APB1LLPENR.  RW   $" RCC_APB1LLPENR @ dup hex.  bin1. ;
: RCC_C1_APB1LLPENR. cr ." RCC_C1_APB1LLPENR.  RW   $" RCC_C1_APB1LLPENR @ dup hex.  bin1. ;
: RCC_C1_APB1HLPENR. cr ." RCC_C1_APB1HLPENR.  RW   $" RCC_C1_APB1HLPENR @ dup hex.  bin1. ;
: RCC_APB1HLPENR. cr ." RCC_APB1HLPENR.  RW   $" RCC_APB1HLPENR @ dup hex.  bin1. ;
: RCC_APB2LPENR. cr ." RCC_APB2LPENR.  RW   $" RCC_APB2LPENR @ dup hex.  bin1. ;
: RCC_C1_APB2LPENR. cr ." RCC_C1_APB2LPENR.  RW   $" RCC_C1_APB2LPENR @ dup hex.  bin1. ;
: RCC_C1_APB4LPENR. cr ." RCC_C1_APB4LPENR.  RW   $" RCC_C1_APB4LPENR @ dup hex.  bin1. ;
: RCC_APB4LPENR. cr ." RCC_APB4LPENR.  RW   $" RCC_APB4LPENR @ dup hex.  bin1. ;
: RCC.
RCC_CR.
RCC_ICSCR.
RCC_CRRCR.
RCC_CFGR.
RCC_D1CFGR.
RCC_D2CFGR.
RCC_D3CFGR.
RCC_PLLCKSELR.
RCC_PLLCFGR.
RCC_PLL1DIVR.
RCC_PLL1FRACR.
RCC_PLL2DIVR.
RCC_PLL2FRACR.
RCC_PLL3DIVR.
RCC_PLL3FRACR.
RCC_D1CCIPR.
RCC_D2CCIP1R.
RCC_D2CCIP2R.
RCC_D3CCIPR.
RCC_CIER.
RCC_CIFR.
RCC_CICR.
RCC_BDCR.
RCC_CSR.
RCC_AHB3RSTR.
RCC_AHB1RSTR.
RCC_AHB2RSTR.
RCC_AHB4RSTR.
RCC_APB3RSTR.
RCC_APB1LRSTR.
RCC_APB1HRSTR.
RCC_APB2RSTR.
RCC_APB4RSTR.
RCC_GCR.
RCC_D3AMR.
RCC_RSR.
RCC_C1_RSR.
RCC_C1_AHB3ENR.
RCC_AHB3ENR.
RCC_AHB1ENR.
RCC_C1_AHB1ENR.
RCC_C1_AHB2ENR.
RCC_AHB2ENR.
RCC_AHB4ENR.
RCC_C1_AHB4ENR.
RCC_C1_APB3ENR.
RCC_APB3ENR.
RCC_APB1LENR.
RCC_C1_APB1LENR.
RCC_APB1HENR.
RCC_C1_APB1HENR.
RCC_C1_APB2ENR.
RCC_APB2ENR.
RCC_APB4ENR.
RCC_C1_APB4ENR.
RCC_C1_AHB3LPENR.
RCC_AHB3LPENR.
RCC_AHB1LPENR.
RCC_C1_AHB1LPENR.
RCC_C1_AHB2LPENR.
RCC_AHB2LPENR.
RCC_AHB4LPENR.
RCC_C1_AHB4LPENR.
RCC_C1_APB3LPENR.
RCC_APB3LPENR.
RCC_APB1LLPENR.
RCC_C1_APB1LLPENR.
RCC_C1_APB1HLPENR.
RCC_APB1HLPENR.
RCC_APB2LPENR.
RCC_C1_APB2LPENR.
RCC_C1_APB4LPENR.
RCC_APB4LPENR.
;

$40002400 constant LPTIM1 ( Low power timer ) 
LPTIM1 $0 + constant LPTIM1_ISR ( read-only )  \ Interrupt and Status Register
LPTIM1 $4 + constant LPTIM1_ICR ( write-only )  \ Interrupt Clear Register
LPTIM1 $8 + constant LPTIM1_IER ( read-write )  \ Interrupt Enable Register
LPTIM1 $C + constant LPTIM1_CFGR ( read-write )  \ Configuration Register
LPTIM1 $10 + constant LPTIM1_CR ( read-write )  \ Control Register
LPTIM1 $14 + constant LPTIM1_CMP ( read-write )  \ Compare Register
LPTIM1 $18 + constant LPTIM1_ARR ( read-write )  \ Autoreload Register
LPTIM1 $1C + constant LPTIM1_CNT ( read-only )  \ Counter Register
LPTIM1 $24 + constant LPTIM1_LPTIM_CFGR2 ( read-write )  \ LPTIM configuration register 2
: LPTIM1_ISR. cr ." LPTIM1_ISR.  RO   $" LPTIM1_ISR @ dup hex.  bin1. ;
: LPTIM1_ICR. cr ." LPTIM1_ICR " WRITEONLY ; 
: LPTIM1_IER. cr ." LPTIM1_IER.  RW   $" LPTIM1_IER @ dup hex.  bin1. ;
: LPTIM1_CFGR. cr ." LPTIM1_CFGR.  RW   $" LPTIM1_CFGR @ dup hex.  bin1. ;
: LPTIM1_CR. cr ." LPTIM1_CR.  RW   $" LPTIM1_CR @ dup hex.  bin1. ;
: LPTIM1_CMP. cr ." LPTIM1_CMP.  RW   $" LPTIM1_CMP @ dup hex.  bin1. ;
: LPTIM1_ARR. cr ." LPTIM1_ARR.  RW   $" LPTIM1_ARR @ dup hex.  bin1. ;
: LPTIM1_CNT. cr ." LPTIM1_CNT.  RO   $" LPTIM1_CNT @ dup hex.  bin1. ;
: LPTIM1_LPTIM_CFGR2. cr ." LPTIM1_LPTIM_CFGR2.  RW   $" LPTIM1_LPTIM_CFGR2 @ dup hex.  bin1. ;
: LPTIM1.
LPTIM1_ISR.
LPTIM1_ICR.
LPTIM1_IER.
LPTIM1_CFGR.
LPTIM1_CR.
LPTIM1_CMP.
LPTIM1_ARR.
LPTIM1_CNT.
LPTIM1_LPTIM_CFGR2.
;

$58002400 constant LPTIM2 ( Low power timer ) 
LPTIM2 $0 + constant LPTIM2_ISR ( read-only )  \ Interrupt and Status Register
LPTIM2 $4 + constant LPTIM2_ICR ( write-only )  \ Interrupt Clear Register
LPTIM2 $8 + constant LPTIM2_IER ( read-write )  \ Interrupt Enable Register
LPTIM2 $C + constant LPTIM2_CFGR ( read-write )  \ Configuration Register
LPTIM2 $10 + constant LPTIM2_CR ( read-write )  \ Control Register
LPTIM2 $14 + constant LPTIM2_CMP ( read-write )  \ Compare Register
LPTIM2 $18 + constant LPTIM2_ARR ( read-write )  \ Autoreload Register
LPTIM2 $1C + constant LPTIM2_CNT ( read-only )  \ Counter Register
LPTIM2 $24 + constant LPTIM2_LPTIM_CFGR2 ( read-write )  \ LPTIM configuration register 2
: LPTIM2_ISR. cr ." LPTIM2_ISR.  RO   $" LPTIM2_ISR @ dup hex.  bin1. ;
: LPTIM2_ICR. cr ." LPTIM2_ICR " WRITEONLY ; 
: LPTIM2_IER. cr ." LPTIM2_IER.  RW   $" LPTIM2_IER @ dup hex.  bin1. ;
: LPTIM2_CFGR. cr ." LPTIM2_CFGR.  RW   $" LPTIM2_CFGR @ dup hex.  bin1. ;
: LPTIM2_CR. cr ." LPTIM2_CR.  RW   $" LPTIM2_CR @ dup hex.  bin1. ;
: LPTIM2_CMP. cr ." LPTIM2_CMP.  RW   $" LPTIM2_CMP @ dup hex.  bin1. ;
: LPTIM2_ARR. cr ." LPTIM2_ARR.  RW   $" LPTIM2_ARR @ dup hex.  bin1. ;
: LPTIM2_CNT. cr ." LPTIM2_CNT.  RO   $" LPTIM2_CNT @ dup hex.  bin1. ;
: LPTIM2_LPTIM_CFGR2. cr ." LPTIM2_LPTIM_CFGR2.  RW   $" LPTIM2_LPTIM_CFGR2 @ dup hex.  bin1. ;
: LPTIM2.
LPTIM2_ISR.
LPTIM2_ICR.
LPTIM2_IER.
LPTIM2_CFGR.
LPTIM2_CR.
LPTIM2_CMP.
LPTIM2_ARR.
LPTIM2_CNT.
LPTIM2_LPTIM_CFGR2.
;

$58002800 constant LPTIM3 ( Low power timer ) 
LPTIM3 $0 + constant LPTIM3_ISR ( read-only )  \ Interrupt and Status Register
LPTIM3 $4 + constant LPTIM3_ICR ( write-only )  \ Interrupt Clear Register
LPTIM3 $8 + constant LPTIM3_IER ( read-write )  \ Interrupt Enable Register
LPTIM3 $C + constant LPTIM3_CFGR ( read-write )  \ Configuration Register
LPTIM3 $10 + constant LPTIM3_CR ( read-write )  \ Control Register
LPTIM3 $14 + constant LPTIM3_CMP ( read-write )  \ Compare Register
LPTIM3 $18 + constant LPTIM3_ARR ( read-write )  \ Autoreload Register
LPTIM3 $1C + constant LPTIM3_CNT ( read-only )  \ Counter Register
LPTIM3 $24 + constant LPTIM3_LPTIM_CFGR2 ( read-write )  \ LPTIM configuration register 2
: LPTIM3_ISR. cr ." LPTIM3_ISR.  RO   $" LPTIM3_ISR @ dup hex.  bin1. ;
: LPTIM3_ICR. cr ." LPTIM3_ICR " WRITEONLY ; 
: LPTIM3_IER. cr ." LPTIM3_IER.  RW   $" LPTIM3_IER @ dup hex.  bin1. ;
: LPTIM3_CFGR. cr ." LPTIM3_CFGR.  RW   $" LPTIM3_CFGR @ dup hex.  bin1. ;
: LPTIM3_CR. cr ." LPTIM3_CR.  RW   $" LPTIM3_CR @ dup hex.  bin1. ;
: LPTIM3_CMP. cr ." LPTIM3_CMP.  RW   $" LPTIM3_CMP @ dup hex.  bin1. ;
: LPTIM3_ARR. cr ." LPTIM3_ARR.  RW   $" LPTIM3_ARR @ dup hex.  bin1. ;
: LPTIM3_CNT. cr ." LPTIM3_CNT.  RO   $" LPTIM3_CNT @ dup hex.  bin1. ;
: LPTIM3_LPTIM_CFGR2. cr ." LPTIM3_LPTIM_CFGR2.  RW   $" LPTIM3_LPTIM_CFGR2 @ dup hex.  bin1. ;
: LPTIM3.
LPTIM3_ISR.
LPTIM3_ICR.
LPTIM3_IER.
LPTIM3_CFGR.
LPTIM3_CR.
LPTIM3_CMP.
LPTIM3_ARR.
LPTIM3_CNT.
LPTIM3_LPTIM_CFGR2.
;

$58002C00 constant LPTIM4 ( Low power timer ) 
LPTIM4 $0 + constant LPTIM4_ISR ( read-only )  \ Interrupt and Status Register
LPTIM4 $4 + constant LPTIM4_ICR ( write-only )  \ Interrupt Clear Register
LPTIM4 $8 + constant LPTIM4_IER ( read-write )  \ Interrupt Enable Register
LPTIM4 $C + constant LPTIM4_CFGR ( read-write )  \ Configuration Register
LPTIM4 $10 + constant LPTIM4_CR ( read-write )  \ Control Register
LPTIM4 $14 + constant LPTIM4_CMP ( read-write )  \ Compare Register
LPTIM4 $18 + constant LPTIM4_ARR ( read-write )  \ Autoreload Register
LPTIM4 $1C + constant LPTIM4_CNT ( read-only )  \ Counter Register
LPTIM4 $24 + constant LPTIM4_LPTIM_CFGR2 ( read-write )  \ LPTIM configuration register 2
: LPTIM4_ISR. cr ." LPTIM4_ISR.  RO   $" LPTIM4_ISR @ dup hex.  bin1. ;
: LPTIM4_ICR. cr ." LPTIM4_ICR " WRITEONLY ; 
: LPTIM4_IER. cr ." LPTIM4_IER.  RW   $" LPTIM4_IER @ dup hex.  bin1. ;
: LPTIM4_CFGR. cr ." LPTIM4_CFGR.  RW   $" LPTIM4_CFGR @ dup hex.  bin1. ;
: LPTIM4_CR. cr ." LPTIM4_CR.  RW   $" LPTIM4_CR @ dup hex.  bin1. ;
: LPTIM4_CMP. cr ." LPTIM4_CMP.  RW   $" LPTIM4_CMP @ dup hex.  bin1. ;
: LPTIM4_ARR. cr ." LPTIM4_ARR.  RW   $" LPTIM4_ARR @ dup hex.  bin1. ;
: LPTIM4_CNT. cr ." LPTIM4_CNT.  RO   $" LPTIM4_CNT @ dup hex.  bin1. ;
: LPTIM4_LPTIM_CFGR2. cr ." LPTIM4_LPTIM_CFGR2.  RW   $" LPTIM4_LPTIM_CFGR2 @ dup hex.  bin1. ;
: LPTIM4.
LPTIM4_ISR.
LPTIM4_ICR.
LPTIM4_IER.
LPTIM4_CFGR.
LPTIM4_CR.
LPTIM4_CMP.
LPTIM4_ARR.
LPTIM4_CNT.
LPTIM4_LPTIM_CFGR2.
;

$58003000 constant LPTIM5 ( Low power timer ) 
LPTIM5 $0 + constant LPTIM5_ISR ( read-only )  \ Interrupt and Status Register
LPTIM5 $4 + constant LPTIM5_ICR ( write-only )  \ Interrupt Clear Register
LPTIM5 $8 + constant LPTIM5_IER ( read-write )  \ Interrupt Enable Register
LPTIM5 $C + constant LPTIM5_CFGR ( read-write )  \ Configuration Register
LPTIM5 $10 + constant LPTIM5_CR ( read-write )  \ Control Register
LPTIM5 $14 + constant LPTIM5_CMP ( read-write )  \ Compare Register
LPTIM5 $18 + constant LPTIM5_ARR ( read-write )  \ Autoreload Register
LPTIM5 $1C + constant LPTIM5_CNT ( read-only )  \ Counter Register
LPTIM5 $24 + constant LPTIM5_LPTIM_CFGR2 ( read-write )  \ LPTIM configuration register 2
: LPTIM5_ISR. cr ." LPTIM5_ISR.  RO   $" LPTIM5_ISR @ dup hex.  bin1. ;
: LPTIM5_ICR. cr ." LPTIM5_ICR " WRITEONLY ; 
: LPTIM5_IER. cr ." LPTIM5_IER.  RW   $" LPTIM5_IER @ dup hex.  bin1. ;
: LPTIM5_CFGR. cr ." LPTIM5_CFGR.  RW   $" LPTIM5_CFGR @ dup hex.  bin1. ;
: LPTIM5_CR. cr ." LPTIM5_CR.  RW   $" LPTIM5_CR @ dup hex.  bin1. ;
: LPTIM5_CMP. cr ." LPTIM5_CMP.  RW   $" LPTIM5_CMP @ dup hex.  bin1. ;
: LPTIM5_ARR. cr ." LPTIM5_ARR.  RW   $" LPTIM5_ARR @ dup hex.  bin1. ;
: LPTIM5_CNT. cr ." LPTIM5_CNT.  RO   $" LPTIM5_CNT @ dup hex.  bin1. ;
: LPTIM5_LPTIM_CFGR2. cr ." LPTIM5_LPTIM_CFGR2.  RW   $" LPTIM5_LPTIM_CFGR2 @ dup hex.  bin1. ;
: LPTIM5.
LPTIM5_ISR.
LPTIM5_ICR.
LPTIM5_IER.
LPTIM5_CFGR.
LPTIM5_CR.
LPTIM5_CMP.
LPTIM5_ARR.
LPTIM5_CNT.
LPTIM5_LPTIM_CFGR2.
;

$58000C00 constant LPUART1 ( LPUART1 ) 
LPUART1 $0 + constant LPUART1_CR1 ( read-write )  \ Control register 1
LPUART1 $4 + constant LPUART1_CR2 ( read-write )  \ Control register 2
LPUART1 $8 + constant LPUART1_CR3 ( read-write )  \ Control register 3
LPUART1 $C + constant LPUART1_BRR ( read-write )  \ Baud rate register
LPUART1 $10 + constant LPUART1_GTPR ( read-write )  \ Guard time and prescaler  register
LPUART1 $14 + constant LPUART1_RTOR ( read-write )  \ Receiver timeout register
LPUART1 $18 + constant LPUART1_RQR ( write-only )  \ Request register
LPUART1 $1C + constant LPUART1_ISR ( read-only )  \ Interrupt & status  register
LPUART1 $20 + constant LPUART1_ICR ( write-only )  \ Interrupt flag clear register
LPUART1 $24 + constant LPUART1_RDR ( read-only )  \ Receive data register
LPUART1 $28 + constant LPUART1_TDR ( read-write )  \ Transmit data register
LPUART1 $2C + constant LPUART1_PRESC ( read-write )  \ Prescaler register
: LPUART1_CR1. cr ." LPUART1_CR1.  RW   $" LPUART1_CR1 @ dup hex.  bin1. ;
: LPUART1_CR2. cr ." LPUART1_CR2.  RW   $" LPUART1_CR2 @ dup hex.  bin1. ;
: LPUART1_CR3. cr ." LPUART1_CR3.  RW   $" LPUART1_CR3 @ dup hex.  bin1. ;
: LPUART1_BRR. cr ." LPUART1_BRR.  RW   $" LPUART1_BRR @ dup hex.  bin1. ;
: LPUART1_GTPR. cr ." LPUART1_GTPR.  RW   $" LPUART1_GTPR @ dup hex.  bin1. ;
: LPUART1_RTOR. cr ." LPUART1_RTOR.  RW   $" LPUART1_RTOR @ dup hex.  bin1. ;
: LPUART1_RQR. cr ." LPUART1_RQR " WRITEONLY ; 
: LPUART1_ISR. cr ." LPUART1_ISR.  RO   $" LPUART1_ISR @ dup hex.  bin1. ;
: LPUART1_ICR. cr ." LPUART1_ICR " WRITEONLY ; 
: LPUART1_RDR. cr ." LPUART1_RDR.  RO   $" LPUART1_RDR @ dup hex.  bin1. ;
: LPUART1_TDR. cr ." LPUART1_TDR.  RW   $" LPUART1_TDR @ dup hex.  bin1. ;
: LPUART1_PRESC. cr ." LPUART1_PRESC.  RW   $" LPUART1_PRESC @ dup hex.  bin1. ;
: LPUART1.
LPUART1_CR1.
LPUART1_CR2.
LPUART1_CR3.
LPUART1_BRR.
LPUART1_GTPR.
LPUART1_RTOR.
LPUART1_RQR.
LPUART1_ISR.
LPUART1_ICR.
LPUART1_RDR.
LPUART1_TDR.
LPUART1_PRESC.
;

$58000400 constant SYSCFG ( System configuration controller ) 
SYSCFG $4 + constant SYSCFG_PMCR ( read-write )  \ peripheral mode configuration  register
SYSCFG $8 + constant SYSCFG_EXTICR1 ( read-write )  \ external interrupt configuration register  1
SYSCFG $C + constant SYSCFG_EXTICR2 ( read-write )  \ external interrupt configuration register  2
SYSCFG $10 + constant SYSCFG_EXTICR3 ( read-write )  \ external interrupt configuration register  3
SYSCFG $14 + constant SYSCFG_EXTICR4 ( read-write )  \ external interrupt configuration register  4
SYSCFG $20 + constant SYSCFG_CCCSR ( read-write )  \ compensation cell control/status  register
SYSCFG $24 + constant SYSCFG_CCVR ( read-only )  \ SYSCFG compensation cell value  register
SYSCFG $28 + constant SYSCFG_CCCR ( read-write )  \ SYSCFG compensation cell code  register
SYSCFG $124 + constant SYSCFG_PKGR ( read-only )  \ SYSCFG package register
SYSCFG $300 + constant SYSCFG_UR0 ( read-only )  \ SYSCFG user register 0
SYSCFG $308 + constant SYSCFG_UR2 ( read-write )  \ SYSCFG user register 2
SYSCFG $30C + constant SYSCFG_UR3 ( read-write )  \ SYSCFG user register 3
SYSCFG $310 + constant SYSCFG_UR4 ( read-only )  \ SYSCFG user register 4
SYSCFG $314 + constant SYSCFG_UR5 ( read-only )  \ SYSCFG user register 5
SYSCFG $318 + constant SYSCFG_UR6 ( read-only )  \ SYSCFG user register 6
SYSCFG $31C + constant SYSCFG_UR7 ( read-only )  \ SYSCFG user register 7
SYSCFG $320 + constant SYSCFG_UR8 ( read-only )  \ SYSCFG user register 8
SYSCFG $324 + constant SYSCFG_UR9 ( read-only )  \ SYSCFG user register 9
SYSCFG $328 + constant SYSCFG_UR10 ( read-only )  \ SYSCFG user register 10
SYSCFG $32C + constant SYSCFG_UR11 ( read-only )  \ SYSCFG user register 11
SYSCFG $330 + constant SYSCFG_UR12 ( read-only )  \ SYSCFG user register 12
SYSCFG $334 + constant SYSCFG_UR13 ( read-only )  \ SYSCFG user register 13
SYSCFG $338 + constant SYSCFG_UR14 ( read-write )  \ SYSCFG user register 14
SYSCFG $33C + constant SYSCFG_UR15 ( read-only )  \ SYSCFG user register 15
SYSCFG $340 + constant SYSCFG_UR16 ( read-only )  \ SYSCFG user register 16
SYSCFG $344 + constant SYSCFG_UR17 ( read-only )  \ SYSCFG user register 17
: SYSCFG_PMCR. cr ." SYSCFG_PMCR.  RW   $" SYSCFG_PMCR @ dup hex.  bin1. ;
: SYSCFG_EXTICR1. cr ." SYSCFG_EXTICR1.  RW   $" SYSCFG_EXTICR1 @ dup hex.  bin1. ;
: SYSCFG_EXTICR2. cr ." SYSCFG_EXTICR2.  RW   $" SYSCFG_EXTICR2 @ dup hex.  bin1. ;
: SYSCFG_EXTICR3. cr ." SYSCFG_EXTICR3.  RW   $" SYSCFG_EXTICR3 @ dup hex.  bin1. ;
: SYSCFG_EXTICR4. cr ." SYSCFG_EXTICR4.  RW   $" SYSCFG_EXTICR4 @ dup hex.  bin1. ;
: SYSCFG_CCCSR. cr ." SYSCFG_CCCSR.  RW   $" SYSCFG_CCCSR @ dup hex.  bin1. ;
: SYSCFG_CCVR. cr ." SYSCFG_CCVR.  RO   $" SYSCFG_CCVR @ dup hex.  bin1. ;
: SYSCFG_CCCR. cr ." SYSCFG_CCCR.  RW   $" SYSCFG_CCCR @ dup hex.  bin1. ;
: SYSCFG_PKGR. cr ." SYSCFG_PKGR.  RO   $" SYSCFG_PKGR @ dup hex.  bin1. ;
: SYSCFG_UR0. cr ." SYSCFG_UR0.  RO   $" SYSCFG_UR0 @ dup hex.  bin1. ;
: SYSCFG_UR2. cr ." SYSCFG_UR2.  RW   $" SYSCFG_UR2 @ dup hex.  bin1. ;
: SYSCFG_UR3. cr ." SYSCFG_UR3.  RW   $" SYSCFG_UR3 @ dup hex.  bin1. ;
: SYSCFG_UR4. cr ." SYSCFG_UR4.  RO   $" SYSCFG_UR4 @ dup hex.  bin1. ;
: SYSCFG_UR5. cr ." SYSCFG_UR5.  RO   $" SYSCFG_UR5 @ dup hex.  bin1. ;
: SYSCFG_UR6. cr ." SYSCFG_UR6.  RO   $" SYSCFG_UR6 @ dup hex.  bin1. ;
: SYSCFG_UR7. cr ." SYSCFG_UR7.  RO   $" SYSCFG_UR7 @ dup hex.  bin1. ;
: SYSCFG_UR8. cr ." SYSCFG_UR8.  RO   $" SYSCFG_UR8 @ dup hex.  bin1. ;
: SYSCFG_UR9. cr ." SYSCFG_UR9.  RO   $" SYSCFG_UR9 @ dup hex.  bin1. ;
: SYSCFG_UR10. cr ." SYSCFG_UR10.  RO   $" SYSCFG_UR10 @ dup hex.  bin1. ;
: SYSCFG_UR11. cr ." SYSCFG_UR11.  RO   $" SYSCFG_UR11 @ dup hex.  bin1. ;
: SYSCFG_UR12. cr ." SYSCFG_UR12.  RO   $" SYSCFG_UR12 @ dup hex.  bin1. ;
: SYSCFG_UR13. cr ." SYSCFG_UR13.  RO   $" SYSCFG_UR13 @ dup hex.  bin1. ;
: SYSCFG_UR14. cr ." SYSCFG_UR14.  RW   $" SYSCFG_UR14 @ dup hex.  bin1. ;
: SYSCFG_UR15. cr ." SYSCFG_UR15.  RO   $" SYSCFG_UR15 @ dup hex.  bin1. ;
: SYSCFG_UR16. cr ." SYSCFG_UR16.  RO   $" SYSCFG_UR16 @ dup hex.  bin1. ;
: SYSCFG_UR17. cr ." SYSCFG_UR17.  RO   $" SYSCFG_UR17 @ dup hex.  bin1. ;
: SYSCFG.
SYSCFG_PMCR.
SYSCFG_EXTICR1.
SYSCFG_EXTICR2.
SYSCFG_EXTICR3.
SYSCFG_EXTICR4.
SYSCFG_CCCSR.
SYSCFG_CCVR.
SYSCFG_CCCR.
SYSCFG_PKGR.
SYSCFG_UR0.
SYSCFG_UR2.
SYSCFG_UR3.
SYSCFG_UR4.
SYSCFG_UR5.
SYSCFG_UR6.
SYSCFG_UR7.
SYSCFG_UR8.
SYSCFG_UR9.
SYSCFG_UR10.
SYSCFG_UR11.
SYSCFG_UR12.
SYSCFG_UR13.
SYSCFG_UR14.
SYSCFG_UR15.
SYSCFG_UR16.
SYSCFG_UR17.
;

$58000000 constant EXTI ( External interrupt/event  controller ) 
EXTI $0 + constant EXTI_RTSR1 ( read-write )  \ EXTI rising trigger selection  register
EXTI $4 + constant EXTI_FTSR1 ( read-write )  \ EXTI falling trigger selection  register
EXTI $8 + constant EXTI_SWIER1 ( read-write )  \ EXTI software interrupt event  register
EXTI $C + constant EXTI_D3PMR1 ( read-write )  \ EXTI D3 pending mask register
EXTI $10 + constant EXTI_D3PCR1L ( read-write )  \ EXTI D3 pending clear selection register  low
EXTI $14 + constant EXTI_D3PCR1H ( read-write )  \ EXTI D3 pending clear selection register  high
EXTI $20 + constant EXTI_RTSR2 ( read-write )  \ EXTI rising trigger selection  register
EXTI $24 + constant EXTI_FTSR2 ( read-write )  \ EXTI falling trigger selection  register
EXTI $28 + constant EXTI_SWIER2 ( read-write )  \ EXTI software interrupt event  register
EXTI $2C + constant EXTI_D3PMR2 ( read-write )  \ EXTI D3 pending mask register
EXTI $30 + constant EXTI_D3PCR2L ( read-write )  \ EXTI D3 pending clear selection register  low
EXTI $34 + constant EXTI_D3PCR2H ( read-write )  \ EXTI D3 pending clear selection register  high
EXTI $40 + constant EXTI_RTSR3 ( read-write )  \ EXTI rising trigger selection  register
EXTI $44 + constant EXTI_FTSR3 ( read-write )  \ EXTI falling trigger selection  register
EXTI $48 + constant EXTI_SWIER3 ( read-write )  \ EXTI software interrupt event  register
EXTI $4C + constant EXTI_D3PMR3 ( read-write )  \ EXTI D3 pending mask register
EXTI $54 + constant EXTI_D3PCR3H ( read-write )  \ EXTI D3 pending clear selection register  high
EXTI $80 + constant EXTI_CPUIMR1 ( read-write )  \ EXTI interrupt mask register
EXTI $84 + constant EXTI_CPUEMR1 ( read-write )  \ EXTI event mask register
EXTI $88 + constant EXTI_CPUPR1 ( read-write )  \ EXTI pending register
EXTI $90 + constant EXTI_CPUIMR2 ( read-write )  \ EXTI interrupt mask register
EXTI $94 + constant EXTI_CPUEMR2 ( read-write )  \ EXTI event mask register
EXTI $98 + constant EXTI_CPUPR2 ( read-only )  \ EXTI pending register
EXTI $A0 + constant EXTI_CPUIMR3 ( read-only )  \ EXTI interrupt mask register
EXTI $A4 + constant EXTI_CPUEMR3 ( read-only )  \ EXTI event mask register
EXTI $A8 + constant EXTI_CPUPR3 ( read-only )  \ EXTI pending register
: EXTI_RTSR1. cr ." EXTI_RTSR1.  RW   $" EXTI_RTSR1 @ dup hex.  bin1. ;
: EXTI_FTSR1. cr ." EXTI_FTSR1.  RW   $" EXTI_FTSR1 @ dup hex.  bin1. ;
: EXTI_SWIER1. cr ." EXTI_SWIER1.  RW   $" EXTI_SWIER1 @ dup hex.  bin1. ;
: EXTI_D3PMR1. cr ." EXTI_D3PMR1.  RW   $" EXTI_D3PMR1 @ dup hex.  bin1. ;
: EXTI_D3PCR1L. cr ." EXTI_D3PCR1L.  RW   $" EXTI_D3PCR1L @ dup hex.  bin1. ;
: EXTI_D3PCR1H. cr ." EXTI_D3PCR1H.  RW   $" EXTI_D3PCR1H @ dup hex.  bin1. ;
: EXTI_RTSR2. cr ." EXTI_RTSR2.  RW   $" EXTI_RTSR2 @ dup hex.  bin1. ;
: EXTI_FTSR2. cr ." EXTI_FTSR2.  RW   $" EXTI_FTSR2 @ dup hex.  bin1. ;
: EXTI_SWIER2. cr ." EXTI_SWIER2.  RW   $" EXTI_SWIER2 @ dup hex.  bin1. ;
: EXTI_D3PMR2. cr ." EXTI_D3PMR2.  RW   $" EXTI_D3PMR2 @ dup hex.  bin1. ;
: EXTI_D3PCR2L. cr ." EXTI_D3PCR2L.  RW   $" EXTI_D3PCR2L @ dup hex.  bin1. ;
: EXTI_D3PCR2H. cr ." EXTI_D3PCR2H.  RW   $" EXTI_D3PCR2H @ dup hex.  bin1. ;
: EXTI_RTSR3. cr ." EXTI_RTSR3.  RW   $" EXTI_RTSR3 @ dup hex.  bin1. ;
: EXTI_FTSR3. cr ." EXTI_FTSR3.  RW   $" EXTI_FTSR3 @ dup hex.  bin1. ;
: EXTI_SWIER3. cr ." EXTI_SWIER3.  RW   $" EXTI_SWIER3 @ dup hex.  bin1. ;
: EXTI_D3PMR3. cr ." EXTI_D3PMR3.  RW   $" EXTI_D3PMR3 @ dup hex.  bin1. ;
: EXTI_D3PCR3H. cr ." EXTI_D3PCR3H.  RW   $" EXTI_D3PCR3H @ dup hex.  bin1. ;
: EXTI_CPUIMR1. cr ." EXTI_CPUIMR1.  RW   $" EXTI_CPUIMR1 @ dup hex.  bin1. ;
: EXTI_CPUEMR1. cr ." EXTI_CPUEMR1.  RW   $" EXTI_CPUEMR1 @ dup hex.  bin1. ;
: EXTI_CPUPR1. cr ." EXTI_CPUPR1.  RW   $" EXTI_CPUPR1 @ dup hex.  bin1. ;
: EXTI_CPUIMR2. cr ." EXTI_CPUIMR2.  RW   $" EXTI_CPUIMR2 @ dup hex.  bin1. ;
: EXTI_CPUEMR2. cr ." EXTI_CPUEMR2.  RW   $" EXTI_CPUEMR2 @ dup hex.  bin1. ;
: EXTI_CPUPR2. cr ." EXTI_CPUPR2.  RO   $" EXTI_CPUPR2 @ dup hex.  bin1. ;
: EXTI_CPUIMR3. cr ." EXTI_CPUIMR3.  RO   $" EXTI_CPUIMR3 @ dup hex.  bin1. ;
: EXTI_CPUEMR3. cr ." EXTI_CPUEMR3.  RO   $" EXTI_CPUEMR3 @ dup hex.  bin1. ;
: EXTI_CPUPR3. cr ." EXTI_CPUPR3.  RO   $" EXTI_CPUPR3 @ dup hex.  bin1. ;
: EXTI.
EXTI_RTSR1.
EXTI_FTSR1.
EXTI_SWIER1.
EXTI_D3PMR1.
EXTI_D3PCR1L.
EXTI_D3PCR1H.
EXTI_RTSR2.
EXTI_FTSR2.
EXTI_SWIER2.
EXTI_D3PMR2.
EXTI_D3PCR2L.
EXTI_D3PCR2H.
EXTI_RTSR3.
EXTI_FTSR3.
EXTI_SWIER3.
EXTI_D3PMR3.
EXTI_D3PCR3H.
EXTI_CPUIMR1.
EXTI_CPUEMR1.
EXTI_CPUPR1.
EXTI_CPUIMR2.
EXTI_CPUEMR2.
EXTI_CPUPR2.
EXTI_CPUIMR3.
EXTI_CPUEMR3.
EXTI_CPUPR3.
;

$52008000 constant DELAY_Block_SDMMC1 ( DELAY_Block_SDMMC1 ) 
DELAY_Block_SDMMC1 $0 + constant DELAY_Block_SDMMC1_CR ( read-write )  \ DLYB control register
DELAY_Block_SDMMC1 $4 + constant DELAY_Block_SDMMC1_CFGR ( read-write )  \ DLYB configuration register
: DELAY_Block_SDMMC1_CR. cr ." DELAY_Block_SDMMC1_CR.  RW   $" DELAY_Block_SDMMC1_CR @ dup hex.  bin1. ;
: DELAY_Block_SDMMC1_CFGR. cr ." DELAY_Block_SDMMC1_CFGR.  RW   $" DELAY_Block_SDMMC1_CFGR @ dup hex.  bin1. ;
: DELAY_Block_SDMMC1.
DELAY_Block_SDMMC1_CR.
DELAY_Block_SDMMC1_CFGR.
;

$52006000 constant DELAY_Block_QUADSPI ( DELAY_Block_SDMMC1 ) 
DELAY_Block_QUADSPI $0 + constant DELAY_Block_QUADSPI_CR ( read-write )  \ DLYB control register
DELAY_Block_QUADSPI $4 + constant DELAY_Block_QUADSPI_CFGR ( read-write )  \ DLYB configuration register
: DELAY_Block_QUADSPI_CR. cr ." DELAY_Block_QUADSPI_CR.  RW   $" DELAY_Block_QUADSPI_CR @ dup hex.  bin1. ;
: DELAY_Block_QUADSPI_CFGR. cr ." DELAY_Block_QUADSPI_CFGR.  RW   $" DELAY_Block_QUADSPI_CFGR @ dup hex.  bin1. ;
: DELAY_Block_QUADSPI.
DELAY_Block_QUADSPI_CR.
DELAY_Block_QUADSPI_CFGR.
;

$48022800 constant DELAY_Block_SDMMC2 ( DELAY_Block_SDMMC1 ) 
DELAY_Block_SDMMC2 $0 + constant DELAY_Block_SDMMC2_CR ( read-write )  \ DLYB control register
DELAY_Block_SDMMC2 $4 + constant DELAY_Block_SDMMC2_CFGR ( read-write )  \ DLYB configuration register
: DELAY_Block_SDMMC2_CR. cr ." DELAY_Block_SDMMC2_CR.  RW   $" DELAY_Block_SDMMC2_CR @ dup hex.  bin1. ;
: DELAY_Block_SDMMC2_CFGR. cr ." DELAY_Block_SDMMC2_CFGR.  RW   $" DELAY_Block_SDMMC2_CFGR @ dup hex.  bin1. ;
: DELAY_Block_SDMMC2.
DELAY_Block_SDMMC2_CR.
DELAY_Block_SDMMC2_CFGR.
;

$52002000 constant Flash ( Flash ) 
Flash $0 + constant Flash_ACR ( read-write )  \ Access control register
Flash $100 + constant Flash_ACR_ ( read-write )  \ Access control register
Flash $4 + constant Flash_KEYR1 ( read-write )  \ FLASH key register for bank 1
Flash $8 + constant Flash_OPTKEYR ( read-write )  \ FLASH option key register
Flash $108 + constant Flash_OPTKEYR_ ( read-write )  \ FLASH option key register
Flash $C + constant Flash_CR1 ( read-write )  \ FLASH control register for bank  1
Flash $10 + constant Flash_SR1 ( read-write )  \ FLASH status register for bank  1
Flash $14 + constant Flash_CCR1 ( read-write )  \ FLASH clear control register for bank  1
Flash $18 + constant Flash_OPTCR ( read-write )  \ FLASH option control register
Flash $118 + constant Flash_OPTCR_ ( read-write )  \ FLASH option control register
Flash $11C + constant Flash_OPTSR_CUR_ ( read-write )  \ FLASH option status register
Flash $1C + constant Flash_OPTSR_CUR ( read-write )  \ FLASH option status register
Flash $20 + constant Flash_OPTSR_PRG ( read-write )  \ FLASH option status register
Flash $120 + constant Flash_OPTSR_PRG_ ( read-write )  \ FLASH option status register
Flash $124 + constant Flash_OPTCCR_ ( write-only )  \ FLASH option clear control  register
Flash $24 + constant Flash_OPTCCR ( write-only )  \ FLASH option clear control  register
Flash $28 + constant Flash_PRAR_CUR1 ( read-only )  \ FLASH protection address for bank  1
Flash $2C + constant Flash_PRAR_PRG1 ( read-write )  \ FLASH protection address for bank  1
Flash $30 + constant Flash_SCAR_CUR1 ( read-write )  \ FLASH secure address for bank  1
Flash $34 + constant Flash_SCAR_PRG1 ( read-write )  \ FLASH secure address for bank  1
Flash $38 + constant Flash_WPSN_CUR1R ( read-only )  \ FLASH write sector protection for bank  1
Flash $3C + constant Flash_WPSN_PRG1R ( read-write )  \ FLASH write sector protection for bank  1
Flash $40 + constant Flash_BOOT_CURR ( read-only )  \ FLASH register with boot  address
Flash $44 + constant Flash_BOOT_PRGR ( read-only )  \ FLASH register with boot  address
Flash $50 + constant Flash_CRCCR1 ( read-write )  \ FLASH CRC control register for bank  1
Flash $54 + constant Flash_CRCSADD1R ( read-write )  \ FLASH CRC start address register for bank  1
Flash $58 + constant Flash_CRCEADD1R ( read-write )  \ FLASH CRC end address register for bank  1
Flash $5C + constant Flash_CRCDATAR ( read-write )  \ FLASH CRC data register
Flash $60 + constant Flash_ECC_FA1R ( read-only )  \ FLASH ECC fail address for bank  1
Flash $104 + constant Flash_KEYR2 ( read-only )  \ FLASH key register for bank 2
Flash $10C + constant Flash_CR2 ( read-write )  \ FLASH control register for bank  2
Flash $110 + constant Flash_SR2 ( read-write )  \ FLASH status register for bank  2
Flash $114 + constant Flash_CCR2 ( read-write )  \ FLASH clear control register for bank  2
Flash $128 + constant Flash_PRAR_CUR2 ( read-only )  \ FLASH protection address for bank  1
Flash $2C + constant Flash_PRAR_PRG2 ( read-write )  \ FLASH protection address for bank  2
Flash $130 + constant Flash_SCAR_CUR2 ( read-write )  \ FLASH secure address for bank  2
Flash $134 + constant Flash_SCAR_PRG2 ( read-write )  \ FLASH secure address for bank  2
Flash $138 + constant Flash_WPSN_CUR2R ( read-only )  \ FLASH write sector protection for bank  2
Flash $13C + constant Flash_WPSN_PRG2R ( read-write )  \ FLASH write sector protection for bank  2
Flash $150 + constant Flash_CRCCR2 ( read-write )  \ FLASH CRC control register for bank  1
Flash $154 + constant Flash_CRCSADD2R ( read-write )  \ FLASH CRC start address register for bank  2
Flash $158 + constant Flash_CRCEADD2R ( read-write )  \ FLASH CRC end address register for bank  2
Flash $160 + constant Flash_ECC_FA2R ( read-only )  \ FLASH ECC fail address for bank  2
: Flash_ACR. cr ." Flash_ACR.  RW   $" Flash_ACR @ dup hex.  bin1. ;
: Flash_ACR_. cr ." Flash_ACR_.  RW   $" Flash_ACR_ @ dup hex.  bin1. ;
: Flash_KEYR1. cr ." Flash_KEYR1.  RW   $" Flash_KEYR1 @ dup hex.  bin1. ;
: Flash_OPTKEYR. cr ." Flash_OPTKEYR.  RW   $" Flash_OPTKEYR @ dup hex.  bin1. ;
: Flash_OPTKEYR_. cr ." Flash_OPTKEYR_.  RW   $" Flash_OPTKEYR_ @ dup hex.  bin1. ;
: Flash_CR1. cr ." Flash_CR1.  RW   $" Flash_CR1 @ dup hex.  bin1. ;
: Flash_SR1. cr ." Flash_SR1.  RW   $" Flash_SR1 @ dup hex.  bin1. ;
: Flash_CCR1. cr ." Flash_CCR1.  RW   $" Flash_CCR1 @ dup hex.  bin1. ;
: Flash_OPTCR. cr ." Flash_OPTCR.  RW   $" Flash_OPTCR @ dup hex.  bin1. ;
: Flash_OPTCR_. cr ." Flash_OPTCR_.  RW   $" Flash_OPTCR_ @ dup hex.  bin1. ;
: Flash_OPTSR_CUR_. cr ." Flash_OPTSR_CUR_.  RW   $" Flash_OPTSR_CUR_ @ dup hex.  bin1. ;
: Flash_OPTSR_CUR. cr ." Flash_OPTSR_CUR.  RW   $" Flash_OPTSR_CUR @ dup hex.  bin1. ;
: Flash_OPTSR_PRG. cr ." Flash_OPTSR_PRG.  RW   $" Flash_OPTSR_PRG @ dup hex.  bin1. ;
: Flash_OPTSR_PRG_. cr ." Flash_OPTSR_PRG_.  RW   $" Flash_OPTSR_PRG_ @ dup hex.  bin1. ;
: Flash_OPTCCR_. cr ." Flash_OPTCCR_ " WRITEONLY ; 
: Flash_OPTCCR. cr ." Flash_OPTCCR " WRITEONLY ; 
: Flash_PRAR_CUR1. cr ." Flash_PRAR_CUR1.  RO   $" Flash_PRAR_CUR1 @ dup hex.  bin1. ;
: Flash_PRAR_PRG1. cr ." Flash_PRAR_PRG1.  RW   $" Flash_PRAR_PRG1 @ dup hex.  bin1. ;
: Flash_SCAR_CUR1. cr ." Flash_SCAR_CUR1.  RW   $" Flash_SCAR_CUR1 @ dup hex.  bin1. ;
: Flash_SCAR_PRG1. cr ." Flash_SCAR_PRG1.  RW   $" Flash_SCAR_PRG1 @ dup hex.  bin1. ;
: Flash_WPSN_CUR1R. cr ." Flash_WPSN_CUR1R.  RO   $" Flash_WPSN_CUR1R @ dup hex.  bin1. ;
: Flash_WPSN_PRG1R. cr ." Flash_WPSN_PRG1R.  RW   $" Flash_WPSN_PRG1R @ dup hex.  bin1. ;
: Flash_BOOT_CURR. cr ." Flash_BOOT_CURR.  RO   $" Flash_BOOT_CURR @ dup hex.  bin1. ;
: Flash_BOOT_PRGR. cr ." Flash_BOOT_PRGR.  RO   $" Flash_BOOT_PRGR @ dup hex.  bin1. ;
: Flash_CRCCR1. cr ." Flash_CRCCR1.  RW   $" Flash_CRCCR1 @ dup hex.  bin1. ;
: Flash_CRCSADD1R. cr ." Flash_CRCSADD1R.  RW   $" Flash_CRCSADD1R @ dup hex.  bin1. ;
: Flash_CRCEADD1R. cr ." Flash_CRCEADD1R.  RW   $" Flash_CRCEADD1R @ dup hex.  bin1. ;
: Flash_CRCDATAR. cr ." Flash_CRCDATAR.  RW   $" Flash_CRCDATAR @ dup hex.  bin1. ;
: Flash_ECC_FA1R. cr ." Flash_ECC_FA1R.  RO   $" Flash_ECC_FA1R @ dup hex.  bin1. ;
: Flash_KEYR2. cr ." Flash_KEYR2.  RO   $" Flash_KEYR2 @ dup hex.  bin1. ;
: Flash_CR2. cr ." Flash_CR2.  RW   $" Flash_CR2 @ dup hex.  bin1. ;
: Flash_SR2. cr ." Flash_SR2.  RW   $" Flash_SR2 @ dup hex.  bin1. ;
: Flash_CCR2. cr ." Flash_CCR2.  RW   $" Flash_CCR2 @ dup hex.  bin1. ;
: Flash_PRAR_CUR2. cr ." Flash_PRAR_CUR2.  RO   $" Flash_PRAR_CUR2 @ dup hex.  bin1. ;
: Flash_PRAR_PRG2. cr ." Flash_PRAR_PRG2.  RW   $" Flash_PRAR_PRG2 @ dup hex.  bin1. ;
: Flash_SCAR_CUR2. cr ." Flash_SCAR_CUR2.  RW   $" Flash_SCAR_CUR2 @ dup hex.  bin1. ;
: Flash_SCAR_PRG2. cr ." Flash_SCAR_PRG2.  RW   $" Flash_SCAR_PRG2 @ dup hex.  bin1. ;
: Flash_WPSN_CUR2R. cr ." Flash_WPSN_CUR2R.  RO   $" Flash_WPSN_CUR2R @ dup hex.  bin1. ;
: Flash_WPSN_PRG2R. cr ." Flash_WPSN_PRG2R.  RW   $" Flash_WPSN_PRG2R @ dup hex.  bin1. ;
: Flash_CRCCR2. cr ." Flash_CRCCR2.  RW   $" Flash_CRCCR2 @ dup hex.  bin1. ;
: Flash_CRCSADD2R. cr ." Flash_CRCSADD2R.  RW   $" Flash_CRCSADD2R @ dup hex.  bin1. ;
: Flash_CRCEADD2R. cr ." Flash_CRCEADD2R.  RW   $" Flash_CRCEADD2R @ dup hex.  bin1. ;
: Flash_ECC_FA2R. cr ." Flash_ECC_FA2R.  RO   $" Flash_ECC_FA2R @ dup hex.  bin1. ;
: Flash.
Flash_ACR.
Flash_ACR_.
Flash_KEYR1.
Flash_OPTKEYR.
Flash_OPTKEYR_.
Flash_CR1.
Flash_SR1.
Flash_CCR1.
Flash_OPTCR.
Flash_OPTCR_.
Flash_OPTSR_CUR_.
Flash_OPTSR_CUR.
Flash_OPTSR_PRG.
Flash_OPTSR_PRG_.
Flash_OPTCCR_.
Flash_OPTCCR.
Flash_PRAR_CUR1.
Flash_PRAR_PRG1.
Flash_SCAR_CUR1.
Flash_SCAR_PRG1.
Flash_WPSN_CUR1R.
Flash_WPSN_PRG1R.
Flash_BOOT_CURR.
Flash_BOOT_PRGR.
Flash_CRCCR1.
Flash_CRCSADD1R.
Flash_CRCEADD1R.
Flash_CRCDATAR.
Flash_ECC_FA1R.
Flash_KEYR2.
Flash_CR2.
Flash_SR2.
Flash_CCR2.
Flash_PRAR_CUR2.
Flash_PRAR_PRG2.
Flash_SCAR_CUR2.
Flash_SCAR_PRG2.
Flash_WPSN_CUR2R.
Flash_WPSN_PRG2R.
Flash_CRCCR2.
Flash_CRCSADD2R.
Flash_CRCEADD2R.
Flash_ECC_FA2R.
;

$51000000 constant AXI ( AXI interconnect registers ) 
AXI $1FD0 + constant AXI_AXI_PERIPH_ID_4 ( read-only )  \ AXI interconnect - peripheral ID4  register
AXI $1FE0 + constant AXI_AXI_PERIPH_ID_0 ( read-only )  \ AXI interconnect - peripheral ID0  register
AXI $1FE4 + constant AXI_AXI_PERIPH_ID_1 ( read-only )  \ AXI interconnect - peripheral ID1  register
AXI $1FE8 + constant AXI_AXI_PERIPH_ID_2 ( read-only )  \ AXI interconnect - peripheral ID2  register
AXI $1FEC + constant AXI_AXI_PERIPH_ID_3 ( read-only )  \ AXI interconnect - peripheral ID3  register
AXI $1FF0 + constant AXI_AXI_COMP_ID_0 ( read-only )  \ AXI interconnect - component ID0  register
AXI $1FF4 + constant AXI_AXI_COMP_ID_1 ( read-only )  \ AXI interconnect - component ID1  register
AXI $1FF8 + constant AXI_AXI_COMP_ID_2 ( read-only )  \ AXI interconnect - component ID2  register
AXI $1FFC + constant AXI_AXI_COMP_ID_3 ( read-only )  \ AXI interconnect - component ID3  register
AXI $2008 + constant AXI_AXI_TARG1_FN_MOD_ISS_BM ( read-write )  \ AXI interconnect - TARG x bus matrix issuing  functionality register
AXI $3008 + constant AXI_AXI_TARG2_FN_MOD_ISS_BM ( read-write )  \ AXI interconnect - TARG x bus matrix issuing  functionality register
AXI $4008 + constant AXI_AXI_TARG3_FN_MOD_ISS_BM ( read-write )  \ AXI interconnect - TARG x bus matrix issuing  functionality register
AXI $5008 + constant AXI_AXI_TARG4_FN_MOD_ISS_BM ( read-write )  \ AXI interconnect - TARG x bus matrix issuing  functionality register
AXI $6008 + constant AXI_AXI_TARG5_FN_MOD_ISS_BM ( read-write )  \ AXI interconnect - TARG x bus matrix issuing  functionality register
AXI $7008 + constant AXI_AXI_TARG6_FN_MOD_ISS_BM ( read-write )  \ AXI interconnect - TARG x bus matrix issuing  functionality register
AXI $800C + constant AXI_AXI_TARG7_FN_MOD_ISS_BM ( read-write )  \ AXI interconnect - TARG x bus matrix issuing  functionality register
AXI $2024 + constant AXI_AXI_TARG1_FN_MOD2 ( read-write )  \ AXI interconnect - TARG x bus matrix  functionality 2 register
AXI $3024 + constant AXI_AXI_TARG2_FN_MOD2 ( read-write )  \ AXI interconnect - TARG x bus matrix  functionality 2 register
AXI $8024 + constant AXI_AXI_TARG7_FN_MOD2 ( read-write )  \ AXI interconnect - TARG x bus matrix  functionality 2 register
AXI $202C + constant AXI_AXI_TARG1_FN_MOD_LB ( read-write )  \ AXI interconnect - TARG x long burst  functionality modification
AXI $302C + constant AXI_AXI_TARG2_FN_MOD_LB ( read-write )  \ AXI interconnect - TARG x long burst  functionality modification
AXI $2108 + constant AXI_AXI_TARG1_FN_MOD ( read-write )  \ AXI interconnect - TARG x long burst  functionality modification
AXI $3108 + constant AXI_AXI_TARG2_FN_MOD ( read-write )  \ AXI interconnect - TARG x long burst  functionality modification
AXI $8108 + constant AXI_AXI_TARG7_FN_MOD ( read-write )  \ AXI interconnect - TARG x long burst  functionality modification
AXI $42024 + constant AXI_AXI_INI1_FN_MOD2 ( read-write )  \ AXI interconnect - INI x functionality  modification 2 register
AXI $44024 + constant AXI_AXI_INI3_FN_MOD2 ( read-write )  \ AXI interconnect - INI x functionality  modification 2 register
AXI $42028 + constant AXI_AXI_INI1_FN_MOD_AHB ( read-write )  \ AXI interconnect - INI x AHB functionality  modification register
AXI $44028 + constant AXI_AXI_INI3_FN_MOD_AHB ( read-write )  \ AXI interconnect - INI x AHB functionality  modification register
AXI $42100 + constant AXI_AXI_INI1_READ_QOS ( read-write )  \ AXI interconnect - INI x read QoS  register
AXI $43100 + constant AXI_AXI_INI2_READ_QOS ( read-write )  \ AXI interconnect - INI x read QoS  register
AXI $44100 + constant AXI_AXI_INI3_READ_QOS ( read-write )  \ AXI interconnect - INI x read QoS  register
AXI $45100 + constant AXI_AXI_INI4_READ_QOS ( read-write )  \ AXI interconnect - INI x read QoS  register
AXI $46100 + constant AXI_AXI_INI5_READ_QOS ( read-write )  \ AXI interconnect - INI x read QoS  register
AXI $47100 + constant AXI_AXI_INI6_READ_QOS ( read-write )  \ AXI interconnect - INI x read QoS  register
AXI $42104 + constant AXI_AXI_INI1_WRITE_QOS ( read-write )  \ AXI interconnect - INI x write QoS  register
AXI $43104 + constant AXI_AXI_INI2_WRITE_QOS ( read-write )  \ AXI interconnect - INI x write QoS  register
AXI $44104 + constant AXI_AXI_INI3_WRITE_QOS ( read-write )  \ AXI interconnect - INI x write QoS  register
AXI $45104 + constant AXI_AXI_INI4_WRITE_QOS ( read-write )  \ AXI interconnect - INI x write QoS  register
AXI $46104 + constant AXI_AXI_INI5_WRITE_QOS ( read-write )  \ AXI interconnect - INI x write QoS  register
AXI $47104 + constant AXI_AXI_INI6_WRITE_QOS ( read-write )  \ AXI interconnect - INI x write QoS  register
AXI $42108 + constant AXI_AXI_INI1_FN_MOD ( read-write )  \ AXI interconnect - INI x issuing  functionality modification register
AXI $43108 + constant AXI_AXI_INI2_FN_MOD ( read-write )  \ AXI interconnect - INI x issuing  functionality modification register
AXI $44108 + constant AXI_AXI_INI3_FN_MOD ( read-write )  \ AXI interconnect - INI x issuing  functionality modification register
AXI $45108 + constant AXI_AXI_INI4_FN_MOD ( read-write )  \ AXI interconnect - INI x issuing  functionality modification register
AXI $46108 + constant AXI_AXI_INI5_FN_MOD ( read-write )  \ AXI interconnect - INI x issuing  functionality modification register
AXI $47108 + constant AXI_AXI_INI6_FN_MOD ( read-write )  \ AXI interconnect - INI x issuing  functionality modification register
: AXI_AXI_PERIPH_ID_4. cr ." AXI_AXI_PERIPH_ID_4.  RO   $" AXI_AXI_PERIPH_ID_4 @ dup hex.  bin1. ;
: AXI_AXI_PERIPH_ID_0. cr ." AXI_AXI_PERIPH_ID_0.  RO   $" AXI_AXI_PERIPH_ID_0 @ dup hex.  bin1. ;
: AXI_AXI_PERIPH_ID_1. cr ." AXI_AXI_PERIPH_ID_1.  RO   $" AXI_AXI_PERIPH_ID_1 @ dup hex.  bin1. ;
: AXI_AXI_PERIPH_ID_2. cr ." AXI_AXI_PERIPH_ID_2.  RO   $" AXI_AXI_PERIPH_ID_2 @ dup hex.  bin1. ;
: AXI_AXI_PERIPH_ID_3. cr ." AXI_AXI_PERIPH_ID_3.  RO   $" AXI_AXI_PERIPH_ID_3 @ dup hex.  bin1. ;
: AXI_AXI_COMP_ID_0. cr ." AXI_AXI_COMP_ID_0.  RO   $" AXI_AXI_COMP_ID_0 @ dup hex.  bin1. ;
: AXI_AXI_COMP_ID_1. cr ." AXI_AXI_COMP_ID_1.  RO   $" AXI_AXI_COMP_ID_1 @ dup hex.  bin1. ;
: AXI_AXI_COMP_ID_2. cr ." AXI_AXI_COMP_ID_2.  RO   $" AXI_AXI_COMP_ID_2 @ dup hex.  bin1. ;
: AXI_AXI_COMP_ID_3. cr ." AXI_AXI_COMP_ID_3.  RO   $" AXI_AXI_COMP_ID_3 @ dup hex.  bin1. ;
: AXI_AXI_TARG1_FN_MOD_ISS_BM. cr ." AXI_AXI_TARG1_FN_MOD_ISS_BM.  RW   $" AXI_AXI_TARG1_FN_MOD_ISS_BM @ dup hex.  bin1. ;
: AXI_AXI_TARG2_FN_MOD_ISS_BM. cr ." AXI_AXI_TARG2_FN_MOD_ISS_BM.  RW   $" AXI_AXI_TARG2_FN_MOD_ISS_BM @ dup hex.  bin1. ;
: AXI_AXI_TARG3_FN_MOD_ISS_BM. cr ." AXI_AXI_TARG3_FN_MOD_ISS_BM.  RW   $" AXI_AXI_TARG3_FN_MOD_ISS_BM @ dup hex.  bin1. ;
: AXI_AXI_TARG4_FN_MOD_ISS_BM. cr ." AXI_AXI_TARG4_FN_MOD_ISS_BM.  RW   $" AXI_AXI_TARG4_FN_MOD_ISS_BM @ dup hex.  bin1. ;
: AXI_AXI_TARG5_FN_MOD_ISS_BM. cr ." AXI_AXI_TARG5_FN_MOD_ISS_BM.  RW   $" AXI_AXI_TARG5_FN_MOD_ISS_BM @ dup hex.  bin1. ;
: AXI_AXI_TARG6_FN_MOD_ISS_BM. cr ." AXI_AXI_TARG6_FN_MOD_ISS_BM.  RW   $" AXI_AXI_TARG6_FN_MOD_ISS_BM @ dup hex.  bin1. ;
: AXI_AXI_TARG7_FN_MOD_ISS_BM. cr ." AXI_AXI_TARG7_FN_MOD_ISS_BM.  RW   $" AXI_AXI_TARG7_FN_MOD_ISS_BM @ dup hex.  bin1. ;
: AXI_AXI_TARG1_FN_MOD2. cr ." AXI_AXI_TARG1_FN_MOD2.  RW   $" AXI_AXI_TARG1_FN_MOD2 @ dup hex.  bin1. ;
: AXI_AXI_TARG2_FN_MOD2. cr ." AXI_AXI_TARG2_FN_MOD2.  RW   $" AXI_AXI_TARG2_FN_MOD2 @ dup hex.  bin1. ;
: AXI_AXI_TARG7_FN_MOD2. cr ." AXI_AXI_TARG7_FN_MOD2.  RW   $" AXI_AXI_TARG7_FN_MOD2 @ dup hex.  bin1. ;
: AXI_AXI_TARG1_FN_MOD_LB. cr ." AXI_AXI_TARG1_FN_MOD_LB.  RW   $" AXI_AXI_TARG1_FN_MOD_LB @ dup hex.  bin1. ;
: AXI_AXI_TARG2_FN_MOD_LB. cr ." AXI_AXI_TARG2_FN_MOD_LB.  RW   $" AXI_AXI_TARG2_FN_MOD_LB @ dup hex.  bin1. ;
: AXI_AXI_TARG1_FN_MOD. cr ." AXI_AXI_TARG1_FN_MOD.  RW   $" AXI_AXI_TARG1_FN_MOD @ dup hex.  bin1. ;
: AXI_AXI_TARG2_FN_MOD. cr ." AXI_AXI_TARG2_FN_MOD.  RW   $" AXI_AXI_TARG2_FN_MOD @ dup hex.  bin1. ;
: AXI_AXI_TARG7_FN_MOD. cr ." AXI_AXI_TARG7_FN_MOD.  RW   $" AXI_AXI_TARG7_FN_MOD @ dup hex.  bin1. ;
: AXI_AXI_INI1_FN_MOD2. cr ." AXI_AXI_INI1_FN_MOD2.  RW   $" AXI_AXI_INI1_FN_MOD2 @ dup hex.  bin1. ;
: AXI_AXI_INI3_FN_MOD2. cr ." AXI_AXI_INI3_FN_MOD2.  RW   $" AXI_AXI_INI3_FN_MOD2 @ dup hex.  bin1. ;
: AXI_AXI_INI1_FN_MOD_AHB. cr ." AXI_AXI_INI1_FN_MOD_AHB.  RW   $" AXI_AXI_INI1_FN_MOD_AHB @ dup hex.  bin1. ;
: AXI_AXI_INI3_FN_MOD_AHB. cr ." AXI_AXI_INI3_FN_MOD_AHB.  RW   $" AXI_AXI_INI3_FN_MOD_AHB @ dup hex.  bin1. ;
: AXI_AXI_INI1_READ_QOS. cr ." AXI_AXI_INI1_READ_QOS.  RW   $" AXI_AXI_INI1_READ_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI2_READ_QOS. cr ." AXI_AXI_INI2_READ_QOS.  RW   $" AXI_AXI_INI2_READ_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI3_READ_QOS. cr ." AXI_AXI_INI3_READ_QOS.  RW   $" AXI_AXI_INI3_READ_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI4_READ_QOS. cr ." AXI_AXI_INI4_READ_QOS.  RW   $" AXI_AXI_INI4_READ_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI5_READ_QOS. cr ." AXI_AXI_INI5_READ_QOS.  RW   $" AXI_AXI_INI5_READ_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI6_READ_QOS. cr ." AXI_AXI_INI6_READ_QOS.  RW   $" AXI_AXI_INI6_READ_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI1_WRITE_QOS. cr ." AXI_AXI_INI1_WRITE_QOS.  RW   $" AXI_AXI_INI1_WRITE_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI2_WRITE_QOS. cr ." AXI_AXI_INI2_WRITE_QOS.  RW   $" AXI_AXI_INI2_WRITE_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI3_WRITE_QOS. cr ." AXI_AXI_INI3_WRITE_QOS.  RW   $" AXI_AXI_INI3_WRITE_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI4_WRITE_QOS. cr ." AXI_AXI_INI4_WRITE_QOS.  RW   $" AXI_AXI_INI4_WRITE_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI5_WRITE_QOS. cr ." AXI_AXI_INI5_WRITE_QOS.  RW   $" AXI_AXI_INI5_WRITE_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI6_WRITE_QOS. cr ." AXI_AXI_INI6_WRITE_QOS.  RW   $" AXI_AXI_INI6_WRITE_QOS @ dup hex.  bin1. ;
: AXI_AXI_INI1_FN_MOD. cr ." AXI_AXI_INI1_FN_MOD.  RW   $" AXI_AXI_INI1_FN_MOD @ dup hex.  bin1. ;
: AXI_AXI_INI2_FN_MOD. cr ." AXI_AXI_INI2_FN_MOD.  RW   $" AXI_AXI_INI2_FN_MOD @ dup hex.  bin1. ;
: AXI_AXI_INI3_FN_MOD. cr ." AXI_AXI_INI3_FN_MOD.  RW   $" AXI_AXI_INI3_FN_MOD @ dup hex.  bin1. ;
: AXI_AXI_INI4_FN_MOD. cr ." AXI_AXI_INI4_FN_MOD.  RW   $" AXI_AXI_INI4_FN_MOD @ dup hex.  bin1. ;
: AXI_AXI_INI5_FN_MOD. cr ." AXI_AXI_INI5_FN_MOD.  RW   $" AXI_AXI_INI5_FN_MOD @ dup hex.  bin1. ;
: AXI_AXI_INI6_FN_MOD. cr ." AXI_AXI_INI6_FN_MOD.  RW   $" AXI_AXI_INI6_FN_MOD @ dup hex.  bin1. ;
: AXI.
AXI_AXI_PERIPH_ID_4.
AXI_AXI_PERIPH_ID_0.
AXI_AXI_PERIPH_ID_1.
AXI_AXI_PERIPH_ID_2.
AXI_AXI_PERIPH_ID_3.
AXI_AXI_COMP_ID_0.
AXI_AXI_COMP_ID_1.
AXI_AXI_COMP_ID_2.
AXI_AXI_COMP_ID_3.
AXI_AXI_TARG1_FN_MOD_ISS_BM.
AXI_AXI_TARG2_FN_MOD_ISS_BM.
AXI_AXI_TARG3_FN_MOD_ISS_BM.
AXI_AXI_TARG4_FN_MOD_ISS_BM.
AXI_AXI_TARG5_FN_MOD_ISS_BM.
AXI_AXI_TARG6_FN_MOD_ISS_BM.
AXI_AXI_TARG7_FN_MOD_ISS_BM.
AXI_AXI_TARG1_FN_MOD2.
AXI_AXI_TARG2_FN_MOD2.
AXI_AXI_TARG7_FN_MOD2.
AXI_AXI_TARG1_FN_MOD_LB.
AXI_AXI_TARG2_FN_MOD_LB.
AXI_AXI_TARG1_FN_MOD.
AXI_AXI_TARG2_FN_MOD.
AXI_AXI_TARG7_FN_MOD.
AXI_AXI_INI1_FN_MOD2.
AXI_AXI_INI3_FN_MOD2.
AXI_AXI_INI1_FN_MOD_AHB.
AXI_AXI_INI3_FN_MOD_AHB.
AXI_AXI_INI1_READ_QOS.
AXI_AXI_INI2_READ_QOS.
AXI_AXI_INI3_READ_QOS.
AXI_AXI_INI4_READ_QOS.
AXI_AXI_INI5_READ_QOS.
AXI_AXI_INI6_READ_QOS.
AXI_AXI_INI1_WRITE_QOS.
AXI_AXI_INI2_WRITE_QOS.
AXI_AXI_INI3_WRITE_QOS.
AXI_AXI_INI4_WRITE_QOS.
AXI_AXI_INI5_WRITE_QOS.
AXI_AXI_INI6_WRITE_QOS.
AXI_AXI_INI1_FN_MOD.
AXI_AXI_INI2_FN_MOD.
AXI_AXI_INI3_FN_MOD.
AXI_AXI_INI4_FN_MOD.
AXI_AXI_INI5_FN_MOD.
AXI_AXI_INI6_FN_MOD.
;

$48020000 constant DCMI ( Digital camera interface ) 
DCMI $0 + constant DCMI_CR ( read-write )  \ control register 1
DCMI $4 + constant DCMI_SR ( read-only )  \ status register
DCMI $8 + constant DCMI_RIS ( read-only )  \ raw interrupt status register
DCMI $C + constant DCMI_IER ( read-write )  \ interrupt enable register
DCMI $10 + constant DCMI_MIS ( read-only )  \ masked interrupt status  register
DCMI $14 + constant DCMI_ICR ( write-only )  \ interrupt clear register
DCMI $18 + constant DCMI_ESCR ( read-write )  \ embedded synchronization code  register
DCMI $1C + constant DCMI_ESUR ( read-write )  \ embedded synchronization unmask  register
DCMI $20 + constant DCMI_CWSTRT ( read-write )  \ crop window start
DCMI $24 + constant DCMI_CWSIZE ( read-write )  \ crop window size
DCMI $28 + constant DCMI_DR ( read-only )  \ data register
: DCMI_CR. cr ." DCMI_CR.  RW   $" DCMI_CR @ dup hex.  bin1. ;
: DCMI_SR. cr ." DCMI_SR.  RO   $" DCMI_SR @ dup hex.  bin1. ;
: DCMI_RIS. cr ." DCMI_RIS.  RO   $" DCMI_RIS @ dup hex.  bin1. ;
: DCMI_IER. cr ." DCMI_IER.  RW   $" DCMI_IER @ dup hex.  bin1. ;
: DCMI_MIS. cr ." DCMI_MIS.  RO   $" DCMI_MIS @ dup hex.  bin1. ;
: DCMI_ICR. cr ." DCMI_ICR " WRITEONLY ; 
: DCMI_ESCR. cr ." DCMI_ESCR.  RW   $" DCMI_ESCR @ dup hex.  bin1. ;
: DCMI_ESUR. cr ." DCMI_ESUR.  RW   $" DCMI_ESUR @ dup hex.  bin1. ;
: DCMI_CWSTRT. cr ." DCMI_CWSTRT.  RW   $" DCMI_CWSTRT @ dup hex.  bin1. ;
: DCMI_CWSIZE. cr ." DCMI_CWSIZE.  RW   $" DCMI_CWSIZE @ dup hex.  bin1. ;
: DCMI_DR. cr ." DCMI_DR.  RO   $" DCMI_DR @ dup hex.  bin1. ;
: DCMI.
DCMI_CR.
DCMI_SR.
DCMI_RIS.
DCMI_IER.
DCMI_MIS.
DCMI_ICR.
DCMI_ESCR.
DCMI_ESUR.
DCMI_CWSTRT.
DCMI_CWSIZE.
DCMI_DR.
;

$40020000 constant DMA1 ( DMA controller ) 
DMA1 $0 + constant DMA1_LISR ( read-only )  \ low interrupt status register
DMA1 $4 + constant DMA1_HISR ( read-only )  \ high interrupt status register
DMA1 $8 + constant DMA1_LIFCR ( read-write )  \ low interrupt flag clear  register
DMA1 $C + constant DMA1_HIFCR ( read-write )  \ high interrupt flag clear  register
DMA1 $10 + constant DMA1_S0CR ( read-write )  \ stream x configuration  register
DMA1 $14 + constant DMA1_S0NDTR ( read-write )  \ stream x number of data  register
DMA1 $18 + constant DMA1_S0PAR ( read-write )  \ stream x peripheral address  register
DMA1 $1C + constant DMA1_S0M0AR ( read-write )  \ stream x memory 0 address  register
DMA1 $20 + constant DMA1_S0M1AR ( read-write )  \ stream x memory 1 address  register
DMA1 $24 + constant DMA1_S0FCR (  )  \ stream x FIFO control register
DMA1 $28 + constant DMA1_S1CR ( read-write )  \ stream x configuration  register
DMA1 $2C + constant DMA1_S1NDTR ( read-write )  \ stream x number of data  register
DMA1 $30 + constant DMA1_S1PAR ( read-write )  \ stream x peripheral address  register
DMA1 $34 + constant DMA1_S1M0AR ( read-write )  \ stream x memory 0 address  register
DMA1 $38 + constant DMA1_S1M1AR ( read-write )  \ stream x memory 1 address  register
DMA1 $3C + constant DMA1_S1FCR (  )  \ stream x FIFO control register
DMA1 $40 + constant DMA1_S2CR ( read-write )  \ stream x configuration  register
DMA1 $44 + constant DMA1_S2NDTR ( read-write )  \ stream x number of data  register
DMA1 $48 + constant DMA1_S2PAR ( read-write )  \ stream x peripheral address  register
DMA1 $4C + constant DMA1_S2M0AR ( read-write )  \ stream x memory 0 address  register
DMA1 $50 + constant DMA1_S2M1AR ( read-write )  \ stream x memory 1 address  register
DMA1 $54 + constant DMA1_S2FCR (  )  \ stream x FIFO control register
DMA1 $58 + constant DMA1_S3CR ( read-write )  \ stream x configuration  register
DMA1 $5C + constant DMA1_S3NDTR ( read-write )  \ stream x number of data  register
DMA1 $60 + constant DMA1_S3PAR ( read-write )  \ stream x peripheral address  register
DMA1 $64 + constant DMA1_S3M0AR ( read-write )  \ stream x memory 0 address  register
DMA1 $68 + constant DMA1_S3M1AR ( read-write )  \ stream x memory 1 address  register
DMA1 $6C + constant DMA1_S3FCR (  )  \ stream x FIFO control register
DMA1 $70 + constant DMA1_S4CR ( read-write )  \ stream x configuration  register
DMA1 $74 + constant DMA1_S4NDTR ( read-write )  \ stream x number of data  register
DMA1 $78 + constant DMA1_S4PAR ( read-write )  \ stream x peripheral address  register
DMA1 $7C + constant DMA1_S4M0AR ( read-write )  \ stream x memory 0 address  register
DMA1 $80 + constant DMA1_S4M1AR ( read-write )  \ stream x memory 1 address  register
DMA1 $84 + constant DMA1_S4FCR (  )  \ stream x FIFO control register
DMA1 $88 + constant DMA1_S5CR ( read-write )  \ stream x configuration  register
DMA1 $8C + constant DMA1_S5NDTR ( read-write )  \ stream x number of data  register
DMA1 $90 + constant DMA1_S5PAR ( read-write )  \ stream x peripheral address  register
DMA1 $94 + constant DMA1_S5M0AR ( read-write )  \ stream x memory 0 address  register
DMA1 $98 + constant DMA1_S5M1AR ( read-write )  \ stream x memory 1 address  register
DMA1 $9C + constant DMA1_S5FCR (  )  \ stream x FIFO control register
DMA1 $A0 + constant DMA1_S6CR ( read-write )  \ stream x configuration  register
DMA1 $A4 + constant DMA1_S6NDTR ( read-write )  \ stream x number of data  register
DMA1 $A8 + constant DMA1_S6PAR ( read-write )  \ stream x peripheral address  register
DMA1 $AC + constant DMA1_S6M0AR ( read-write )  \ stream x memory 0 address  register
DMA1 $B0 + constant DMA1_S6M1AR ( read-write )  \ stream x memory 1 address  register
DMA1 $B4 + constant DMA1_S6FCR (  )  \ stream x FIFO control register
DMA1 $B8 + constant DMA1_S7CR ( read-write )  \ stream x configuration  register
DMA1 $BC + constant DMA1_S7NDTR ( read-write )  \ stream x number of data  register
DMA1 $C0 + constant DMA1_S7PAR ( read-write )  \ stream x peripheral address  register
DMA1 $C4 + constant DMA1_S7M0AR ( read-write )  \ stream x memory 0 address  register
DMA1 $C8 + constant DMA1_S7M1AR ( read-write )  \ stream x memory 1 address  register
DMA1 $CC + constant DMA1_S7FCR (  )  \ stream x FIFO control register
: DMA1_LISR. cr ." DMA1_LISR.  RO   $" DMA1_LISR @ dup hex.  bin1. ;
: DMA1_HISR. cr ." DMA1_HISR.  RO   $" DMA1_HISR @ dup hex.  bin1. ;
: DMA1_LIFCR. cr ." DMA1_LIFCR.  RW   $" DMA1_LIFCR @ dup hex.  bin1. ;
: DMA1_HIFCR. cr ." DMA1_HIFCR.  RW   $" DMA1_HIFCR @ dup hex.  bin1. ;
: DMA1_S0CR. cr ." DMA1_S0CR.  RW   $" DMA1_S0CR @ dup hex.  bin1. ;
: DMA1_S0NDTR. cr ." DMA1_S0NDTR.  RW   $" DMA1_S0NDTR @ dup hex.  bin1. ;
: DMA1_S0PAR. cr ." DMA1_S0PAR.  RW   $" DMA1_S0PAR @ dup hex.  bin1. ;
: DMA1_S0M0AR. cr ." DMA1_S0M0AR.  RW   $" DMA1_S0M0AR @ dup hex.  bin1. ;
: DMA1_S0M1AR. cr ." DMA1_S0M1AR.  RW   $" DMA1_S0M1AR @ dup hex.  bin1. ;
: DMA1_S0FCR. cr ." DMA1_S0FCR.   $" DMA1_S0FCR @ dup hex.  bin1. ;
: DMA1_S1CR. cr ." DMA1_S1CR.  RW   $" DMA1_S1CR @ dup hex.  bin1. ;
: DMA1_S1NDTR. cr ." DMA1_S1NDTR.  RW   $" DMA1_S1NDTR @ dup hex.  bin1. ;
: DMA1_S1PAR. cr ." DMA1_S1PAR.  RW   $" DMA1_S1PAR @ dup hex.  bin1. ;
: DMA1_S1M0AR. cr ." DMA1_S1M0AR.  RW   $" DMA1_S1M0AR @ dup hex.  bin1. ;
: DMA1_S1M1AR. cr ." DMA1_S1M1AR.  RW   $" DMA1_S1M1AR @ dup hex.  bin1. ;
: DMA1_S1FCR. cr ." DMA1_S1FCR.   $" DMA1_S1FCR @ dup hex.  bin1. ;
: DMA1_S2CR. cr ." DMA1_S2CR.  RW   $" DMA1_S2CR @ dup hex.  bin1. ;
: DMA1_S2NDTR. cr ." DMA1_S2NDTR.  RW   $" DMA1_S2NDTR @ dup hex.  bin1. ;
: DMA1_S2PAR. cr ." DMA1_S2PAR.  RW   $" DMA1_S2PAR @ dup hex.  bin1. ;
: DMA1_S2M0AR. cr ." DMA1_S2M0AR.  RW   $" DMA1_S2M0AR @ dup hex.  bin1. ;
: DMA1_S2M1AR. cr ." DMA1_S2M1AR.  RW   $" DMA1_S2M1AR @ dup hex.  bin1. ;
: DMA1_S2FCR. cr ." DMA1_S2FCR.   $" DMA1_S2FCR @ dup hex.  bin1. ;
: DMA1_S3CR. cr ." DMA1_S3CR.  RW   $" DMA1_S3CR @ dup hex.  bin1. ;
: DMA1_S3NDTR. cr ." DMA1_S3NDTR.  RW   $" DMA1_S3NDTR @ dup hex.  bin1. ;
: DMA1_S3PAR. cr ." DMA1_S3PAR.  RW   $" DMA1_S3PAR @ dup hex.  bin1. ;
: DMA1_S3M0AR. cr ." DMA1_S3M0AR.  RW   $" DMA1_S3M0AR @ dup hex.  bin1. ;
: DMA1_S3M1AR. cr ." DMA1_S3M1AR.  RW   $" DMA1_S3M1AR @ dup hex.  bin1. ;
: DMA1_S3FCR. cr ." DMA1_S3FCR.   $" DMA1_S3FCR @ dup hex.  bin1. ;
: DMA1_S4CR. cr ." DMA1_S4CR.  RW   $" DMA1_S4CR @ dup hex.  bin1. ;
: DMA1_S4NDTR. cr ." DMA1_S4NDTR.  RW   $" DMA1_S4NDTR @ dup hex.  bin1. ;
: DMA1_S4PAR. cr ." DMA1_S4PAR.  RW   $" DMA1_S4PAR @ dup hex.  bin1. ;
: DMA1_S4M0AR. cr ." DMA1_S4M0AR.  RW   $" DMA1_S4M0AR @ dup hex.  bin1. ;
: DMA1_S4M1AR. cr ." DMA1_S4M1AR.  RW   $" DMA1_S4M1AR @ dup hex.  bin1. ;
: DMA1_S4FCR. cr ." DMA1_S4FCR.   $" DMA1_S4FCR @ dup hex.  bin1. ;
: DMA1_S5CR. cr ." DMA1_S5CR.  RW   $" DMA1_S5CR @ dup hex.  bin1. ;
: DMA1_S5NDTR. cr ." DMA1_S5NDTR.  RW   $" DMA1_S5NDTR @ dup hex.  bin1. ;
: DMA1_S5PAR. cr ." DMA1_S5PAR.  RW   $" DMA1_S5PAR @ dup hex.  bin1. ;
: DMA1_S5M0AR. cr ." DMA1_S5M0AR.  RW   $" DMA1_S5M0AR @ dup hex.  bin1. ;
: DMA1_S5M1AR. cr ." DMA1_S5M1AR.  RW   $" DMA1_S5M1AR @ dup hex.  bin1. ;
: DMA1_S5FCR. cr ." DMA1_S5FCR.   $" DMA1_S5FCR @ dup hex.  bin1. ;
: DMA1_S6CR. cr ." DMA1_S6CR.  RW   $" DMA1_S6CR @ dup hex.  bin1. ;
: DMA1_S6NDTR. cr ." DMA1_S6NDTR.  RW   $" DMA1_S6NDTR @ dup hex.  bin1. ;
: DMA1_S6PAR. cr ." DMA1_S6PAR.  RW   $" DMA1_S6PAR @ dup hex.  bin1. ;
: DMA1_S6M0AR. cr ." DMA1_S6M0AR.  RW   $" DMA1_S6M0AR @ dup hex.  bin1. ;
: DMA1_S6M1AR. cr ." DMA1_S6M1AR.  RW   $" DMA1_S6M1AR @ dup hex.  bin1. ;
: DMA1_S6FCR. cr ." DMA1_S6FCR.   $" DMA1_S6FCR @ dup hex.  bin1. ;
: DMA1_S7CR. cr ." DMA1_S7CR.  RW   $" DMA1_S7CR @ dup hex.  bin1. ;
: DMA1_S7NDTR. cr ." DMA1_S7NDTR.  RW   $" DMA1_S7NDTR @ dup hex.  bin1. ;
: DMA1_S7PAR. cr ." DMA1_S7PAR.  RW   $" DMA1_S7PAR @ dup hex.  bin1. ;
: DMA1_S7M0AR. cr ." DMA1_S7M0AR.  RW   $" DMA1_S7M0AR @ dup hex.  bin1. ;
: DMA1_S7M1AR. cr ." DMA1_S7M1AR.  RW   $" DMA1_S7M1AR @ dup hex.  bin1. ;
: DMA1_S7FCR. cr ." DMA1_S7FCR.   $" DMA1_S7FCR @ dup hex.  bin1. ;
: DMA1.
DMA1_LISR.
DMA1_HISR.
DMA1_LIFCR.
DMA1_HIFCR.
DMA1_S0CR.
DMA1_S0NDTR.
DMA1_S0PAR.
DMA1_S0M0AR.
DMA1_S0M1AR.
DMA1_S0FCR.
DMA1_S1CR.
DMA1_S1NDTR.
DMA1_S1PAR.
DMA1_S1M0AR.
DMA1_S1M1AR.
DMA1_S1FCR.
DMA1_S2CR.
DMA1_S2NDTR.
DMA1_S2PAR.
DMA1_S2M0AR.
DMA1_S2M1AR.
DMA1_S2FCR.
DMA1_S3CR.
DMA1_S3NDTR.
DMA1_S3PAR.
DMA1_S3M0AR.
DMA1_S3M1AR.
DMA1_S3FCR.
DMA1_S4CR.
DMA1_S4NDTR.
DMA1_S4PAR.
DMA1_S4M0AR.
DMA1_S4M1AR.
DMA1_S4FCR.
DMA1_S5CR.
DMA1_S5NDTR.
DMA1_S5PAR.
DMA1_S5M0AR.
DMA1_S5M1AR.
DMA1_S5FCR.
DMA1_S6CR.
DMA1_S6NDTR.
DMA1_S6PAR.
DMA1_S6M0AR.
DMA1_S6M1AR.
DMA1_S6FCR.
DMA1_S7CR.
DMA1_S7NDTR.
DMA1_S7PAR.
DMA1_S7M0AR.
DMA1_S7M1AR.
DMA1_S7FCR.
;

$40020400 constant DMA2 ( DMA controller ) 
DMA2 $0 + constant DMA2_LISR ( read-only )  \ low interrupt status register
DMA2 $4 + constant DMA2_HISR ( read-only )  \ high interrupt status register
DMA2 $8 + constant DMA2_LIFCR ( read-write )  \ low interrupt flag clear  register
DMA2 $C + constant DMA2_HIFCR ( read-write )  \ high interrupt flag clear  register
DMA2 $10 + constant DMA2_S0CR ( read-write )  \ stream x configuration  register
DMA2 $14 + constant DMA2_S0NDTR ( read-write )  \ stream x number of data  register
DMA2 $18 + constant DMA2_S0PAR ( read-write )  \ stream x peripheral address  register
DMA2 $1C + constant DMA2_S0M0AR ( read-write )  \ stream x memory 0 address  register
DMA2 $20 + constant DMA2_S0M1AR ( read-write )  \ stream x memory 1 address  register
DMA2 $24 + constant DMA2_S0FCR (  )  \ stream x FIFO control register
DMA2 $28 + constant DMA2_S1CR ( read-write )  \ stream x configuration  register
DMA2 $2C + constant DMA2_S1NDTR ( read-write )  \ stream x number of data  register
DMA2 $30 + constant DMA2_S1PAR ( read-write )  \ stream x peripheral address  register
DMA2 $34 + constant DMA2_S1M0AR ( read-write )  \ stream x memory 0 address  register
DMA2 $38 + constant DMA2_S1M1AR ( read-write )  \ stream x memory 1 address  register
DMA2 $3C + constant DMA2_S1FCR (  )  \ stream x FIFO control register
DMA2 $40 + constant DMA2_S2CR ( read-write )  \ stream x configuration  register
DMA2 $44 + constant DMA2_S2NDTR ( read-write )  \ stream x number of data  register
DMA2 $48 + constant DMA2_S2PAR ( read-write )  \ stream x peripheral address  register
DMA2 $4C + constant DMA2_S2M0AR ( read-write )  \ stream x memory 0 address  register
DMA2 $50 + constant DMA2_S2M1AR ( read-write )  \ stream x memory 1 address  register
DMA2 $54 + constant DMA2_S2FCR (  )  \ stream x FIFO control register
DMA2 $58 + constant DMA2_S3CR ( read-write )  \ stream x configuration  register
DMA2 $5C + constant DMA2_S3NDTR ( read-write )  \ stream x number of data  register
DMA2 $60 + constant DMA2_S3PAR ( read-write )  \ stream x peripheral address  register
DMA2 $64 + constant DMA2_S3M0AR ( read-write )  \ stream x memory 0 address  register
DMA2 $68 + constant DMA2_S3M1AR ( read-write )  \ stream x memory 1 address  register
DMA2 $6C + constant DMA2_S3FCR (  )  \ stream x FIFO control register
DMA2 $70 + constant DMA2_S4CR ( read-write )  \ stream x configuration  register
DMA2 $74 + constant DMA2_S4NDTR ( read-write )  \ stream x number of data  register
DMA2 $78 + constant DMA2_S4PAR ( read-write )  \ stream x peripheral address  register
DMA2 $7C + constant DMA2_S4M0AR ( read-write )  \ stream x memory 0 address  register
DMA2 $80 + constant DMA2_S4M1AR ( read-write )  \ stream x memory 1 address  register
DMA2 $84 + constant DMA2_S4FCR (  )  \ stream x FIFO control register
DMA2 $88 + constant DMA2_S5CR ( read-write )  \ stream x configuration  register
DMA2 $8C + constant DMA2_S5NDTR ( read-write )  \ stream x number of data  register
DMA2 $90 + constant DMA2_S5PAR ( read-write )  \ stream x peripheral address  register
DMA2 $94 + constant DMA2_S5M0AR ( read-write )  \ stream x memory 0 address  register
DMA2 $98 + constant DMA2_S5M1AR ( read-write )  \ stream x memory 1 address  register
DMA2 $9C + constant DMA2_S5FCR (  )  \ stream x FIFO control register
DMA2 $A0 + constant DMA2_S6CR ( read-write )  \ stream x configuration  register
DMA2 $A4 + constant DMA2_S6NDTR ( read-write )  \ stream x number of data  register
DMA2 $A8 + constant DMA2_S6PAR ( read-write )  \ stream x peripheral address  register
DMA2 $AC + constant DMA2_S6M0AR ( read-write )  \ stream x memory 0 address  register
DMA2 $B0 + constant DMA2_S6M1AR ( read-write )  \ stream x memory 1 address  register
DMA2 $B4 + constant DMA2_S6FCR (  )  \ stream x FIFO control register
DMA2 $B8 + constant DMA2_S7CR ( read-write )  \ stream x configuration  register
DMA2 $BC + constant DMA2_S7NDTR ( read-write )  \ stream x number of data  register
DMA2 $C0 + constant DMA2_S7PAR ( read-write )  \ stream x peripheral address  register
DMA2 $C4 + constant DMA2_S7M0AR ( read-write )  \ stream x memory 0 address  register
DMA2 $C8 + constant DMA2_S7M1AR ( read-write )  \ stream x memory 1 address  register
DMA2 $CC + constant DMA2_S7FCR (  )  \ stream x FIFO control register
: DMA2_LISR. cr ." DMA2_LISR.  RO   $" DMA2_LISR @ dup hex.  bin1. ;
: DMA2_HISR. cr ." DMA2_HISR.  RO   $" DMA2_HISR @ dup hex.  bin1. ;
: DMA2_LIFCR. cr ." DMA2_LIFCR.  RW   $" DMA2_LIFCR @ dup hex.  bin1. ;
: DMA2_HIFCR. cr ." DMA2_HIFCR.  RW   $" DMA2_HIFCR @ dup hex.  bin1. ;
: DMA2_S0CR. cr ." DMA2_S0CR.  RW   $" DMA2_S0CR @ dup hex.  bin1. ;
: DMA2_S0NDTR. cr ." DMA2_S0NDTR.  RW   $" DMA2_S0NDTR @ dup hex.  bin1. ;
: DMA2_S0PAR. cr ." DMA2_S0PAR.  RW   $" DMA2_S0PAR @ dup hex.  bin1. ;
: DMA2_S0M0AR. cr ." DMA2_S0M0AR.  RW   $" DMA2_S0M0AR @ dup hex.  bin1. ;
: DMA2_S0M1AR. cr ." DMA2_S0M1AR.  RW   $" DMA2_S0M1AR @ dup hex.  bin1. ;
: DMA2_S0FCR. cr ." DMA2_S0FCR.   $" DMA2_S0FCR @ dup hex.  bin1. ;
: DMA2_S1CR. cr ." DMA2_S1CR.  RW   $" DMA2_S1CR @ dup hex.  bin1. ;
: DMA2_S1NDTR. cr ." DMA2_S1NDTR.  RW   $" DMA2_S1NDTR @ dup hex.  bin1. ;
: DMA2_S1PAR. cr ." DMA2_S1PAR.  RW   $" DMA2_S1PAR @ dup hex.  bin1. ;
: DMA2_S1M0AR. cr ." DMA2_S1M0AR.  RW   $" DMA2_S1M0AR @ dup hex.  bin1. ;
: DMA2_S1M1AR. cr ." DMA2_S1M1AR.  RW   $" DMA2_S1M1AR @ dup hex.  bin1. ;
: DMA2_S1FCR. cr ." DMA2_S1FCR.   $" DMA2_S1FCR @ dup hex.  bin1. ;
: DMA2_S2CR. cr ." DMA2_S2CR.  RW   $" DMA2_S2CR @ dup hex.  bin1. ;
: DMA2_S2NDTR. cr ." DMA2_S2NDTR.  RW   $" DMA2_S2NDTR @ dup hex.  bin1. ;
: DMA2_S2PAR. cr ." DMA2_S2PAR.  RW   $" DMA2_S2PAR @ dup hex.  bin1. ;
: DMA2_S2M0AR. cr ." DMA2_S2M0AR.  RW   $" DMA2_S2M0AR @ dup hex.  bin1. ;
: DMA2_S2M1AR. cr ." DMA2_S2M1AR.  RW   $" DMA2_S2M1AR @ dup hex.  bin1. ;
: DMA2_S2FCR. cr ." DMA2_S2FCR.   $" DMA2_S2FCR @ dup hex.  bin1. ;
: DMA2_S3CR. cr ." DMA2_S3CR.  RW   $" DMA2_S3CR @ dup hex.  bin1. ;
: DMA2_S3NDTR. cr ." DMA2_S3NDTR.  RW   $" DMA2_S3NDTR @ dup hex.  bin1. ;
: DMA2_S3PAR. cr ." DMA2_S3PAR.  RW   $" DMA2_S3PAR @ dup hex.  bin1. ;
: DMA2_S3M0AR. cr ." DMA2_S3M0AR.  RW   $" DMA2_S3M0AR @ dup hex.  bin1. ;
: DMA2_S3M1AR. cr ." DMA2_S3M1AR.  RW   $" DMA2_S3M1AR @ dup hex.  bin1. ;
: DMA2_S3FCR. cr ." DMA2_S3FCR.   $" DMA2_S3FCR @ dup hex.  bin1. ;
: DMA2_S4CR. cr ." DMA2_S4CR.  RW   $" DMA2_S4CR @ dup hex.  bin1. ;
: DMA2_S4NDTR. cr ." DMA2_S4NDTR.  RW   $" DMA2_S4NDTR @ dup hex.  bin1. ;
: DMA2_S4PAR. cr ." DMA2_S4PAR.  RW   $" DMA2_S4PAR @ dup hex.  bin1. ;
: DMA2_S4M0AR. cr ." DMA2_S4M0AR.  RW   $" DMA2_S4M0AR @ dup hex.  bin1. ;
: DMA2_S4M1AR. cr ." DMA2_S4M1AR.  RW   $" DMA2_S4M1AR @ dup hex.  bin1. ;
: DMA2_S4FCR. cr ." DMA2_S4FCR.   $" DMA2_S4FCR @ dup hex.  bin1. ;
: DMA2_S5CR. cr ." DMA2_S5CR.  RW   $" DMA2_S5CR @ dup hex.  bin1. ;
: DMA2_S5NDTR. cr ." DMA2_S5NDTR.  RW   $" DMA2_S5NDTR @ dup hex.  bin1. ;
: DMA2_S5PAR. cr ." DMA2_S5PAR.  RW   $" DMA2_S5PAR @ dup hex.  bin1. ;
: DMA2_S5M0AR. cr ." DMA2_S5M0AR.  RW   $" DMA2_S5M0AR @ dup hex.  bin1. ;
: DMA2_S5M1AR. cr ." DMA2_S5M1AR.  RW   $" DMA2_S5M1AR @ dup hex.  bin1. ;
: DMA2_S5FCR. cr ." DMA2_S5FCR.   $" DMA2_S5FCR @ dup hex.  bin1. ;
: DMA2_S6CR. cr ." DMA2_S6CR.  RW   $" DMA2_S6CR @ dup hex.  bin1. ;
: DMA2_S6NDTR. cr ." DMA2_S6NDTR.  RW   $" DMA2_S6NDTR @ dup hex.  bin1. ;
: DMA2_S6PAR. cr ." DMA2_S6PAR.  RW   $" DMA2_S6PAR @ dup hex.  bin1. ;
: DMA2_S6M0AR. cr ." DMA2_S6M0AR.  RW   $" DMA2_S6M0AR @ dup hex.  bin1. ;
: DMA2_S6M1AR. cr ." DMA2_S6M1AR.  RW   $" DMA2_S6M1AR @ dup hex.  bin1. ;
: DMA2_S6FCR. cr ." DMA2_S6FCR.   $" DMA2_S6FCR @ dup hex.  bin1. ;
: DMA2_S7CR. cr ." DMA2_S7CR.  RW   $" DMA2_S7CR @ dup hex.  bin1. ;
: DMA2_S7NDTR. cr ." DMA2_S7NDTR.  RW   $" DMA2_S7NDTR @ dup hex.  bin1. ;
: DMA2_S7PAR. cr ." DMA2_S7PAR.  RW   $" DMA2_S7PAR @ dup hex.  bin1. ;
: DMA2_S7M0AR. cr ." DMA2_S7M0AR.  RW   $" DMA2_S7M0AR @ dup hex.  bin1. ;
: DMA2_S7M1AR. cr ." DMA2_S7M1AR.  RW   $" DMA2_S7M1AR @ dup hex.  bin1. ;
: DMA2_S7FCR. cr ." DMA2_S7FCR.   $" DMA2_S7FCR @ dup hex.  bin1. ;
: DMA2.
DMA2_LISR.
DMA2_HISR.
DMA2_LIFCR.
DMA2_HIFCR.
DMA2_S0CR.
DMA2_S0NDTR.
DMA2_S0PAR.
DMA2_S0M0AR.
DMA2_S0M1AR.
DMA2_S0FCR.
DMA2_S1CR.
DMA2_S1NDTR.
DMA2_S1PAR.
DMA2_S1M0AR.
DMA2_S1M1AR.
DMA2_S1FCR.
DMA2_S2CR.
DMA2_S2NDTR.
DMA2_S2PAR.
DMA2_S2M0AR.
DMA2_S2M1AR.
DMA2_S2FCR.
DMA2_S3CR.
DMA2_S3NDTR.
DMA2_S3PAR.
DMA2_S3M0AR.
DMA2_S3M1AR.
DMA2_S3FCR.
DMA2_S4CR.
DMA2_S4NDTR.
DMA2_S4PAR.
DMA2_S4M0AR.
DMA2_S4M1AR.
DMA2_S4FCR.
DMA2_S5CR.
DMA2_S5NDTR.
DMA2_S5PAR.
DMA2_S5M0AR.
DMA2_S5M1AR.
DMA2_S5FCR.
DMA2_S6CR.
DMA2_S6NDTR.
DMA2_S6PAR.
DMA2_S6M0AR.
DMA2_S6M1AR.
DMA2_S6FCR.
DMA2_S7CR.
DMA2_S7NDTR.
DMA2_S7PAR.
DMA2_S7M0AR.
DMA2_S7M1AR.
DMA2_S7FCR.
;

$40017400 constant HRTIM_Master ( High Resolution Timer: Master  Timers ) 
HRTIM_Master $0 + constant HRTIM_Master_MCR ( read-write )  \ Master Timer Control Register
HRTIM_Master $4 + constant HRTIM_Master_MISR ( read-only )  \ Master Timer Interrupt Status  Register
HRTIM_Master $8 + constant HRTIM_Master_MICR ( write-only )  \ Master Timer Interrupt Clear  Register
HRTIM_Master $C + constant HRTIM_Master_MDIER4 ( read-write )  \ MDIER4
HRTIM_Master $10 + constant HRTIM_Master_MCNTR ( read-write )  \ Master Timer Counter Register
HRTIM_Master $14 + constant HRTIM_Master_MPER ( read-write )  \ Master Timer Period Register
HRTIM_Master $18 + constant HRTIM_Master_MREP ( read-write )  \ Master Timer Repetition  Register
HRTIM_Master $1C + constant HRTIM_Master_MCMP1R ( read-write )  \ Master Timer Compare 1  Register
HRTIM_Master $24 + constant HRTIM_Master_MCMP2R ( read-write )  \ Master Timer Compare 2  Register
HRTIM_Master $28 + constant HRTIM_Master_MCMP3R ( read-write )  \ Master Timer Compare 3  Register
HRTIM_Master $2C + constant HRTIM_Master_MCMP4R ( read-write )  \ Master Timer Compare 4  Register
: HRTIM_Master_MCR. cr ." HRTIM_Master_MCR.  RW   $" HRTIM_Master_MCR @ dup hex.  bin1. ;
: HRTIM_Master_MISR. cr ." HRTIM_Master_MISR.  RO   $" HRTIM_Master_MISR @ dup hex.  bin1. ;
: HRTIM_Master_MICR. cr ." HRTIM_Master_MICR " WRITEONLY ; 
: HRTIM_Master_MDIER4. cr ." HRTIM_Master_MDIER4.  RW   $" HRTIM_Master_MDIER4 @ dup hex.  bin1. ;
: HRTIM_Master_MCNTR. cr ." HRTIM_Master_MCNTR.  RW   $" HRTIM_Master_MCNTR @ dup hex.  bin1. ;
: HRTIM_Master_MPER. cr ." HRTIM_Master_MPER.  RW   $" HRTIM_Master_MPER @ dup hex.  bin1. ;
: HRTIM_Master_MREP. cr ." HRTIM_Master_MREP.  RW   $" HRTIM_Master_MREP @ dup hex.  bin1. ;
: HRTIM_Master_MCMP1R. cr ." HRTIM_Master_MCMP1R.  RW   $" HRTIM_Master_MCMP1R @ dup hex.  bin1. ;
: HRTIM_Master_MCMP2R. cr ." HRTIM_Master_MCMP2R.  RW   $" HRTIM_Master_MCMP2R @ dup hex.  bin1. ;
: HRTIM_Master_MCMP3R. cr ." HRTIM_Master_MCMP3R.  RW   $" HRTIM_Master_MCMP3R @ dup hex.  bin1. ;
: HRTIM_Master_MCMP4R. cr ." HRTIM_Master_MCMP4R.  RW   $" HRTIM_Master_MCMP4R @ dup hex.  bin1. ;
: HRTIM_Master.
HRTIM_Master_MCR.
HRTIM_Master_MISR.
HRTIM_Master_MICR.
HRTIM_Master_MDIER4.
HRTIM_Master_MCNTR.
HRTIM_Master_MPER.
HRTIM_Master_MREP.
HRTIM_Master_MCMP1R.
HRTIM_Master_MCMP2R.
HRTIM_Master_MCMP3R.
HRTIM_Master_MCMP4R.
;

$40017480 constant HRTIM_TIMA ( High Resolution Timer: TIMA ) 
HRTIM_TIMA $0 + constant HRTIM_TIMA_TIMACR ( read-write )  \ Timerx Control Register
HRTIM_TIMA $4 + constant HRTIM_TIMA_TIMAISR ( read-only )  \ Timerx Interrupt Status  Register
HRTIM_TIMA $8 + constant HRTIM_TIMA_TIMAICR ( write-only )  \ Timerx Interrupt Clear  Register
HRTIM_TIMA $C + constant HRTIM_TIMA_TIMADIER5 ( read-write )  \ TIMxDIER5
HRTIM_TIMA $10 + constant HRTIM_TIMA_CNTAR ( read-write )  \ Timerx Counter Register
HRTIM_TIMA $14 + constant HRTIM_TIMA_PERAR ( read-write )  \ Timerx Period Register
HRTIM_TIMA $18 + constant HRTIM_TIMA_REPAR ( read-write )  \ Timerx Repetition Register
HRTIM_TIMA $1C + constant HRTIM_TIMA_CMP1AR ( read-write )  \ Timerx Compare 1 Register
HRTIM_TIMA $20 + constant HRTIM_TIMA_CMP1CAR ( read-write )  \ Timerx Compare 1 Compound  Register
HRTIM_TIMA $24 + constant HRTIM_TIMA_CMP2AR ( read-write )  \ Timerx Compare 2 Register
HRTIM_TIMA $28 + constant HRTIM_TIMA_CMP3AR ( read-write )  \ Timerx Compare 3 Register
HRTIM_TIMA $2C + constant HRTIM_TIMA_CMP4AR ( read-write )  \ Timerx Compare 4 Register
HRTIM_TIMA $30 + constant HRTIM_TIMA_CPT1AR ( read-only )  \ Timerx Capture 1 Register
HRTIM_TIMA $34 + constant HRTIM_TIMA_CPT2AR ( read-only )  \ Timerx Capture 2 Register
HRTIM_TIMA $38 + constant HRTIM_TIMA_DTAR ( read-write )  \ Timerx Deadtime Register
HRTIM_TIMA $3C + constant HRTIM_TIMA_SETA1R ( read-write )  \ Timerx Output1 Set Register
HRTIM_TIMA $40 + constant HRTIM_TIMA_RSTA1R ( read-write )  \ Timerx Output1 Reset Register
HRTIM_TIMA $44 + constant HRTIM_TIMA_SETA2R ( read-write )  \ Timerx Output2 Set Register
HRTIM_TIMA $48 + constant HRTIM_TIMA_RSTA2R ( read-write )  \ Timerx Output2 Reset Register
HRTIM_TIMA $4C + constant HRTIM_TIMA_EEFAR1 ( read-write )  \ Timerx External Event Filtering Register  1
HRTIM_TIMA $50 + constant HRTIM_TIMA_EEFAR2 ( read-write )  \ Timerx External Event Filtering Register  2
HRTIM_TIMA $54 + constant HRTIM_TIMA_RSTAR ( read-write )  \ TimerA Reset Register
HRTIM_TIMA $58 + constant HRTIM_TIMA_CHPAR ( read-write )  \ Timerx Chopper Register
HRTIM_TIMA $5C + constant HRTIM_TIMA_CPT1ACR ( read-write )  \ Timerx Capture 2 Control  Register
HRTIM_TIMA $60 + constant HRTIM_TIMA_CPT2ACR ( read-write )  \ CPT2xCR
HRTIM_TIMA $64 + constant HRTIM_TIMA_OUTAR ( read-write )  \ Timerx Output Register
HRTIM_TIMA $68 + constant HRTIM_TIMA_FLTAR ( read-write )  \ Timerx Fault Register
: HRTIM_TIMA_TIMACR. cr ." HRTIM_TIMA_TIMACR.  RW   $" HRTIM_TIMA_TIMACR @ dup hex.  bin1. ;
: HRTIM_TIMA_TIMAISR. cr ." HRTIM_TIMA_TIMAISR.  RO   $" HRTIM_TIMA_TIMAISR @ dup hex.  bin1. ;
: HRTIM_TIMA_TIMAICR. cr ." HRTIM_TIMA_TIMAICR " WRITEONLY ; 
: HRTIM_TIMA_TIMADIER5. cr ." HRTIM_TIMA_TIMADIER5.  RW   $" HRTIM_TIMA_TIMADIER5 @ dup hex.  bin1. ;
: HRTIM_TIMA_CNTAR. cr ." HRTIM_TIMA_CNTAR.  RW   $" HRTIM_TIMA_CNTAR @ dup hex.  bin1. ;
: HRTIM_TIMA_PERAR. cr ." HRTIM_TIMA_PERAR.  RW   $" HRTIM_TIMA_PERAR @ dup hex.  bin1. ;
: HRTIM_TIMA_REPAR. cr ." HRTIM_TIMA_REPAR.  RW   $" HRTIM_TIMA_REPAR @ dup hex.  bin1. ;
: HRTIM_TIMA_CMP1AR. cr ." HRTIM_TIMA_CMP1AR.  RW   $" HRTIM_TIMA_CMP1AR @ dup hex.  bin1. ;
: HRTIM_TIMA_CMP1CAR. cr ." HRTIM_TIMA_CMP1CAR.  RW   $" HRTIM_TIMA_CMP1CAR @ dup hex.  bin1. ;
: HRTIM_TIMA_CMP2AR. cr ." HRTIM_TIMA_CMP2AR.  RW   $" HRTIM_TIMA_CMP2AR @ dup hex.  bin1. ;
: HRTIM_TIMA_CMP3AR. cr ." HRTIM_TIMA_CMP3AR.  RW   $" HRTIM_TIMA_CMP3AR @ dup hex.  bin1. ;
: HRTIM_TIMA_CMP4AR. cr ." HRTIM_TIMA_CMP4AR.  RW   $" HRTIM_TIMA_CMP4AR @ dup hex.  bin1. ;
: HRTIM_TIMA_CPT1AR. cr ." HRTIM_TIMA_CPT1AR.  RO   $" HRTIM_TIMA_CPT1AR @ dup hex.  bin1. ;
: HRTIM_TIMA_CPT2AR. cr ." HRTIM_TIMA_CPT2AR.  RO   $" HRTIM_TIMA_CPT2AR @ dup hex.  bin1. ;
: HRTIM_TIMA_DTAR. cr ." HRTIM_TIMA_DTAR.  RW   $" HRTIM_TIMA_DTAR @ dup hex.  bin1. ;
: HRTIM_TIMA_SETA1R. cr ." HRTIM_TIMA_SETA1R.  RW   $" HRTIM_TIMA_SETA1R @ dup hex.  bin1. ;
: HRTIM_TIMA_RSTA1R. cr ." HRTIM_TIMA_RSTA1R.  RW   $" HRTIM_TIMA_RSTA1R @ dup hex.  bin1. ;
: HRTIM_TIMA_SETA2R. cr ." HRTIM_TIMA_SETA2R.  RW   $" HRTIM_TIMA_SETA2R @ dup hex.  bin1. ;
: HRTIM_TIMA_RSTA2R. cr ." HRTIM_TIMA_RSTA2R.  RW   $" HRTIM_TIMA_RSTA2R @ dup hex.  bin1. ;
: HRTIM_TIMA_EEFAR1. cr ." HRTIM_TIMA_EEFAR1.  RW   $" HRTIM_TIMA_EEFAR1 @ dup hex.  bin1. ;
: HRTIM_TIMA_EEFAR2. cr ." HRTIM_TIMA_EEFAR2.  RW   $" HRTIM_TIMA_EEFAR2 @ dup hex.  bin1. ;
: HRTIM_TIMA_RSTAR. cr ." HRTIM_TIMA_RSTAR.  RW   $" HRTIM_TIMA_RSTAR @ dup hex.  bin1. ;
: HRTIM_TIMA_CHPAR. cr ." HRTIM_TIMA_CHPAR.  RW   $" HRTIM_TIMA_CHPAR @ dup hex.  bin1. ;
: HRTIM_TIMA_CPT1ACR. cr ." HRTIM_TIMA_CPT1ACR.  RW   $" HRTIM_TIMA_CPT1ACR @ dup hex.  bin1. ;
: HRTIM_TIMA_CPT2ACR. cr ." HRTIM_TIMA_CPT2ACR.  RW   $" HRTIM_TIMA_CPT2ACR @ dup hex.  bin1. ;
: HRTIM_TIMA_OUTAR. cr ." HRTIM_TIMA_OUTAR.  RW   $" HRTIM_TIMA_OUTAR @ dup hex.  bin1. ;
: HRTIM_TIMA_FLTAR. cr ." HRTIM_TIMA_FLTAR.  RW   $" HRTIM_TIMA_FLTAR @ dup hex.  bin1. ;
: HRTIM_TIMA.
HRTIM_TIMA_TIMACR.
HRTIM_TIMA_TIMAISR.
HRTIM_TIMA_TIMAICR.
HRTIM_TIMA_TIMADIER5.
HRTIM_TIMA_CNTAR.
HRTIM_TIMA_PERAR.
HRTIM_TIMA_REPAR.
HRTIM_TIMA_CMP1AR.
HRTIM_TIMA_CMP1CAR.
HRTIM_TIMA_CMP2AR.
HRTIM_TIMA_CMP3AR.
HRTIM_TIMA_CMP4AR.
HRTIM_TIMA_CPT1AR.
HRTIM_TIMA_CPT2AR.
HRTIM_TIMA_DTAR.
HRTIM_TIMA_SETA1R.
HRTIM_TIMA_RSTA1R.
HRTIM_TIMA_SETA2R.
HRTIM_TIMA_RSTA2R.
HRTIM_TIMA_EEFAR1.
HRTIM_TIMA_EEFAR2.
HRTIM_TIMA_RSTAR.
HRTIM_TIMA_CHPAR.
HRTIM_TIMA_CPT1ACR.
HRTIM_TIMA_CPT2ACR.
HRTIM_TIMA_OUTAR.
HRTIM_TIMA_FLTAR.
;

$40017500 constant HRTIM_TIMB ( High Resolution Timer: TIMB ) 
HRTIM_TIMB $0 + constant HRTIM_TIMB_TIMBCR ( read-write )  \ Timerx Control Register
HRTIM_TIMB $4 + constant HRTIM_TIMB_TIMBISR ( read-only )  \ Timerx Interrupt Status  Register
HRTIM_TIMB $8 + constant HRTIM_TIMB_TIMBICR ( write-only )  \ Timerx Interrupt Clear  Register
HRTIM_TIMB $C + constant HRTIM_TIMB_TIMBDIER5 ( read-write )  \ TIMxDIER5
HRTIM_TIMB $10 + constant HRTIM_TIMB_CNTR ( read-write )  \ Timerx Counter Register
HRTIM_TIMB $14 + constant HRTIM_TIMB_PERBR ( read-write )  \ Timerx Period Register
HRTIM_TIMB $18 + constant HRTIM_TIMB_REPBR ( read-write )  \ Timerx Repetition Register
HRTIM_TIMB $1C + constant HRTIM_TIMB_CMP1BR ( read-write )  \ Timerx Compare 1 Register
HRTIM_TIMB $20 + constant HRTIM_TIMB_CMP1CBR ( read-write )  \ Timerx Compare 1 Compound  Register
HRTIM_TIMB $24 + constant HRTIM_TIMB_CMP2BR ( read-write )  \ Timerx Compare 2 Register
HRTIM_TIMB $28 + constant HRTIM_TIMB_CMP3BR ( read-write )  \ Timerx Compare 3 Register
HRTIM_TIMB $2C + constant HRTIM_TIMB_CMP4BR ( read-write )  \ Timerx Compare 4 Register
HRTIM_TIMB $30 + constant HRTIM_TIMB_CPT1BR ( read-only )  \ Timerx Capture 1 Register
HRTIM_TIMB $34 + constant HRTIM_TIMB_CPT2BR ( read-only )  \ Timerx Capture 2 Register
HRTIM_TIMB $38 + constant HRTIM_TIMB_DTBR ( read-write )  \ Timerx Deadtime Register
HRTIM_TIMB $3C + constant HRTIM_TIMB_SETB1R ( read-write )  \ Timerx Output1 Set Register
HRTIM_TIMB $40 + constant HRTIM_TIMB_RSTB1R ( read-write )  \ Timerx Output1 Reset Register
HRTIM_TIMB $44 + constant HRTIM_TIMB_SETB2R ( read-write )  \ Timerx Output2 Set Register
HRTIM_TIMB $48 + constant HRTIM_TIMB_RSTB2R ( read-write )  \ Timerx Output2 Reset Register
HRTIM_TIMB $4C + constant HRTIM_TIMB_EEFBR1 ( read-write )  \ Timerx External Event Filtering Register  1
HRTIM_TIMB $50 + constant HRTIM_TIMB_EEFBR2 ( read-write )  \ Timerx External Event Filtering Register  2
HRTIM_TIMB $54 + constant HRTIM_TIMB_RSTBR ( read-write )  \ TimerA Reset Register
HRTIM_TIMB $58 + constant HRTIM_TIMB_CHPBR ( read-write )  \ Timerx Chopper Register
HRTIM_TIMB $5C + constant HRTIM_TIMB_CPT1BCR ( read-write )  \ Timerx Capture 2 Control  Register
HRTIM_TIMB $60 + constant HRTIM_TIMB_CPT2BCR ( read-write )  \ CPT2xCR
HRTIM_TIMB $64 + constant HRTIM_TIMB_OUTBR ( read-write )  \ Timerx Output Register
HRTIM_TIMB $68 + constant HRTIM_TIMB_FLTBR ( read-write )  \ Timerx Fault Register
: HRTIM_TIMB_TIMBCR. cr ." HRTIM_TIMB_TIMBCR.  RW   $" HRTIM_TIMB_TIMBCR @ dup hex.  bin1. ;
: HRTIM_TIMB_TIMBISR. cr ." HRTIM_TIMB_TIMBISR.  RO   $" HRTIM_TIMB_TIMBISR @ dup hex.  bin1. ;
: HRTIM_TIMB_TIMBICR. cr ." HRTIM_TIMB_TIMBICR " WRITEONLY ; 
: HRTIM_TIMB_TIMBDIER5. cr ." HRTIM_TIMB_TIMBDIER5.  RW   $" HRTIM_TIMB_TIMBDIER5 @ dup hex.  bin1. ;
: HRTIM_TIMB_CNTR. cr ." HRTIM_TIMB_CNTR.  RW   $" HRTIM_TIMB_CNTR @ dup hex.  bin1. ;
: HRTIM_TIMB_PERBR. cr ." HRTIM_TIMB_PERBR.  RW   $" HRTIM_TIMB_PERBR @ dup hex.  bin1. ;
: HRTIM_TIMB_REPBR. cr ." HRTIM_TIMB_REPBR.  RW   $" HRTIM_TIMB_REPBR @ dup hex.  bin1. ;
: HRTIM_TIMB_CMP1BR. cr ." HRTIM_TIMB_CMP1BR.  RW   $" HRTIM_TIMB_CMP1BR @ dup hex.  bin1. ;
: HRTIM_TIMB_CMP1CBR. cr ." HRTIM_TIMB_CMP1CBR.  RW   $" HRTIM_TIMB_CMP1CBR @ dup hex.  bin1. ;
: HRTIM_TIMB_CMP2BR. cr ." HRTIM_TIMB_CMP2BR.  RW   $" HRTIM_TIMB_CMP2BR @ dup hex.  bin1. ;
: HRTIM_TIMB_CMP3BR. cr ." HRTIM_TIMB_CMP3BR.  RW   $" HRTIM_TIMB_CMP3BR @ dup hex.  bin1. ;
: HRTIM_TIMB_CMP4BR. cr ." HRTIM_TIMB_CMP4BR.  RW   $" HRTIM_TIMB_CMP4BR @ dup hex.  bin1. ;
: HRTIM_TIMB_CPT1BR. cr ." HRTIM_TIMB_CPT1BR.  RO   $" HRTIM_TIMB_CPT1BR @ dup hex.  bin1. ;
: HRTIM_TIMB_CPT2BR. cr ." HRTIM_TIMB_CPT2BR.  RO   $" HRTIM_TIMB_CPT2BR @ dup hex.  bin1. ;
: HRTIM_TIMB_DTBR. cr ." HRTIM_TIMB_DTBR.  RW   $" HRTIM_TIMB_DTBR @ dup hex.  bin1. ;
: HRTIM_TIMB_SETB1R. cr ." HRTIM_TIMB_SETB1R.  RW   $" HRTIM_TIMB_SETB1R @ dup hex.  bin1. ;
: HRTIM_TIMB_RSTB1R. cr ." HRTIM_TIMB_RSTB1R.  RW   $" HRTIM_TIMB_RSTB1R @ dup hex.  bin1. ;
: HRTIM_TIMB_SETB2R. cr ." HRTIM_TIMB_SETB2R.  RW   $" HRTIM_TIMB_SETB2R @ dup hex.  bin1. ;
: HRTIM_TIMB_RSTB2R. cr ." HRTIM_TIMB_RSTB2R.  RW   $" HRTIM_TIMB_RSTB2R @ dup hex.  bin1. ;
: HRTIM_TIMB_EEFBR1. cr ." HRTIM_TIMB_EEFBR1.  RW   $" HRTIM_TIMB_EEFBR1 @ dup hex.  bin1. ;
: HRTIM_TIMB_EEFBR2. cr ." HRTIM_TIMB_EEFBR2.  RW   $" HRTIM_TIMB_EEFBR2 @ dup hex.  bin1. ;
: HRTIM_TIMB_RSTBR. cr ." HRTIM_TIMB_RSTBR.  RW   $" HRTIM_TIMB_RSTBR @ dup hex.  bin1. ;
: HRTIM_TIMB_CHPBR. cr ." HRTIM_TIMB_CHPBR.  RW   $" HRTIM_TIMB_CHPBR @ dup hex.  bin1. ;
: HRTIM_TIMB_CPT1BCR. cr ." HRTIM_TIMB_CPT1BCR.  RW   $" HRTIM_TIMB_CPT1BCR @ dup hex.  bin1. ;
: HRTIM_TIMB_CPT2BCR. cr ." HRTIM_TIMB_CPT2BCR.  RW   $" HRTIM_TIMB_CPT2BCR @ dup hex.  bin1. ;
: HRTIM_TIMB_OUTBR. cr ." HRTIM_TIMB_OUTBR.  RW   $" HRTIM_TIMB_OUTBR @ dup hex.  bin1. ;
: HRTIM_TIMB_FLTBR. cr ." HRTIM_TIMB_FLTBR.  RW   $" HRTIM_TIMB_FLTBR @ dup hex.  bin1. ;
: HRTIM_TIMB.
HRTIM_TIMB_TIMBCR.
HRTIM_TIMB_TIMBISR.
HRTIM_TIMB_TIMBICR.
HRTIM_TIMB_TIMBDIER5.
HRTIM_TIMB_CNTR.
HRTIM_TIMB_PERBR.
HRTIM_TIMB_REPBR.
HRTIM_TIMB_CMP1BR.
HRTIM_TIMB_CMP1CBR.
HRTIM_TIMB_CMP2BR.
HRTIM_TIMB_CMP3BR.
HRTIM_TIMB_CMP4BR.
HRTIM_TIMB_CPT1BR.
HRTIM_TIMB_CPT2BR.
HRTIM_TIMB_DTBR.
HRTIM_TIMB_SETB1R.
HRTIM_TIMB_RSTB1R.
HRTIM_TIMB_SETB2R.
HRTIM_TIMB_RSTB2R.
HRTIM_TIMB_EEFBR1.
HRTIM_TIMB_EEFBR2.
HRTIM_TIMB_RSTBR.
HRTIM_TIMB_CHPBR.
HRTIM_TIMB_CPT1BCR.
HRTIM_TIMB_CPT2BCR.
HRTIM_TIMB_OUTBR.
HRTIM_TIMB_FLTBR.
;

$40017580 constant HRTIM_TIMC ( High Resolution Timer: TIMC ) 
HRTIM_TIMC $0 + constant HRTIM_TIMC_TIMCCR ( read-write )  \ Timerx Control Register
HRTIM_TIMC $4 + constant HRTIM_TIMC_TIMCISR ( read-only )  \ Timerx Interrupt Status  Register
HRTIM_TIMC $8 + constant HRTIM_TIMC_TIMCICR ( write-only )  \ Timerx Interrupt Clear  Register
HRTIM_TIMC $C + constant HRTIM_TIMC_TIMCDIER5 ( read-write )  \ TIMxDIER5
HRTIM_TIMC $10 + constant HRTIM_TIMC_CNTCR ( read-write )  \ Timerx Counter Register
HRTIM_TIMC $14 + constant HRTIM_TIMC_PERCR ( read-write )  \ Timerx Period Register
HRTIM_TIMC $18 + constant HRTIM_TIMC_REPCR ( read-write )  \ Timerx Repetition Register
HRTIM_TIMC $1C + constant HRTIM_TIMC_CMP1CR ( read-write )  \ Timerx Compare 1 Register
HRTIM_TIMC $20 + constant HRTIM_TIMC_CMP1CCR ( read-write )  \ Timerx Compare 1 Compound  Register
HRTIM_TIMC $24 + constant HRTIM_TIMC_CMP2CR ( read-write )  \ Timerx Compare 2 Register
HRTIM_TIMC $28 + constant HRTIM_TIMC_CMP3CR ( read-write )  \ Timerx Compare 3 Register
HRTIM_TIMC $2C + constant HRTIM_TIMC_CMP4CR ( read-write )  \ Timerx Compare 4 Register
HRTIM_TIMC $30 + constant HRTIM_TIMC_CPT1CR ( read-only )  \ Timerx Capture 1 Register
HRTIM_TIMC $34 + constant HRTIM_TIMC_CPT2CR ( read-only )  \ Timerx Capture 2 Register
HRTIM_TIMC $38 + constant HRTIM_TIMC_DTCR ( read-write )  \ Timerx Deadtime Register
HRTIM_TIMC $3C + constant HRTIM_TIMC_SETC1R ( read-write )  \ Timerx Output1 Set Register
HRTIM_TIMC $40 + constant HRTIM_TIMC_RSTC1R ( read-write )  \ Timerx Output1 Reset Register
HRTIM_TIMC $44 + constant HRTIM_TIMC_SETC2R ( read-write )  \ Timerx Output2 Set Register
HRTIM_TIMC $48 + constant HRTIM_TIMC_RSTC2R ( read-write )  \ Timerx Output2 Reset Register
HRTIM_TIMC $4C + constant HRTIM_TIMC_EEFCR1 ( read-write )  \ Timerx External Event Filtering Register  1
HRTIM_TIMC $50 + constant HRTIM_TIMC_EEFCR2 ( read-write )  \ Timerx External Event Filtering Register  2
HRTIM_TIMC $54 + constant HRTIM_TIMC_RSTCR ( read-write )  \ TimerA Reset Register
HRTIM_TIMC $58 + constant HRTIM_TIMC_CHPCR ( read-write )  \ Timerx Chopper Register
HRTIM_TIMC $5C + constant HRTIM_TIMC_CPT1CCR ( read-write )  \ Timerx Capture 2 Control  Register
HRTIM_TIMC $60 + constant HRTIM_TIMC_CPT2CCR ( read-write )  \ CPT2xCR
HRTIM_TIMC $64 + constant HRTIM_TIMC_OUTCR ( read-write )  \ Timerx Output Register
HRTIM_TIMC $68 + constant HRTIM_TIMC_FLTCR ( read-write )  \ Timerx Fault Register
: HRTIM_TIMC_TIMCCR. cr ." HRTIM_TIMC_TIMCCR.  RW   $" HRTIM_TIMC_TIMCCR @ dup hex.  bin1. ;
: HRTIM_TIMC_TIMCISR. cr ." HRTIM_TIMC_TIMCISR.  RO   $" HRTIM_TIMC_TIMCISR @ dup hex.  bin1. ;
: HRTIM_TIMC_TIMCICR. cr ." HRTIM_TIMC_TIMCICR " WRITEONLY ; 
: HRTIM_TIMC_TIMCDIER5. cr ." HRTIM_TIMC_TIMCDIER5.  RW   $" HRTIM_TIMC_TIMCDIER5 @ dup hex.  bin1. ;
: HRTIM_TIMC_CNTCR. cr ." HRTIM_TIMC_CNTCR.  RW   $" HRTIM_TIMC_CNTCR @ dup hex.  bin1. ;
: HRTIM_TIMC_PERCR. cr ." HRTIM_TIMC_PERCR.  RW   $" HRTIM_TIMC_PERCR @ dup hex.  bin1. ;
: HRTIM_TIMC_REPCR. cr ." HRTIM_TIMC_REPCR.  RW   $" HRTIM_TIMC_REPCR @ dup hex.  bin1. ;
: HRTIM_TIMC_CMP1CR. cr ." HRTIM_TIMC_CMP1CR.  RW   $" HRTIM_TIMC_CMP1CR @ dup hex.  bin1. ;
: HRTIM_TIMC_CMP1CCR. cr ." HRTIM_TIMC_CMP1CCR.  RW   $" HRTIM_TIMC_CMP1CCR @ dup hex.  bin1. ;
: HRTIM_TIMC_CMP2CR. cr ." HRTIM_TIMC_CMP2CR.  RW   $" HRTIM_TIMC_CMP2CR @ dup hex.  bin1. ;
: HRTIM_TIMC_CMP3CR. cr ." HRTIM_TIMC_CMP3CR.  RW   $" HRTIM_TIMC_CMP3CR @ dup hex.  bin1. ;
: HRTIM_TIMC_CMP4CR. cr ." HRTIM_TIMC_CMP4CR.  RW   $" HRTIM_TIMC_CMP4CR @ dup hex.  bin1. ;
: HRTIM_TIMC_CPT1CR. cr ." HRTIM_TIMC_CPT1CR.  RO   $" HRTIM_TIMC_CPT1CR @ dup hex.  bin1. ;
: HRTIM_TIMC_CPT2CR. cr ." HRTIM_TIMC_CPT2CR.  RO   $" HRTIM_TIMC_CPT2CR @ dup hex.  bin1. ;
: HRTIM_TIMC_DTCR. cr ." HRTIM_TIMC_DTCR.  RW   $" HRTIM_TIMC_DTCR @ dup hex.  bin1. ;
: HRTIM_TIMC_SETC1R. cr ." HRTIM_TIMC_SETC1R.  RW   $" HRTIM_TIMC_SETC1R @ dup hex.  bin1. ;
: HRTIM_TIMC_RSTC1R. cr ." HRTIM_TIMC_RSTC1R.  RW   $" HRTIM_TIMC_RSTC1R @ dup hex.  bin1. ;
: HRTIM_TIMC_SETC2R. cr ." HRTIM_TIMC_SETC2R.  RW   $" HRTIM_TIMC_SETC2R @ dup hex.  bin1. ;
: HRTIM_TIMC_RSTC2R. cr ." HRTIM_TIMC_RSTC2R.  RW   $" HRTIM_TIMC_RSTC2R @ dup hex.  bin1. ;
: HRTIM_TIMC_EEFCR1. cr ." HRTIM_TIMC_EEFCR1.  RW   $" HRTIM_TIMC_EEFCR1 @ dup hex.  bin1. ;
: HRTIM_TIMC_EEFCR2. cr ." HRTIM_TIMC_EEFCR2.  RW   $" HRTIM_TIMC_EEFCR2 @ dup hex.  bin1. ;
: HRTIM_TIMC_RSTCR. cr ." HRTIM_TIMC_RSTCR.  RW   $" HRTIM_TIMC_RSTCR @ dup hex.  bin1. ;
: HRTIM_TIMC_CHPCR. cr ." HRTIM_TIMC_CHPCR.  RW   $" HRTIM_TIMC_CHPCR @ dup hex.  bin1. ;
: HRTIM_TIMC_CPT1CCR. cr ." HRTIM_TIMC_CPT1CCR.  RW   $" HRTIM_TIMC_CPT1CCR @ dup hex.  bin1. ;
: HRTIM_TIMC_CPT2CCR. cr ." HRTIM_TIMC_CPT2CCR.  RW   $" HRTIM_TIMC_CPT2CCR @ dup hex.  bin1. ;
: HRTIM_TIMC_OUTCR. cr ." HRTIM_TIMC_OUTCR.  RW   $" HRTIM_TIMC_OUTCR @ dup hex.  bin1. ;
: HRTIM_TIMC_FLTCR. cr ." HRTIM_TIMC_FLTCR.  RW   $" HRTIM_TIMC_FLTCR @ dup hex.  bin1. ;
: HRTIM_TIMC.
HRTIM_TIMC_TIMCCR.
HRTIM_TIMC_TIMCISR.
HRTIM_TIMC_TIMCICR.
HRTIM_TIMC_TIMCDIER5.
HRTIM_TIMC_CNTCR.
HRTIM_TIMC_PERCR.
HRTIM_TIMC_REPCR.
HRTIM_TIMC_CMP1CR.
HRTIM_TIMC_CMP1CCR.
HRTIM_TIMC_CMP2CR.
HRTIM_TIMC_CMP3CR.
HRTIM_TIMC_CMP4CR.
HRTIM_TIMC_CPT1CR.
HRTIM_TIMC_CPT2CR.
HRTIM_TIMC_DTCR.
HRTIM_TIMC_SETC1R.
HRTIM_TIMC_RSTC1R.
HRTIM_TIMC_SETC2R.
HRTIM_TIMC_RSTC2R.
HRTIM_TIMC_EEFCR1.
HRTIM_TIMC_EEFCR2.
HRTIM_TIMC_RSTCR.
HRTIM_TIMC_CHPCR.
HRTIM_TIMC_CPT1CCR.
HRTIM_TIMC_CPT2CCR.
HRTIM_TIMC_OUTCR.
HRTIM_TIMC_FLTCR.
;

$40017600 constant HRTIM_TIMD ( High Resolution Timer: TIMD ) 
HRTIM_TIMD $0 + constant HRTIM_TIMD_TIMDCR ( read-write )  \ Timerx Control Register
HRTIM_TIMD $4 + constant HRTIM_TIMD_TIMDISR ( read-only )  \ Timerx Interrupt Status  Register
HRTIM_TIMD $8 + constant HRTIM_TIMD_TIMDICR ( write-only )  \ Timerx Interrupt Clear  Register
HRTIM_TIMD $C + constant HRTIM_TIMD_TIMDDIER5 ( read-write )  \ TIMxDIER5
HRTIM_TIMD $10 + constant HRTIM_TIMD_CNTDR ( read-write )  \ Timerx Counter Register
HRTIM_TIMD $14 + constant HRTIM_TIMD_PERDR ( read-write )  \ Timerx Period Register
HRTIM_TIMD $18 + constant HRTIM_TIMD_REPDR ( read-write )  \ Timerx Repetition Register
HRTIM_TIMD $1C + constant HRTIM_TIMD_CMP1DR ( read-write )  \ Timerx Compare 1 Register
HRTIM_TIMD $20 + constant HRTIM_TIMD_CMP1CDR ( read-write )  \ Timerx Compare 1 Compound  Register
HRTIM_TIMD $24 + constant HRTIM_TIMD_CMP2DR ( read-write )  \ Timerx Compare 2 Register
HRTIM_TIMD $28 + constant HRTIM_TIMD_CMP3DR ( read-write )  \ Timerx Compare 3 Register
HRTIM_TIMD $2C + constant HRTIM_TIMD_CMP4DR ( read-write )  \ Timerx Compare 4 Register
HRTIM_TIMD $30 + constant HRTIM_TIMD_CPT1DR ( read-only )  \ Timerx Capture 1 Register
HRTIM_TIMD $34 + constant HRTIM_TIMD_CPT2DR ( read-only )  \ Timerx Capture 2 Register
HRTIM_TIMD $38 + constant HRTIM_TIMD_DTDR ( read-write )  \ Timerx Deadtime Register
HRTIM_TIMD $3C + constant HRTIM_TIMD_SETD1R ( read-write )  \ Timerx Output1 Set Register
HRTIM_TIMD $40 + constant HRTIM_TIMD_RSTD1R ( read-write )  \ Timerx Output1 Reset Register
HRTIM_TIMD $44 + constant HRTIM_TIMD_SETD2R ( read-write )  \ Timerx Output2 Set Register
HRTIM_TIMD $48 + constant HRTIM_TIMD_RSTD2R ( read-write )  \ Timerx Output2 Reset Register
HRTIM_TIMD $4C + constant HRTIM_TIMD_EEFDR1 ( read-write )  \ Timerx External Event Filtering Register  1
HRTIM_TIMD $50 + constant HRTIM_TIMD_EEFDR2 ( read-write )  \ Timerx External Event Filtering Register  2
HRTIM_TIMD $54 + constant HRTIM_TIMD_RSTDR ( read-write )  \ TimerA Reset Register
HRTIM_TIMD $58 + constant HRTIM_TIMD_CHPDR ( read-write )  \ Timerx Chopper Register
HRTIM_TIMD $5C + constant HRTIM_TIMD_CPT1DCR ( read-write )  \ Timerx Capture 2 Control  Register
HRTIM_TIMD $60 + constant HRTIM_TIMD_CPT2DCR ( read-write )  \ CPT2xCR
HRTIM_TIMD $64 + constant HRTIM_TIMD_OUTDR ( read-write )  \ Timerx Output Register
HRTIM_TIMD $68 + constant HRTIM_TIMD_FLTDR ( read-write )  \ Timerx Fault Register
: HRTIM_TIMD_TIMDCR. cr ." HRTIM_TIMD_TIMDCR.  RW   $" HRTIM_TIMD_TIMDCR @ dup hex.  bin1. ;
: HRTIM_TIMD_TIMDISR. cr ." HRTIM_TIMD_TIMDISR.  RO   $" HRTIM_TIMD_TIMDISR @ dup hex.  bin1. ;
: HRTIM_TIMD_TIMDICR. cr ." HRTIM_TIMD_TIMDICR " WRITEONLY ; 
: HRTIM_TIMD_TIMDDIER5. cr ." HRTIM_TIMD_TIMDDIER5.  RW   $" HRTIM_TIMD_TIMDDIER5 @ dup hex.  bin1. ;
: HRTIM_TIMD_CNTDR. cr ." HRTIM_TIMD_CNTDR.  RW   $" HRTIM_TIMD_CNTDR @ dup hex.  bin1. ;
: HRTIM_TIMD_PERDR. cr ." HRTIM_TIMD_PERDR.  RW   $" HRTIM_TIMD_PERDR @ dup hex.  bin1. ;
: HRTIM_TIMD_REPDR. cr ." HRTIM_TIMD_REPDR.  RW   $" HRTIM_TIMD_REPDR @ dup hex.  bin1. ;
: HRTIM_TIMD_CMP1DR. cr ." HRTIM_TIMD_CMP1DR.  RW   $" HRTIM_TIMD_CMP1DR @ dup hex.  bin1. ;
: HRTIM_TIMD_CMP1CDR. cr ." HRTIM_TIMD_CMP1CDR.  RW   $" HRTIM_TIMD_CMP1CDR @ dup hex.  bin1. ;
: HRTIM_TIMD_CMP2DR. cr ." HRTIM_TIMD_CMP2DR.  RW   $" HRTIM_TIMD_CMP2DR @ dup hex.  bin1. ;
: HRTIM_TIMD_CMP3DR. cr ." HRTIM_TIMD_CMP3DR.  RW   $" HRTIM_TIMD_CMP3DR @ dup hex.  bin1. ;
: HRTIM_TIMD_CMP4DR. cr ." HRTIM_TIMD_CMP4DR.  RW   $" HRTIM_TIMD_CMP4DR @ dup hex.  bin1. ;
: HRTIM_TIMD_CPT1DR. cr ." HRTIM_TIMD_CPT1DR.  RO   $" HRTIM_TIMD_CPT1DR @ dup hex.  bin1. ;
: HRTIM_TIMD_CPT2DR. cr ." HRTIM_TIMD_CPT2DR.  RO   $" HRTIM_TIMD_CPT2DR @ dup hex.  bin1. ;
: HRTIM_TIMD_DTDR. cr ." HRTIM_TIMD_DTDR.  RW   $" HRTIM_TIMD_DTDR @ dup hex.  bin1. ;
: HRTIM_TIMD_SETD1R. cr ." HRTIM_TIMD_SETD1R.  RW   $" HRTIM_TIMD_SETD1R @ dup hex.  bin1. ;
: HRTIM_TIMD_RSTD1R. cr ." HRTIM_TIMD_RSTD1R.  RW   $" HRTIM_TIMD_RSTD1R @ dup hex.  bin1. ;
: HRTIM_TIMD_SETD2R. cr ." HRTIM_TIMD_SETD2R.  RW   $" HRTIM_TIMD_SETD2R @ dup hex.  bin1. ;
: HRTIM_TIMD_RSTD2R. cr ." HRTIM_TIMD_RSTD2R.  RW   $" HRTIM_TIMD_RSTD2R @ dup hex.  bin1. ;
: HRTIM_TIMD_EEFDR1. cr ." HRTIM_TIMD_EEFDR1.  RW   $" HRTIM_TIMD_EEFDR1 @ dup hex.  bin1. ;
: HRTIM_TIMD_EEFDR2. cr ." HRTIM_TIMD_EEFDR2.  RW   $" HRTIM_TIMD_EEFDR2 @ dup hex.  bin1. ;
: HRTIM_TIMD_RSTDR. cr ." HRTIM_TIMD_RSTDR.  RW   $" HRTIM_TIMD_RSTDR @ dup hex.  bin1. ;
: HRTIM_TIMD_CHPDR. cr ." HRTIM_TIMD_CHPDR.  RW   $" HRTIM_TIMD_CHPDR @ dup hex.  bin1. ;
: HRTIM_TIMD_CPT1DCR. cr ." HRTIM_TIMD_CPT1DCR.  RW   $" HRTIM_TIMD_CPT1DCR @ dup hex.  bin1. ;
: HRTIM_TIMD_CPT2DCR. cr ." HRTIM_TIMD_CPT2DCR.  RW   $" HRTIM_TIMD_CPT2DCR @ dup hex.  bin1. ;
: HRTIM_TIMD_OUTDR. cr ." HRTIM_TIMD_OUTDR.  RW   $" HRTIM_TIMD_OUTDR @ dup hex.  bin1. ;
: HRTIM_TIMD_FLTDR. cr ." HRTIM_TIMD_FLTDR.  RW   $" HRTIM_TIMD_FLTDR @ dup hex.  bin1. ;
: HRTIM_TIMD.
HRTIM_TIMD_TIMDCR.
HRTIM_TIMD_TIMDISR.
HRTIM_TIMD_TIMDICR.
HRTIM_TIMD_TIMDDIER5.
HRTIM_TIMD_CNTDR.
HRTIM_TIMD_PERDR.
HRTIM_TIMD_REPDR.
HRTIM_TIMD_CMP1DR.
HRTIM_TIMD_CMP1CDR.
HRTIM_TIMD_CMP2DR.
HRTIM_TIMD_CMP3DR.
HRTIM_TIMD_CMP4DR.
HRTIM_TIMD_CPT1DR.
HRTIM_TIMD_CPT2DR.
HRTIM_TIMD_DTDR.
HRTIM_TIMD_SETD1R.
HRTIM_TIMD_RSTD1R.
HRTIM_TIMD_SETD2R.
HRTIM_TIMD_RSTD2R.
HRTIM_TIMD_EEFDR1.
HRTIM_TIMD_EEFDR2.
HRTIM_TIMD_RSTDR.
HRTIM_TIMD_CHPDR.
HRTIM_TIMD_CPT1DCR.
HRTIM_TIMD_CPT2DCR.
HRTIM_TIMD_OUTDR.
HRTIM_TIMD_FLTDR.
;

$40017680 constant HRTIM_TIME ( High Resolution Timer: TIME ) 
HRTIM_TIME $0 + constant HRTIM_TIME_TIMECR ( read-write )  \ Timerx Control Register
HRTIM_TIME $4 + constant HRTIM_TIME_TIMEISR ( read-only )  \ Timerx Interrupt Status  Register
HRTIM_TIME $8 + constant HRTIM_TIME_TIMEICR ( write-only )  \ Timerx Interrupt Clear  Register
HRTIM_TIME $C + constant HRTIM_TIME_TIMEDIER5 ( read-write )  \ TIMxDIER5
HRTIM_TIME $10 + constant HRTIM_TIME_CNTER ( read-write )  \ Timerx Counter Register
HRTIM_TIME $14 + constant HRTIM_TIME_PERER ( read-write )  \ Timerx Period Register
HRTIM_TIME $18 + constant HRTIM_TIME_REPER ( read-write )  \ Timerx Repetition Register
HRTIM_TIME $1C + constant HRTIM_TIME_CMP1ER ( read-write )  \ Timerx Compare 1 Register
HRTIM_TIME $20 + constant HRTIM_TIME_CMP1CER ( read-write )  \ Timerx Compare 1 Compound  Register
HRTIM_TIME $24 + constant HRTIM_TIME_CMP2ER ( read-write )  \ Timerx Compare 2 Register
HRTIM_TIME $28 + constant HRTIM_TIME_CMP3ER ( read-write )  \ Timerx Compare 3 Register
HRTIM_TIME $2C + constant HRTIM_TIME_CMP4ER ( read-write )  \ Timerx Compare 4 Register
HRTIM_TIME $30 + constant HRTIM_TIME_CPT1ER ( read-only )  \ Timerx Capture 1 Register
HRTIM_TIME $34 + constant HRTIM_TIME_CPT2ER ( read-only )  \ Timerx Capture 2 Register
HRTIM_TIME $38 + constant HRTIM_TIME_DTER ( read-write )  \ Timerx Deadtime Register
HRTIM_TIME $3C + constant HRTIM_TIME_SETE1R ( read-write )  \ Timerx Output1 Set Register
HRTIM_TIME $40 + constant HRTIM_TIME_RSTE1R ( read-write )  \ Timerx Output1 Reset Register
HRTIM_TIME $44 + constant HRTIM_TIME_SETE2R ( read-write )  \ Timerx Output2 Set Register
HRTIM_TIME $48 + constant HRTIM_TIME_RSTE2R ( read-write )  \ Timerx Output2 Reset Register
HRTIM_TIME $4C + constant HRTIM_TIME_EEFER1 ( read-write )  \ Timerx External Event Filtering Register  1
HRTIM_TIME $50 + constant HRTIM_TIME_EEFER2 ( read-write )  \ Timerx External Event Filtering Register  2
HRTIM_TIME $54 + constant HRTIM_TIME_RSTER ( read-write )  \ TimerA Reset Register
HRTIM_TIME $58 + constant HRTIM_TIME_CHPER ( read-write )  \ Timerx Chopper Register
HRTIM_TIME $5C + constant HRTIM_TIME_CPT1ECR ( read-write )  \ Timerx Capture 2 Control  Register
HRTIM_TIME $60 + constant HRTIM_TIME_CPT2ECR ( read-write )  \ CPT2xCR
HRTIM_TIME $64 + constant HRTIM_TIME_OUTER ( read-write )  \ Timerx Output Register
HRTIM_TIME $68 + constant HRTIM_TIME_FLTER ( read-write )  \ Timerx Fault Register
: HRTIM_TIME_TIMECR. cr ." HRTIM_TIME_TIMECR.  RW   $" HRTIM_TIME_TIMECR @ dup hex.  bin1. ;
: HRTIM_TIME_TIMEISR. cr ." HRTIM_TIME_TIMEISR.  RO   $" HRTIM_TIME_TIMEISR @ dup hex.  bin1. ;
: HRTIM_TIME_TIMEICR. cr ." HRTIM_TIME_TIMEICR " WRITEONLY ; 
: HRTIM_TIME_TIMEDIER5. cr ." HRTIM_TIME_TIMEDIER5.  RW   $" HRTIM_TIME_TIMEDIER5 @ dup hex.  bin1. ;
: HRTIM_TIME_CNTER. cr ." HRTIM_TIME_CNTER.  RW   $" HRTIM_TIME_CNTER @ dup hex.  bin1. ;
: HRTIM_TIME_PERER. cr ." HRTIM_TIME_PERER.  RW   $" HRTIM_TIME_PERER @ dup hex.  bin1. ;
: HRTIM_TIME_REPER. cr ." HRTIM_TIME_REPER.  RW   $" HRTIM_TIME_REPER @ dup hex.  bin1. ;
: HRTIM_TIME_CMP1ER. cr ." HRTIM_TIME_CMP1ER.  RW   $" HRTIM_TIME_CMP1ER @ dup hex.  bin1. ;
: HRTIM_TIME_CMP1CER. cr ." HRTIM_TIME_CMP1CER.  RW   $" HRTIM_TIME_CMP1CER @ dup hex.  bin1. ;
: HRTIM_TIME_CMP2ER. cr ." HRTIM_TIME_CMP2ER.  RW   $" HRTIM_TIME_CMP2ER @ dup hex.  bin1. ;
: HRTIM_TIME_CMP3ER. cr ." HRTIM_TIME_CMP3ER.  RW   $" HRTIM_TIME_CMP3ER @ dup hex.  bin1. ;
: HRTIM_TIME_CMP4ER. cr ." HRTIM_TIME_CMP4ER.  RW   $" HRTIM_TIME_CMP4ER @ dup hex.  bin1. ;
: HRTIM_TIME_CPT1ER. cr ." HRTIM_TIME_CPT1ER.  RO   $" HRTIM_TIME_CPT1ER @ dup hex.  bin1. ;
: HRTIM_TIME_CPT2ER. cr ." HRTIM_TIME_CPT2ER.  RO   $" HRTIM_TIME_CPT2ER @ dup hex.  bin1. ;
: HRTIM_TIME_DTER. cr ." HRTIM_TIME_DTER.  RW   $" HRTIM_TIME_DTER @ dup hex.  bin1. ;
: HRTIM_TIME_SETE1R. cr ." HRTIM_TIME_SETE1R.  RW   $" HRTIM_TIME_SETE1R @ dup hex.  bin1. ;
: HRTIM_TIME_RSTE1R. cr ." HRTIM_TIME_RSTE1R.  RW   $" HRTIM_TIME_RSTE1R @ dup hex.  bin1. ;
: HRTIM_TIME_SETE2R. cr ." HRTIM_TIME_SETE2R.  RW   $" HRTIM_TIME_SETE2R @ dup hex.  bin1. ;
: HRTIM_TIME_RSTE2R. cr ." HRTIM_TIME_RSTE2R.  RW   $" HRTIM_TIME_RSTE2R @ dup hex.  bin1. ;
: HRTIM_TIME_EEFER1. cr ." HRTIM_TIME_EEFER1.  RW   $" HRTIM_TIME_EEFER1 @ dup hex.  bin1. ;
: HRTIM_TIME_EEFER2. cr ." HRTIM_TIME_EEFER2.  RW   $" HRTIM_TIME_EEFER2 @ dup hex.  bin1. ;
: HRTIM_TIME_RSTER. cr ." HRTIM_TIME_RSTER.  RW   $" HRTIM_TIME_RSTER @ dup hex.  bin1. ;
: HRTIM_TIME_CHPER. cr ." HRTIM_TIME_CHPER.  RW   $" HRTIM_TIME_CHPER @ dup hex.  bin1. ;
: HRTIM_TIME_CPT1ECR. cr ." HRTIM_TIME_CPT1ECR.  RW   $" HRTIM_TIME_CPT1ECR @ dup hex.  bin1. ;
: HRTIM_TIME_CPT2ECR. cr ." HRTIM_TIME_CPT2ECR.  RW   $" HRTIM_TIME_CPT2ECR @ dup hex.  bin1. ;
: HRTIM_TIME_OUTER. cr ." HRTIM_TIME_OUTER.  RW   $" HRTIM_TIME_OUTER @ dup hex.  bin1. ;
: HRTIM_TIME_FLTER. cr ." HRTIM_TIME_FLTER.  RW   $" HRTIM_TIME_FLTER @ dup hex.  bin1. ;
: HRTIM_TIME.
HRTIM_TIME_TIMECR.
HRTIM_TIME_TIMEISR.
HRTIM_TIME_TIMEICR.
HRTIM_TIME_TIMEDIER5.
HRTIM_TIME_CNTER.
HRTIM_TIME_PERER.
HRTIM_TIME_REPER.
HRTIM_TIME_CMP1ER.
HRTIM_TIME_CMP1CER.
HRTIM_TIME_CMP2ER.
HRTIM_TIME_CMP3ER.
HRTIM_TIME_CMP4ER.
HRTIM_TIME_CPT1ER.
HRTIM_TIME_CPT2ER.
HRTIM_TIME_DTER.
HRTIM_TIME_SETE1R.
HRTIM_TIME_RSTE1R.
HRTIM_TIME_SETE2R.
HRTIM_TIME_RSTE2R.
HRTIM_TIME_EEFER1.
HRTIM_TIME_EEFER2.
HRTIM_TIME_RSTER.
HRTIM_TIME_CHPER.
HRTIM_TIME_CPT1ECR.
HRTIM_TIME_CPT2ECR.
HRTIM_TIME_OUTER.
HRTIM_TIME_FLTER.
;

$40017780 constant HRTIM_Common ( High Resolution Timer: Common  functions ) 
HRTIM_Common $0 + constant HRTIM_Common_CR1 ( read-write )  \ Control Register 1
HRTIM_Common $4 + constant HRTIM_Common_CR2 ( read-write )  \ Control Register 2
HRTIM_Common $8 + constant HRTIM_Common_ISR (  )  \ Interrupt Status Register
HRTIM_Common $C + constant HRTIM_Common_ICR (  )  \ Interrupt Clear Register
HRTIM_Common $10 + constant HRTIM_Common_IER ( read-write )  \ Interrupt Enable Register
HRTIM_Common $14 + constant HRTIM_Common_OENR ( write-only )  \ Output Enable Register
HRTIM_Common $18 + constant HRTIM_Common_DISR ( read-write )  \ DISR
HRTIM_Common $1C + constant HRTIM_Common_ODSR ( read-only )  \ Output Disable Status Register
HRTIM_Common $20 + constant HRTIM_Common_BMCR ( read-write )  \ Burst Mode Control Register
HRTIM_Common $24 + constant HRTIM_Common_BMTRG ( read-write )  \ BMTRG
HRTIM_Common $28 + constant HRTIM_Common_BMCMPR6 ( read-write )  \ BMCMPR6
HRTIM_Common $2C + constant HRTIM_Common_BMPER ( read-write )  \ Burst Mode Period Register
HRTIM_Common $30 + constant HRTIM_Common_EECR1 ( read-write )  \ Timer External Event Control Register  1
HRTIM_Common $34 + constant HRTIM_Common_EECR2 ( read-write )  \ Timer External Event Control Register  2
HRTIM_Common $38 + constant HRTIM_Common_EECR3 ( read-write )  \ Timer External Event Control Register  3
HRTIM_Common $3C + constant HRTIM_Common_ADC1R ( read-write )  \ ADC Trigger 1 Register
HRTIM_Common $40 + constant HRTIM_Common_ADC2R ( read-write )  \ ADC Trigger 2 Register
HRTIM_Common $44 + constant HRTIM_Common_ADC3R ( read-write )  \ ADC Trigger 3 Register
HRTIM_Common $48 + constant HRTIM_Common_ADC4R ( read-write )  \ ADC Trigger 4 Register
HRTIM_Common $4C + constant HRTIM_Common_DLLCR ( read-write )  \ DLL Control Register
HRTIM_Common $50 + constant HRTIM_Common_FLTINR1 ( read-write )  \ HRTIM Fault Input Register 1
HRTIM_Common $54 + constant HRTIM_Common_FLTINR2 ( read-write )  \ HRTIM Fault Input Register 2
HRTIM_Common $58 + constant HRTIM_Common_BDMUPDR ( read-write )  \ BDMUPDR
HRTIM_Common $5C + constant HRTIM_Common_BDTxUPR ( read-write )  \ Burst DMA Timerx update  Register
HRTIM_Common $60 + constant HRTIM_Common_BDMADR ( read-write )  \ Burst DMA Data Register
: HRTIM_Common_CR1. cr ." HRTIM_Common_CR1.  RW   $" HRTIM_Common_CR1 @ dup hex.  bin1. ;
: HRTIM_Common_CR2. cr ." HRTIM_Common_CR2.  RW   $" HRTIM_Common_CR2 @ dup hex.  bin1. ;
: HRTIM_Common_ISR. cr ." HRTIM_Common_ISR.   $" HRTIM_Common_ISR @ dup hex.  bin1. ;
: HRTIM_Common_ICR. cr ." HRTIM_Common_ICR.   $" HRTIM_Common_ICR @ dup hex.  bin1. ;
: HRTIM_Common_IER. cr ." HRTIM_Common_IER.  RW   $" HRTIM_Common_IER @ dup hex.  bin1. ;
: HRTIM_Common_OENR. cr ." HRTIM_Common_OENR " WRITEONLY ; 
: HRTIM_Common_DISR. cr ." HRTIM_Common_DISR.  RW   $" HRTIM_Common_DISR @ dup hex.  bin1. ;
: HRTIM_Common_ODSR. cr ." HRTIM_Common_ODSR.  RO   $" HRTIM_Common_ODSR @ dup hex.  bin1. ;
: HRTIM_Common_BMCR. cr ." HRTIM_Common_BMCR.  RW   $" HRTIM_Common_BMCR @ dup hex.  bin1. ;
: HRTIM_Common_BMTRG. cr ." HRTIM_Common_BMTRG.  RW   $" HRTIM_Common_BMTRG @ dup hex.  bin1. ;
: HRTIM_Common_BMCMPR6. cr ." HRTIM_Common_BMCMPR6.  RW   $" HRTIM_Common_BMCMPR6 @ dup hex.  bin1. ;
: HRTIM_Common_BMPER. cr ." HRTIM_Common_BMPER.  RW   $" HRTIM_Common_BMPER @ dup hex.  bin1. ;
: HRTIM_Common_EECR1. cr ." HRTIM_Common_EECR1.  RW   $" HRTIM_Common_EECR1 @ dup hex.  bin1. ;
: HRTIM_Common_EECR2. cr ." HRTIM_Common_EECR2.  RW   $" HRTIM_Common_EECR2 @ dup hex.  bin1. ;
: HRTIM_Common_EECR3. cr ." HRTIM_Common_EECR3.  RW   $" HRTIM_Common_EECR3 @ dup hex.  bin1. ;
: HRTIM_Common_ADC1R. cr ." HRTIM_Common_ADC1R.  RW   $" HRTIM_Common_ADC1R @ dup hex.  bin1. ;
: HRTIM_Common_ADC2R. cr ." HRTIM_Common_ADC2R.  RW   $" HRTIM_Common_ADC2R @ dup hex.  bin1. ;
: HRTIM_Common_ADC3R. cr ." HRTIM_Common_ADC3R.  RW   $" HRTIM_Common_ADC3R @ dup hex.  bin1. ;
: HRTIM_Common_ADC4R. cr ." HRTIM_Common_ADC4R.  RW   $" HRTIM_Common_ADC4R @ dup hex.  bin1. ;
: HRTIM_Common_DLLCR. cr ." HRTIM_Common_DLLCR.  RW   $" HRTIM_Common_DLLCR @ dup hex.  bin1. ;
: HRTIM_Common_FLTINR1. cr ." HRTIM_Common_FLTINR1.  RW   $" HRTIM_Common_FLTINR1 @ dup hex.  bin1. ;
: HRTIM_Common_FLTINR2. cr ." HRTIM_Common_FLTINR2.  RW   $" HRTIM_Common_FLTINR2 @ dup hex.  bin1. ;
: HRTIM_Common_BDMUPDR. cr ." HRTIM_Common_BDMUPDR.  RW   $" HRTIM_Common_BDMUPDR @ dup hex.  bin1. ;
: HRTIM_Common_BDTxUPR. cr ." HRTIM_Common_BDTxUPR.  RW   $" HRTIM_Common_BDTxUPR @ dup hex.  bin1. ;
: HRTIM_Common_BDMADR. cr ." HRTIM_Common_BDMADR.  RW   $" HRTIM_Common_BDMADR @ dup hex.  bin1. ;
: HRTIM_Common.
HRTIM_Common_CR1.
HRTIM_Common_CR2.
HRTIM_Common_ISR.
HRTIM_Common_ICR.
HRTIM_Common_IER.
HRTIM_Common_OENR.
HRTIM_Common_DISR.
HRTIM_Common_ODSR.
HRTIM_Common_BMCR.
HRTIM_Common_BMTRG.
HRTIM_Common_BMCMPR6.
HRTIM_Common_BMPER.
HRTIM_Common_EECR1.
HRTIM_Common_EECR2.
HRTIM_Common_EECR3.
HRTIM_Common_ADC1R.
HRTIM_Common_ADC2R.
HRTIM_Common_ADC3R.
HRTIM_Common_ADC4R.
HRTIM_Common_DLLCR.
HRTIM_Common_FLTINR1.
HRTIM_Common_FLTINR2.
HRTIM_Common_BDMUPDR.
HRTIM_Common_BDTxUPR.
HRTIM_Common_BDMADR.
;

$40014400 constant TIM16 ( General-purpose-timers ) 
TIM16 $0 + constant TIM16_CR1 ( read-write )  \ control register 1
TIM16 $4 + constant TIM16_CR2 ( read-write )  \ control register 2
TIM16 $C + constant TIM16_DIER ( read-write )  \ DMA/Interrupt enable register
TIM16 $10 + constant TIM16_SR ( read-write )  \ status register
TIM16 $14 + constant TIM16_EGR ( write-only )  \ event generation register
TIM16 $18 + constant TIM16_CCMR1_Output ( read-write )  \ capture/compare mode register output  mode
TIM16 $18 + constant TIM16_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM16 $20 + constant TIM16_CCER ( read-write )  \ capture/compare enable  register
TIM16 $24 + constant TIM16_CNT (  )  \ counter
TIM16 $28 + constant TIM16_PSC ( read-write )  \ prescaler
TIM16 $2C + constant TIM16_ARR ( read-write )  \ auto-reload register
TIM16 $30 + constant TIM16_RCR ( read-write )  \ repetition counter register
TIM16 $34 + constant TIM16_CCR1 ( read-write )  \ capture/compare register 1
TIM16 $44 + constant TIM16_BDTR ( read-write )  \ break and dead-time register
TIM16 $48 + constant TIM16_DCR ( read-write )  \ DMA control register
TIM16 $4C + constant TIM16_DMAR ( read-write )  \ DMA address for full transfer
TIM16 $60 + constant TIM16_TIM16_AF1 ( read-write )  \ TIM16 alternate function register  1
TIM16 $68 + constant TIM16_TIM16_TISEL ( read-write )  \ TIM16 input selection register
: TIM16_CR1. cr ." TIM16_CR1.  RW   $" TIM16_CR1 @ dup hex.  bin1. ;
: TIM16_CR2. cr ." TIM16_CR2.  RW   $" TIM16_CR2 @ dup hex.  bin1. ;
: TIM16_DIER. cr ." TIM16_DIER.  RW   $" TIM16_DIER @ dup hex.  bin1. ;
: TIM16_SR. cr ." TIM16_SR.  RW   $" TIM16_SR @ dup hex.  bin1. ;
: TIM16_EGR. cr ." TIM16_EGR " WRITEONLY ; 
: TIM16_CCMR1_Output. cr ." TIM16_CCMR1_Output.  RW   $" TIM16_CCMR1_Output @ dup hex.  bin1. ;
: TIM16_CCMR1_Input. cr ." TIM16_CCMR1_Input.  RW   $" TIM16_CCMR1_Input @ dup hex.  bin1. ;
: TIM16_CCER. cr ." TIM16_CCER.  RW   $" TIM16_CCER @ dup hex.  bin1. ;
: TIM16_CNT. cr ." TIM16_CNT.   $" TIM16_CNT @ dup hex.  bin1. ;
: TIM16_PSC. cr ." TIM16_PSC.  RW   $" TIM16_PSC @ dup hex.  bin1. ;
: TIM16_ARR. cr ." TIM16_ARR.  RW   $" TIM16_ARR @ dup hex.  bin1. ;
: TIM16_RCR. cr ." TIM16_RCR.  RW   $" TIM16_RCR @ dup hex.  bin1. ;
: TIM16_CCR1. cr ." TIM16_CCR1.  RW   $" TIM16_CCR1 @ dup hex.  bin1. ;
: TIM16_BDTR. cr ." TIM16_BDTR.  RW   $" TIM16_BDTR @ dup hex.  bin1. ;
: TIM16_DCR. cr ." TIM16_DCR.  RW   $" TIM16_DCR @ dup hex.  bin1. ;
: TIM16_DMAR. cr ." TIM16_DMAR.  RW   $" TIM16_DMAR @ dup hex.  bin1. ;
: TIM16_TIM16_AF1. cr ." TIM16_TIM16_AF1.  RW   $" TIM16_TIM16_AF1 @ dup hex.  bin1. ;
: TIM16_TIM16_TISEL. cr ." TIM16_TIM16_TISEL.  RW   $" TIM16_TIM16_TISEL @ dup hex.  bin1. ;
: TIM16.
TIM16_CR1.
TIM16_CR2.
TIM16_DIER.
TIM16_SR.
TIM16_EGR.
TIM16_CCMR1_Output.
TIM16_CCMR1_Input.
TIM16_CCER.
TIM16_CNT.
TIM16_PSC.
TIM16_ARR.
TIM16_RCR.
TIM16_CCR1.
TIM16_BDTR.
TIM16_DCR.
TIM16_DMAR.
TIM16_TIM16_AF1.
TIM16_TIM16_TISEL.
;

$40014800 constant TIM17 ( General-purpose-timers ) 
TIM17 $0 + constant TIM17_CR1 ( read-write )  \ control register 1
TIM17 $4 + constant TIM17_CR2 ( read-write )  \ control register 2
TIM17 $C + constant TIM17_DIER ( read-write )  \ DMA/Interrupt enable register
TIM17 $10 + constant TIM17_SR ( read-write )  \ status register
TIM17 $14 + constant TIM17_EGR ( write-only )  \ event generation register
TIM17 $18 + constant TIM17_CCMR1_Output ( read-write )  \ capture/compare mode register output  mode
TIM17 $18 + constant TIM17_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM17 $20 + constant TIM17_CCER ( read-write )  \ capture/compare enable  register
TIM17 $24 + constant TIM17_CNT (  )  \ counter
TIM17 $28 + constant TIM17_PSC ( read-write )  \ prescaler
TIM17 $2C + constant TIM17_ARR ( read-write )  \ auto-reload register
TIM17 $30 + constant TIM17_RCR ( read-write )  \ repetition counter register
TIM17 $34 + constant TIM17_CCR1 ( read-write )  \ capture/compare register 1
TIM17 $44 + constant TIM17_BDTR ( read-write )  \ break and dead-time register
TIM17 $48 + constant TIM17_DCR ( read-write )  \ DMA control register
TIM17 $4C + constant TIM17_DMAR ( read-write )  \ DMA address for full transfer
TIM17 $60 + constant TIM17_TIM17_AF1 ( read-write )  \ TIM17 alternate function register  1
TIM17 $68 + constant TIM17_TIM17_TISEL ( read-write )  \ TIM17 input selection register
: TIM17_CR1. cr ." TIM17_CR1.  RW   $" TIM17_CR1 @ dup hex.  bin1. ;
: TIM17_CR2. cr ." TIM17_CR2.  RW   $" TIM17_CR2 @ dup hex.  bin1. ;
: TIM17_DIER. cr ." TIM17_DIER.  RW   $" TIM17_DIER @ dup hex.  bin1. ;
: TIM17_SR. cr ." TIM17_SR.  RW   $" TIM17_SR @ dup hex.  bin1. ;
: TIM17_EGR. cr ." TIM17_EGR " WRITEONLY ; 
: TIM17_CCMR1_Output. cr ." TIM17_CCMR1_Output.  RW   $" TIM17_CCMR1_Output @ dup hex.  bin1. ;
: TIM17_CCMR1_Input. cr ." TIM17_CCMR1_Input.  RW   $" TIM17_CCMR1_Input @ dup hex.  bin1. ;
: TIM17_CCER. cr ." TIM17_CCER.  RW   $" TIM17_CCER @ dup hex.  bin1. ;
: TIM17_CNT. cr ." TIM17_CNT.   $" TIM17_CNT @ dup hex.  bin1. ;
: TIM17_PSC. cr ." TIM17_PSC.  RW   $" TIM17_PSC @ dup hex.  bin1. ;
: TIM17_ARR. cr ." TIM17_ARR.  RW   $" TIM17_ARR @ dup hex.  bin1. ;
: TIM17_RCR. cr ." TIM17_RCR.  RW   $" TIM17_RCR @ dup hex.  bin1. ;
: TIM17_CCR1. cr ." TIM17_CCR1.  RW   $" TIM17_CCR1 @ dup hex.  bin1. ;
: TIM17_BDTR. cr ." TIM17_BDTR.  RW   $" TIM17_BDTR @ dup hex.  bin1. ;
: TIM17_DCR. cr ." TIM17_DCR.  RW   $" TIM17_DCR @ dup hex.  bin1. ;
: TIM17_DMAR. cr ." TIM17_DMAR.  RW   $" TIM17_DMAR @ dup hex.  bin1. ;
: TIM17_TIM17_AF1. cr ." TIM17_TIM17_AF1.  RW   $" TIM17_TIM17_AF1 @ dup hex.  bin1. ;
: TIM17_TIM17_TISEL. cr ." TIM17_TIM17_TISEL.  RW   $" TIM17_TIM17_TISEL @ dup hex.  bin1. ;
: TIM17.
TIM17_CR1.
TIM17_CR2.
TIM17_DIER.
TIM17_SR.
TIM17_EGR.
TIM17_CCMR1_Output.
TIM17_CCMR1_Input.
TIM17_CCER.
TIM17_CNT.
TIM17_PSC.
TIM17_ARR.
TIM17_RCR.
TIM17_CCR1.
TIM17_BDTR.
TIM17_DCR.
TIM17_DMAR.
TIM17_TIM17_AF1.
TIM17_TIM17_TISEL.
;

$40014000 constant TIM15 ( General purpose timers ) 
TIM15 $0 + constant TIM15_CR1 ( read-write )  \ control register 1
TIM15 $4 + constant TIM15_CR2 ( read-write )  \ control register 2
TIM15 $8 + constant TIM15_SMCR ( read-write )  \ slave mode control register
TIM15 $C + constant TIM15_DIER ( read-write )  \ DMA/Interrupt enable register
TIM15 $10 + constant TIM15_SR ( read-write )  \ status register
TIM15 $14 + constant TIM15_EGR ( write-only )  \ event generation register
TIM15 $18 + constant TIM15_CCMR1_Output ( read-write )  \ capture/compare mode register output  mode
TIM15 $18 + constant TIM15_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM15 $20 + constant TIM15_CCER ( read-write )  \ capture/compare enable  register
TIM15 $24 + constant TIM15_CNT (  )  \ counter
TIM15 $28 + constant TIM15_PSC ( read-write )  \ prescaler
TIM15 $2C + constant TIM15_ARR ( read-write )  \ auto-reload register
TIM15 $30 + constant TIM15_RCR ( read-write )  \ repetition counter register
TIM15 $34 + constant TIM15_CCR1 ( read-write )  \ capture/compare register 1
TIM15 $38 + constant TIM15_CCR2 ( read-write )  \ capture/compare register 2
TIM15 $44 + constant TIM15_BDTR ( read-write )  \ break and dead-time register
TIM15 $48 + constant TIM15_DCR ( read-write )  \ DMA control register
TIM15 $4C + constant TIM15_DMAR ( read-write )  \ DMA address for full transfer
TIM15 $60 + constant TIM15_AF1 ( read-write )  \ TIM15 alternate fdfsdm1_breakon register  1
TIM15 $68 + constant TIM15_TISEL ( read-write )  \ TIM15 input selection register
: TIM15_CR1. cr ." TIM15_CR1.  RW   $" TIM15_CR1 @ dup hex.  bin1. ;
: TIM15_CR2. cr ." TIM15_CR2.  RW   $" TIM15_CR2 @ dup hex.  bin1. ;
: TIM15_SMCR. cr ." TIM15_SMCR.  RW   $" TIM15_SMCR @ dup hex.  bin1. ;
: TIM15_DIER. cr ." TIM15_DIER.  RW   $" TIM15_DIER @ dup hex.  bin1. ;
: TIM15_SR. cr ." TIM15_SR.  RW   $" TIM15_SR @ dup hex.  bin1. ;
: TIM15_EGR. cr ." TIM15_EGR " WRITEONLY ; 
: TIM15_CCMR1_Output. cr ." TIM15_CCMR1_Output.  RW   $" TIM15_CCMR1_Output @ dup hex.  bin1. ;
: TIM15_CCMR1_Input. cr ." TIM15_CCMR1_Input.  RW   $" TIM15_CCMR1_Input @ dup hex.  bin1. ;
: TIM15_CCER. cr ." TIM15_CCER.  RW   $" TIM15_CCER @ dup hex.  bin1. ;
: TIM15_CNT. cr ." TIM15_CNT.   $" TIM15_CNT @ dup hex.  bin1. ;
: TIM15_PSC. cr ." TIM15_PSC.  RW   $" TIM15_PSC @ dup hex.  bin1. ;
: TIM15_ARR. cr ." TIM15_ARR.  RW   $" TIM15_ARR @ dup hex.  bin1. ;
: TIM15_RCR. cr ." TIM15_RCR.  RW   $" TIM15_RCR @ dup hex.  bin1. ;
: TIM15_CCR1. cr ." TIM15_CCR1.  RW   $" TIM15_CCR1 @ dup hex.  bin1. ;
: TIM15_CCR2. cr ." TIM15_CCR2.  RW   $" TIM15_CCR2 @ dup hex.  bin1. ;
: TIM15_BDTR. cr ." TIM15_BDTR.  RW   $" TIM15_BDTR @ dup hex.  bin1. ;
: TIM15_DCR. cr ." TIM15_DCR.  RW   $" TIM15_DCR @ dup hex.  bin1. ;
: TIM15_DMAR. cr ." TIM15_DMAR.  RW   $" TIM15_DMAR @ dup hex.  bin1. ;
: TIM15_AF1. cr ." TIM15_AF1.  RW   $" TIM15_AF1 @ dup hex.  bin1. ;
: TIM15_TISEL. cr ." TIM15_TISEL.  RW   $" TIM15_TISEL @ dup hex.  bin1. ;
: TIM15.
TIM15_CR1.
TIM15_CR2.
TIM15_SMCR.
TIM15_DIER.
TIM15_SR.
TIM15_EGR.
TIM15_CCMR1_Output.
TIM15_CCMR1_Input.
TIM15_CCER.
TIM15_CNT.
TIM15_PSC.
TIM15_ARR.
TIM15_RCR.
TIM15_CCR1.
TIM15_CCR2.
TIM15_BDTR.
TIM15_DCR.
TIM15_DMAR.
TIM15_AF1.
TIM15_TISEL.
;

$40011000 constant USART1 ( Universal synchronous asynchronous receiver  transmitter ) 
USART1 $0 + constant USART1_CR1 ( read-write )  \ Control register 1
USART1 $4 + constant USART1_CR2 ( read-write )  \ Control register 2
USART1 $8 + constant USART1_CR3 ( read-write )  \ Control register 3
USART1 $C + constant USART1_BRR ( read-write )  \ Baud rate register
USART1 $10 + constant USART1_GTPR ( read-write )  \ Guard time and prescaler  register
USART1 $14 + constant USART1_RTOR ( read-write )  \ Receiver timeout register
USART1 $18 + constant USART1_RQR ( write-only )  \ Request register
USART1 $1C + constant USART1_ISR ( read-only )  \ Interrupt & status  register
USART1 $20 + constant USART1_ICR ( write-only )  \ Interrupt flag clear register
USART1 $24 + constant USART1_RDR ( read-only )  \ Receive data register
USART1 $28 + constant USART1_TDR ( read-write )  \ Transmit data register
USART1 $2C + constant USART1_PRESC ( read-write )  \ USART prescaler register
: USART1_CR1. cr ." USART1_CR1.  RW   $" USART1_CR1 @ dup hex.  bin1. ;
: USART1_CR2. cr ." USART1_CR2.  RW   $" USART1_CR2 @ dup hex.  bin1. ;
: USART1_CR3. cr ." USART1_CR3.  RW   $" USART1_CR3 @ dup hex.  bin1. ;
: USART1_BRR. cr ." USART1_BRR.  RW   $" USART1_BRR @ dup hex.  bin1. ;
: USART1_GTPR. cr ." USART1_GTPR.  RW   $" USART1_GTPR @ dup hex.  bin1. ;
: USART1_RTOR. cr ." USART1_RTOR.  RW   $" USART1_RTOR @ dup hex.  bin1. ;
: USART1_RQR. cr ." USART1_RQR " WRITEONLY ; 
: USART1_ISR. cr ." USART1_ISR.  RO   $" USART1_ISR @ dup hex.  bin1. ;
: USART1_ICR. cr ." USART1_ICR " WRITEONLY ; 
: USART1_RDR. cr ." USART1_RDR.  RO   $" USART1_RDR @ dup hex.  bin1. ;
: USART1_TDR. cr ." USART1_TDR.  RW   $" USART1_TDR @ dup hex.  bin1. ;
: USART1_PRESC. cr ." USART1_PRESC.  RW   $" USART1_PRESC @ dup hex.  bin1. ;
: USART1.
USART1_CR1.
USART1_CR2.
USART1_CR3.
USART1_BRR.
USART1_GTPR.
USART1_RTOR.
USART1_RQR.
USART1_ISR.
USART1_ICR.
USART1_RDR.
USART1_TDR.
USART1_PRESC.
;

$40004400 constant USART2 ( Universal synchronous asynchronous receiver  transmitter ) 
USART2 $0 + constant USART2_CR1 ( read-write )  \ Control register 1
USART2 $4 + constant USART2_CR2 ( read-write )  \ Control register 2
USART2 $8 + constant USART2_CR3 ( read-write )  \ Control register 3
USART2 $C + constant USART2_BRR ( read-write )  \ Baud rate register
USART2 $10 + constant USART2_GTPR ( read-write )  \ Guard time and prescaler  register
USART2 $14 + constant USART2_RTOR ( read-write )  \ Receiver timeout register
USART2 $18 + constant USART2_RQR ( write-only )  \ Request register
USART2 $1C + constant USART2_ISR ( read-only )  \ Interrupt & status  register
USART2 $20 + constant USART2_ICR ( write-only )  \ Interrupt flag clear register
USART2 $24 + constant USART2_RDR ( read-only )  \ Receive data register
USART2 $28 + constant USART2_TDR ( read-write )  \ Transmit data register
USART2 $2C + constant USART2_PRESC ( read-write )  \ USART prescaler register
: USART2_CR1. cr ." USART2_CR1.  RW   $" USART2_CR1 @ dup hex.  bin1. ;
: USART2_CR2. cr ." USART2_CR2.  RW   $" USART2_CR2 @ dup hex.  bin1. ;
: USART2_CR3. cr ." USART2_CR3.  RW   $" USART2_CR3 @ dup hex.  bin1. ;
: USART2_BRR. cr ." USART2_BRR.  RW   $" USART2_BRR @ dup hex.  bin1. ;
: USART2_GTPR. cr ." USART2_GTPR.  RW   $" USART2_GTPR @ dup hex.  bin1. ;
: USART2_RTOR. cr ." USART2_RTOR.  RW   $" USART2_RTOR @ dup hex.  bin1. ;
: USART2_RQR. cr ." USART2_RQR " WRITEONLY ; 
: USART2_ISR. cr ." USART2_ISR.  RO   $" USART2_ISR @ dup hex.  bin1. ;
: USART2_ICR. cr ." USART2_ICR " WRITEONLY ; 
: USART2_RDR. cr ." USART2_RDR.  RO   $" USART2_RDR @ dup hex.  bin1. ;
: USART2_TDR. cr ." USART2_TDR.  RW   $" USART2_TDR @ dup hex.  bin1. ;
: USART2_PRESC. cr ." USART2_PRESC.  RW   $" USART2_PRESC @ dup hex.  bin1. ;
: USART2.
USART2_CR1.
USART2_CR2.
USART2_CR3.
USART2_BRR.
USART2_GTPR.
USART2_RTOR.
USART2_RQR.
USART2_ISR.
USART2_ICR.
USART2_RDR.
USART2_TDR.
USART2_PRESC.
;

$40004800 constant USART3 ( Universal synchronous asynchronous receiver  transmitter ) 
USART3 $0 + constant USART3_CR1 ( read-write )  \ Control register 1
USART3 $4 + constant USART3_CR2 ( read-write )  \ Control register 2
USART3 $8 + constant USART3_CR3 ( read-write )  \ Control register 3
USART3 $C + constant USART3_BRR ( read-write )  \ Baud rate register
USART3 $10 + constant USART3_GTPR ( read-write )  \ Guard time and prescaler  register
USART3 $14 + constant USART3_RTOR ( read-write )  \ Receiver timeout register
USART3 $18 + constant USART3_RQR ( write-only )  \ Request register
USART3 $1C + constant USART3_ISR ( read-only )  \ Interrupt & status  register
USART3 $20 + constant USART3_ICR ( write-only )  \ Interrupt flag clear register
USART3 $24 + constant USART3_RDR ( read-only )  \ Receive data register
USART3 $28 + constant USART3_TDR ( read-write )  \ Transmit data register
USART3 $2C + constant USART3_PRESC ( read-write )  \ USART prescaler register
: USART3_CR1. cr ." USART3_CR1.  RW   $" USART3_CR1 @ dup hex.  bin1. ;
: USART3_CR2. cr ." USART3_CR2.  RW   $" USART3_CR2 @ dup hex.  bin1. ;
: USART3_CR3. cr ." USART3_CR3.  RW   $" USART3_CR3 @ dup hex.  bin1. ;
: USART3_BRR. cr ." USART3_BRR.  RW   $" USART3_BRR @ dup hex.  bin1. ;
: USART3_GTPR. cr ." USART3_GTPR.  RW   $" USART3_GTPR @ dup hex.  bin1. ;
: USART3_RTOR. cr ." USART3_RTOR.  RW   $" USART3_RTOR @ dup hex.  bin1. ;
: USART3_RQR. cr ." USART3_RQR " WRITEONLY ; 
: USART3_ISR. cr ." USART3_ISR.  RO   $" USART3_ISR @ dup hex.  bin1. ;
: USART3_ICR. cr ." USART3_ICR " WRITEONLY ; 
: USART3_RDR. cr ." USART3_RDR.  RO   $" USART3_RDR @ dup hex.  bin1. ;
: USART3_TDR. cr ." USART3_TDR.  RW   $" USART3_TDR @ dup hex.  bin1. ;
: USART3_PRESC. cr ." USART3_PRESC.  RW   $" USART3_PRESC @ dup hex.  bin1. ;
: USART3.
USART3_CR1.
USART3_CR2.
USART3_CR3.
USART3_BRR.
USART3_GTPR.
USART3_RTOR.
USART3_RQR.
USART3_ISR.
USART3_ICR.
USART3_RDR.
USART3_TDR.
USART3_PRESC.
;

$40004C00 constant UART4 ( Universal synchronous asynchronous receiver  transmitter ) 
UART4 $0 + constant UART4_CR1 ( read-write )  \ Control register 1
UART4 $4 + constant UART4_CR2 ( read-write )  \ Control register 2
UART4 $8 + constant UART4_CR3 ( read-write )  \ Control register 3
UART4 $C + constant UART4_BRR ( read-write )  \ Baud rate register
UART4 $10 + constant UART4_GTPR ( read-write )  \ Guard time and prescaler  register
UART4 $14 + constant UART4_RTOR ( read-write )  \ Receiver timeout register
UART4 $18 + constant UART4_RQR ( write-only )  \ Request register
UART4 $1C + constant UART4_ISR ( read-only )  \ Interrupt & status  register
UART4 $20 + constant UART4_ICR ( write-only )  \ Interrupt flag clear register
UART4 $24 + constant UART4_RDR ( read-only )  \ Receive data register
UART4 $28 + constant UART4_TDR ( read-write )  \ Transmit data register
UART4 $2C + constant UART4_PRESC ( read-write )  \ USART prescaler register
: UART4_CR1. cr ." UART4_CR1.  RW   $" UART4_CR1 @ dup hex.  bin1. ;
: UART4_CR2. cr ." UART4_CR2.  RW   $" UART4_CR2 @ dup hex.  bin1. ;
: UART4_CR3. cr ." UART4_CR3.  RW   $" UART4_CR3 @ dup hex.  bin1. ;
: UART4_BRR. cr ." UART4_BRR.  RW   $" UART4_BRR @ dup hex.  bin1. ;
: UART4_GTPR. cr ." UART4_GTPR.  RW   $" UART4_GTPR @ dup hex.  bin1. ;
: UART4_RTOR. cr ." UART4_RTOR.  RW   $" UART4_RTOR @ dup hex.  bin1. ;
: UART4_RQR. cr ." UART4_RQR " WRITEONLY ; 
: UART4_ISR. cr ." UART4_ISR.  RO   $" UART4_ISR @ dup hex.  bin1. ;
: UART4_ICR. cr ." UART4_ICR " WRITEONLY ; 
: UART4_RDR. cr ." UART4_RDR.  RO   $" UART4_RDR @ dup hex.  bin1. ;
: UART4_TDR. cr ." UART4_TDR.  RW   $" UART4_TDR @ dup hex.  bin1. ;
: UART4_PRESC. cr ." UART4_PRESC.  RW   $" UART4_PRESC @ dup hex.  bin1. ;
: UART4.
UART4_CR1.
UART4_CR2.
UART4_CR3.
UART4_BRR.
UART4_GTPR.
UART4_RTOR.
UART4_RQR.
UART4_ISR.
UART4_ICR.
UART4_RDR.
UART4_TDR.
UART4_PRESC.
;

$40005000 constant UART5 ( Universal synchronous asynchronous receiver  transmitter ) 
UART5 $0 + constant UART5_CR1 ( read-write )  \ Control register 1
UART5 $4 + constant UART5_CR2 ( read-write )  \ Control register 2
UART5 $8 + constant UART5_CR3 ( read-write )  \ Control register 3
UART5 $C + constant UART5_BRR ( read-write )  \ Baud rate register
UART5 $10 + constant UART5_GTPR ( read-write )  \ Guard time and prescaler  register
UART5 $14 + constant UART5_RTOR ( read-write )  \ Receiver timeout register
UART5 $18 + constant UART5_RQR ( write-only )  \ Request register
UART5 $1C + constant UART5_ISR ( read-only )  \ Interrupt & status  register
UART5 $20 + constant UART5_ICR ( write-only )  \ Interrupt flag clear register
UART5 $24 + constant UART5_RDR ( read-only )  \ Receive data register
UART5 $28 + constant UART5_TDR ( read-write )  \ Transmit data register
UART5 $2C + constant UART5_PRESC ( read-write )  \ USART prescaler register
: UART5_CR1. cr ." UART5_CR1.  RW   $" UART5_CR1 @ dup hex.  bin1. ;
: UART5_CR2. cr ." UART5_CR2.  RW   $" UART5_CR2 @ dup hex.  bin1. ;
: UART5_CR3. cr ." UART5_CR3.  RW   $" UART5_CR3 @ dup hex.  bin1. ;
: UART5_BRR. cr ." UART5_BRR.  RW   $" UART5_BRR @ dup hex.  bin1. ;
: UART5_GTPR. cr ." UART5_GTPR.  RW   $" UART5_GTPR @ dup hex.  bin1. ;
: UART5_RTOR. cr ." UART5_RTOR.  RW   $" UART5_RTOR @ dup hex.  bin1. ;
: UART5_RQR. cr ." UART5_RQR " WRITEONLY ; 
: UART5_ISR. cr ." UART5_ISR.  RO   $" UART5_ISR @ dup hex.  bin1. ;
: UART5_ICR. cr ." UART5_ICR " WRITEONLY ; 
: UART5_RDR. cr ." UART5_RDR.  RO   $" UART5_RDR @ dup hex.  bin1. ;
: UART5_TDR. cr ." UART5_TDR.  RW   $" UART5_TDR @ dup hex.  bin1. ;
: UART5_PRESC. cr ." UART5_PRESC.  RW   $" UART5_PRESC @ dup hex.  bin1. ;
: UART5.
UART5_CR1.
UART5_CR2.
UART5_CR3.
UART5_BRR.
UART5_GTPR.
UART5_RTOR.
UART5_RQR.
UART5_ISR.
UART5_ICR.
UART5_RDR.
UART5_TDR.
UART5_PRESC.
;

$40011400 constant USART6 ( Universal synchronous asynchronous receiver  transmitter ) 
USART6 $0 + constant USART6_CR1 ( read-write )  \ Control register 1
USART6 $4 + constant USART6_CR2 ( read-write )  \ Control register 2
USART6 $8 + constant USART6_CR3 ( read-write )  \ Control register 3
USART6 $C + constant USART6_BRR ( read-write )  \ Baud rate register
USART6 $10 + constant USART6_GTPR ( read-write )  \ Guard time and prescaler  register
USART6 $14 + constant USART6_RTOR ( read-write )  \ Receiver timeout register
USART6 $18 + constant USART6_RQR ( write-only )  \ Request register
USART6 $1C + constant USART6_ISR ( read-only )  \ Interrupt & status  register
USART6 $20 + constant USART6_ICR ( write-only )  \ Interrupt flag clear register
USART6 $24 + constant USART6_RDR ( read-only )  \ Receive data register
USART6 $28 + constant USART6_TDR ( read-write )  \ Transmit data register
USART6 $2C + constant USART6_PRESC ( read-write )  \ USART prescaler register
: USART6_CR1. cr ." USART6_CR1.  RW   $" USART6_CR1 @ dup hex.  bin1. ;
: USART6_CR2. cr ." USART6_CR2.  RW   $" USART6_CR2 @ dup hex.  bin1. ;
: USART6_CR3. cr ." USART6_CR3.  RW   $" USART6_CR3 @ dup hex.  bin1. ;
: USART6_BRR. cr ." USART6_BRR.  RW   $" USART6_BRR @ dup hex.  bin1. ;
: USART6_GTPR. cr ." USART6_GTPR.  RW   $" USART6_GTPR @ dup hex.  bin1. ;
: USART6_RTOR. cr ." USART6_RTOR.  RW   $" USART6_RTOR @ dup hex.  bin1. ;
: USART6_RQR. cr ." USART6_RQR " WRITEONLY ; 
: USART6_ISR. cr ." USART6_ISR.  RO   $" USART6_ISR @ dup hex.  bin1. ;
: USART6_ICR. cr ." USART6_ICR " WRITEONLY ; 
: USART6_RDR. cr ." USART6_RDR.  RO   $" USART6_RDR @ dup hex.  bin1. ;
: USART6_TDR. cr ." USART6_TDR.  RW   $" USART6_TDR @ dup hex.  bin1. ;
: USART6_PRESC. cr ." USART6_PRESC.  RW   $" USART6_PRESC @ dup hex.  bin1. ;
: USART6.
USART6_CR1.
USART6_CR2.
USART6_CR3.
USART6_BRR.
USART6_GTPR.
USART6_RTOR.
USART6_RQR.
USART6_ISR.
USART6_ICR.
USART6_RDR.
USART6_TDR.
USART6_PRESC.
;

$40007800 constant UART7 ( Universal synchronous asynchronous receiver  transmitter ) 
UART7 $0 + constant UART7_CR1 ( read-write )  \ Control register 1
UART7 $4 + constant UART7_CR2 ( read-write )  \ Control register 2
UART7 $8 + constant UART7_CR3 ( read-write )  \ Control register 3
UART7 $C + constant UART7_BRR ( read-write )  \ Baud rate register
UART7 $10 + constant UART7_GTPR ( read-write )  \ Guard time and prescaler  register
UART7 $14 + constant UART7_RTOR ( read-write )  \ Receiver timeout register
UART7 $18 + constant UART7_RQR ( write-only )  \ Request register
UART7 $1C + constant UART7_ISR ( read-only )  \ Interrupt & status  register
UART7 $20 + constant UART7_ICR ( write-only )  \ Interrupt flag clear register
UART7 $24 + constant UART7_RDR ( read-only )  \ Receive data register
UART7 $28 + constant UART7_TDR ( read-write )  \ Transmit data register
UART7 $2C + constant UART7_PRESC ( read-write )  \ USART prescaler register
: UART7_CR1. cr ." UART7_CR1.  RW   $" UART7_CR1 @ dup hex.  bin1. ;
: UART7_CR2. cr ." UART7_CR2.  RW   $" UART7_CR2 @ dup hex.  bin1. ;
: UART7_CR3. cr ." UART7_CR3.  RW   $" UART7_CR3 @ dup hex.  bin1. ;
: UART7_BRR. cr ." UART7_BRR.  RW   $" UART7_BRR @ dup hex.  bin1. ;
: UART7_GTPR. cr ." UART7_GTPR.  RW   $" UART7_GTPR @ dup hex.  bin1. ;
: UART7_RTOR. cr ." UART7_RTOR.  RW   $" UART7_RTOR @ dup hex.  bin1. ;
: UART7_RQR. cr ." UART7_RQR " WRITEONLY ; 
: UART7_ISR. cr ." UART7_ISR.  RO   $" UART7_ISR @ dup hex.  bin1. ;
: UART7_ICR. cr ." UART7_ICR " WRITEONLY ; 
: UART7_RDR. cr ." UART7_RDR.  RO   $" UART7_RDR @ dup hex.  bin1. ;
: UART7_TDR. cr ." UART7_TDR.  RW   $" UART7_TDR @ dup hex.  bin1. ;
: UART7_PRESC. cr ." UART7_PRESC.  RW   $" UART7_PRESC @ dup hex.  bin1. ;
: UART7.
UART7_CR1.
UART7_CR2.
UART7_CR3.
UART7_BRR.
UART7_GTPR.
UART7_RTOR.
UART7_RQR.
UART7_ISR.
UART7_ICR.
UART7_RDR.
UART7_TDR.
UART7_PRESC.
;

$40007C00 constant UART8 ( Universal synchronous asynchronous receiver  transmitter ) 
UART8 $0 + constant UART8_CR1 ( read-write )  \ Control register 1
UART8 $4 + constant UART8_CR2 ( read-write )  \ Control register 2
UART8 $8 + constant UART8_CR3 ( read-write )  \ Control register 3
UART8 $C + constant UART8_BRR ( read-write )  \ Baud rate register
UART8 $10 + constant UART8_GTPR ( read-write )  \ Guard time and prescaler  register
UART8 $14 + constant UART8_RTOR ( read-write )  \ Receiver timeout register
UART8 $18 + constant UART8_RQR ( write-only )  \ Request register
UART8 $1C + constant UART8_ISR ( read-only )  \ Interrupt & status  register
UART8 $20 + constant UART8_ICR ( write-only )  \ Interrupt flag clear register
UART8 $24 + constant UART8_RDR ( read-only )  \ Receive data register
UART8 $28 + constant UART8_TDR ( read-write )  \ Transmit data register
UART8 $2C + constant UART8_PRESC ( read-write )  \ USART prescaler register
: UART8_CR1. cr ." UART8_CR1.  RW   $" UART8_CR1 @ dup hex.  bin1. ;
: UART8_CR2. cr ." UART8_CR2.  RW   $" UART8_CR2 @ dup hex.  bin1. ;
: UART8_CR3. cr ." UART8_CR3.  RW   $" UART8_CR3 @ dup hex.  bin1. ;
: UART8_BRR. cr ." UART8_BRR.  RW   $" UART8_BRR @ dup hex.  bin1. ;
: UART8_GTPR. cr ." UART8_GTPR.  RW   $" UART8_GTPR @ dup hex.  bin1. ;
: UART8_RTOR. cr ." UART8_RTOR.  RW   $" UART8_RTOR @ dup hex.  bin1. ;
: UART8_RQR. cr ." UART8_RQR " WRITEONLY ; 
: UART8_ISR. cr ." UART8_ISR.  RO   $" UART8_ISR @ dup hex.  bin1. ;
: UART8_ICR. cr ." UART8_ICR " WRITEONLY ; 
: UART8_RDR. cr ." UART8_RDR.  RO   $" UART8_RDR @ dup hex.  bin1. ;
: UART8_TDR. cr ." UART8_TDR.  RW   $" UART8_TDR @ dup hex.  bin1. ;
: UART8_PRESC. cr ." UART8_PRESC.  RW   $" UART8_PRESC @ dup hex.  bin1. ;
: UART8.
UART8_CR1.
UART8_CR2.
UART8_CR3.
UART8_BRR.
UART8_GTPR.
UART8_RTOR.
UART8_RQR.
UART8_ISR.
UART8_ICR.
UART8_RDR.
UART8_TDR.
UART8_PRESC.
;

$40010000 constant TIM1 ( Advanced-timers ) 
TIM1 $0 + constant TIM1_CR1 ( read-write )  \ control register 1
TIM1 $4 + constant TIM1_CR2 ( read-write )  \ control register 2
TIM1 $8 + constant TIM1_SMCR ( read-write )  \ slave mode control register
TIM1 $C + constant TIM1_DIER ( read-write )  \ DMA/Interrupt enable register
TIM1 $10 + constant TIM1_SR ( read-write )  \ status register
TIM1 $14 + constant TIM1_EGR ( write-only )  \ event generation register
TIM1 $18 + constant TIM1_CCMR1_Output ( read-write )  \ capture/compare mode register 1 output  mode
TIM1 $18 + constant TIM1_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM1 $1C + constant TIM1_CCMR2_Output ( read-write )  \ capture/compare mode register 2 output  mode
TIM1 $1C + constant TIM1_CCMR2_Input ( read-write )  \ capture/compare mode register 2 input  mode
TIM1 $20 + constant TIM1_CCER ( read-write )  \ capture/compare enable  register
TIM1 $24 + constant TIM1_CNT (  )  \ counter
TIM1 $28 + constant TIM1_PSC ( read-write )  \ prescaler
TIM1 $2C + constant TIM1_ARR ( read-write )  \ auto-reload register
TIM1 $34 + constant TIM1_CCR1 ( read-write )  \ capture/compare register 1
TIM1 $38 + constant TIM1_CCR2 ( read-write )  \ capture/compare register 2
TIM1 $3C + constant TIM1_CCR3 ( read-write )  \ capture/compare register 3
TIM1 $40 + constant TIM1_CCR4 ( read-write )  \ capture/compare register 4
TIM1 $48 + constant TIM1_DCR ( read-write )  \ DMA control register
TIM1 $4C + constant TIM1_DMAR ( read-write )  \ DMA address for full transfer
TIM1 $30 + constant TIM1_RCR ( read-write )  \ repetition counter register
TIM1 $44 + constant TIM1_BDTR ( read-write )  \ break and dead-time register
TIM1 $54 + constant TIM1_CCMR3_Output ( read-write )  \ capture/compare mode register 3 output  mode
TIM1 $58 + constant TIM1_CCR5 ( read-write )  \ capture/compare register 5
TIM1 $5C + constant TIM1_CRR6 ( read-write )  \ capture/compare register 6
TIM1 $60 + constant TIM1_AF1 ( read-write )  \ TIM1 alternate function option register  1
TIM1 $64 + constant TIM1_AF2 ( read-write )  \ TIM1 Alternate function odfsdm1_breakster  2
TIM1 $68 + constant TIM1_TISEL ( read-write )  \ TIM1 timer input selection  register
: TIM1_CR1. cr ." TIM1_CR1.  RW   $" TIM1_CR1 @ dup hex.  bin1. ;
: TIM1_CR2. cr ." TIM1_CR2.  RW   $" TIM1_CR2 @ dup hex.  bin1. ;
: TIM1_SMCR. cr ." TIM1_SMCR.  RW   $" TIM1_SMCR @ dup hex.  bin1. ;
: TIM1_DIER. cr ." TIM1_DIER.  RW   $" TIM1_DIER @ dup hex.  bin1. ;
: TIM1_SR. cr ." TIM1_SR.  RW   $" TIM1_SR @ dup hex.  bin1. ;
: TIM1_EGR. cr ." TIM1_EGR " WRITEONLY ; 
: TIM1_CCMR1_Output. cr ." TIM1_CCMR1_Output.  RW   $" TIM1_CCMR1_Output @ dup hex.  bin1. ;
: TIM1_CCMR1_Input. cr ." TIM1_CCMR1_Input.  RW   $" TIM1_CCMR1_Input @ dup hex.  bin1. ;
: TIM1_CCMR2_Output. cr ." TIM1_CCMR2_Output.  RW   $" TIM1_CCMR2_Output @ dup hex.  bin1. ;
: TIM1_CCMR2_Input. cr ." TIM1_CCMR2_Input.  RW   $" TIM1_CCMR2_Input @ dup hex.  bin1. ;
: TIM1_CCER. cr ." TIM1_CCER.  RW   $" TIM1_CCER @ dup hex.  bin1. ;
: TIM1_CNT. cr ." TIM1_CNT.   $" TIM1_CNT @ dup hex.  bin1. ;
: TIM1_PSC. cr ." TIM1_PSC.  RW   $" TIM1_PSC @ dup hex.  bin1. ;
: TIM1_ARR. cr ." TIM1_ARR.  RW   $" TIM1_ARR @ dup hex.  bin1. ;
: TIM1_CCR1. cr ." TIM1_CCR1.  RW   $" TIM1_CCR1 @ dup hex.  bin1. ;
: TIM1_CCR2. cr ." TIM1_CCR2.  RW   $" TIM1_CCR2 @ dup hex.  bin1. ;
: TIM1_CCR3. cr ." TIM1_CCR3.  RW   $" TIM1_CCR3 @ dup hex.  bin1. ;
: TIM1_CCR4. cr ." TIM1_CCR4.  RW   $" TIM1_CCR4 @ dup hex.  bin1. ;
: TIM1_DCR. cr ." TIM1_DCR.  RW   $" TIM1_DCR @ dup hex.  bin1. ;
: TIM1_DMAR. cr ." TIM1_DMAR.  RW   $" TIM1_DMAR @ dup hex.  bin1. ;
: TIM1_RCR. cr ." TIM1_RCR.  RW   $" TIM1_RCR @ dup hex.  bin1. ;
: TIM1_BDTR. cr ." TIM1_BDTR.  RW   $" TIM1_BDTR @ dup hex.  bin1. ;
: TIM1_CCMR3_Output. cr ." TIM1_CCMR3_Output.  RW   $" TIM1_CCMR3_Output @ dup hex.  bin1. ;
: TIM1_CCR5. cr ." TIM1_CCR5.  RW   $" TIM1_CCR5 @ dup hex.  bin1. ;
: TIM1_CRR6. cr ." TIM1_CRR6.  RW   $" TIM1_CRR6 @ dup hex.  bin1. ;
: TIM1_AF1. cr ." TIM1_AF1.  RW   $" TIM1_AF1 @ dup hex.  bin1. ;
: TIM1_AF2. cr ." TIM1_AF2.  RW   $" TIM1_AF2 @ dup hex.  bin1. ;
: TIM1_TISEL. cr ." TIM1_TISEL.  RW   $" TIM1_TISEL @ dup hex.  bin1. ;
: TIM1.
TIM1_CR1.
TIM1_CR2.
TIM1_SMCR.
TIM1_DIER.
TIM1_SR.
TIM1_EGR.
TIM1_CCMR1_Output.
TIM1_CCMR1_Input.
TIM1_CCMR2_Output.
TIM1_CCMR2_Input.
TIM1_CCER.
TIM1_CNT.
TIM1_PSC.
TIM1_ARR.
TIM1_CCR1.
TIM1_CCR2.
TIM1_CCR3.
TIM1_CCR4.
TIM1_DCR.
TIM1_DMAR.
TIM1_RCR.
TIM1_BDTR.
TIM1_CCMR3_Output.
TIM1_CCR5.
TIM1_CRR6.
TIM1_AF1.
TIM1_AF2.
TIM1_TISEL.
;

$40010400 constant TIM8 ( Advanced-timers ) 
TIM8 $0 + constant TIM8_CR1 ( read-write )  \ control register 1
TIM8 $4 + constant TIM8_CR2 ( read-write )  \ control register 2
TIM8 $8 + constant TIM8_SMCR ( read-write )  \ slave mode control register
TIM8 $C + constant TIM8_DIER ( read-write )  \ DMA/Interrupt enable register
TIM8 $10 + constant TIM8_SR ( read-write )  \ status register
TIM8 $14 + constant TIM8_EGR ( write-only )  \ event generation register
TIM8 $18 + constant TIM8_CCMR1_Output ( read-write )  \ capture/compare mode register 1 output  mode
TIM8 $18 + constant TIM8_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM8 $1C + constant TIM8_CCMR2_Output ( read-write )  \ capture/compare mode register 2 output  mode
TIM8 $1C + constant TIM8_CCMR2_Input ( read-write )  \ capture/compare mode register 2 input  mode
TIM8 $20 + constant TIM8_CCER ( read-write )  \ capture/compare enable  register
TIM8 $24 + constant TIM8_CNT (  )  \ counter
TIM8 $28 + constant TIM8_PSC ( read-write )  \ prescaler
TIM8 $2C + constant TIM8_ARR ( read-write )  \ auto-reload register
TIM8 $34 + constant TIM8_CCR1 ( read-write )  \ capture/compare register 1
TIM8 $38 + constant TIM8_CCR2 ( read-write )  \ capture/compare register 2
TIM8 $3C + constant TIM8_CCR3 ( read-write )  \ capture/compare register 3
TIM8 $40 + constant TIM8_CCR4 ( read-write )  \ capture/compare register 4
TIM8 $48 + constant TIM8_DCR ( read-write )  \ DMA control register
TIM8 $4C + constant TIM8_DMAR ( read-write )  \ DMA address for full transfer
TIM8 $30 + constant TIM8_RCR ( read-write )  \ repetition counter register
TIM8 $44 + constant TIM8_BDTR ( read-write )  \ break and dead-time register
TIM8 $54 + constant TIM8_CCMR3_Output ( read-write )  \ capture/compare mode register 3 output  mode
TIM8 $58 + constant TIM8_CCR5 ( read-write )  \ capture/compare register 5
TIM8 $5C + constant TIM8_CRR6 ( read-write )  \ capture/compare register 6
TIM8 $60 + constant TIM8_AF1 ( read-write )  \ TIM1 alternate function option register  1
TIM8 $64 + constant TIM8_AF2 ( read-write )  \ TIM1 Alternate function odfsdm1_breakster  2
TIM8 $68 + constant TIM8_TISEL ( read-write )  \ TIM1 timer input selection  register
: TIM8_CR1. cr ." TIM8_CR1.  RW   $" TIM8_CR1 @ dup hex.  bin1. ;
: TIM8_CR2. cr ." TIM8_CR2.  RW   $" TIM8_CR2 @ dup hex.  bin1. ;
: TIM8_SMCR. cr ." TIM8_SMCR.  RW   $" TIM8_SMCR @ dup hex.  bin1. ;
: TIM8_DIER. cr ." TIM8_DIER.  RW   $" TIM8_DIER @ dup hex.  bin1. ;
: TIM8_SR. cr ." TIM8_SR.  RW   $" TIM8_SR @ dup hex.  bin1. ;
: TIM8_EGR. cr ." TIM8_EGR " WRITEONLY ; 
: TIM8_CCMR1_Output. cr ." TIM8_CCMR1_Output.  RW   $" TIM8_CCMR1_Output @ dup hex.  bin1. ;
: TIM8_CCMR1_Input. cr ." TIM8_CCMR1_Input.  RW   $" TIM8_CCMR1_Input @ dup hex.  bin1. ;
: TIM8_CCMR2_Output. cr ." TIM8_CCMR2_Output.  RW   $" TIM8_CCMR2_Output @ dup hex.  bin1. ;
: TIM8_CCMR2_Input. cr ." TIM8_CCMR2_Input.  RW   $" TIM8_CCMR2_Input @ dup hex.  bin1. ;
: TIM8_CCER. cr ." TIM8_CCER.  RW   $" TIM8_CCER @ dup hex.  bin1. ;
: TIM8_CNT. cr ." TIM8_CNT.   $" TIM8_CNT @ dup hex.  bin1. ;
: TIM8_PSC. cr ." TIM8_PSC.  RW   $" TIM8_PSC @ dup hex.  bin1. ;
: TIM8_ARR. cr ." TIM8_ARR.  RW   $" TIM8_ARR @ dup hex.  bin1. ;
: TIM8_CCR1. cr ." TIM8_CCR1.  RW   $" TIM8_CCR1 @ dup hex.  bin1. ;
: TIM8_CCR2. cr ." TIM8_CCR2.  RW   $" TIM8_CCR2 @ dup hex.  bin1. ;
: TIM8_CCR3. cr ." TIM8_CCR3.  RW   $" TIM8_CCR3 @ dup hex.  bin1. ;
: TIM8_CCR4. cr ." TIM8_CCR4.  RW   $" TIM8_CCR4 @ dup hex.  bin1. ;
: TIM8_DCR. cr ." TIM8_DCR.  RW   $" TIM8_DCR @ dup hex.  bin1. ;
: TIM8_DMAR. cr ." TIM8_DMAR.  RW   $" TIM8_DMAR @ dup hex.  bin1. ;
: TIM8_RCR. cr ." TIM8_RCR.  RW   $" TIM8_RCR @ dup hex.  bin1. ;
: TIM8_BDTR. cr ." TIM8_BDTR.  RW   $" TIM8_BDTR @ dup hex.  bin1. ;
: TIM8_CCMR3_Output. cr ." TIM8_CCMR3_Output.  RW   $" TIM8_CCMR3_Output @ dup hex.  bin1. ;
: TIM8_CCR5. cr ." TIM8_CCR5.  RW   $" TIM8_CCR5 @ dup hex.  bin1. ;
: TIM8_CRR6. cr ." TIM8_CRR6.  RW   $" TIM8_CRR6 @ dup hex.  bin1. ;
: TIM8_AF1. cr ." TIM8_AF1.  RW   $" TIM8_AF1 @ dup hex.  bin1. ;
: TIM8_AF2. cr ." TIM8_AF2.  RW   $" TIM8_AF2 @ dup hex.  bin1. ;
: TIM8_TISEL. cr ." TIM8_TISEL.  RW   $" TIM8_TISEL @ dup hex.  bin1. ;
: TIM8.
TIM8_CR1.
TIM8_CR2.
TIM8_SMCR.
TIM8_DIER.
TIM8_SR.
TIM8_EGR.
TIM8_CCMR1_Output.
TIM8_CCMR1_Input.
TIM8_CCMR2_Output.
TIM8_CCMR2_Input.
TIM8_CCER.
TIM8_CNT.
TIM8_PSC.
TIM8_ARR.
TIM8_CCR1.
TIM8_CCR2.
TIM8_CCR3.
TIM8_CCR4.
TIM8_DCR.
TIM8_DMAR.
TIM8_RCR.
TIM8_BDTR.
TIM8_CCMR3_Output.
TIM8_CCR5.
TIM8_CRR6.
TIM8_AF1.
TIM8_AF2.
TIM8_TISEL.
;

$40000000 constant TIM2 ( General purpose timers ) 
TIM2 $0 + constant TIM2_CR1 ( read-write )  \ control register 1
TIM2 $4 + constant TIM2_CR2 ( read-write )  \ control register 2
TIM2 $8 + constant TIM2_SMCR ( read-write )  \ slave mode control register
TIM2 $C + constant TIM2_DIER ( read-write )  \ DMA/Interrupt enable register
TIM2 $10 + constant TIM2_SR ( read-write )  \ status register
TIM2 $14 + constant TIM2_EGR ( write-only )  \ event generation register
TIM2 $18 + constant TIM2_CCMR1_Output ( read-write )  \ capture/compare mode register 1 output  mode
TIM2 $18 + constant TIM2_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM2 $1C + constant TIM2_CCMR2_Output ( read-write )  \ capture/compare mode register 2 output  mode
TIM2 $1C + constant TIM2_CCMR2_Input ( read-write )  \ capture/compare mode register 2 input  mode
TIM2 $20 + constant TIM2_CCER ( read-write )  \ capture/compare enable  register
TIM2 $24 + constant TIM2_CNT ( read-write )  \ counter
TIM2 $28 + constant TIM2_PSC ( read-write )  \ prescaler
TIM2 $2C + constant TIM2_ARR ( read-write )  \ auto-reload register
TIM2 $34 + constant TIM2_CCR1 ( read-write )  \ capture/compare register 1
TIM2 $38 + constant TIM2_CCR2 ( read-write )  \ capture/compare register 2
TIM2 $3C + constant TIM2_CCR3 ( read-write )  \ capture/compare register 3
TIM2 $40 + constant TIM2_CCR4 ( read-write )  \ capture/compare register 4
TIM2 $48 + constant TIM2_DCR ( read-write )  \ DMA control register
TIM2 $4C + constant TIM2_DMAR ( read-write )  \ DMA address for full transfer
TIM2 $60 + constant TIM2_AF1 ( read-write )  \ TIM alternate function option register  1
TIM2 $68 + constant TIM2_TISEL ( read-write )  \ TIM timer input selection  register
: TIM2_CR1. cr ." TIM2_CR1.  RW   $" TIM2_CR1 @ dup hex.  bin1. ;
: TIM2_CR2. cr ." TIM2_CR2.  RW   $" TIM2_CR2 @ dup hex.  bin1. ;
: TIM2_SMCR. cr ." TIM2_SMCR.  RW   $" TIM2_SMCR @ dup hex.  bin1. ;
: TIM2_DIER. cr ." TIM2_DIER.  RW   $" TIM2_DIER @ dup hex.  bin1. ;
: TIM2_SR. cr ." TIM2_SR.  RW   $" TIM2_SR @ dup hex.  bin1. ;
: TIM2_EGR. cr ." TIM2_EGR " WRITEONLY ; 
: TIM2_CCMR1_Output. cr ." TIM2_CCMR1_Output.  RW   $" TIM2_CCMR1_Output @ dup hex.  bin1. ;
: TIM2_CCMR1_Input. cr ." TIM2_CCMR1_Input.  RW   $" TIM2_CCMR1_Input @ dup hex.  bin1. ;
: TIM2_CCMR2_Output. cr ." TIM2_CCMR2_Output.  RW   $" TIM2_CCMR2_Output @ dup hex.  bin1. ;
: TIM2_CCMR2_Input. cr ." TIM2_CCMR2_Input.  RW   $" TIM2_CCMR2_Input @ dup hex.  bin1. ;
: TIM2_CCER. cr ." TIM2_CCER.  RW   $" TIM2_CCER @ dup hex.  bin1. ;
: TIM2_CNT. cr ." TIM2_CNT.  RW   $" TIM2_CNT @ dup hex.  bin1. ;
: TIM2_PSC. cr ." TIM2_PSC.  RW   $" TIM2_PSC @ dup hex.  bin1. ;
: TIM2_ARR. cr ." TIM2_ARR.  RW   $" TIM2_ARR @ dup hex.  bin1. ;
: TIM2_CCR1. cr ." TIM2_CCR1.  RW   $" TIM2_CCR1 @ dup hex.  bin1. ;
: TIM2_CCR2. cr ." TIM2_CCR2.  RW   $" TIM2_CCR2 @ dup hex.  bin1. ;
: TIM2_CCR3. cr ." TIM2_CCR3.  RW   $" TIM2_CCR3 @ dup hex.  bin1. ;
: TIM2_CCR4. cr ." TIM2_CCR4.  RW   $" TIM2_CCR4 @ dup hex.  bin1. ;
: TIM2_DCR. cr ." TIM2_DCR.  RW   $" TIM2_DCR @ dup hex.  bin1. ;
: TIM2_DMAR. cr ." TIM2_DMAR.  RW   $" TIM2_DMAR @ dup hex.  bin1. ;
: TIM2_AF1. cr ." TIM2_AF1.  RW   $" TIM2_AF1 @ dup hex.  bin1. ;
: TIM2_TISEL. cr ." TIM2_TISEL.  RW   $" TIM2_TISEL @ dup hex.  bin1. ;
: TIM2.
TIM2_CR1.
TIM2_CR2.
TIM2_SMCR.
TIM2_DIER.
TIM2_SR.
TIM2_EGR.
TIM2_CCMR1_Output.
TIM2_CCMR1_Input.
TIM2_CCMR2_Output.
TIM2_CCMR2_Input.
TIM2_CCER.
TIM2_CNT.
TIM2_PSC.
TIM2_ARR.
TIM2_CCR1.
TIM2_CCR2.
TIM2_CCR3.
TIM2_CCR4.
TIM2_DCR.
TIM2_DMAR.
TIM2_AF1.
TIM2_TISEL.
;

$40000400 constant TIM3 ( General purpose timers ) 
TIM3 $0 + constant TIM3_CR1 ( read-write )  \ control register 1
TIM3 $4 + constant TIM3_CR2 ( read-write )  \ control register 2
TIM3 $8 + constant TIM3_SMCR ( read-write )  \ slave mode control register
TIM3 $C + constant TIM3_DIER ( read-write )  \ DMA/Interrupt enable register
TIM3 $10 + constant TIM3_SR ( read-write )  \ status register
TIM3 $14 + constant TIM3_EGR ( write-only )  \ event generation register
TIM3 $18 + constant TIM3_CCMR1_Output ( read-write )  \ capture/compare mode register 1 output  mode
TIM3 $18 + constant TIM3_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM3 $1C + constant TIM3_CCMR2_Output ( read-write )  \ capture/compare mode register 2 output  mode
TIM3 $1C + constant TIM3_CCMR2_Input ( read-write )  \ capture/compare mode register 2 input  mode
TIM3 $20 + constant TIM3_CCER ( read-write )  \ capture/compare enable  register
TIM3 $24 + constant TIM3_CNT ( read-write )  \ counter
TIM3 $28 + constant TIM3_PSC ( read-write )  \ prescaler
TIM3 $2C + constant TIM3_ARR ( read-write )  \ auto-reload register
TIM3 $34 + constant TIM3_CCR1 ( read-write )  \ capture/compare register 1
TIM3 $38 + constant TIM3_CCR2 ( read-write )  \ capture/compare register 2
TIM3 $3C + constant TIM3_CCR3 ( read-write )  \ capture/compare register 3
TIM3 $40 + constant TIM3_CCR4 ( read-write )  \ capture/compare register 4
TIM3 $48 + constant TIM3_DCR ( read-write )  \ DMA control register
TIM3 $4C + constant TIM3_DMAR ( read-write )  \ DMA address for full transfer
TIM3 $60 + constant TIM3_AF1 ( read-write )  \ TIM alternate function option register  1
TIM3 $68 + constant TIM3_TISEL ( read-write )  \ TIM timer input selection  register
: TIM3_CR1. cr ." TIM3_CR1.  RW   $" TIM3_CR1 @ dup hex.  bin1. ;
: TIM3_CR2. cr ." TIM3_CR2.  RW   $" TIM3_CR2 @ dup hex.  bin1. ;
: TIM3_SMCR. cr ." TIM3_SMCR.  RW   $" TIM3_SMCR @ dup hex.  bin1. ;
: TIM3_DIER. cr ." TIM3_DIER.  RW   $" TIM3_DIER @ dup hex.  bin1. ;
: TIM3_SR. cr ." TIM3_SR.  RW   $" TIM3_SR @ dup hex.  bin1. ;
: TIM3_EGR. cr ." TIM3_EGR " WRITEONLY ; 
: TIM3_CCMR1_Output. cr ." TIM3_CCMR1_Output.  RW   $" TIM3_CCMR1_Output @ dup hex.  bin1. ;
: TIM3_CCMR1_Input. cr ." TIM3_CCMR1_Input.  RW   $" TIM3_CCMR1_Input @ dup hex.  bin1. ;
: TIM3_CCMR2_Output. cr ." TIM3_CCMR2_Output.  RW   $" TIM3_CCMR2_Output @ dup hex.  bin1. ;
: TIM3_CCMR2_Input. cr ." TIM3_CCMR2_Input.  RW   $" TIM3_CCMR2_Input @ dup hex.  bin1. ;
: TIM3_CCER. cr ." TIM3_CCER.  RW   $" TIM3_CCER @ dup hex.  bin1. ;
: TIM3_CNT. cr ." TIM3_CNT.  RW   $" TIM3_CNT @ dup hex.  bin1. ;
: TIM3_PSC. cr ." TIM3_PSC.  RW   $" TIM3_PSC @ dup hex.  bin1. ;
: TIM3_ARR. cr ." TIM3_ARR.  RW   $" TIM3_ARR @ dup hex.  bin1. ;
: TIM3_CCR1. cr ." TIM3_CCR1.  RW   $" TIM3_CCR1 @ dup hex.  bin1. ;
: TIM3_CCR2. cr ." TIM3_CCR2.  RW   $" TIM3_CCR2 @ dup hex.  bin1. ;
: TIM3_CCR3. cr ." TIM3_CCR3.  RW   $" TIM3_CCR3 @ dup hex.  bin1. ;
: TIM3_CCR4. cr ." TIM3_CCR4.  RW   $" TIM3_CCR4 @ dup hex.  bin1. ;
: TIM3_DCR. cr ." TIM3_DCR.  RW   $" TIM3_DCR @ dup hex.  bin1. ;
: TIM3_DMAR. cr ." TIM3_DMAR.  RW   $" TIM3_DMAR @ dup hex.  bin1. ;
: TIM3_AF1. cr ." TIM3_AF1.  RW   $" TIM3_AF1 @ dup hex.  bin1. ;
: TIM3_TISEL. cr ." TIM3_TISEL.  RW   $" TIM3_TISEL @ dup hex.  bin1. ;
: TIM3.
TIM3_CR1.
TIM3_CR2.
TIM3_SMCR.
TIM3_DIER.
TIM3_SR.
TIM3_EGR.
TIM3_CCMR1_Output.
TIM3_CCMR1_Input.
TIM3_CCMR2_Output.
TIM3_CCMR2_Input.
TIM3_CCER.
TIM3_CNT.
TIM3_PSC.
TIM3_ARR.
TIM3_CCR1.
TIM3_CCR2.
TIM3_CCR3.
TIM3_CCR4.
TIM3_DCR.
TIM3_DMAR.
TIM3_AF1.
TIM3_TISEL.
;

$40000800 constant TIM4 ( General purpose timers ) 
TIM4 $0 + constant TIM4_CR1 ( read-write )  \ control register 1
TIM4 $4 + constant TIM4_CR2 ( read-write )  \ control register 2
TIM4 $8 + constant TIM4_SMCR ( read-write )  \ slave mode control register
TIM4 $C + constant TIM4_DIER ( read-write )  \ DMA/Interrupt enable register
TIM4 $10 + constant TIM4_SR ( read-write )  \ status register
TIM4 $14 + constant TIM4_EGR ( write-only )  \ event generation register
TIM4 $18 + constant TIM4_CCMR1_Output ( read-write )  \ capture/compare mode register 1 output  mode
TIM4 $18 + constant TIM4_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM4 $1C + constant TIM4_CCMR2_Output ( read-write )  \ capture/compare mode register 2 output  mode
TIM4 $1C + constant TIM4_CCMR2_Input ( read-write )  \ capture/compare mode register 2 input  mode
TIM4 $20 + constant TIM4_CCER ( read-write )  \ capture/compare enable  register
TIM4 $24 + constant TIM4_CNT ( read-write )  \ counter
TIM4 $28 + constant TIM4_PSC ( read-write )  \ prescaler
TIM4 $2C + constant TIM4_ARR ( read-write )  \ auto-reload register
TIM4 $34 + constant TIM4_CCR1 ( read-write )  \ capture/compare register 1
TIM4 $38 + constant TIM4_CCR2 ( read-write )  \ capture/compare register 2
TIM4 $3C + constant TIM4_CCR3 ( read-write )  \ capture/compare register 3
TIM4 $40 + constant TIM4_CCR4 ( read-write )  \ capture/compare register 4
TIM4 $48 + constant TIM4_DCR ( read-write )  \ DMA control register
TIM4 $4C + constant TIM4_DMAR ( read-write )  \ DMA address for full transfer
TIM4 $60 + constant TIM4_AF1 ( read-write )  \ TIM alternate function option register  1
TIM4 $68 + constant TIM4_TISEL ( read-write )  \ TIM timer input selection  register
: TIM4_CR1. cr ." TIM4_CR1.  RW   $" TIM4_CR1 @ dup hex.  bin1. ;
: TIM4_CR2. cr ." TIM4_CR2.  RW   $" TIM4_CR2 @ dup hex.  bin1. ;
: TIM4_SMCR. cr ." TIM4_SMCR.  RW   $" TIM4_SMCR @ dup hex.  bin1. ;
: TIM4_DIER. cr ." TIM4_DIER.  RW   $" TIM4_DIER @ dup hex.  bin1. ;
: TIM4_SR. cr ." TIM4_SR.  RW   $" TIM4_SR @ dup hex.  bin1. ;
: TIM4_EGR. cr ." TIM4_EGR " WRITEONLY ; 
: TIM4_CCMR1_Output. cr ." TIM4_CCMR1_Output.  RW   $" TIM4_CCMR1_Output @ dup hex.  bin1. ;
: TIM4_CCMR1_Input. cr ." TIM4_CCMR1_Input.  RW   $" TIM4_CCMR1_Input @ dup hex.  bin1. ;
: TIM4_CCMR2_Output. cr ." TIM4_CCMR2_Output.  RW   $" TIM4_CCMR2_Output @ dup hex.  bin1. ;
: TIM4_CCMR2_Input. cr ." TIM4_CCMR2_Input.  RW   $" TIM4_CCMR2_Input @ dup hex.  bin1. ;
: TIM4_CCER. cr ." TIM4_CCER.  RW   $" TIM4_CCER @ dup hex.  bin1. ;
: TIM4_CNT. cr ." TIM4_CNT.  RW   $" TIM4_CNT @ dup hex.  bin1. ;
: TIM4_PSC. cr ." TIM4_PSC.  RW   $" TIM4_PSC @ dup hex.  bin1. ;
: TIM4_ARR. cr ." TIM4_ARR.  RW   $" TIM4_ARR @ dup hex.  bin1. ;
: TIM4_CCR1. cr ." TIM4_CCR1.  RW   $" TIM4_CCR1 @ dup hex.  bin1. ;
: TIM4_CCR2. cr ." TIM4_CCR2.  RW   $" TIM4_CCR2 @ dup hex.  bin1. ;
: TIM4_CCR3. cr ." TIM4_CCR3.  RW   $" TIM4_CCR3 @ dup hex.  bin1. ;
: TIM4_CCR4. cr ." TIM4_CCR4.  RW   $" TIM4_CCR4 @ dup hex.  bin1. ;
: TIM4_DCR. cr ." TIM4_DCR.  RW   $" TIM4_DCR @ dup hex.  bin1. ;
: TIM4_DMAR. cr ." TIM4_DMAR.  RW   $" TIM4_DMAR @ dup hex.  bin1. ;
: TIM4_AF1. cr ." TIM4_AF1.  RW   $" TIM4_AF1 @ dup hex.  bin1. ;
: TIM4_TISEL. cr ." TIM4_TISEL.  RW   $" TIM4_TISEL @ dup hex.  bin1. ;
: TIM4.
TIM4_CR1.
TIM4_CR2.
TIM4_SMCR.
TIM4_DIER.
TIM4_SR.
TIM4_EGR.
TIM4_CCMR1_Output.
TIM4_CCMR1_Input.
TIM4_CCMR2_Output.
TIM4_CCMR2_Input.
TIM4_CCER.
TIM4_CNT.
TIM4_PSC.
TIM4_ARR.
TIM4_CCR1.
TIM4_CCR2.
TIM4_CCR3.
TIM4_CCR4.
TIM4_DCR.
TIM4_DMAR.
TIM4_AF1.
TIM4_TISEL.
;

$40000C00 constant TIM5 ( General purpose timers ) 
TIM5 $0 + constant TIM5_CR1 ( read-write )  \ control register 1
TIM5 $4 + constant TIM5_CR2 ( read-write )  \ control register 2
TIM5 $8 + constant TIM5_SMCR ( read-write )  \ slave mode control register
TIM5 $C + constant TIM5_DIER ( read-write )  \ DMA/Interrupt enable register
TIM5 $10 + constant TIM5_SR ( read-write )  \ status register
TIM5 $14 + constant TIM5_EGR ( write-only )  \ event generation register
TIM5 $18 + constant TIM5_CCMR1_Output ( read-write )  \ capture/compare mode register 1 output  mode
TIM5 $18 + constant TIM5_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM5 $1C + constant TIM5_CCMR2_Output ( read-write )  \ capture/compare mode register 2 output  mode
TIM5 $1C + constant TIM5_CCMR2_Input ( read-write )  \ capture/compare mode register 2 input  mode
TIM5 $20 + constant TIM5_CCER ( read-write )  \ capture/compare enable  register
TIM5 $24 + constant TIM5_CNT ( read-write )  \ counter
TIM5 $28 + constant TIM5_PSC ( read-write )  \ prescaler
TIM5 $2C + constant TIM5_ARR ( read-write )  \ auto-reload register
TIM5 $34 + constant TIM5_CCR1 ( read-write )  \ capture/compare register 1
TIM5 $38 + constant TIM5_CCR2 ( read-write )  \ capture/compare register 2
TIM5 $3C + constant TIM5_CCR3 ( read-write )  \ capture/compare register 3
TIM5 $40 + constant TIM5_CCR4 ( read-write )  \ capture/compare register 4
TIM5 $48 + constant TIM5_DCR ( read-write )  \ DMA control register
TIM5 $4C + constant TIM5_DMAR ( read-write )  \ DMA address for full transfer
TIM5 $60 + constant TIM5_AF1 ( read-write )  \ TIM alternate function option register  1
TIM5 $68 + constant TIM5_TISEL ( read-write )  \ TIM timer input selection  register
: TIM5_CR1. cr ." TIM5_CR1.  RW   $" TIM5_CR1 @ dup hex.  bin1. ;
: TIM5_CR2. cr ." TIM5_CR2.  RW   $" TIM5_CR2 @ dup hex.  bin1. ;
: TIM5_SMCR. cr ." TIM5_SMCR.  RW   $" TIM5_SMCR @ dup hex.  bin1. ;
: TIM5_DIER. cr ." TIM5_DIER.  RW   $" TIM5_DIER @ dup hex.  bin1. ;
: TIM5_SR. cr ." TIM5_SR.  RW   $" TIM5_SR @ dup hex.  bin1. ;
: TIM5_EGR. cr ." TIM5_EGR " WRITEONLY ; 
: TIM5_CCMR1_Output. cr ." TIM5_CCMR1_Output.  RW   $" TIM5_CCMR1_Output @ dup hex.  bin1. ;
: TIM5_CCMR1_Input. cr ." TIM5_CCMR1_Input.  RW   $" TIM5_CCMR1_Input @ dup hex.  bin1. ;
: TIM5_CCMR2_Output. cr ." TIM5_CCMR2_Output.  RW   $" TIM5_CCMR2_Output @ dup hex.  bin1. ;
: TIM5_CCMR2_Input. cr ." TIM5_CCMR2_Input.  RW   $" TIM5_CCMR2_Input @ dup hex.  bin1. ;
: TIM5_CCER. cr ." TIM5_CCER.  RW   $" TIM5_CCER @ dup hex.  bin1. ;
: TIM5_CNT. cr ." TIM5_CNT.  RW   $" TIM5_CNT @ dup hex.  bin1. ;
: TIM5_PSC. cr ." TIM5_PSC.  RW   $" TIM5_PSC @ dup hex.  bin1. ;
: TIM5_ARR. cr ." TIM5_ARR.  RW   $" TIM5_ARR @ dup hex.  bin1. ;
: TIM5_CCR1. cr ." TIM5_CCR1.  RW   $" TIM5_CCR1 @ dup hex.  bin1. ;
: TIM5_CCR2. cr ." TIM5_CCR2.  RW   $" TIM5_CCR2 @ dup hex.  bin1. ;
: TIM5_CCR3. cr ." TIM5_CCR3.  RW   $" TIM5_CCR3 @ dup hex.  bin1. ;
: TIM5_CCR4. cr ." TIM5_CCR4.  RW   $" TIM5_CCR4 @ dup hex.  bin1. ;
: TIM5_DCR. cr ." TIM5_DCR.  RW   $" TIM5_DCR @ dup hex.  bin1. ;
: TIM5_DMAR. cr ." TIM5_DMAR.  RW   $" TIM5_DMAR @ dup hex.  bin1. ;
: TIM5_AF1. cr ." TIM5_AF1.  RW   $" TIM5_AF1 @ dup hex.  bin1. ;
: TIM5_TISEL. cr ." TIM5_TISEL.  RW   $" TIM5_TISEL @ dup hex.  bin1. ;
: TIM5.
TIM5_CR1.
TIM5_CR2.
TIM5_SMCR.
TIM5_DIER.
TIM5_SR.
TIM5_EGR.
TIM5_CCMR1_Output.
TIM5_CCMR1_Input.
TIM5_CCMR2_Output.
TIM5_CCMR2_Input.
TIM5_CCER.
TIM5_CNT.
TIM5_PSC.
TIM5_ARR.
TIM5_CCR1.
TIM5_CCR2.
TIM5_CCR3.
TIM5_CCR4.
TIM5_DCR.
TIM5_DMAR.
TIM5_AF1.
TIM5_TISEL.
;

$40001800 constant TIM12 ( General purpose timers ) 
TIM12 $0 + constant TIM12_CR1 ( read-write )  \ control register 1
TIM12 $4 + constant TIM12_CR2 ( read-write )  \ control register 2
TIM12 $8 + constant TIM12_SMCR ( read-write )  \ slave mode control register
TIM12 $C + constant TIM12_DIER ( read-write )  \ DMA/Interrupt enable register
TIM12 $10 + constant TIM12_SR ( read-write )  \ status register
TIM12 $14 + constant TIM12_EGR ( write-only )  \ event generation register
TIM12 $18 + constant TIM12_CCMR1_Output ( read-write )  \ capture/compare mode register 1 output  mode
TIM12 $18 + constant TIM12_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM12 $1C + constant TIM12_CCMR2_Output ( read-write )  \ capture/compare mode register 2 output  mode
TIM12 $1C + constant TIM12_CCMR2_Input ( read-write )  \ capture/compare mode register 2 input  mode
TIM12 $20 + constant TIM12_CCER ( read-write )  \ capture/compare enable  register
TIM12 $24 + constant TIM12_CNT ( read-write )  \ counter
TIM12 $28 + constant TIM12_PSC ( read-write )  \ prescaler
TIM12 $2C + constant TIM12_ARR ( read-write )  \ auto-reload register
TIM12 $34 + constant TIM12_CCR1 ( read-write )  \ capture/compare register 1
TIM12 $38 + constant TIM12_CCR2 ( read-write )  \ capture/compare register 2
TIM12 $3C + constant TIM12_CCR3 ( read-write )  \ capture/compare register 3
TIM12 $40 + constant TIM12_CCR4 ( read-write )  \ capture/compare register 4
TIM12 $48 + constant TIM12_DCR ( read-write )  \ DMA control register
TIM12 $4C + constant TIM12_DMAR ( read-write )  \ DMA address for full transfer
TIM12 $60 + constant TIM12_AF1 ( read-write )  \ TIM alternate function option register  1
TIM12 $68 + constant TIM12_TISEL ( read-write )  \ TIM timer input selection  register
: TIM12_CR1. cr ." TIM12_CR1.  RW   $" TIM12_CR1 @ dup hex.  bin1. ;
: TIM12_CR2. cr ." TIM12_CR2.  RW   $" TIM12_CR2 @ dup hex.  bin1. ;
: TIM12_SMCR. cr ." TIM12_SMCR.  RW   $" TIM12_SMCR @ dup hex.  bin1. ;
: TIM12_DIER. cr ." TIM12_DIER.  RW   $" TIM12_DIER @ dup hex.  bin1. ;
: TIM12_SR. cr ." TIM12_SR.  RW   $" TIM12_SR @ dup hex.  bin1. ;
: TIM12_EGR. cr ." TIM12_EGR " WRITEONLY ; 
: TIM12_CCMR1_Output. cr ." TIM12_CCMR1_Output.  RW   $" TIM12_CCMR1_Output @ dup hex.  bin1. ;
: TIM12_CCMR1_Input. cr ." TIM12_CCMR1_Input.  RW   $" TIM12_CCMR1_Input @ dup hex.  bin1. ;
: TIM12_CCMR2_Output. cr ." TIM12_CCMR2_Output.  RW   $" TIM12_CCMR2_Output @ dup hex.  bin1. ;
: TIM12_CCMR2_Input. cr ." TIM12_CCMR2_Input.  RW   $" TIM12_CCMR2_Input @ dup hex.  bin1. ;
: TIM12_CCER. cr ." TIM12_CCER.  RW   $" TIM12_CCER @ dup hex.  bin1. ;
: TIM12_CNT. cr ." TIM12_CNT.  RW   $" TIM12_CNT @ dup hex.  bin1. ;
: TIM12_PSC. cr ." TIM12_PSC.  RW   $" TIM12_PSC @ dup hex.  bin1. ;
: TIM12_ARR. cr ." TIM12_ARR.  RW   $" TIM12_ARR @ dup hex.  bin1. ;
: TIM12_CCR1. cr ." TIM12_CCR1.  RW   $" TIM12_CCR1 @ dup hex.  bin1. ;
: TIM12_CCR2. cr ." TIM12_CCR2.  RW   $" TIM12_CCR2 @ dup hex.  bin1. ;
: TIM12_CCR3. cr ." TIM12_CCR3.  RW   $" TIM12_CCR3 @ dup hex.  bin1. ;
: TIM12_CCR4. cr ." TIM12_CCR4.  RW   $" TIM12_CCR4 @ dup hex.  bin1. ;
: TIM12_DCR. cr ." TIM12_DCR.  RW   $" TIM12_DCR @ dup hex.  bin1. ;
: TIM12_DMAR. cr ." TIM12_DMAR.  RW   $" TIM12_DMAR @ dup hex.  bin1. ;
: TIM12_AF1. cr ." TIM12_AF1.  RW   $" TIM12_AF1 @ dup hex.  bin1. ;
: TIM12_TISEL. cr ." TIM12_TISEL.  RW   $" TIM12_TISEL @ dup hex.  bin1. ;
: TIM12.
TIM12_CR1.
TIM12_CR2.
TIM12_SMCR.
TIM12_DIER.
TIM12_SR.
TIM12_EGR.
TIM12_CCMR1_Output.
TIM12_CCMR1_Input.
TIM12_CCMR2_Output.
TIM12_CCMR2_Input.
TIM12_CCER.
TIM12_CNT.
TIM12_PSC.
TIM12_ARR.
TIM12_CCR1.
TIM12_CCR2.
TIM12_CCR3.
TIM12_CCR4.
TIM12_DCR.
TIM12_DMAR.
TIM12_AF1.
TIM12_TISEL.
;

$40001C00 constant TIM13 ( General purpose timers ) 
TIM13 $0 + constant TIM13_CR1 ( read-write )  \ control register 1
TIM13 $4 + constant TIM13_CR2 ( read-write )  \ control register 2
TIM13 $8 + constant TIM13_SMCR ( read-write )  \ slave mode control register
TIM13 $C + constant TIM13_DIER ( read-write )  \ DMA/Interrupt enable register
TIM13 $10 + constant TIM13_SR ( read-write )  \ status register
TIM13 $14 + constant TIM13_EGR ( write-only )  \ event generation register
TIM13 $18 + constant TIM13_CCMR1_Output ( read-write )  \ capture/compare mode register 1 output  mode
TIM13 $18 + constant TIM13_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM13 $1C + constant TIM13_CCMR2_Output ( read-write )  \ capture/compare mode register 2 output  mode
TIM13 $1C + constant TIM13_CCMR2_Input ( read-write )  \ capture/compare mode register 2 input  mode
TIM13 $20 + constant TIM13_CCER ( read-write )  \ capture/compare enable  register
TIM13 $24 + constant TIM13_CNT ( read-write )  \ counter
TIM13 $28 + constant TIM13_PSC ( read-write )  \ prescaler
TIM13 $2C + constant TIM13_ARR ( read-write )  \ auto-reload register
TIM13 $34 + constant TIM13_CCR1 ( read-write )  \ capture/compare register 1
TIM13 $38 + constant TIM13_CCR2 ( read-write )  \ capture/compare register 2
TIM13 $3C + constant TIM13_CCR3 ( read-write )  \ capture/compare register 3
TIM13 $40 + constant TIM13_CCR4 ( read-write )  \ capture/compare register 4
TIM13 $48 + constant TIM13_DCR ( read-write )  \ DMA control register
TIM13 $4C + constant TIM13_DMAR ( read-write )  \ DMA address for full transfer
TIM13 $60 + constant TIM13_AF1 ( read-write )  \ TIM alternate function option register  1
TIM13 $68 + constant TIM13_TISEL ( read-write )  \ TIM timer input selection  register
: TIM13_CR1. cr ." TIM13_CR1.  RW   $" TIM13_CR1 @ dup hex.  bin1. ;
: TIM13_CR2. cr ." TIM13_CR2.  RW   $" TIM13_CR2 @ dup hex.  bin1. ;
: TIM13_SMCR. cr ." TIM13_SMCR.  RW   $" TIM13_SMCR @ dup hex.  bin1. ;
: TIM13_DIER. cr ." TIM13_DIER.  RW   $" TIM13_DIER @ dup hex.  bin1. ;
: TIM13_SR. cr ." TIM13_SR.  RW   $" TIM13_SR @ dup hex.  bin1. ;
: TIM13_EGR. cr ." TIM13_EGR " WRITEONLY ; 
: TIM13_CCMR1_Output. cr ." TIM13_CCMR1_Output.  RW   $" TIM13_CCMR1_Output @ dup hex.  bin1. ;
: TIM13_CCMR1_Input. cr ." TIM13_CCMR1_Input.  RW   $" TIM13_CCMR1_Input @ dup hex.  bin1. ;
: TIM13_CCMR2_Output. cr ." TIM13_CCMR2_Output.  RW   $" TIM13_CCMR2_Output @ dup hex.  bin1. ;
: TIM13_CCMR2_Input. cr ." TIM13_CCMR2_Input.  RW   $" TIM13_CCMR2_Input @ dup hex.  bin1. ;
: TIM13_CCER. cr ." TIM13_CCER.  RW   $" TIM13_CCER @ dup hex.  bin1. ;
: TIM13_CNT. cr ." TIM13_CNT.  RW   $" TIM13_CNT @ dup hex.  bin1. ;
: TIM13_PSC. cr ." TIM13_PSC.  RW   $" TIM13_PSC @ dup hex.  bin1. ;
: TIM13_ARR. cr ." TIM13_ARR.  RW   $" TIM13_ARR @ dup hex.  bin1. ;
: TIM13_CCR1. cr ." TIM13_CCR1.  RW   $" TIM13_CCR1 @ dup hex.  bin1. ;
: TIM13_CCR2. cr ." TIM13_CCR2.  RW   $" TIM13_CCR2 @ dup hex.  bin1. ;
: TIM13_CCR3. cr ." TIM13_CCR3.  RW   $" TIM13_CCR3 @ dup hex.  bin1. ;
: TIM13_CCR4. cr ." TIM13_CCR4.  RW   $" TIM13_CCR4 @ dup hex.  bin1. ;
: TIM13_DCR. cr ." TIM13_DCR.  RW   $" TIM13_DCR @ dup hex.  bin1. ;
: TIM13_DMAR. cr ." TIM13_DMAR.  RW   $" TIM13_DMAR @ dup hex.  bin1. ;
: TIM13_AF1. cr ." TIM13_AF1.  RW   $" TIM13_AF1 @ dup hex.  bin1. ;
: TIM13_TISEL. cr ." TIM13_TISEL.  RW   $" TIM13_TISEL @ dup hex.  bin1. ;
: TIM13.
TIM13_CR1.
TIM13_CR2.
TIM13_SMCR.
TIM13_DIER.
TIM13_SR.
TIM13_EGR.
TIM13_CCMR1_Output.
TIM13_CCMR1_Input.
TIM13_CCMR2_Output.
TIM13_CCMR2_Input.
TIM13_CCER.
TIM13_CNT.
TIM13_PSC.
TIM13_ARR.
TIM13_CCR1.
TIM13_CCR2.
TIM13_CCR3.
TIM13_CCR4.
TIM13_DCR.
TIM13_DMAR.
TIM13_AF1.
TIM13_TISEL.
;

$40002000 constant TIM14 ( General purpose timers ) 
TIM14 $0 + constant TIM14_CR1 ( read-write )  \ control register 1
TIM14 $4 + constant TIM14_CR2 ( read-write )  \ control register 2
TIM14 $8 + constant TIM14_SMCR ( read-write )  \ slave mode control register
TIM14 $C + constant TIM14_DIER ( read-write )  \ DMA/Interrupt enable register
TIM14 $10 + constant TIM14_SR ( read-write )  \ status register
TIM14 $14 + constant TIM14_EGR ( write-only )  \ event generation register
TIM14 $18 + constant TIM14_CCMR1_Output ( read-write )  \ capture/compare mode register 1 output  mode
TIM14 $18 + constant TIM14_CCMR1_Input ( read-write )  \ capture/compare mode register 1 input  mode
TIM14 $1C + constant TIM14_CCMR2_Output ( read-write )  \ capture/compare mode register 2 output  mode
TIM14 $1C + constant TIM14_CCMR2_Input ( read-write )  \ capture/compare mode register 2 input  mode
TIM14 $20 + constant TIM14_CCER ( read-write )  \ capture/compare enable  register
TIM14 $24 + constant TIM14_CNT ( read-write )  \ counter
TIM14 $28 + constant TIM14_PSC ( read-write )  \ prescaler
TIM14 $2C + constant TIM14_ARR ( read-write )  \ auto-reload register
TIM14 $34 + constant TIM14_CCR1 ( read-write )  \ capture/compare register 1
TIM14 $38 + constant TIM14_CCR2 ( read-write )  \ capture/compare register 2
TIM14 $3C + constant TIM14_CCR3 ( read-write )  \ capture/compare register 3
TIM14 $40 + constant TIM14_CCR4 ( read-write )  \ capture/compare register 4
TIM14 $48 + constant TIM14_DCR ( read-write )  \ DMA control register
TIM14 $4C + constant TIM14_DMAR ( read-write )  \ DMA address for full transfer
TIM14 $60 + constant TIM14_AF1 ( read-write )  \ TIM alternate function option register  1
TIM14 $68 + constant TIM14_TISEL ( read-write )  \ TIM timer input selection  register
: TIM14_CR1. cr ." TIM14_CR1.  RW   $" TIM14_CR1 @ dup hex.  bin1. ;
: TIM14_CR2. cr ." TIM14_CR2.  RW   $" TIM14_CR2 @ dup hex.  bin1. ;
: TIM14_SMCR. cr ." TIM14_SMCR.  RW   $" TIM14_SMCR @ dup hex.  bin1. ;
: TIM14_DIER. cr ." TIM14_DIER.  RW   $" TIM14_DIER @ dup hex.  bin1. ;
: TIM14_SR. cr ." TIM14_SR.  RW   $" TIM14_SR @ dup hex.  bin1. ;
: TIM14_EGR. cr ." TIM14_EGR " WRITEONLY ; 
: TIM14_CCMR1_Output. cr ." TIM14_CCMR1_Output.  RW   $" TIM14_CCMR1_Output @ dup hex.  bin1. ;
: TIM14_CCMR1_Input. cr ." TIM14_CCMR1_Input.  RW   $" TIM14_CCMR1_Input @ dup hex.  bin1. ;
: TIM14_CCMR2_Output. cr ." TIM14_CCMR2_Output.  RW   $" TIM14_CCMR2_Output @ dup hex.  bin1. ;
: TIM14_CCMR2_Input. cr ." TIM14_CCMR2_Input.  RW   $" TIM14_CCMR2_Input @ dup hex.  bin1. ;
: TIM14_CCER. cr ." TIM14_CCER.  RW   $" TIM14_CCER @ dup hex.  bin1. ;
: TIM14_CNT. cr ." TIM14_CNT.  RW   $" TIM14_CNT @ dup hex.  bin1. ;
: TIM14_PSC. cr ." TIM14_PSC.  RW   $" TIM14_PSC @ dup hex.  bin1. ;
: TIM14_ARR. cr ." TIM14_ARR.  RW   $" TIM14_ARR @ dup hex.  bin1. ;
: TIM14_CCR1. cr ." TIM14_CCR1.  RW   $" TIM14_CCR1 @ dup hex.  bin1. ;
: TIM14_CCR2. cr ." TIM14_CCR2.  RW   $" TIM14_CCR2 @ dup hex.  bin1. ;
: TIM14_CCR3. cr ." TIM14_CCR3.  RW   $" TIM14_CCR3 @ dup hex.  bin1. ;
: TIM14_CCR4. cr ." TIM14_CCR4.  RW   $" TIM14_CCR4 @ dup hex.  bin1. ;
: TIM14_DCR. cr ." TIM14_DCR.  RW   $" TIM14_DCR @ dup hex.  bin1. ;
: TIM14_DMAR. cr ." TIM14_DMAR.  RW   $" TIM14_DMAR @ dup hex.  bin1. ;
: TIM14_AF1. cr ." TIM14_AF1.  RW   $" TIM14_AF1 @ dup hex.  bin1. ;
: TIM14_TISEL. cr ." TIM14_TISEL.  RW   $" TIM14_TISEL @ dup hex.  bin1. ;
: TIM14.
TIM14_CR1.
TIM14_CR2.
TIM14_SMCR.
TIM14_DIER.
TIM14_SR.
TIM14_EGR.
TIM14_CCMR1_Output.
TIM14_CCMR1_Input.
TIM14_CCMR2_Output.
TIM14_CCMR2_Input.
TIM14_CCER.
TIM14_CNT.
TIM14_PSC.
TIM14_ARR.
TIM14_CCR1.
TIM14_CCR2.
TIM14_CCR3.
TIM14_CCR4.
TIM14_DCR.
TIM14_DMAR.
TIM14_AF1.
TIM14_TISEL.
;

$40001000 constant TIM6 ( Basic timers ) 
TIM6 $0 + constant TIM6_CR1 ( read-write )  \ control register 1
TIM6 $4 + constant TIM6_CR2 ( read-write )  \ control register 2
TIM6 $C + constant TIM6_DIER ( read-write )  \ DMA/Interrupt enable register
TIM6 $10 + constant TIM6_SR ( read-write )  \ status register
TIM6 $14 + constant TIM6_EGR ( write-only )  \ event generation register
TIM6 $24 + constant TIM6_CNT ( read-write )  \ counter
TIM6 $28 + constant TIM6_PSC ( read-write )  \ prescaler
TIM6 $2C + constant TIM6_ARR ( read-write )  \ auto-reload register
: TIM6_CR1. cr ." TIM6_CR1.  RW   $" TIM6_CR1 @ dup hex.  bin1. ;
: TIM6_CR2. cr ." TIM6_CR2.  RW   $" TIM6_CR2 @ dup hex.  bin1. ;
: TIM6_DIER. cr ." TIM6_DIER.  RW   $" TIM6_DIER @ dup hex.  bin1. ;
: TIM6_SR. cr ." TIM6_SR.  RW   $" TIM6_SR @ dup hex.  bin1. ;
: TIM6_EGR. cr ." TIM6_EGR " WRITEONLY ; 
: TIM6_CNT. cr ." TIM6_CNT.  RW   $" TIM6_CNT @ dup hex.  bin1. ;
: TIM6_PSC. cr ." TIM6_PSC.  RW   $" TIM6_PSC @ dup hex.  bin1. ;
: TIM6_ARR. cr ." TIM6_ARR.  RW   $" TIM6_ARR @ dup hex.  bin1. ;
: TIM6.
TIM6_CR1.
TIM6_CR2.
TIM6_DIER.
TIM6_SR.
TIM6_EGR.
TIM6_CNT.
TIM6_PSC.
TIM6_ARR.
;

$40001400 constant TIM7 ( Basic timers ) 
TIM7 $0 + constant TIM7_CR1 ( read-write )  \ control register 1
TIM7 $4 + constant TIM7_CR2 ( read-write )  \ control register 2
TIM7 $C + constant TIM7_DIER ( read-write )  \ DMA/Interrupt enable register
TIM7 $10 + constant TIM7_SR ( read-write )  \ status register
TIM7 $14 + constant TIM7_EGR ( write-only )  \ event generation register
TIM7 $24 + constant TIM7_CNT ( read-write )  \ counter
TIM7 $28 + constant TIM7_PSC ( read-write )  \ prescaler
TIM7 $2C + constant TIM7_ARR ( read-write )  \ auto-reload register
: TIM7_CR1. cr ." TIM7_CR1.  RW   $" TIM7_CR1 @ dup hex.  bin1. ;
: TIM7_CR2. cr ." TIM7_CR2.  RW   $" TIM7_CR2 @ dup hex.  bin1. ;
: TIM7_DIER. cr ." TIM7_DIER.  RW   $" TIM7_DIER @ dup hex.  bin1. ;
: TIM7_SR. cr ." TIM7_SR.  RW   $" TIM7_SR @ dup hex.  bin1. ;
: TIM7_EGR. cr ." TIM7_EGR " WRITEONLY ; 
: TIM7_CNT. cr ." TIM7_CNT.  RW   $" TIM7_CNT @ dup hex.  bin1. ;
: TIM7_PSC. cr ." TIM7_PSC.  RW   $" TIM7_PSC @ dup hex.  bin1. ;
: TIM7_ARR. cr ." TIM7_ARR.  RW   $" TIM7_ARR @ dup hex.  bin1. ;
: TIM7.
TIM7_CR1.
TIM7_CR2.
TIM7_DIER.
TIM7_SR.
TIM7_EGR.
TIM7_CNT.
TIM7_PSC.
TIM7_ARR.
;

$5C001000 constant DBGMCU ( Microcontroller Debug Unit ) 
DBGMCU $0 + constant DBGMCU_IDC ( read-only )  \ DBGMCU Identity Code Register
DBGMCU $4 + constant DBGMCU_CR ( read-write )  \ DBGMCU Configuration Register
DBGMCU $34 + constant DBGMCU_APB3FZ1 ( read-write )  \ DBGMCU APB3 peripheral freeze register
DBGMCU $3C + constant DBGMCU_APB1LFZ1 ( read-write )  \ DBGMCU APB1L peripheral freeze register
DBGMCU $4C + constant DBGMCU_APB2FZ1 ( read-write )  \ DBGMCU APB2 peripheral freeze register
DBGMCU $54 + constant DBGMCU_APB4FZ1 ( read-write )  \ DBGMCU APB4 peripheral freeze register
: DBGMCU_IDC. cr ." DBGMCU_IDC.  RO   $" DBGMCU_IDC @ dup hex.  bin1. ;
: DBGMCU_CR. cr ." DBGMCU_CR.  RW   $" DBGMCU_CR @ dup hex.  bin1. ;
: DBGMCU_APB3FZ1. cr ." DBGMCU_APB3FZ1.  RW   $" DBGMCU_APB3FZ1 @ dup hex.  bin1. ;
: DBGMCU_APB1LFZ1. cr ." DBGMCU_APB1LFZ1.  RW   $" DBGMCU_APB1LFZ1 @ dup hex.  bin1. ;
: DBGMCU_APB2FZ1. cr ." DBGMCU_APB2FZ1.  RW   $" DBGMCU_APB2FZ1 @ dup hex.  bin1. ;
: DBGMCU_APB4FZ1. cr ." DBGMCU_APB4FZ1.  RW   $" DBGMCU_APB4FZ1 @ dup hex.  bin1. ;
: DBGMCU.
DBGMCU_IDC.
DBGMCU_CR.
DBGMCU_APB3FZ1.
DBGMCU_APB1LFZ1.
DBGMCU_APB2FZ1.
DBGMCU_APB4FZ1.
;


compiletoram
