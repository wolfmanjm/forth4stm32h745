\ TEMPLATE FILE for STM32H750x
\ created by svdcutter for Mecrisp-Stellaris Forth by Matthias Koch
\ sdvcutter  takes a CMSIS-SVD file plus a hand edited config.xml file as input 
\ By Terry Porter "terry@tjporter.com.au", released under the GPL V2 Licence
\ Available forth template words as selected by config.xm 

compiletoflash


$58003800 constant COMP1 ( COMP1 ) 
COMP1 $0 + constant COMP1_COMP1_SR ( read-only )  \ Comparator status register
COMP1 $4 + constant COMP1_COMP1_ICFR ( write-only )  \ Comparator interrupt clear flag  register
COMP1 $8 + constant COMP1_COMP1_OR ( read-write )  \ Comparator option register
COMP1 $C + constant COMP1_COMP1_CFGR1 ( read-write )  \ Comparator configuration register  1
COMP1 $10 + constant COMP1_COMP1_CFGR2 ( read-write )  \ Comparator configuration register  2
$40008400 constant CRS ( CRS ) 
CRS $0 + constant CRS_CRS_CR (  )  \ CRS control register
CRS $4 + constant CRS_CRS_CFGR ( read-write )  \ This register can be written only when the  frequency error counter is disabled CEN bit is cleared  in CRS_CR. When the counter is enabled, this register is  write-protected.
CRS $8 + constant CRS_CRS_ISR ( read-only )  \ CRS interrupt and status  register
CRS $C + constant CRS_CRS_ICR ( read-write )  \ CRS interrupt flag clear  register
$40006C00 constant CEC ( CEC ) 
CEC $0 + constant CEC_CEC_CR ( read-write )  \ CEC control register
CEC $4 + constant CEC_CEC_CFGR ( read-write )  \ This register is used to configure the  HDMI-CEC controller. It is mandatory to write CEC_CFGR  only when CECEN=0.
CEC $8 + constant CEC_CEC_TXDR ( write-only )  \ CEC Tx data register
CEC $C + constant CEC_CEC_RXDR ( read-only )  \ CEC Rx Data Register
CEC $10 + constant CEC_CEC_ISR ( read-write )  \ CEC Interrupt and Status  Register
CEC $14 + constant CEC_CEC_IER ( read-write )  \ CEC interrupt enable register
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
$48021800 constant RNG ( RNG ) 
RNG $0 + constant RNG_RNG_CR ( read-write )  \ RNG control register
RNG $4 + constant RNG_RNG_SR (  )  \ RNG status register
RNG $8 + constant RNG_RNG_DR ( read-only )  \ The RNG_DR register is a read-only register  that delivers a 32-bit random value when read. The  content of this register is valid when DRDY= 1, even if  RNGEN=0.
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
$58003C00 constant VREFBUF ( VREFBUF ) 
VREFBUF $0 + constant VREFBUF_VREFBUF_CSR (  )  \ VREFBUF control and status  register
VREFBUF $4 + constant VREFBUF_VREFBUF_CCR ( read-write )  \ VREFBUF calibration control  register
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
$58026300 constant ADC3_Common ( Analog-to-Digital Converter ) 
ADC3_Common $0 + constant ADC3_Common_CSR ( read-only )  \ ADC Common status register
ADC3_Common $8 + constant ADC3_Common_CCR ( read-write )  \ ADC common control register
ADC3_Common $C + constant ADC3_Common_CDR ( read-only )  \ ADC common regular data register for dual  and triple modes
$40022300 constant ADC12_Common ( Analog-to-Digital Converter ) 
ADC12_Common $0 + constant ADC12_Common_CSR ( read-only )  \ ADC Common status register
ADC12_Common $8 + constant ADC12_Common_CCR ( read-write )  \ ADC common control register
ADC12_Common $C + constant ADC12_Common_CDR ( read-only )  \ ADC common regular data register for dual  and triple modes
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
$58024C00 constant CRC ( Cryptographic processor ) 
CRC $0 + constant CRC_DR ( read-write )  \ Data register
CRC $4 + constant CRC_IDR ( read-write )  \ Independent Data register
CRC $8 + constant CRC_CR (  )  \ Control register
CRC $C + constant CRC_INIT ( read-write )  \ Initial CRC value
CRC $10 + constant CRC_POL ( read-write )  \ CRC polynomial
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
RCC $D4 + constant RCC_AHB3ENR ( read-write )  \ RCC AHB3 Clock Register
RCC $D8 + constant RCC_AHB1ENR ( read-write )  \ RCC AHB1 Clock Register
RCC $DC + constant RCC_AHB2ENR ( read-write )  \ RCC AHB2 Clock Register
RCC $E0 + constant RCC_AHB4ENR ( read-write )  \ RCC AHB4 Clock Register
RCC $E4 + constant RCC_APB3ENR ( read-write )  \ RCC APB3 Clock Register
RCC $E8 + constant RCC_APB1LENR ( read-write )  \ RCC APB1 Clock Register
RCC $EC + constant RCC_APB1HENR ( read-write )  \ RCC APB1 Clock Register
RCC $F0 + constant RCC_APB2ENR ( read-write )  \ RCC APB2 Clock Register
RCC $F4 + constant RCC_APB4ENR ( read-write )  \ RCC APB4 Clock Register
RCC $FC + constant RCC_AHB3LPENR ( read-write )  \ RCC AHB3 Sleep Clock Register
RCC $100 + constant RCC_AHB1LPENR ( read-write )  \ RCC AHB1 Sleep Clock Register
RCC $104 + constant RCC_AHB2LPENR ( read-write )  \ RCC AHB2 Sleep Clock Register
RCC $108 + constant RCC_AHB4LPENR ( read-write )  \ RCC AHB4 Sleep Clock Register
RCC $10C + constant RCC_APB3LPENR ( read-write )  \ RCC APB3 Sleep Clock Register
RCC $110 + constant RCC_APB1LLPENR ( read-write )  \ RCC APB1 Low Sleep Clock  Register
RCC $114 + constant RCC_APB1HLPENR ( read-write )  \ RCC APB1 High Sleep Clock  Register
RCC $118 + constant RCC_APB2LPENR ( read-write )  \ RCC APB2 Sleep Clock Register
RCC $11C + constant RCC_APB4LPENR ( read-write )  \ RCC APB4 Sleep Clock Register
RCC $130 + constant RCC_C1_RSR ( read-write )  \ RCC Reset Status Register
RCC $134 + constant RCC_C1_AHB3ENR ( read-write )  \ RCC AHB3 Clock Register
RCC $138 + constant RCC_C1_AHB1ENR ( read-write )  \ RCC AHB1 Clock Register
RCC $13C + constant RCC_C1_AHB2ENR ( read-write )  \ RCC AHB2 Clock Register
RCC $140 + constant RCC_C1_AHB4ENR ( read-write )  \ RCC AHB4 Clock Register
RCC $144 + constant RCC_C1_APB3ENR ( read-write )  \ RCC APB3 Clock Register
RCC $148 + constant RCC_C1_APB1LENR ( read-write )  \ RCC APB1 Clock Register
RCC $14C + constant RCC_C1_APB1HENR ( read-write )  \ RCC APB1 Clock Register
RCC $150 + constant RCC_C1_APB2ENR ( read-write )  \ RCC APB2 Clock Register
RCC $154 + constant RCC_C1_APB4ENR ( read-write )  \ RCC APB4 Clock Register
RCC $15C + constant RCC_C1_AHB3LPENR ( read-write )  \ RCC AHB3 Sleep Clock Register
RCC $160 + constant RCC_C1_AHB1LPENR ( read-write )  \ RCC AHB1 Sleep Clock Register
RCC $164 + constant RCC_C1_AHB2LPENR ( read-write )  \ RCC AHB2 Sleep Clock Register
RCC $168 + constant RCC_C1_AHB4LPENR ( read-write )  \ RCC AHB4 Sleep Clock Register
RCC $16C + constant RCC_C1_APB3LPENR ( read-write )  \ RCC APB3 Sleep Clock Register
RCC $170 + constant RCC_C1_APB1LLPENR ( read-write )  \ RCC APB1 Low Sleep Clock  Register
RCC $174 + constant RCC_C1_APB1HLPENR ( read-write )  \ RCC APB1 High Sleep Clock  Register
RCC $178 + constant RCC_C1_APB2LPENR ( read-write )  \ RCC APB2 Sleep Clock Register
RCC $17C + constant RCC_C1_APB4LPENR ( read-write )  \ RCC APB4 Sleep Clock Register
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
$52008000 constant DELAY_Block_SDMMC1 ( DELAY_Block_SDMMC1 ) 
DELAY_Block_SDMMC1 $0 + constant DELAY_Block_SDMMC1_CR ( read-write )  \ DLYB control register
DELAY_Block_SDMMC1 $4 + constant DELAY_Block_SDMMC1_CFGR ( read-write )  \ DLYB configuration register
$52006000 constant DELAY_Block_QUADSPI ( DELAY_Block_SDMMC1 ) 
DELAY_Block_QUADSPI $0 + constant DELAY_Block_QUADSPI_CR ( read-write )  \ DLYB control register
DELAY_Block_QUADSPI $4 + constant DELAY_Block_QUADSPI_CFGR ( read-write )  \ DLYB configuration register
$48022800 constant DELAY_Block_SDMMC2 ( DELAY_Block_SDMMC1 ) 
DELAY_Block_SDMMC2 $0 + constant DELAY_Block_SDMMC2_CR ( read-write )  \ DLYB control register
DELAY_Block_SDMMC2 $4 + constant DELAY_Block_SDMMC2_CFGR ( read-write )  \ DLYB configuration register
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
$40001000 constant TIM6 ( Basic timers ) 
TIM6 $0 + constant TIM6_CR1 ( read-write )  \ control register 1
TIM6 $4 + constant TIM6_CR2 ( read-write )  \ control register 2
TIM6 $C + constant TIM6_DIER ( read-write )  \ DMA/Interrupt enable register
TIM6 $10 + constant TIM6_SR ( read-write )  \ status register
TIM6 $14 + constant TIM6_EGR ( write-only )  \ event generation register
TIM6 $24 + constant TIM6_CNT ( read-write )  \ counter
TIM6 $28 + constant TIM6_PSC ( read-write )  \ prescaler
TIM6 $2C + constant TIM6_ARR ( read-write )  \ auto-reload register
$40001400 constant TIM7 ( Basic timers ) 
TIM7 $0 + constant TIM7_CR1 ( read-write )  \ control register 1
TIM7 $4 + constant TIM7_CR2 ( read-write )  \ control register 2
TIM7 $C + constant TIM7_DIER ( read-write )  \ DMA/Interrupt enable register
TIM7 $10 + constant TIM7_SR ( read-write )  \ status register
TIM7 $14 + constant TIM7_EGR ( write-only )  \ event generation register
TIM7 $24 + constant TIM7_CNT ( read-write )  \ counter
TIM7 $28 + constant TIM7_PSC ( read-write )  \ prescaler
TIM7 $2C + constant TIM7_ARR ( read-write )  \ auto-reload register
$5C001000 constant DBGMCU ( Microcontroller Debug Unit ) 
DBGMCU $0 + constant DBGMCU_IDC ( read-only )  \ DBGMCU Identity Code Register
DBGMCU $4 + constant DBGMCU_CR ( read-write )  \ DBGMCU Configuration Register
DBGMCU $34 + constant DBGMCU_APB3FZ1 ( read-write )  \ DBGMCU APB3 peripheral freeze register
DBGMCU $3C + constant DBGMCU_APB1LFZ1 ( read-write )  \ DBGMCU APB1L peripheral freeze register
DBGMCU $4C + constant DBGMCU_APB2FZ1 ( read-write )  \ DBGMCU APB2 peripheral freeze register
DBGMCU $54 + constant DBGMCU_APB4FZ1 ( read-write )  \ DBGMCU APB4 peripheral freeze register

compiletoram
